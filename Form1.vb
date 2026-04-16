Imports System
Imports System.ComponentModel
Imports System.Diagnostics
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography.X509Certificates
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Forms
'Imports Excel = Microsoft.Office.Interop.Excel
Imports WF = System.Windows.Forms

Imports ClosedXML.Excel
Imports System.Linq
Imports Timer = System.Windows.Forms.Timer




Module Program
    <STAThread>
    Sub Main()
        AddHandler AppDomain.CurrentDomain.UnhandledException, AddressOf OnUnhandled
        AddHandler Application.ThreadException, AddressOf OnThreadException
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New Form1())
    End Sub

    Private Sub OnUnhandled(sender As Object, e As UnhandledExceptionEventArgs)
        MessageBox.Show(e.ExceptionObject.ToString(), "Unhandled", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Private Sub OnThreadException(sender As Object, e As Threading.ThreadExceptionEventArgs)
        MessageBox.Show(e.Exception.ToString(), "ThreadException", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
End Module





Module ExportImport

    ' ======== CONFIG: set your shared path here ========
    Public ReadOnly Property SHARE_ROOT As String =
        Path.Combine("C:\Users", Environment.UserName, "Safeway, Inc", "Safeway, Inc - LiveView Repository")



    Private Function ResolveIncidentExportFolder(incNumber As String) As String


        ' Base root
        Directory.CreateDirectory(SHARE_ROOT)

        Dim safeInc As String = ToSafeFileSegment(incNumber, 40)
        If String.IsNullOrWhiteSpace(safeInc) Then
            safeInc = "NO_INC"
        End If

        ' Look for any existing folder that starts with "<INC> - "
        Dim existing = Directory.GetDirectories(SHARE_ROOT).
        FirstOrDefault(Function(d)
                           Path.GetFileName(d).
                               StartsWith(safeInc & " - ", StringComparison.OrdinalIgnoreCase)

                       End Function)

        If existing IsNot Nothing Then
            Return existing
        End If

        ' Otherwise, create a new folder with today's date
        Dim datePart As String = DateTime.Now.ToString("MMM-dd-yyyy", CultureInfo.InvariantCulture)
        Dim folderName As String = $"{safeInc} - {datePart}"
        Dim fullPath As String = Path.Combine(SHARE_ROOT, folderName)

        Directory.CreateDirectory(fullPath)
        Return fullPath
    End Function



    Private Function ToSafeFileSegment(input As String, Optional maxLen As Integer = 40) As String
        If String.IsNullOrWhiteSpace(input) Then Return String.Empty

        Dim invalid = IO.Path.GetInvalidFileNameChars()
        Dim cleaned = New String(input.Select(Function(ch) If(invalid.Contains(ch), " "c, ch)).ToArray())

        cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, "\s+", " ").Trim()

        If cleaned.Length > maxLen Then cleaned = cleaned.Substring(0, maxLen)

        Return cleaned
    End Function



    Public Function SaveFormScreenshotNextToSpreadsheet(targetForm As Form, spreadsheetFilePath As String) As String
        If targetForm Is Nothing Then Throw New ArgumentNullException(NameOf(targetForm))
        If String.IsNullOrWhiteSpace(spreadsheetFilePath) Then _
            Throw New ArgumentException("Spreadsheet file path cannot be empty.", NameOf(spreadsheetFilePath))

        Dim pngPath As String = Path.ChangeExtension(spreadsheetFilePath, ".png")
        Dim dir As String = Path.GetDirectoryName(pngPath)
        If String.IsNullOrEmpty(dir) Then _
            Throw New ArgumentException("Invalid spreadsheet path.", NameOf(spreadsheetFilePath))
        Directory.CreateDirectory(dir)

        ' Make sure our app window is the foreground window so CopyFromScreen captures it (not Excel).
        ' Give the UI a moment to settle after export.
        Try
            targetForm.Activate()
        Catch
            ' Ignore if cannot activate.
        End Try
        Application.DoEvents()
        Thread.Sleep(120) ' small pause to avoid racing with Excel focus/paint

        ' Ensure layout is up to date
        targetForm.Refresh()
        targetForm.Update()

        Using bmp As New Bitmap(targetForm.Width, targetForm.Height)
            Dim captured As Boolean = False

            ' Preferred: DrawToBitmap (crisp vector rendering for standard controls)
            Try
                targetForm.DrawToBitmap(bmp, New Rectangle(0, 0, bmp.Width, bmp.Height))
                captured = True
            Catch
                ' Some controls (e.g., GPU-accelerated, browser controls) may not render here
            End Try

            ' Fallback: capture the rectangle from the screen (reliable for "what you see")
            If Not captured Then
                Dim topLeftOnScreen As Point = targetForm.PointToScreen(Point.Empty)
                Using g As Graphics = Graphics.FromImage(bmp)
                    g.CopyFromScreen(topLeftOnScreen, Point.Empty, targetForm.Size)
                End Using
            End If

            bmp.Save(pngPath, ImageFormat.Png)
        End Using

        Return pngPath
    End Function



    ' ===================== CLOSEDXML EXPORT =====================
    Public Function ExportFormToExcel(f As Form1) As String
        Directory.CreateDirectory(SHARE_ROOT)

        ' Build file name (you can include your INC if you have it)
        Dim stamp As String = DateTime.Now.ToString("yyMMdd_HHmm")
        Dim prioRaw As String = If(f.btnPrio.Text = "Raise to P1", "P2", "P1")
        Dim miRaw As String = If(f.btnPromoted.Text = "Promoted", "Non-MI", "MI")

        Dim incSafe As String = ToSafeFileSegment(If(f.tbINC.Text, String.Empty), 30)
        Dim prioSafe As String = ToSafeFileSegment(prioRaw, 10)
        Dim miSafe As String = ToSafeFileSegment(miRaw, 10)
        Dim descSafe As String = ToSafeFileSegment(String.Join(" ", f.tbDesc.Text.Split({vbCr, vbLf}, StringSplitOptions.RemoveEmptyEntries)), 50)
        Dim userId As String = ToSafeFileSegment(Environment.UserName)
        Dim userSafe As String = ToSafeFileSegment(userId, 40)

        If String.IsNullOrWhiteSpace(incSafe) Then incSafe = "NO_INC"
        If String.IsNullOrWhiteSpace(descSafe) Then descSafe = "NoDesc"
        If String.IsNullOrWhiteSpace(userSafe) Then userSafe = "UnknownUser"

        Dim fileName As String = $"{incSafe} - {prioSafe}({miSafe}) - {descSafe} - {stamp}.xlsx"
        'Dim filePath As String = IO.Path.Combine(SHARE_ROOT, fileName)


        ' Resolve per-INC export folder
        Dim exportFolder As String = ResolveIncidentExportFolder(f.tbINC.Text)

        Dim filePath As String = IO.Path.Combine(exportFolder, fileName)



        Try
            ' Collect data from the form
            Dim summary As List(Of (String, String)) = CollectSummary(f)
            Dim findings As List(Of String()) = CollectFindings(f)
            Dim actions As List(Of String()) = CollectActionItemsB(f)
            Dim teams As List(Of String()) = CollectTeamEngaged(f)

            ' Create workbook via ClosedXML
            Using wb As New XLWorkbook()

                ' Summary sheet
                Dim wsSummary = wb.Worksheets.Add("Summary")
                wsSummary.Cell(1, 1).Value = "Key"
                wsSummary.Cell(1, 2).Value = "Value"
                wsSummary.Range(1, 1, 1, 2).Style.Font.Bold = True
                For r = 0 To summary.Count - 1
                    wsSummary.Cell(r + 2, 1).Value = summary(r).Item1
                    wsSummary.Cell(r + 2, 2).Value = summary(r).Item2
                Next
                AdjustToContentsSafe(wsSummary)

                ' Findings
                Dim wsFindings = wb.Worksheets.Add("Findings")
                WriteWithHeader_CXL(wsFindings,
                                    {"Finding/Notes", "Time Stamp (MST)"},
                                    findings)

                ' Action Items
                Dim wsActions = wb.Worksheets.Add("Action Items")
                WriteWithHeader_CXL(wsActions,
                                    {"Team", "Action Plan", "Time Started", "ETA", "Status/Reason"},
                                    actions)

                ' Teams Engaged
                Dim wsTeams = wb.Worksheets.Add("Teams Engaged")
                WriteWithHeader_CXL(wsTeams,
                                    {"Team", "Time Engaged"},
                                    teams)

                ' -------- CHANGE SCRUB SHEET --------
                If f._changeScrubRows IsNot Nothing AndAlso f._changeScrubRows.Count > 0 Then

                    Dim wsChange = wb.Worksheets.Add("Change Scrub")

                    ' Headers (11 base columns + Selected)
                    wsChange.Cell(1, 1).Value = "Number"
                    wsChange.Cell(1, 2).Value = "Short Description"
                    wsChange.Cell(1, 3).Value = "Approval"
                    wsChange.Cell(1, 4).Value = "Type"
                    wsChange.Cell(1, 5).Value = "State"
                    wsChange.Cell(1, 6).Value = "Planned Start"
                    wsChange.Cell(1, 7).Value = "Planned End"
                    wsChange.Cell(1, 8).Value = "Assigned To"
                    wsChange.Cell(1, 9).Value = "Phase State"
                    wsChange.Cell(1, 10).Value = "Affected CIs"
                    wsChange.Cell(1, 11).Value = "Impacted Services"
                    wsChange.Cell(1, 12).Value = "Selected"

                    ' Bold headers
                    wsChange.Range(1, 1, 1, 12).Style.Font.Bold = True

                    ' Fill rows
                    Dim r As Integer = 2
                    For Each row In f._changeScrubRows

                        wsChange.Cell(r, 1).Value = row.Number
                        wsChange.Cell(r, 2).Value = row.ShortDescription
                        wsChange.Cell(r, 3).Value = row.Approval
                        wsChange.Cell(r, 4).Value = row.Type
                        wsChange.Cell(r, 5).Value = row.State
                        wsChange.Cell(r, 6).Value = row.PlannedStart
                        wsChange.Cell(r, 7).Value = row.PlannedEnd
                        wsChange.Cell(r, 8).Value = row.AssignedTo
                        wsChange.Cell(r, 9).Value = row.PhaseState
                        wsChange.Cell(r, 10).Value = row.AffectedCIs
                        wsChange.Cell(r, 11).Value = row.ImpactedServices
                        wsChange.Cell(r, 12).Value = row.Selected

                        r += 1
                    Next

                    wsChange.Columns().AdjustToContents()
                End If





                wb.SaveAs(filePath)
            End Using

            Dim screenshotPath As String = SaveFormScreenshotNextToSpreadsheet(f, filePath)
            Return filePath

        Catch ex As Exception
            ' Optional: CSV fallback if Excel writing fails
            Dim csvFolder = Path.Combine(SHARE_ROOT, "CSV_Fallback_" & DateTime.Now.ToString("yyyyMMdd"))
            Directory.CreateDirectory(csvFolder)
            File.WriteAllLines(Path.Combine(csvFolder, "Summary.csv"), ToCsvLines(CollectSummary(f)))
            File.WriteAllLines(Path.Combine(csvFolder, "Findings.csv"), ToCsvLines(CollectFindings(f)))
            File.WriteAllLines(Path.Combine(csvFolder, "ActionItemsB.csv"), ToCsvLines(CollectActionItemsB(f)))
            File.WriteAllLines(Path.Combine(csvFolder, "TeamEngaged.csv"), ToCsvLines(CollectTeamEngaged(f)))
            Throw New ApplicationException("ClosedXML export failed; CSV fallback saved to: " & csvFolder, ex)
        End Try
    End Function

    Private Sub WriteWithHeader_CXL(ws As IXLWorksheet, headers() As String, rows As List(Of String()))
        ' Header
        For c = 0 To headers.Length - 1
            ws.Cell(1, c + 1).Value = headers(c)
            ws.Cell(1, c + 1).Style.Font.Bold = True
        Next

        ' Data
        For r = 0 To rows.Count - 1
            Dim row = rows(r)
            For c = 0 To row.Length - 1
                ws.Cell(r + 2, c + 1).Value = row(c)
            Next
        Next

        AdjustToContentsSafe(ws)
    End Sub

    Private Sub AdjustToContentsSafe(ws As IXLWorksheet)
        Dim used = ws.RangeUsed()
        If used IsNot Nothing Then
            ws.Columns(used.FirstColumnUsed().ColumnNumber(), used.LastColumnUsed().ColumnNumber()).AdjustToContents()
        End If
    End Sub



    ' ===================== CLOSEDXML IMPORT =====================
    ' Load data from a workbook previously exported by ExportFormToExcel
    Public Sub LoadFormFromExcel(f As Form1, filePath As String)
        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException("File not found.", filePath)
        End If

        Using wb As New XLWorkbook(filePath)

            ' 1) Summary
            Dim wsSummary = wb.Worksheets.FirstOrDefault(Function(s) s.Name = "Summary")
            If wsSummary Is Nothing Then Throw New ApplicationException("Worksheet 'Summary' not found.")
            Dim kv = ReadSheet_CXL(wsSummary) ' returns List(Of String())
            ApplySummaryToForm(f, kv)

            ' 2) Findings
            Dim wsFindings = wb.Worksheets.FirstOrDefault(Function(s) s.Name = "Findings")
            If wsFindings IsNot Nothing Then
                Dim findings = ReadSheet_CXL(wsFindings, hasHeader:=True) ' returns List(Of String())
                ApplyFindingsToForm(f, findings)
            End If

            ' 3) Action Items B
            Dim wsActions = wb.Worksheets.FirstOrDefault(Function(s) s.Name = "Action Items")
            If wsActions IsNot Nothing Then
                Dim actions = ReadSheet_CXL(wsActions, hasHeader:=True)
                ApplyActionItemsBToForm(f, actions)
            End If

            ' 4) Team Engaged
            Dim wsTeams = wb.Worksheets.FirstOrDefault(Function(s) s.Name = "Teams Engaged")
            If wsTeams IsNot Nothing Then
                Dim teams = ReadSheet_CXL(wsTeams, hasHeader:=True)
                ApplyTeamEngagedToForm(f, teams)
            End If

            ' -------- CHANGE SCRUB IMPORT --------
            ' -------- CHANGE SCRUB IMPORT (DEFENSIVE) --------
            Dim wsChange = wb.Worksheets.FirstOrDefault(Function(s) s.Name = "Change Scrub")
            If wsChange IsNot Nothing Then
                Dim used = wsChange.RangeUsed()
                If used IsNot Nothing Then

                    Dim lastRow = wsChange.LastRowUsed().RowNumber()
                    Dim res As New List(Of Form1.ChangeScrubRow)

                    Dim getSafe As Func(Of Integer, Integer, String) =
                        Function(r As Integer, c As Integer) As String
                            Dim cell = wsChange.Cell(r, c)
                            If cell Is Nothing OrElse cell.IsEmpty() Then Return ""
                            Return cell.GetFormattedString()
                        End Function

                    For r As Integer = 2 To lastRow
                        Dim cs As New Form1.ChangeScrubRow With {
                            .Number = getSafe(r, 1),
                            .ShortDescription = getSafe(r, 2),
                            .Approval = getSafe(r, 3),
                            .Type = getSafe(r, 4),
                            .State = getSafe(r, 5),
                            .PlannedStart = getSafe(r, 6),
                            .PlannedEnd = getSafe(r, 7),
                            .AssignedTo = getSafe(r, 8),
                            .PhaseState = getSafe(r, 9),
                            .AffectedCIs = getSafe(r, 10),
                            .ImpactedServices = getSafe(r, 11)
                        }

                        ' Selected column may be blank/missing → default False
                        Dim parsed As Boolean = False
                        Boolean.TryParse(getSafe(r, 12), parsed)
                        cs.Selected = parsed

                        ' Skip completely empty rows
                        If Not String.IsNullOrWhiteSpace(cs.Number) OrElse Not String.IsNullOrWhiteSpace(cs.ShortDescription) Then
                            res.Add(cs)
                        End If
                    Next

                    f._changeScrubRows = res

                    If f._changeScrubRows IsNot Nothing Then
                        Dim selected = f._changeScrubRows.Where(Function(x) x.Selected).ToList()
                        If selected.Count > 0 Then
                            f._changeScrubSelected = selected
                            f.RenderChangeScrubSelectionToPanel(selected)
                        End If
                    End If
                End If
            End If
            ' -------- /CHANGE SCRUB IMPORT --------



        End Using
    End Sub

    Private Function ReadSheet_CXL(ws As IXLWorksheet, Optional hasHeader As Boolean = False) As List(Of String())
        Dim list As New List(Of String())()
        If ws Is Nothing Then Return list

        Dim used = ws.RangeUsed()
        If used Is Nothing Then Return list

        Dim rows As Integer = used.RowCount()
        Dim cols As Integer = used.ColumnCount()
        Dim startRow As Integer = If(hasHeader, 2, 1)

        For r = startRow To rows
            Dim row(cols - 1) As String
            Dim hasAny As Boolean = False
            For c = 1 To cols
                Dim cell = used.Cell(r, c)
                Dim s As String = GetCellText(cell)
                row(c - 1) = s
                If s.Length > 0 Then hasAny = True
            Next
            If hasAny Then list.Add(row)
        Next

        Return list
    End Function

    Private Function GetCellText(cell As IXLCell) As String
        If cell Is Nothing Then Return String.Empty
        If cell.IsEmpty() Then Return String.Empty
        ' Use formatted text so date/number cells import the way users see them
        Return cell.GetFormattedString()
    End Function



    ' ========= INTERNAL HELPERS (UNCHANGED FROM YOURS) =========



    Private Function CollectSummary(f As Form1) As List(Of (String, String))
        Dim s As New List(Of (String, String))()
        ' Add whatever high-level fields you want to persist
        s.Add(("Exported At", DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss tt")))
        s.Add(("Incident Number", f.tbINC.Text))
        s.Add(("Incident Description", f.tbDesc.Text))
        s.Add(("Business Impact", f.rtbBusinessImpact.Text))

        If f.btnPrio.Text = "Raise to P1" Then
            s.Add(("Priority", "P2"))
        Else
            s.Add(("Priority", "P1"))
        End If

        If f.btnPromoted.Text = "Promoted" Then
            s.Add(("MI State", "Non-MI"))
        Else
            s.Add(("MI State", "MI"))
        End If

        s.Add(("Start Time", f.tbStartTime.Text))
        s.Add(("Issue Duration", f.lblIssueDurationTimer.Text))
        s.Add(("CC Engagement Time", f.lblCCEngagementDurationTimer.Text))
        s.Add(("Incident Commander", f.tbCommander.Text))
        s.Add(("Communications Lead", f.tbCommsLead.Text))
        s.Add(("Logistics Lead", f.tbLogisticsLead.Text))
        s.Add(("Technical Lead", f.tbTechLead.Text))

        Return s
    End Function

    Private Function CollectFindings(f As Form1) As List(Of String())
        Dim result As New List(Of String())()
        ' Rows start at 1 (0 is header)
        For r = 1 To f.tlpFindings.RowCount - 1
            Dim c0 = f.tlpFindings.GetControlFromPosition(0, r)
            Dim c1 = f.tlpFindings.GetControlFromPosition(1, r)

            Dim finding As String = ""
            Dim ts As String = ""

            If TypeOf c0 Is Label Then
                finding = DirectCast(c0, Label).Text
            ElseIf TypeOf c0 Is TextBox Then
                finding = DirectCast(c0, TextBox).Text
            End If

            If TypeOf c1 Is Label Then
                ts = DirectCast(c1, Label).Text
            ElseIf TypeOf c1 Is TextBox Then
                ts = DirectCast(c1, TextBox).Text
            End If

            If Not String.IsNullOrWhiteSpace(finding) Then
                result.Add(New String() {finding, ts})
            End If
        Next
        Return result
    End Function

    Private Function CollectActionItemsB(f As Form1) As List(Of String())
        Dim result As New List(Of String())()
        For r = 1 To f.tlpActionItemsB.RowCount - 1
            Dim vals(4) As String
            For c = 0 To 4
                Dim ctrl = f.tlpActionItemsB.GetControlFromPosition(c, r)
                If TypeOf ctrl Is TextBox Then
                    vals(c) = DirectCast(ctrl, TextBox).Text
                ElseIf TypeOf ctrl Is Label Then
                    vals(c) = DirectCast(ctrl, Label).Text
                ElseIf TypeOf ctrl Is ComboBox Then
                    vals(c) = DirectCast(ctrl, ComboBox).Text
                Else
                    vals(c) = ""
                End If
            Next
            If vals.Any(Function(x) Not String.IsNullOrWhiteSpace(x)) Then
                result.Add(vals)
            End If
        Next
        Return result
    End Function

    Private Function CollectTeamEngaged(f As Form1) As List(Of String())
        Dim result As New List(Of String())()
        For r = 1 To f.tlpTeamEngaged.RowCount - 1
            Dim team As String = ""
            Dim timeEngaged As String = ""

            Dim c0 = f.tlpTeamEngaged.GetControlFromPosition(0, r)
            Dim c1 = f.tlpTeamEngaged.GetControlFromPosition(1, r)

            If TypeOf c0 Is TextBox Then team = DirectCast(c0, TextBox).Text
            If TypeOf c0 Is Label Then team = DirectCast(c0, Label).Text
            If TypeOf c1 Is TextBox Then timeEngaged = DirectCast(c1, TextBox).Text
            If TypeOf c1 Is Label Then timeEngaged = DirectCast(c1, Label).Text

            If Not String.IsNullOrWhiteSpace(team) OrElse Not String.IsNullOrWhiteSpace(timeEngaged) Then
                result.Add(New String() {team, timeEngaged})
            End If
        Next
        Return result
    End Function

    ' ---- Apply (import) helpers ----

    Private Sub ApplySummaryToForm(f As Form1, kv As List(Of String()))
        ' Find useful keys
        Dim map = kv.Where(Function(a) a.Length >= 2).ToDictionary(Function(a) a(0), Function(a) a(1))

        ' map: Dictionary(Of String, String)
        If map.ContainsKey("Start Time") Then
            Dim raw As String = If(map("Start Time"), String.Empty).Trim()

            Dim parsed As DateTime
            Dim serial As Double

            ' Try Excel serial (OADate)
            If Double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, serial) Then
                parsed = DateTime.FromOADate(serial)

            ElseIf DateTime.TryParse(raw, parsed) Then
                ' parsed ok

            Else
                parsed = DateTime.Now.AddHours(-1)
            End If

            f.tbStartTime.Text = parsed.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
        Else
            ' Key missing – set a sensible default
            f.tbStartTime.Text = DateTime.Now.AddHours(-1).ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
        End If

        ' Manual mapping of other fields
        If map.ContainsKey("Incident Number") Then f.tbINC.Text = map("Incident Number")
        If map.ContainsKey("Incident Description") Then f.tbDesc.Text = map("Incident Description")
        If map.ContainsKey("Business Impact") Then f.rtbBusinessImpact.Text = map("Business Impact")

        If map.ContainsKey("Priority") Then
            If map("Priority") = "P2" Then
                f.pbPrio.Image = My.Resources.icon_P2
                f.btnPrio.Text = "Raise to P1"
            ElseIf map("Priority") = "P1" Then
                f.pbPrio.Image = My.Resources.icon_P1
                f.btnPrio.Text = "Lower to P2"
            End If
            f.lblPrio.Text = "Priority"
        End If

        If map.ContainsKey("MI State") Then
            If map("MI State") = "MI" Then
                f.picboxMIState.Image = My.Resources.Promoted_to_MI
                f.btnPromoted.Text = "Demoted"
            ElseIf map("MI State") = "Non-MI" Then
                f.picboxMIState.Image = My.Resources.Non_MI
                f.btnPromoted.Text = "Promoted"
            End If
        End If


        If map.ContainsKey("CC Engagement Time") Then
            ' Continue the live counter from the imported value
            f.ApplyImportedCcEngagementTime(map("CC Engagement Time"))
        End If

        If map.ContainsKey("Incident Commander") Then f.tbCommander.Text = map("Incident Commander")
        If map.ContainsKey("Communications Lead") Then f.tbCommsLead.Text = map("Communications Lead")
        If map.ContainsKey("Logistics Lead") Then f.tbLogisticsLead.Text = map("Logistics Lead")
        If map.ContainsKey("Technical Lead") Then f.tbTechLead.Text = map("Technical Lead")

        ' Re-validate timers after setting start time
        f.ValidateAndStartIssueTimer()
    End Sub

    Private Sub ApplyFindingsToForm(f As Form1, data As List(Of String()))
        ' Clear and re-init
        f.tlpFindings.Controls.Clear()
        f.tlpFindings.RowStyles.Clear()
        f.tlpFindings.RowCount = 0
        f.InitFindingsTable() ' adds header

        ' Add rows as read-only labels
        For Each row In data
            Dim finding As String = If(row.Length > 0, row(0), "")
            Dim tsRaw As String = If(row.Length > 1, row(1), "")
            Dim ts As String = NormalizeTs(tsRaw)

            Dim r As Integer = f.tlpFindings.RowCount
            f.tlpFindings.RowCount += 1
            f.tlpFindings.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            Dim lblFinding As New Label() With {
                .Text = finding,
                .AutoSize = True,
                .Dock = DockStyle.Fill,
                .Margin = New Padding(2, 2, 4, 2)
            }
            Dim lblTs As New Label() With {
                .Text = ts,
                .AutoSize = True,
                .TextAlign = ContentAlignment.MiddleRight,
                .Margin = New Padding(0, 4, 2, 2)
            }

            f.tlpFindings.Controls.Add(lblFinding, 0, r)
            f.tlpFindings.Controls.Add(lblTs, 1, r)
        Next

        ' Add a new live input row at the end
        f.AddInputRow()
    End Sub

    Private Sub ApplyActionItemsBToForm(f As Form1, data As List(Of String()))
        ' Clear and re-init
        f.tlpActionItemsB.Controls.Clear()
        f.tlpActionItemsB.RowStyles.Clear()
        f.tlpActionItemsB.RowCount = 0
        f.InitActionItemsTable_B() ' header

        ' Add read-only rows
        For Each row In data
            Dim r As Integer = f.tlpActionItemsB.RowCount
            f.tlpActionItemsB.RowCount += 1
            f.tlpActionItemsB.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            For c = 0 To 4
                Dim raw As String = If(c < row.Length, row(c), String.Empty)
                Dim display As String = If(c = 2 OrElse c = 3, NormalizeTs(raw), raw)



                If c = 4 Then
                    ' NEW: Status/Reason imports as ComboBox (retains dropdown options)
                    Dim cb As ComboBox = f.CreateStatusReasonCombo_B(display)

                    ' If you want imported rows editable:
                    cb.Enabled = True

                    ' If you want imported rows locked (view-only) but still shown as dropdown:
                    ' cb.Enabled = False

                    f.tlpActionItemsB.Controls.Add(cb, c, r)

                Else

                    Dim tb As New TextBox() With {
                    .AutoSize = False,
                    .Multiline = False,
                    .Height = 26,
                    .Dock = DockStyle.Fill,
                    .BorderStyle = BorderStyle.None,
                    .Margin = New Padding(2),
                    .ReadOnly = False,
                    .Text = display
                }
                    f.tlpActionItemsB.Controls.Add(tb, c, r)

                End If

            Next
        Next

        ' Add one new editable row
        f.AddInputRow_ActionItems_B()
    End Sub

    Private Sub ApplyTeamEngagedToForm(f As Form1, data As List(Of String()))
        ' Clear and re-init
        f.tlpTeamEngaged.Controls.Clear()
        f.tlpTeamEngaged.RowStyles.Clear()
        f.tlpTeamEngaged.RowCount = 0
        f.InitTeamEngagedTable_TE2() ' header

        ' Add read-only rows
        For Each row In data
            Dim r As Integer = f.tlpTeamEngaged.RowCount
            f.tlpTeamEngaged.RowCount += 1
            f.tlpTeamEngaged.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            Dim timeRaw As String = If(row.Length > 1, row(1), String.Empty)

            Dim tbTeam As New TextBox() With {
                .AutoSize = False, .Multiline = False, .Height = 26,
                .Dock = DockStyle.Fill, .BorderStyle = BorderStyle.None, .Margin = New Padding(2),
                .ReadOnly = False, .Text = If(row.Length > 0, row(0), "")
            }
            Dim tbTime As New TextBox() With {
                .AutoSize = False, .Multiline = False, .Height = 26,
                .Dock = DockStyle.Fill, .BorderStyle = BorderStyle.None, .Margin = New Padding(2),
                .ReadOnly = True, .Text = NormalizeTs(timeRaw)
            }

            f.tlpTeamEngaged.Controls.Add(tbTeam, 0, r)
            f.tlpTeamEngaged.Controls.Add(tbTime, 1, r)
        Next

        ' Add one new editable row
        f.AddInputRow_TeamEngaged_TE2()
    End Sub



    ' ---- CSV fallback helpers (used only in catch) ----
    Private Function ToCsvLines(kv As List(Of (String, String))) As IEnumerable(Of String)
        Dim lines As New List(Of String) From {"Key,Value"}
        lines.AddRange(kv.Select(Function(t) Csv(t.Item1, t.Item2)))
        Return lines
    End Function

    Private Function ToCsvLines(rows As List(Of String())) As IEnumerable(Of String)
        Return rows.Select(Function(r) String.Join(",", r.Select(AddressOf CsvCell)))
    End Function

    Private Function Csv(ParamArray cells() As String) As String
        Return String.Join(",", cells.Select(AddressOf CsvCell))
    End Function

    Private Function CsvCell(s As String) As String
        If s Is Nothing Then s = ""
        s = s.Replace("""", """""")
        If s.Contains(",") OrElse s.Contains("""") OrElse s.Contains(vbCr) OrElse s.Contains(vbLf) Then
            Return $"""{s}"""
        End If
        Return s
    End Function

    Private Function NormalizeTs(raw As String) As String
        If String.IsNullOrWhiteSpace(raw) Then Return String.Empty

        Dim s As String = raw.Trim()
        Dim dt As DateTime

        ' 1) Try Excel serial (OADate) first
        Dim serial As Double

        ' Try invariant first (e.g., "45678.5")
        If Double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, serial) Then
            Try
                dt = DateTime.FromOADate(serial)
                Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
            Catch
                ' fall through
            End Try
        End If

        ' Try current culture too (e.g., "45678,5")
        If Double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, serial) Then
            Try
                dt = DateTime.FromOADate(serial)
                Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
            Catch
                ' fall through
            End Try
        End If

        ' Optional: remove thousands separators and retry as numeric (works for most cultures)
        Dim sNoGroup As String = s.Replace(CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator, "")
        If sNoGroup <> s Then
            If Double.TryParse(sNoGroup, NumberStyles.Float, CultureInfo.CurrentCulture, serial) Then
                Try
                    dt = DateTime.FromOADate(serial)
                    Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
                Catch
                End Try
            End If
        End If

        ' 2) Try explicit formats you expect to see (string dates/times)
        Dim formats As String() = {
            "yyyy/MM/dd HH:mm:ss",
            "yyyy/MM/dd hh:mm:ss tt",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd hh:mm:ss tt",
            "M/d/yyyy h:mm tt",
            "M/d/yyyy H:mm",
            "MM/dd/yyyy hh:mm:ss tt",
            "MM/dd/yyyy HH:mm:ss",
            "MM/dd/yyyy",
            "yyyy-MM-dd",
            "yyyy/MM/dd",
            "h:mm tt",
            "H:mm"
        }

        If DateTime.TryParseExact(
            s,
            formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces Or DateTimeStyles.AssumeLocal,
            dt) Then

            Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
        End If

        ' 3) Last resort: general TryParse with current culture
        If DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, dt) Then
            Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
        End If

        ' 4) Could not parse
        Return String.Empty
    End Function


End Module


'
'~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ FORM SECTION ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~'
'

Public Class Form1

    ' === Globals === '

    Private sw As New Stopwatch()



    ' Tracks any pre-existing elapsed to continue from (e.g., imported from Excel)
    Private _ccElapsedOffset As TimeSpan = TimeSpan.Zero


    'Image Related
    Private _noteIndex As Integer = 0
    Private showingImage1 As Boolean = True
    Private showingImage2 As Boolean = True
    Public prio As String = ""


    ' Keep the parsed start time here when valid
    Private _startFrom As DateTime


    ' Try to parse strings like "0:00:05", "12:34:56", "123:45:06" (hours can exceed 23)
    Private Function TryParseHmsFlexible(ByVal s As String, ByRef result As TimeSpan) As Boolean
        If String.IsNullOrWhiteSpace(s) Then Return False
        Dim m = System.Text.RegularExpressions.Regex.Match(s.Trim(), "^(?<h>\d+):(?<m>\d{1,2}):(?<s>\d{1,2})$")
        If Not m.Success Then Return False

        Dim h As Integer = Integer.Parse(m.Groups("h").Value)
        Dim mi As Integer = Integer.Parse(m.Groups("m").Value)
        Dim se As Integer = Integer.Parse(m.Groups("s").Value)

        If mi < 0 OrElse mi > 59 OrElse se < 0 OrElse se > 59 Then Return False

        result = TimeSpan.FromHours(h) + TimeSpan.FromMinutes(mi) + TimeSpan.FromSeconds(se)
        Return True
    End Function

    ' Apply imported elapsed (continue counting from that point)
    Public Sub ApplyImportedCcEngagementTime(ByVal value As String)
        Dim ts As TimeSpan
        If TryParseHmsFlexible(value, ts) Then
            _ccElapsedOffset = ts

            ' Normalize label and restart the live stopwatch from zero;
            ' rendered value will be (offset + sw.Elapsed)
            lblCCEngagementDurationTimer.Text = $"{CInt(ts.TotalHours):00}:{ts.Minutes:00}:{ts.Seconds:00}"

            sw.Reset()
            sw.Start()
        Else
            ' If parsing fails, keep counting from zero
            _ccElapsedOffset = TimeSpan.Zero
            lblCCEngagementDurationTimer.Text = "00:00:00"

            sw.Reset()
            sw.Start()
        End If
    End Sub

    Private Sub YourForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.WindowState = FormWindowState.Maximized


        InitializeAllSections()

        ValidateAndStartIssueTimer()
        UpdateElapsedLabel(TimeSpan.Zero)

        lblPrio.Tag = "header"
        lblMIState.Tag = "header"
        lblStartTime.Tag = "header"
        lblCommander.Tag = "header"
        lblCommsLead.Tag = "header"
        lblLogisticsLead.Tag = "header"
        lblTechnicalLead.Tag = "header"
        lblIssueDuration.Tag = "header"
        lblCCEngagementDuration.Tag = "header"
        'lblChangeScrub.Tag = "header"

        lblBusinessImpact.Tag = "header_2"
        lblFindings.Tag = "header_2"

        Timer1.Interval = 100
        Timer1.Enabled = True
        sw.Start()


        ' Start 1-minute SLA check timer (resource-friendly)
        tmrActionItemSlaCheck.Interval = 15000 ' 60,000 ms = 1 minute
        tmrActionItemSlaCheck.Start()


        ApplyLabelStyles(10, False)  ' global normal labels
        StyleHeaderLabels()          ' optional for header labels





    End Sub




    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

    End Sub


    Private Sub ApplyLabelStyles(Optional fontSize As Single = 10, Optional makeBold As Boolean = False)
        Dim style As FontStyle = If(makeBold, FontStyle.Bold, FontStyle.Regular)

        For Each lbl As Label In GetAllLabels(Me)
            lbl.Font = New Font(lbl.Font.FontFamily, fontSize, style)
        Next
    End Sub

    Private Function GetAllLabels(parent As Control) As IEnumerable(Of Label)
        Dim list As New List(Of Label)
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is Label Then
                list.Add(DirectCast(ctrl, Label))
            End If
            If ctrl.HasChildren Then
                list.AddRange(GetAllLabels(ctrl))
            End If
        Next
        Return list
    End Function



    Private Sub StyleHeaderLabels()
        For Each lbl As Label In GetAllLabels(Me)
            If CStr(lbl.Tag) = "header" Then
                lbl.Font = New Font(lbl.Font.FontFamily, 10, FontStyle.Bold)
            ElseIf CStr(lbl.Tag) = "header_2" Then
                lbl.Font = New Font(lbl.Font.FontFamily, 14, FontStyle.Bold)
            End If
        Next
    End Sub




    Private Const TS_FORMAT As String = "yyyy/MM/dd hh:mm:ss tt"

    Private Sub ShowDateTimeDialogFor(textBox As TextBox)
        Using dlg As New Form()
            dlg.Text = "Select Date & Time"
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.MinimizeBox = False
            dlg.MaximizeBox = False
            dlg.ShowInTaskbar = False
            dlg.ClientSize = New Size(360, 110)
            dlg.Padding = New Padding(0, 0, 0, 8) ' small bottom inset

            Dim dtp As New DateTimePicker() With {
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = TS_FORMAT,
            .ShowUpDown = True,
            .Left = 12,
            .Top = 12,
            .Width = dlg.ClientSize.Width - 24,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }

            ' Initialize from current textbox if parseable
            Dim initial As DateTime = DateTime.Now
            Dim parsed As DateTime
            Dim txt As String = If(textBox.Text, String.Empty).Trim()
            If DateTime.TryParseExact(txt, TS_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, parsed) Then
                initial = parsed
            ElseIf DateTime.TryParse(txt, parsed) Then
                initial = parsed
            End If
            dtp.Value = initial

            Dim btnOK As New Button() With {.Text = "OK", .DialogResult = DialogResult.OK, .Width = 80, .Height = 28}
            Dim btnCancel As New Button() With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .Width = 80, .Height = 28}

            ' Button positions (right‑aligned)
            btnCancel.Left = dlg.ClientSize.Width - btnCancel.Width - 12
            btnOK.Left = btnCancel.Left - btnOK.Width - 8
            btnOK.Top = 50
            btnCancel.Top = 50

            dlg.Controls.AddRange({dtp, btnOK, btnCancel})
            dlg.AcceptButton = btnOK
            dlg.CancelButton = btnCancel

            If dlg.ShowDialog(Me) = DialogResult.OK Then
                textBox.Text = dtp.Value.ToString(TS_FORMAT, CultureInfo.InvariantCulture)
            End If
        End Using
    End Sub



    Private Sub NormalizeDateTextbox(tb As TextBox)
        Dim s = If(tb.Text, String.Empty).Trim()
        If s.Length = 0 Then Exit Sub

        Dim dt As DateTime
        If DateTime.TryParseExact(s, TS_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, dt) _
       OrElse DateTime.TryParse(s, dt) Then
            tb.Text = dt.ToString(TS_FORMAT, CultureInfo.InvariantCulture)
        Else
            ' Invalid -> either clear or show a message; here we clear:
            tb.Clear()
            ' Or: MessageBox.Show("Invalid date/time format.")
        End If
    End Sub




    ' ===================== ETA Minutes Popup (NEW, with Preview + Confirm) =====================
    Private Function TryParseTimestamp(text As String, ByRef dt As DateTime) As Boolean
        Dim s As String = If(text, String.Empty).Trim()
        If s.Length = 0 Then Return False

        ' Prefer exact format, then fallback to general parse
        If DateTime.TryParseExact(s, TS_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, dt) Then
            Return True
        End If

        Return DateTime.TryParse(s, dt)
    End Function

    Private Function PromptMinutesOther(owner As IWin32Window) As Integer?
        Dim raw As String = Microsoft.VisualBasic.Interaction.InputBox(
        "Enter minutes (whole number):",
        "Other ETA (minutes)",
        ""
    )

        raw = If(raw, String.Empty).Trim()
        If raw.Length = 0 Then Return Nothing

        Dim mins As Integer
        If Not Integer.TryParse(raw, mins) OrElse mins <= 0 Then
            MessageBox.Show(owner,
                        "Please enter a valid positive whole number of minutes.",
                        "Invalid Minutes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Return Nothing
        End If

        Return mins
    End Function


    Private Sub ShowExpectedEtaDialog(timeStartedTb As TextBox,
                                      etaTb As TextBox,
                                      statusCb As ComboBox,
                                      commitRow As Action)

        If timeStartedTb Is Nothing OrElse etaTb Is Nothing Then Return
        ' statusCb and commitRow can be Nothing in other usages, so don't hard-stop on them

        ' Normalize Time Started first; invalid values will clear
        NormalizeDateTextbox(timeStartedTb)

        Dim startDt As DateTime
        If Not TryParseTimestamp(timeStartedTb.Text, startDt) Then
            MessageBox.Show(Me,
                        "Please enter a valid 'Time Started' first (or click Time Started to select a time).",
                        "Time Started Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            timeStartedTb.Focus()
            timeStartedTb.SelectAll()
            Return
        End If

        Using dlg As New Form()
            dlg.Text = "Please Input Expected ETA"
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.MinimizeBox = False
            dlg.MaximizeBox = False
            dlg.ShowInTaskbar = False

            'dlg.ClientSize = New Size(520, 190)
            dlg.AutoSize = True
            dlg.AutoSizeMode = AutoSizeMode.GrowAndShrink
            dlg.MinimumSize = New Size(520, 0)


            Dim header As New Label() With {
            .Text = "Please Input Expected ETA",
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 42,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 10, 12, 0),
            .Font = New Font(Me.Font, FontStyle.Bold)
        }

            ' Preview line (updates when user clicks a minutes choice)
            Dim lblPreview As New Label() With {
            .Text = $"Time Started: {startDt.ToString(TS_FORMAT, CultureInfo.InvariantCulture)} → ETA: —",
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 34,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 0, 12, 0)
        }

            ' Minutes buttons row
            Dim pnlButtons As New FlowLayoutPanel() With {
            .Dock = DockStyle.Top,
            .FlowDirection = FlowDirection.LeftToRight,
            .Padding = New Padding(12, 8, 12, 6),
            .Height = 52,
            .WrapContents = False
        }

            Dim btn15 As New Button() With {.Text = "15 mins", .Width = 100, .Height = 34}
            Dim btn30 As New Button() With {.Text = "30 mins", .Width = 100, .Height = 34}
            Dim btn60 As New Button() With {.Text = "60 mins", .Width = 100, .Height = 34}
            Dim btnOther As New Button() With {.Text = "Other", .Width = 100, .Height = 34}

            pnlButtons.Controls.AddRange({btn15, btn30, btn60, btnOther})

            ' Confirm/Cancel row



            Dim spacer As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 8
            }


            Dim pnlConfirm As New FlowLayoutPanel() With {
            .Dock = DockStyle.Top,   ' <-- CRITICAL CHANGE
            .FlowDirection = FlowDirection.RightToLeft,
            .Padding = New Padding(12, 12, 12, 12),
            .WrapContents = False,
            .AutoSize = True
            }


            Dim btnConfirm As New Button() With {.Text = "Save", .Width = 100, .Height = 34}
            Dim btnCancel As New Button() With {.Text = "Close", .Width = 100, .Height = 34, .DialogResult = DialogResult.Cancel}

            pnlConfirm.Controls.AddRange({btnConfirm, btnCancel})


            ' Track selected ETA; only write when Confirm is clicked
            Dim selectedEta As DateTime? = Nothing

            Dim setPreview As Action(Of Integer) =
            Sub(mins As Integer)
                Dim eta As DateTime = startDt.AddMinutes(mins)
                selectedEta = eta
                lblPreview.Text = $"Time Started: {startDt.ToString(TS_FORMAT, CultureInfo.InvariantCulture)} → ETA: {eta.ToString(TS_FORMAT, CultureInfo.InvariantCulture)}"
                btnConfirm.Enabled = True
                btnConfirm.Focus()
            End Sub

            AddHandler btn15.Click, Sub() setPreview(15)
            AddHandler btn30.Click, Sub() setPreview(30)
            AddHandler btn60.Click, Sub() setPreview(60)

            AddHandler btnOther.Click,
            Sub()
                Dim minsOpt = PromptMinutesOther(dlg)
                If minsOpt.HasValue Then
                    setPreview(minsOpt.Value)
                End If
            End Sub

            'AddHandler btnConfirm.Click,
            'Sub()
            '    If selectedEta.HasValue Then
            '        etaTb.Text = selectedEta.Value.ToString(TS_FORMAT, CultureInfo.InvariantCulture)
            '        dlg.DialogResult = DialogResult.OK
            '        dlg.Close()
            '    End If
            'End Sub

            AddHandler btnConfirm.Click,
            Sub()
                If Not selectedEta.HasValue Then Return

                ' 1) Save ETA
                etaTb.Text = selectedEta.Value.ToString(TS_FORMAT, CultureInfo.InvariantCulture)

                ' 2) If ETA > Time Started, auto-set Status/Reason to "In Progress"
                If selectedEta.Value > startDt Then
                    If statusCb IsNot Nothing Then
                        ' Ensure the value exists in dropdown (DropDownList)
                        Dim desired As String = "In Progress"
                        Dim exists As Boolean = statusCb.Items.Cast(Of Object)().
                            Any(Function(x) String.Equals(CStr(x), desired, StringComparison.OrdinalIgnoreCase))

                        If Not exists Then
                            ' Insert before "Other" if present, else add
                            Dim otherIdx As Integer = statusCb.Items.IndexOf("Other")
                            If otherIdx >= 0 Then
                                statusCb.Items.Insert(otherIdx, desired)
                            Else
                                statusCb.Items.Add(desired)
                            End If
                        End If

                        statusCb.SelectedItem = desired
                    End If
                End If

                ' 3) Close dialog first, then commit row + create new row (avoids Leave/Enter re-entrancy)
                dlg.DialogResult = DialogResult.OK
                dlg.Close()

                If commitRow IsNot Nothing Then
                    Me.BeginInvoke(New Action(Sub()
                                                  commitRow.Invoke()
                                              End Sub))
                End If
            End Sub



            Dim sep As New Label() With {
            .Dock = DockStyle.Bottom,
            .Height = 1,
            .BackColor = Color.Gainsboro
            }


            dlg.Controls.Add(header)
            dlg.Controls.Add(lblPreview)
            dlg.Controls.Add(pnlButtons)
            dlg.Controls.Add(sep)
            dlg.Controls.Add(pnlConfirm)



            dlg.AcceptButton = btnConfirm        ' Enter confirms (only after a selection)
            dlg.CancelButton = btnCancel         ' Esc cancels

            dlg.ShowDialog(Me)
        End Using
    End Sub


    Private Sub ShowSlaAlertDialog(rowIndex As Integer,
                              team As String,
                              actionPlan As String,
                              timeStartedCtrl As Control,
                              slaCtrl As Control,
                              statusCtrl As Control,
                              nowMst As DateTime,
                              slaDt As DateTime)

        Using dlg As New Form()
            dlg.Text = "SLA Alert"
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.MinimizeBox = False
            dlg.MaximizeBox = False
            dlg.ShowInTaskbar = False

            'dlg.ClientSize = New Size(620, 260)


            dlg.AutoSize = True
            dlg.AutoSizeMode = AutoSizeMode.GrowAndShrink
            dlg.MinimumSize = New Size(620, 0)


            Dim header As New Label() With {
            .Text = "SLA reached — follow up required",
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 42,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 10, 12, 0),
            .Font = New Font(Me.Font, FontStyle.Bold)
        }

            Dim msg As New Label() With {
            .Text = $"Team: {team}{Environment.NewLine}Action Item: {actionPlan}",
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 54,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 0, 12, 0)
        }

            Dim lblPreview As New Label() With {
            .Text = $"Now (MST): {nowMst.ToString(TS_FORMAT, CultureInfo.InvariantCulture)}  |  SLA: {slaDt.ToString(TS_FORMAT, CultureInfo.InvariantCulture)}",
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 30,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 0, 12, 0)
        }

            ' Extend SLA buttons
            Dim pnlButtons As New FlowLayoutPanel() With {
            .Dock = DockStyle.Top,
            .FlowDirection = FlowDirection.LeftToRight,
            .Padding = New Padding(12, 8, 12, 6),
            .Height = 50,
            .WrapContents = False
        }

            Dim btn15 As New Button() With {.Text = "+15 mins", .Width = 110, .Height = 34}
            Dim btn30 As New Button() With {.Text = "+30 mins", .Width = 110, .Height = 34}
            Dim btn60 As New Button() With {.Text = "+60 mins", .Width = 110, .Height = 34}
            Dim btnOther As New Button() With {.Text = "Other", .Width = 110, .Height = 34}

            pnlButtons.Controls.AddRange({btn15, btn30, btn60, btnOther})


            Dim sep2 As New Label() With {
                .Dock = DockStyle.Top,
                .Height = 1,
                .BackColor = Color.Gainsboro,
                .Margin = New Padding(12, 4, 12, 6)
            }



            ' Status selection row

            Dim pnlStatus As New Panel() With {
                .Dock = DockStyle.Top,
                .AutoSize = True,
                .Padding = New Padding(12, 6, 12, 6)
            }

            Dim lblStatus As New Label() With {.Text = "Status/Reason:", .AutoSize = True, .Left = 0, .Top = 8}
            Dim cbStatus As New ComboBox() With {
            .Left = 110, .Top = 4, .Width = 480,
            .DropDownStyle = ComboBoxStyle.DropDownList
        }
            cbStatus.Items.AddRange(AI_B_STATUS_OPTIONS)
            pnlStatus.Controls.Add(lblStatus)
            pnlStatus.Controls.Add(cbStatus)

            ' Initialize to current status if present
            Dim currentStatus As String = GetCtrlText(statusCtrl).Trim()
            If currentStatus.Length > 0 Then
                Dim exists As Boolean = cbStatus.Items.Cast(Of Object)().
                Any(Function(x) String.Equals(CStr(x), currentStatus, StringComparison.OrdinalIgnoreCase))
                If Not exists Then
                    Dim otherIndex As Integer = cbStatus.Items.IndexOf("Other")
                    If otherIndex >= 0 Then cbStatus.Items.Insert(otherIndex, currentStatus) Else cbStatus.Items.Add(currentStatus)
                End If
                cbStatus.SelectedItem = currentStatus
            Else
                cbStatus.SelectedIndex = -1
            End If

            AddHandler cbStatus.SelectedIndexChanged, Sub() HandleStatusOtherSelection_B(cbStatus)

            ' Confirm / Cancel row
            Dim pnlConfirm As New FlowLayoutPanel() With {
            .Dock = DockStyle.Top,
            .FlowDirection = FlowDirection.RightToLeft,
            .Padding = New Padding(12, 6, 12, 12),
            .AutoSize = True,
            .WrapContents = False
        }

            Dim btnConfirm As New Button() With {.Text = "Save", .Width = 100, .Height = 34}
            Dim btnCancel As New Button() With {.Text = "Close", .Width = 100, .Height = 34, .DialogResult = DialogResult.Cancel}
            pnlConfirm.Controls.AddRange({btnConfirm, btnCancel})

            ' Track new SLA selection
            Dim newSla As DateTime? = Nothing

            Dim applyExtend As Action(Of Integer) =
            Sub(mins As Integer)
                Dim baseTime As DateTime = slaDt ' extend from existing SLA (not from start)
                newSla = baseTime.AddMinutes(mins)
                lblPreview.Text = $"Now (MST): {nowMst.ToString(TS_FORMAT, CultureInfo.InvariantCulture)}  |  SLA: {newSla.Value.ToString(TS_FORMAT, CultureInfo.InvariantCulture)}"
            End Sub

            AddHandler btn15.Click, Sub() applyExtend(15)
            AddHandler btn30.Click, Sub() applyExtend(30)
            AddHandler btn60.Click, Sub() applyExtend(60)
            AddHandler btnOther.Click,
            Sub()
                Dim minsOpt = PromptMinutesOther(dlg)
                If minsOpt.HasValue Then applyExtend(minsOpt.Value)
            End Sub

            AddHandler btnConfirm.Click,
            Sub()

                ' Save SLA (if extended) and Status/Reason
                If newSla.HasValue Then

                    SetCtrlText(slaCtrl, newSla.Value.ToString(TS_FORMAT, CultureInfo.InvariantCulture))

                    ' IMPORTANT: remove prior "already alerted" record so the new SLA can alert when breached
                    If _slaAlertedForRow.ContainsKey(rowIndex) Then
                        _slaAlertedForRow.Remove(rowIndex)
                    End If

                    ' Snooze for 1 minute to prevent immediate re-alert right after Save
                    _slaSnoozeUntil(rowIndex) = GetNowMst().AddMinutes(1)

                End If

                Dim chosenStatus As String = If(cbStatus.Text, "").Trim()
                If chosenStatus.Length > 0 Then
                    SetCtrlText(statusCtrl, chosenStatus)
                End If

                dlg.DialogResult = DialogResult.OK
                dlg.Close()
            End Sub

            Dim spacer As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 8
        }


            dlg.Controls.Add(header)
            dlg.Controls.Add(msg)
            dlg.Controls.Add(lblPreview)
            dlg.Controls.Add(pnlButtons)
            dlg.Controls.Add(sep2)
            dlg.Controls.Add(pnlStatus)
            dlg.Controls.Add(spacer)
            dlg.Controls.Add(pnlConfirm)


            dlg.AcceptButton = btnConfirm
            dlg.CancelButton = btnCancel

            dlg.PerformLayout()
            dlg.ShowDialog(Me)

        End Using

    End Sub









    ' ===================== /ETA Minutes Popup (NEW) =====================





    Private Sub btnPromoted_Click(sender As Object, e As EventArgs) Handles btnPromoted.Click

        Dim actionPerformed As String = If(showingImage1, "Promoted", "Demoted")

        If showingImage1 Then
            picboxMIState.Image = My.Resources.Promoted_to_MI
            btnPromoted.Text = "Demoted"
        Else
            picboxMIState.Image = My.Resources.Non_MI
            btnPromoted.Text = "Promoted"
        End If
        showingImage1 = Not showingImage1

        AddFindingEntry($"MI State toggled: {actionPerformed}")

    End Sub

    Private Sub btnPrio_Click(sender As Object, e As EventArgs) Handles btnPrio.Click

        Dim actionPerformedPrio As String = If(showingImage2, "Raised to P1", "Lowered to P2")

        If showingImage2 Then
            pbPrio.Image = My.Resources.icon_P1
            btnPrio.Text = "Lower to P2"
            prio = "P1"
        Else
            pbPrio.Image = My.Resources.icon_P2
            btnPrio.Text = "Raise to P1"
            prio = "P2"
        End If
        showingImage2 = Not showingImage2

        AddFindingEntry($"Priority toggled: {actionPerformedPrio}")



    End Sub

    ' == Findings Section == '

    ' Track the live input row controls
    Private currentInputBox As TextBox
    Private currentTsLabel As Label
    Private _findingsCommitInProgress As Boolean = False

    ' ====== Recommended constants you can tweak ======
    'Private Const TIMESTAMP_COL_WIDTH As Single = 140.0F  ' Narrow timestamp column
    Private Const INPUT_HEIGHT As Integer = 26            ' Compact single-line TextBox height
    Private Const MARGIN_ALL As Integer = 2               ' Tight margins
    ' ==================================================




    Private Sub tmrUi_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        ' Show: importedOffset + stopwatch
        UpdateElapsedLabel(_ccElapsedOffset + sw.Elapsed)

    End Sub

    Private Sub UpdateElapsedLabel(ts As TimeSpan)
        ' Format: HH:MM:SS — shows hours even when 0 (e.g., 00:00:03)
        lblCCEngagementDurationTimer.Text = $"{CInt(ts.TotalHours):00}:{ts.Minutes:00}:{ts.Seconds:00}"
    End Sub


    Public Sub InitFindingsTable()

        tlpFindings.SuspendLayout()
        tlpFindings.Controls.Clear()
        tlpFindings.RowStyles.Clear()
        tlpFindings.RowCount = 0
        tlpFindings.ColumnStyles.Clear()
        tlpFindings.ColumnCount = 0

        tlpFindings.GrowStyle = TableLayoutPanelGrowStyle.AddRows
        tlpFindings.AutoSize = True
        tlpFindings.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFindings.Dock = DockStyle.Top
        tlpFindings.Padding = New Padding(0)
        tlpFindings.Margin = New Padding(0)
        tlpFindings.CellBorderStyle = TableLayoutPanelCellBorderStyle.None

        tlpFindings.ColumnCount = 2
        tlpFindings.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70.0F))
        tlpFindings.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0F))

        AddHeaderRow()
        tlpFindings.ResumeLayout()

    End Sub

    Private Sub AddHeaderRow()
        Dim hdrFinding As New Label() With {
            .Text = "Findings/Notes",
            .AutoSize = True,
            .Margin = New Padding(MARGIN_ALL, 0, MARGIN_ALL, MARGIN_ALL),
            .Tag = "header"
        }

        Dim hdrTime As New Label() With {
            .Text = "Time Stamp (MST)",
            .AutoSize = True,
            .Margin = New Padding(MARGIN_ALL, 0, MARGIN_ALL, MARGIN_ALL),
            .Tag = "header"
        }

        Dim r As Integer = tlpFindings.RowCount
        tlpFindings.RowCount += 1
        tlpFindings.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        tlpFindings.Controls.Add(hdrFinding, 0, r)
        tlpFindings.Controls.Add(hdrTime, 1, r)
    End Sub

    Public Sub AddInputRow()
        tlpFindings.SuspendLayout()

        Dim r As Integer = tlpFindings.RowCount
        tlpFindings.RowCount += 1
        tlpFindings.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        ' Column 1: compact single-line input
        Dim tb As New TextBox() With {
            .AutoSize = False,          ' allow fixed height
            .Multiline = False,         ' single-line for compactness
            .Height = INPUT_HEIGHT,     ' compact row
            .Dock = DockStyle.Fill,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(MARGIN_ALL, MARGIN_ALL, MARGIN_ALL + 2, MARGIN_ALL) ' slight right space before timestamp
        }
        AddHandler tb.KeyDown, AddressOf InputBox_KeyDown ' Enter to submit (Shift+Enter kept for future multiline use)
        AddHandler tb.Leave, AddressOf Findings_CommitOnLeave
        ' Column 2: timestamp placeholder
        Dim ts As New Label() With {
            .Text = "—",
            .AutoSize = True,
            .TextAlign = ContentAlignment.MiddleRight,
            .Margin = New Padding(0, MARGIN_ALL + 2, MARGIN_ALL, MARGIN_ALL),
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        }

        tlpFindings.Controls.Add(tb, 0, r)
        tlpFindings.Controls.Add(ts, 1, r)

        currentInputBox = tb
        currentTsLabel = ts

        tlpFindings.ResumeLayout()

        ' Scroll to and focus the input
        pnlFindings.ScrollControlIntoView(currentInputBox)
        currentInputBox.Focus()
    End Sub


    ' Press Enter to submit; Shift+Enter would insert newline if Multiline=True later
    Private Sub InputBox_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter AndAlso Not e.Shift Then
            e.SuppressKeyPress = True
            e.Handled = True
            CommitFindingsRow()
        End If
    End Sub


    ' Centralized commit for Findings (replaces button dependency)
    Private Sub CommitFindingsRow()
        If _findingsCommitInProgress Then Return
        If currentInputBox Is Nothing Then Return

        Dim text As String = currentInputBox.Text.Trim()
        If text.Length = 0 Then
            currentInputBox.Focus()
            Return
        End If

        Try
            _findingsCommitInProgress = True
            FreezeCurrentRow(text)
            AddInputRow()
        Finally
            _findingsCommitInProgress = False
        End Try
    End Sub

    ' Commit when user naturally leaves the Findings input box
    Private Sub Findings_CommitOnLeave(sender As Object, e As EventArgs)
        If _findingsCommitInProgress Then Return
        If currentInputBox Is Nothing Then Return

        ' 🔑 Critical: only commit if the sender is STILL the current live input box.
        ' This prevents the "Enter created a new row, then Leave validates the new blank row" bug.
        If Not Object.ReferenceEquals(sender, currentInputBox) Then Return

        Dim text As String = currentInputBox.Text.Trim()
        If text.Length = 0 Then Return

        ' Defer so focus-change completes cleanly
        Me.BeginInvoke(New Action(Sub()
                                      CommitFindingsRow()
                                  End Sub))
    End Sub


    ' Adds a Finding entry programmatically using the same pipeline as manual entry
    Private Sub AddFindingEntry(text As String)
        If String.IsNullOrWhiteSpace(text) Then Return

        ' Ensure the Findings table/input row exists
        If currentInputBox Is Nothing OrElse currentTsLabel Is Nothing Then
            AddInputRow()  ' your existing method that creates the live input row
        End If

        currentInputBox.Text = text.Trim()

        ' Reuse your existing flow (timestamps + row freeze logic)
        CommitFindingsRow()
    End Sub









    ' == Action Items Section == '"


    Private Const AI_B_MARGIN As Integer = 2
    Private Const AI_B_INPUT_HEIGHT As Integer = 26

    ' ====== live input row (distinct names) ======
    Private aiB_Team As TextBox
    Private aiB_ActionPlan As TextBox
    Private aiB_TimeStarted As TextBox
    Private aiB_ETA As TextBox
    Private aiB_StatusReason As ComboBox
    Private _aiBCommitInProgress As Boolean = False

    ' ===== Status/Reason Dropdown Options (EASY TO EDIT) =====
    Private Shared ReadOnly AI_B_STATUS_OPTIONS As String() = {
    "In Progress",
    "Completed",
    "Skipped/Cancelled",
    "No Longer Needed",
    "Other"
    }


    ' ===== SLA STOP LIST (requested) =====
    ' Any row whose Status/Reason is in this list will NOT trigger SLA alerts.
    Private Shared ReadOnly AI_B_STATUS_OPTIONS_STOP_SLA_CHECK As HashSet(Of String) =
    New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "Completed",
        "Skipped/Cancelled",
        "No Longer Needed"
    }



    ' ===== SLA CHECK TIMER (1-min interval) =====
    Private WithEvents tmrActionItemSlaCheck As New Timer()

    ' Prevent re-entrancy (Tick can fire while a modal dialog is open)
    Private _slaCheckRunning As Boolean = False

    ' Remember which SLA value we already alerted for each row
    ' Key = Row index (in tlpActionItemsB), Value = SLA timestamp string last alerted
    Private _slaAlertedForRow As New Dictionary(Of Integer, String)()

    Private _slaSnoozeUntil As New Dictionary(Of Integer, DateTime)()

    ' ===== SLA VISUAL INDICATOR COLORS (PASTEL) =====
    Private ReadOnly SLA_COLOR_SAFE As Color = Color.FromArgb(235, 245, 235)   ' light green
    Private ReadOnly SLA_COLOR_WARNING As Color = Color.FromArgb(255, 249, 230) ' light yellow
    Private ReadOnly SLA_COLOR_BREACHED As Color = Color.FromArgb(255, 235, 235) ' light red







    'Private Sub YourForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    ' start with one blank row
    ' End Sub

    ' -------------------------------------------------
    ' Initialize the inner TableLayoutPanel and headers
    ' -------------------------------------------------
    Public Sub InitActionItemsTable_B()
        tlpActionItemsB.SuspendLayout()

        tlpActionItemsB.GrowStyle = TableLayoutPanelGrowStyle.AddRows
        tlpActionItemsB.AutoSize = True
        tlpActionItemsB.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpActionItemsB.Dock = DockStyle.Top
        tlpActionItemsB.Padding = New Padding(0)
        tlpActionItemsB.Margin = New Padding(0)
        tlpActionItemsB.CellBorderStyle = TableLayoutPanelCellBorderStyle.None

        ' 5 percent-based columns: 20% | 40% | 15% | 15% | 10%
        tlpActionItemsB.ColumnCount = 5
        tlpActionItemsB.ColumnStyles.Clear()
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F)) ' Team
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F)) ' Action Plan
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0F)) ' Time Started
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0F)) ' ETA
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10.0F)) ' Status/Reason

        tlpActionItemsB.RowCount = 0
        tlpActionItemsB.RowStyles.Clear()

        ' Header row
        Dim headers() As String = {"Team", "Action Plan", "Time Started", "ETA", "Status/Reason"}
        Dim r As Integer = tlpActionItemsB.RowCount
        tlpActionItemsB.RowCount += 1
        tlpActionItemsB.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        For c As Integer = 0 To headers.Length - 1
            Dim hdr As New Label() With {
                .Text = headers(c),
                .AutoSize = True,
                .Font = New Font(Me.Font, FontStyle.Bold),
                .Margin = New Padding(AI_B_MARGIN, 0, AI_B_MARGIN, AI_B_MARGIN),
                .Tag = "header"
            }
            tlpActionItemsB.Controls.Add(hdr, c, r)
        Next

        tlpActionItemsB.ResumeLayout()
    End Sub

    ' -------------------------------------------------
    ' Add a new (live) input row of TextBoxes
    ' -------------------------------------------------
    Public Sub AddInputRow_ActionItems_B()
        tlpActionItemsB.SuspendLayout()

        Dim r As Integer = tlpActionItemsB.RowCount
        tlpActionItemsB.RowCount += 1
        tlpActionItemsB.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        aiB_Team = CreateCellTextBox_B()
        aiB_ActionPlan = CreateCellTextBox_B()
        aiB_TimeStarted = CreateCellTextBox_B()
        aiB_ETA = CreateCellTextBox_B()


        aiB_ETA.ReadOnly = True
        aiB_ETA.BackColor = Color.White
        aiB_ETA.Cursor = Cursors.Hand



        aiB_StatusReason = CreateCellComboBox_B(AI_B_STATUS_OPTIONS)
        AddHandler aiB_StatusReason.SelectedIndexChanged, Sub() HandleStatusOtherSelection_B(aiB_StatusReason)








        ' (Optional) Pre-fill Time Started with current local time in a readable format
        ' aiB_TimeStarted.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm tt")

        ' Let Enter in Action Plan submit the row (optional)
        AddHandler aiB_Team.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_ActionPlan.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_TimeStarted.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_ETA.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_StatusReason.KeyDown, AddressOf AI_B_SubmitOnEnter

        ' Commit when user leaves the row naturally (tab/click away)
        AddHandler aiB_Team.Leave, AddressOf AI_B_CommitOnLeave
        AddHandler aiB_ActionPlan.Leave, AddressOf AI_B_CommitOnLeave
        AddHandler aiB_TimeStarted.Leave, AddressOf AI_B_CommitOnLeave
        AddHandler aiB_ETA.Leave, AddressOf AI_B_CommitOnLeave
        AddHandler aiB_StatusReason.Leave, AddressOf AI_B_CommitOnLeave


        AddHandler aiB_TimeStarted.Click, Sub(s, e) ShowDateTimeDialogFor(aiB_TimeStarted)

        ' NEW: ETA uses minutes popup based on Time Started
        'AddHandler aiB_ETA.Click, Sub(s, e) ShowExpectedEtaDialog(aiB_TimeStarted, aiB_ETA)
        AddHandler aiB_ETA.Click, Sub(s, e) ShowExpectedEtaDialog(aiB_TimeStarted, aiB_ETA, aiB_StatusReason, AddressOf CommitActionItemRow_B)

        ' Optional: F4 opens the picker for Time Started
        AddHandler aiB_TimeStarted.KeyDown, Sub(s, e)
                                                If e.KeyCode = Keys.F4 Then
                                                    e.SuppressKeyPress = True
                                                    ShowDateTimeDialogFor(aiB_TimeStarted)
                                                End If
                                            End Sub

        ' NEW: F4 opens minutes popup for ETA
        AddHandler aiB_ETA.KeyDown, Sub(s, e)
                                        If e.KeyCode = Keys.F4 Then
                                            e.SuppressKeyPress = True
                                            ShowExpectedEtaDialog(aiB_TimeStarted, aiB_ETA, aiB_StatusReason, AddressOf CommitActionItemRow_B)
                                        End If
                                    End Sub



        AddHandler aiB_TimeStarted.Leave, Sub(s, e) NormalizeDateTextbox(aiB_TimeStarted)
        AddHandler aiB_ETA.Leave, Sub(s, e) NormalizeDateTextbox(aiB_ETA)


        tlpActionItemsB.Controls.Add(aiB_Team, 0, r)
        tlpActionItemsB.Controls.Add(aiB_ActionPlan, 1, r)
        tlpActionItemsB.Controls.Add(aiB_TimeStarted, 2, r)
        tlpActionItemsB.Controls.Add(aiB_ETA, 3, r)
        tlpActionItemsB.Controls.Add(aiB_StatusReason, 4, r)

        tlpActionItemsB.ResumeLayout()

        ' Scroll to and focus the first cell of the new row
        pnlActionItemsB.ScrollControlIntoView(aiB_Team)
        aiB_Team.Focus()
    End Sub

    Private Function CreateCellTextBox_B() As TextBox
        Return New TextBox() With {
            .AutoSize = False,
            .Multiline = False,
            .Height = AI_B_INPUT_HEIGHT,
            .Dock = DockStyle.Fill,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(AI_B_MARGIN)
        }
    End Function




    ' Creates a Status/Reason combobox and ensures the imported value is present + selected.
    Public Function CreateStatusReasonCombo_B(importedValue As String) As ComboBox
        Dim cb As ComboBox = CreateCellComboBox_B(AI_B_STATUS_OPTIONS)

        Dim val As String = If(importedValue, String.Empty).Trim()
        If val.Length = 0 Then
            cb.SelectedIndex = -1
            Return cb
        End If

        ' If not in list, add it (insert before "Other" if present)
        Dim exists As Boolean = False
        For Each obj In cb.Items
            If String.Equals(CStr(obj), val, StringComparison.OrdinalIgnoreCase) Then
                exists = True
                Exit For
            End If
        Next

        If Not exists Then
            Dim otherIndex As Integer = cb.Items.IndexOf("Other")
            If otherIndex >= 0 Then
                cb.Items.Insert(otherIndex, val)
            Else
                cb.Items.Add(val)
            End If
        End If

        cb.SelectedItem = val

        ' Keep your "Other" behavior for edited rows:
        AddHandler cb.SelectedIndexChanged, Sub() HandleStatusOtherSelection_B(cb)

        Return cb
    End Function




    Private Function CreateCellComboBox_B(items As IEnumerable(Of String)) As ComboBox
        Dim cb As New ComboBox() With {
        .Dock = DockStyle.Fill,
        .Margin = New Padding(AI_B_MARGIN),
        .DropDownStyle = ComboBoxStyle.DropDownList,
        .IntegralHeight = False
    }

        cb.Items.Clear()
        For Each it In items
            cb.Items.Add(it)
        Next

        Return cb
    End Function

    Private Sub HandleStatusOtherSelection_B(cb As ComboBox)
        If cb Is Nothing Then Return
        If String.Equals(CStr(cb.SelectedItem), "Other", StringComparison.OrdinalIgnoreCase) Then
            Dim raw As String = Microsoft.VisualBasic.Interaction.InputBox(
            "Enter custom Status/Reason:",
            "Other (Status/Reason)",
            ""
        )

            raw = If(raw, String.Empty).Trim()

            ' If user cancels or enters blank, revert to no selection and keep focus
            If raw.Length = 0 Then
                cb.SelectedIndex = -1
                cb.Focus()
                Return
            End If

            ' If custom value doesn't exist, add it (so it can be re-used easily)
            Dim exists As Boolean = False
            For Each obj In cb.Items
                If String.Equals(CStr(obj), raw, StringComparison.OrdinalIgnoreCase) Then
                    exists = True
                    Exit For
                End If
            Next

            If Not exists Then
                ' Insert before "Other" to keep "Other" at the end (optional)
                Dim otherIndex As Integer = cb.Items.IndexOf("Other")
                If otherIndex >= 0 Then
                    cb.Items.Insert(otherIndex, raw)
                Else
                    cb.Items.Add(raw)
                End If
            End If

            cb.SelectedItem = raw
        End If
    End Sub


    ' Centralized commit for Action Items row (replaces button dependency)
    Private Sub CommitActionItemRow_B()
        If _aiBCommitInProgress Then Return

        Try
            _aiBCommitInProgress = True

            ' Validate all fields are non-empty (same logic as your button click)
            If Not ValidateRow_B(aiB_Team, "Team") Then Exit Sub
            If Not ValidateRow_B(aiB_ActionPlan, "Action Plan") Then Exit Sub
            If Not ValidateTimestampRequired_B(aiB_TimeStarted, "Time Started") Then Exit Sub
            If Not ValidateTimestampRequired_B(aiB_ETA, "ETA") Then Exit Sub
            If Not ValidateStatusReason_B(aiB_StatusReason, "Status/Reason") Then Exit Sub

            FreezeCurrentRow_ActionItems_B()
            AddInputRow_ActionItems_B()

        Finally
            _aiBCommitInProgress = False
        End Try
    End Sub

    ' Commit when user leaves the row naturally (only if row is complete)
    Private Sub AI_B_CommitOnLeave(sender As Object, e As EventArgs)
        If _aiBCommitInProgress Then Return

        ' If live row isn't present, do nothing
        If aiB_Team Is Nothing OrElse aiB_ActionPlan Is Nothing OrElse aiB_TimeStarted Is Nothing OrElse aiB_ETA Is Nothing OrElse aiB_StatusReason Is Nothing Then Return

        ' 🔑 Critical: Only commit if the sender is STILL one of the current live row controls.
        ' Prevents "old row Leave fires after Enter created a new row" bug.
        If Not (Object.ReferenceEquals(sender, aiB_Team) OrElse
            Object.ReferenceEquals(sender, aiB_ActionPlan) OrElse
            Object.ReferenceEquals(sender, aiB_TimeStarted) OrElse
            Object.ReferenceEquals(sender, aiB_ETA) OrElse
            Object.ReferenceEquals(sender, aiB_StatusReason)) Then
            Return
        End If

        Dim teamText As String = aiB_Team.Text.Trim()
        Dim planText As String = aiB_ActionPlan.Text.Trim()
        Dim startText As String = aiB_TimeStarted.Text.Trim()
        Dim etaText As String = aiB_ETA.Text.Trim()
        Dim statusText As String = aiB_StatusReason.Text.Trim()

        ' If the row is completely empty, don't auto-create/commit
        If teamText = "" AndAlso planText = "" AndAlso startText = "" AndAlso etaText = "" AndAlso statusText = "" Then Return

        ' If partially filled, do NOT popup validation (avoid annoyance mid-entry)
        If teamText = "" OrElse planText = "" OrElse startText = "" OrElse etaText = "" OrElse statusText = "" Then Return

        ' Defer commit so focus change completes cleanly
        Me.BeginInvoke(New Action(Sub()
                                      CommitActionItemRow_B()
                                  End Sub))
    End Sub


    ' Optional: Press Enter in Action Plan to submit (Shift+Enter would be newline if Multiline=True)
    Private Sub AI_B_SubmitOnEnter(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter AndAlso Not e.Shift Then
            e.SuppressKeyPress = True
            e.Handled = True
            CommitActionItemRow_B()
        End If
    End Sub

    ' -------------------------------------------------
    ' Button click: VALIDATE, freeze current row, add new row
    ' -------------------------------------------------

    Private Sub btnAddActionItem_Click(sender As Object, e As EventArgs) Handles btnAddActionItem.Click
        CommitActionItemRow_B()
    End Sub




    Private Function ValidateRow_B(tb As TextBox, fieldName As String) As Boolean
        If tb Is Nothing Then Return False
        If String.IsNullOrWhiteSpace(tb.Text) Then
            MessageBox.Show($"Please enter a value for '{fieldName}'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            tb.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function ValidateStatusReason_B(cb As ComboBox, fieldName As String) As Boolean
        If cb Is Nothing Then Return False

        Dim val As String = If(cb.Text, String.Empty).Trim()
        If val.Length = 0 Then
            MessageBox.Show($"Please select a value for '{fieldName}'.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            cb.Focus()
            Return False
        End If

        Return True
    End Function


    Private Function ValidateTimestampRequired_B(tb As TextBox, fieldName As String) As Boolean
        If tb Is Nothing Then Return False

        ' Normalize first (formats valid dates and clears invalid)
        NormalizeDateTextbox(tb)

        If String.IsNullOrWhiteSpace(tb.Text) Then
            MessageBox.Show($"Please enter a valid value for '{fieldName}'.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            tb.Focus()
            tb.SelectAll()
            Return False
        End If

        Return True
    End Function








    ' -------------------------------------------------
    ' Freeze the current live row by making TextBoxes read-only
    ' -------------------------------------------------
    Private Sub FreezeCurrentRow_ActionItems_B()
        If aiB_Team Is Nothing Then Return

        tlpActionItemsB.SuspendLayout()

        'MakeReadOnly_B(aiB_Team)
        'MakeReadOnly_B(aiB_ActionPlan)
        MakeReadOnly_B(aiB_TimeStarted)
        'MakeReadOnly_B(aiB_ETA)
        'MakeReadOnly_B(aiB_StatusReason)

        ' Clear current references so a fresh row can be tracked
        aiB_Team = Nothing
        aiB_ActionPlan = Nothing
        aiB_TimeStarted = Nothing
        aiB_ETA = Nothing
        aiB_StatusReason = Nothing

        tlpActionItemsB.ResumeLayout()
    End Sub

    Private Sub MakeReadOnly_B(tb As TextBox)
        If tb Is Nothing Then Return
        tb.ReadOnly = True
        tb.BorderStyle = BorderStyle.None
        tb.BackColor = tlpActionItemsB.BackColor
        tb.Margin = New Padding(AI_B_MARGIN)
        ' Keep Dock=Fill so columns stay aligned
    End Sub



    ' == Team Engaged == '




    ' ---- Layout constants (TE2) ----
    Private Const TE2_MARGIN As Integer = 2
    Private Const TE2_INPUT_HEIGHT As Integer = 26

    ' ---- Column style constants (percent widths) ----
    Private Const TE2_COL_TEAM_PERCENT As Single = 60.0F
    Private Const TE2_COL_TIME_PERCENT As Single = 40.0F

    ' ---- Live input row references (TE2) ----
    Private te2_TeamTB As TextBox
    Private te2_TimeTB As TextBox

    ' ---- Initialization guard ----
    Private te2_IsInitialized As Boolean = False


    Private _te2CommitInProgress As Boolean = False


    ' Public: safe to call multiple times (won’t double-init)
    Public Sub EnsureInitialized_TE2()
        If te2_IsInitialized Then Return
        InitTeamEngagedTable_TE2()
        AddInputRow_TeamEngaged_TE2() ' <-- creates the FIRST input row
        te2_IsInitialized = True
    End Sub

    ' -------------------------------------------------
    ' Initialize the inner TableLayoutPanel and headers
    ' -------------------------------------------------
    Public Sub InitTeamEngagedTable_TE2()
        ' Ensure the outer panel scrolls
        pnlTeamEngaged.AutoScroll = True
        pnlTeamEngaged.Dock = DockStyle.Fill

        tlpTeamEngaged.SuspendLayout()

        tlpTeamEngaged.GrowStyle = TableLayoutPanelGrowStyle.AddRows
        tlpTeamEngaged.AutoSize = True
        tlpTeamEngaged.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpTeamEngaged.Dock = DockStyle.Top
        tlpTeamEngaged.Padding = New Padding(0)
        tlpTeamEngaged.Margin = New Padding(0)
        tlpTeamEngaged.CellBorderStyle = TableLayoutPanelCellBorderStyle.None

        ' 2 columns with Percent widths: 60% | 40%
        tlpTeamEngaged.ColumnCount = 2
        tlpTeamEngaged.ColumnStyles.Clear()
        tlpTeamEngaged.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, TE2_COL_TEAM_PERCENT)) ' Team
        tlpTeamEngaged.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, TE2_COL_TIME_PERCENT)) ' Time Engaged

        ' Clear & add header row
        tlpTeamEngaged.RowCount = 0
        tlpTeamEngaged.RowStyles.Clear()

        Dim r As Integer = tlpTeamEngaged.RowCount
        tlpTeamEngaged.RowCount += 1
        tlpTeamEngaged.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        Dim hdrTeam As New Label() With {
            .Text = "Team",
            .AutoSize = True,
            .Font = New Font(Me.Font, FontStyle.Bold),
            .Margin = New Padding(TE2_MARGIN, 0, TE2_MARGIN, TE2_MARGIN),
            .Tag = "header"
        }
        Dim hdrTime As New Label() With {
            .Text = "Time Engaged",
            .AutoSize = True,
            .Font = New Font(Me.Font, FontStyle.Bold),
            .Margin = New Padding(TE2_MARGIN, 0, TE2_MARGIN, TE2_MARGIN),
            .Tag = "header"
        }

        tlpTeamEngaged.Controls.Add(hdrTeam, 0, r)
        tlpTeamEngaged.Controls.Add(hdrTime, 1, r)

        tlpTeamEngaged.ResumeLayout()
    End Sub

    ' -------------------------------------------------
    ' Add a new (live) input row of TextBoxes
    ' -------------------------------------------------
    Public Sub AddInputRow_TeamEngaged_TE2()
        tlpTeamEngaged.SuspendLayout()

        Dim r As Integer = tlpTeamEngaged.RowCount
        tlpTeamEngaged.RowCount += 1
        tlpTeamEngaged.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        te2_TeamTB = CreateCellTextBox_TE2()
        te2_TimeTB = CreateCellTextBox_TE2()

        ' Optional: let Enter in Time Engaged submit
        AddHandler te2_TeamTB.KeyDown, AddressOf TE2_SubmitOnEnter
        AddHandler te2_TimeTB.KeyDown, AddressOf TE2_SubmitOnEnter

        AddHandler te2_TeamTB.Leave, AddressOf TE2_CommitOnLeave
        AddHandler te2_TimeTB.Leave, AddressOf TE2_CommitOnLeave

        AddHandler te2_TimeTB.DoubleClick, Sub(s, e) ShowDateTimeDialogFor(te2_TimeTB)

        ' Optional: F4 opens the picker (like many date editors)
        AddHandler te2_TimeTB.KeyDown, Sub(s, e)
                                           If e.KeyCode = Keys.F4 Then
                                               e.SuppressKeyPress = True
                                               ShowDateTimeDialogFor(te2_TimeTB)
                                           End If
                                       End Sub






        tlpTeamEngaged.Controls.Add(te2_TeamTB, 0, r)
        tlpTeamEngaged.Controls.Add(te2_TimeTB, 1, r)

        tlpTeamEngaged.ResumeLayout()

        ' Scroll to and focus the first cell of the new row
        pnlTeamEngaged.ScrollControlIntoView(te2_TeamTB)
        te2_TeamTB.Focus()
    End Sub

    Private Function CreateCellTextBox_TE2() As TextBox
        Return New TextBox() With {
            .AutoSize = False,
            .Multiline = False,
            .Height = TE2_INPUT_HEIGHT,
            .Dock = DockStyle.Fill,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(TE2_MARGIN)
        }
    End Function


    ' Centralized commit for Team Engaged row (replaces button dependency)
    Private Sub CommitTeamEngagedRow_TE2()

        If _te2CommitInProgress Then Return

        Try
            _te2CommitInProgress = True

            EnsureInitialized_TE2()

            If Not ValidateNotEmpty_TE2(te2_TeamTB, "Team") Then Exit Sub
            If Not ValidateNotEmpty_TE2(te2_TimeTB, "Time Engaged") Then Exit Sub

            FreezeCurrentRow_TeamEngaged_TE2()
            AddInputRow_TeamEngaged_TE2()

        Finally
            _te2CommitInProgress = False
        End Try

    End Sub



    ' Optional: Press Enter in Time Engaged to submit (Shift+Enter would be newline if Multiline=True)
    Private Sub TE2_SubmitOnEnter(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter AndAlso Not e.Shift Then
            e.SuppressKeyPress = True
            e.Handled = True
            CommitTeamEngagedRow_TE2()

            'btnTeamEngaged.PerformClick()
        End If
    End Sub



    ' Commits when the user leaves either textbox.
    ' Uses BeginInvoke so focus-change completes before we potentially add a new row.
    Private Sub TE2_CommitOnLeave(sender As Object, e As EventArgs)
        If _te2CommitInProgress Then Return

        ' If either control is Nothing, do nothing
        If te2_TeamTB Is Nothing OrElse te2_TimeTB Is Nothing Then Return

        ' If user hasn't typed anything yet, don't auto-create new rows
        Dim teamText As String = te2_TeamTB.Text.Trim()
        Dim timeText As String = te2_TimeTB.Text.Trim()
        If teamText.Length = 0 AndAlso timeText.Length = 0 Then Return

        ' Only commit if both are filled; otherwise let validation happen on explicit Enter,
        ' or when they complete the row.
        If teamText.Length = 0 OrElse timeText.Length = 0 Then Return

        ' Defer commit to avoid re-entrancy during focus change
        Me.BeginInvoke(New Action(Sub()
                                      CommitTeamEngagedRow_TE2()
                                  End Sub))
    End Sub

    ' -------------------------------------------------
    ' Button click: VALIDATE, freeze current row, add new row
    ' -------------------------------------------------
    Private Sub btnteamengaged_click(sender As Object, e As EventArgs) Handles btnTeamEngaged.Click
        CommitTeamEngagedRow_TE2()
    End Sub

    Private Function ValidateNotEmpty_TE2(tb As TextBox, fieldName As String) As Boolean
        If tb Is Nothing Then Return False
        If String.IsNullOrWhiteSpace(tb.Text) Then
            MessageBox.Show($"Please enter a value for '{fieldName}'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            tb.Focus()
            tb.SelectAll()
            Return False
        End If
        Return True
    End Function


    Private Sub tmrActionItemSlaCheck_Tick(sender As Object, e As EventArgs) Handles tmrActionItemSlaCheck.Tick
        If _slaCheckRunning Then Return
        _slaCheckRunning = True

        Try
            CheckActionItemsSlaAndAlert()
        Catch ex As Exception
            ' Fail-safe: do not crash the app due to SLA alerts
            Debug.WriteLine("SLA Check error: " & ex.ToString())
        Finally
            _slaCheckRunning = False
        End Try
    End Sub

    Private Sub CheckActionItemsSlaAndAlert()
        If tlpActionItemsB Is Nothing Then Return
        If tlpActionItemsB.RowCount <= 1 Then Return ' header only

        Dim nowMst As DateTime = GetNowMst()

        ' Row 0 is header. Data rows start at 1.
        For r As Integer = 1 To tlpActionItemsB.RowCount - 1

            Dim teamCtrl = tlpActionItemsB.GetControlFromPosition(0, r)
            Dim actionCtrl = tlpActionItemsB.GetControlFromPosition(1, r)
            Dim startCtrl = tlpActionItemsB.GetControlFromPosition(2, r)
            Dim slaCtrl = tlpActionItemsB.GetControlFromPosition(3, r) ' ETA used as SLA
            Dim statusCtrl = tlpActionItemsB.GetControlFromPosition(4, r)

            ' If the row is incomplete (common for the live input row), skip safely
            Dim slaText As String = GetCtrlText(slaCtrl).Trim()
            Dim statusText As String = GetCtrlText(statusCtrl).Trim()


            If slaText.Length = 0 Then
                ' No SLA → ensure no visual indicator
                ApplySlaVisualState(slaCtrl, nowMst, DateTime.MinValue, False)
                Continue For
            End If



            Dim isMonitored As Boolean = True

            ' Stop-list bypass (requested)
            If statusText.Length > 0 AndAlso AI_B_STATUS_OPTIONS_STOP_SLA_CHECK.Contains(statusText) Then
                isMonitored = False
            End If


            ' Parse SLA timestamp
            Dim slaDt As DateTime
            If Not TryParseTimestamp(slaText, slaDt) Then
                Continue For
            End If


            ' Apply visual SLA indicator (before alert logic)
            ApplySlaVisualState(slaCtrl, nowMst, slaDt, isMonitored)


            ' Has SLA been reached?
            If nowMst < slaDt Then
                ' Not reached yet; clear any prior alert record if SLA moved forward
                ' (Optional: keep record; but clearing helps re-alert if SLA edited manually.)
                Continue For
            End If


            ' If row is snoozed, skip until snooze expires
            Dim snooze As DateTime
            If _slaSnoozeUntil.TryGetValue(r, snooze) Then
                If nowMst < snooze Then
                    Continue For
                Else
                    _slaSnoozeUntil.Remove(r)
                End If
            End If


            ' Prevent repeat alerts for same SLA value in same row
            Dim alreadyAlertedFor As String = Nothing
            If _slaAlertedForRow.TryGetValue(r, alreadyAlertedFor) Then
                If String.Equals(alreadyAlertedFor, slaText, StringComparison.OrdinalIgnoreCase) Then
                    Continue For
                End If
            End If

            ' Mark alerted BEFORE showing dialog to avoid duplicate alerts if user takes time
            _slaAlertedForRow(r) = slaText

            ' Show SLA alert dialog (modal)
            Dim team As String = GetCtrlText(teamCtrl).Trim()
            Dim actionPlan As String = GetCtrlText(actionCtrl).Trim()
            ShowSlaAlertDialog(r, team, actionPlan, startCtrl, slaCtrl, statusCtrl, nowMst, slaDt)

        Next
    End Sub

    Private Function GetCtrlText(ctrl As Control) As String
        If ctrl Is Nothing Then Return ""
        If TypeOf ctrl Is TextBox Then Return DirectCast(ctrl, TextBox).Text
        If TypeOf ctrl Is Label Then Return DirectCast(ctrl, Label).Text
        If TypeOf ctrl Is ComboBox Then Return DirectCast(ctrl, ComboBox).Text
        Return ""
    End Function

    Private Sub SetCtrlText(ctrl As Control, value As String)
        If ctrl Is Nothing Then Return
        If TypeOf ctrl Is TextBox Then DirectCast(ctrl, TextBox).Text = value : Return
        If TypeOf ctrl Is Label Then DirectCast(ctrl, Label).Text = value : Return
        If TypeOf ctrl Is ComboBox Then
            Dim cb = DirectCast(ctrl, ComboBox)
            ' Ensure value exists if it's a custom one
            If cb.Items IsNot Nothing AndAlso value IsNot Nothing AndAlso value.Trim().Length > 0 Then
                Dim exists As Boolean = cb.Items.Cast(Of Object)().
                Any(Function(x) String.Equals(CStr(x), value, StringComparison.OrdinalIgnoreCase))
                If Not exists Then
                    Dim otherIdx As Integer = cb.Items.IndexOf("Other")
                    If otherIdx >= 0 Then cb.Items.Insert(otherIdx, value) Else cb.Items.Add(value)
                End If
            End If
            cb.SelectedItem = value
            Return
        End If
    End Sub


    Private Sub ApplySlaVisualState(
    slaCtrl As Control,
    nowMst As DateTime,
    slaDt As DateTime,
    isMonitored As Boolean)

        If slaCtrl Is Nothing Then Return

        ' If not actively monitored, clear background
        If Not isMonitored Then
            slaCtrl.BackColor = SystemColors.Window
            Return
        End If

        ' Compute remaining time
        Dim totalSeconds As Double = (slaDt - nowMst).TotalSeconds

        ' Breached
        If totalSeconds <= 0 Then
            slaCtrl.BackColor = SLA_COLOR_BREACHED
            Return
        End If

        ' Use a 60-minute normalization window for gradient
        ' (You can tune this number later if you want)
        Dim windowSeconds As Double = 60 * 60
        Dim ratio As Double = Math.Min(totalSeconds / windowSeconds, 1.0)


        If ratio > 0.5 Then
            ' Plenty of time left
            slaCtrl.BackColor = SLA_COLOR_SAFE
        Else
            ' Approaching SLA
            slaCtrl.BackColor = SLA_COLOR_WARNING
        End If


    End Sub





    Private Function GetNowMst() As DateTime
        ' Use UTC -> MST conversion so the result is correct regardless of workstation timezone.
        Dim mst As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("US Mountain Standard Time")
        Return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, mst)
    End Function




    ' -------------------------------------------------
    ' Freeze the current live row by making TextBoxes read-only
    ' -------------------------------------------------
    Private Sub FreezeCurrentRow_TeamEngaged_TE2()
        If te2_TeamTB Is Nothing Then Return

        tlpTeamEngaged.SuspendLayout()

        MakeReadOnly_TE2(te2_TeamTB)
        MakeReadOnly_TE2(te2_TimeTB)

        ' Clear current references so a fresh row can be tracked
        te2_TeamTB = Nothing
        te2_TimeTB = Nothing

        tlpTeamEngaged.ResumeLayout()
    End Sub

    Private Sub MakeReadOnly_TE2(tb As TextBox)
        If tb Is Nothing Then Return
        tb.ReadOnly = True
        tb.BorderStyle = BorderStyle.None
        tb.BackColor = tlpTeamEngaged.BackColor
        tb.Margin = New Padding(TE2_MARGIN)
        ' Keep Dock=Fill so columns stay aligned
    End Sub





    ' == Change Scrub Section == '

    ' --------- CHANGE SCRUB: DATA MODEL + STATE ---------

    ' Model representing one row in the Change Scrub table


    Private pnlChangeScrub As Panel
    Private tlpChangeScrub As TableLayoutPanel
    Private _csToolTip As New ToolTip() With {.ShowAlways = True, .InitialDelay = 300, .ReshowDelay = 100}

    ' --- Form1: Change Scrub selection display (scroll + table) ---

    Private _csControlsWired As Boolean = False

    Private Sub EnsureChangeScrubControlsCreated()
        If _csControlsWired Then Return

        ' If you dropped a placeholder panel in the Designer (recommended),
        ' name it pnlChangeScrubHost. Otherwise, fallback to the Form.
        Dim host As Control = Me.Controls.Find("pnlChangeScrubHost", True).FirstOrDefault()
        If host Is Nothing Then host = Me

        ' 1) Scroll host
        If pnlChangeScrub Is Nothing Then
            pnlChangeScrub = New Panel() With {
            .Name = "pnlChangeScrub",
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BorderStyle = BorderStyle.None
        }
            host.Controls.Add(pnlChangeScrub)
            pnlChangeScrub.BringToFront()
        End If

        ' 2) Table
        If tlpChangeScrub Is Nothing Then
            tlpChangeScrub = New TableLayoutPanel() With {
            .Name = "tlpChangeScrub",
            .Dock = DockStyle.Top,                ' table grows downward
            .AutoSize = False,                    ' width controlled by us
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
            .GrowStyle = TableLayoutPanelGrowStyle.AddRows,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
            pnlChangeScrub.Controls.Add(tlpChangeScrub)

            ' Keep table width equal to visible viewport of the host panel
            tlpChangeScrub.Width = pnlChangeScrub.ClientSize.Width
            AddHandler pnlChangeScrub.Resize, Sub() tlpChangeScrub.Width = pnlChangeScrub.ClientSize.Width
        End If

        _csControlsWired = True
    End Sub



    ' Row heights (tweak as you like)
    Private Const CS_HEADER_HEIGHT As Integer = 28
    Private Const CS_ROW_HEIGHT As Integer = 26


    Private Sub InitChangeScrubSelectionTable()
        If tlpChangeScrub Is Nothing Then Return

        tlpChangeScrub.SuspendLayout()
        ResetTable(tlpChangeScrub)                         ' your helper (disposes/clears)  [1](https://rxsafeway-my.sharepoint.com/personal/rroda03_safeway_com/Documents/Microsoft%20Copilot%20Chat%20Files/Form1.txt)

        ' 6 columns: Number, Short Description, Type, State, Planned Start, Planned End
        tlpChangeScrub.ColumnCount = 6
        tlpChangeScrub.ColumnStyles.Clear()
        tlpChangeScrub.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.0F)) ' Number
        tlpChangeScrub.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0F)) ' Short Description
        tlpChangeScrub.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10.0F)) ' Type
        tlpChangeScrub.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10.0F)) ' State
        tlpChangeScrub.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0F)) ' Planned Start
        tlpChangeScrub.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0F)) ' Planned End

        ' Fixed-height header so the look is stable at startup
        tlpChangeScrub.RowCount = 1
        tlpChangeScrub.RowStyles.Add(New RowStyle(SizeType.Absolute, CS_HEADER_HEIGHT))

        Dim headers = {"Number", "Short Description", "Type", "State", "Planned Start", "Planned End"}

        For c As Integer = 0 To headers.Length - 1
            Dim hdr As New Label() With {
            .Text = headers(c),
            .AutoSize = False,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Margin = New Padding(8, 5, 8, 5),
            .Font = New Font(Me.Font.FontFamily, Me.Font.Size, FontStyle.Bold) ' same family/size, bolded
        }
            tlpChangeScrub.Controls.Add(hdr, c, 0)
        Next

        tlpChangeScrub.ResumeLayout(performLayout:=True)
    End Sub








    Public Sub RenderChangeScrubSelectionToPanel(selected As IList(Of ChangeScrubRow))
        If tlpChangeScrub Is Nothing Then Return

        tlpChangeScrub.SuspendLayout()
        InitChangeScrubSelectionTable()  ' builds the fixed-height header

        If selected Is Nothing OrElse selected.Count = 0 Then
            tlpChangeScrub.ResumeLayout(performLayout:=True)
            ' hint the panel that at least the header is scrollable content
            If pnlChangeScrub IsNot Nothing Then
                pnlChangeScrub.AutoScrollMinSize = New Size(0, tlpChangeScrub.Height + 8)
                pnlChangeScrub.PerformLayout()
                pnlChangeScrub.Refresh()
            End If
            Return
        End If

        ' Fixed single-line row height (consistent look)
        Const ROW_H As Integer = CS_ROW_HEIGHT  ' you already set CS_ROW_HEIGHT = 26

        For Each r In selected
            Dim visualRow = tlpChangeScrub.RowCount
            tlpChangeScrub.RowCount += 1
            tlpChangeScrub.RowStyles.Add(New RowStyle(SizeType.Absolute, ROW_H))

            Dim cells As String() = {
            r.Number, r.ShortDescription, r.Type, r.State, r.PlannedStart, r.PlannedEnd
        }

            For c As Integer = 0 To cells.Length - 1
                Dim txt As String = If(cells(c), String.Empty)

                Dim lbl As New Label() With {
                .Text = txt,
                .AutoSize = False,                    ' keep single-line
                .Dock = DockStyle.Fill,               ' use full cell area
                .TextAlign = ContentAlignment.MiddleLeft,
                .Margin = New Padding(8, 4, 8, 4),
                .AutoEllipsis = True                  ' show … when text is too long
            }

                If c = 1 Then
                    lbl.AutoEllipsis = False
                    lbl.MaximumSize = New Size(0, 0)   ' allow height growth
                    lbl.AutoSize = True                ' label grows vertically to fit text
                    ' Let this row’s height auto-size:
                    tlpChangeScrub.RowStyles(visualRow) = New RowStyle(SizeType.AutoSize)
                End If


                ' Always show the full value on hover (esp. for Short Description)
                If txt.Length > 0 Then _csToolTip.SetToolTip(lbl, txt)

                tlpChangeScrub.Controls.Add(lbl, c, visualRow)
            Next
        Next

        tlpChangeScrub.ResumeLayout(performLayout:=True)

        ' 🔑 Tell the scroll host how tall the content is so it shows a scrollbar at 3+ rows
        If pnlChangeScrub IsNot Nothing Then
            pnlChangeScrub.AutoScrollMinSize = New Size(0, tlpChangeScrub.Height + 8)
            pnlChangeScrub.PerformLayout()
            pnlChangeScrub.BringToFront()
            pnlChangeScrub.Refresh()
        End If
    End Sub








    Public Class ChangeScrubRow

        Public Property Number As String
        Public Property ShortDescription As String
        Public Property Approval As String
        Public Property Type As String
        Public Property State As String
        Public Property PlannedStart As String
        Public Property PlannedEnd As String
        Public Property AssignedTo As String
        Public Property PhaseState As String
        Public Property AffectedCIs As String
        Public Property ImpactedServices As String
        ' Extra column (checkbox)
        Public Property Selected As Boolean = False
    End Class

    ' Where we store all rows loaded/saved
    Public _changeScrubRows As New List(Of ChangeScrubRow)()

    ' Where we keep the subset the user checked in the Edit popup
    Public _changeScrubSelected As New List(Of ChangeScrubRow)()

    ' File used to persist data locally (under your SHARE_ROOT)
    Private ReadOnly CHANGE_SCRUB_FILE As String =
    IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LiveView2", "ChangeScrub_Data.csv")



    ' Fixed header order (11 base columns + "Include" checkbox shown last)
    Private Shared ReadOnly CHANGE_HEADERS As String() = {
    "Number", "Short Description", "Approval", "Type", "State",
    "Planned Start", "Planned End", "Assigned To", "Phase State",
    "Affected CIs", "Impacted Services"
}


    ' ---- CSV helpers (local to Form1) ----
    Private Function CsvCellLocal(s As String) As String
        If s Is Nothing Then s = ""
        s = s.Replace("""", """""")
        If s.Contains(",") OrElse s.Contains("""") OrElse s.Contains(vbCr) OrElse s.Contains(vbLf) Then
            Return $"""{s}"""
        End If
        Return s
    End Function

    Private Sub SaveChangeScrubToDisk(rows As IEnumerable(Of ChangeScrubRow))
        Directory.CreateDirectory(Path.GetDirectoryName(CHANGE_SCRUB_FILE))
        Using sw As New StreamWriter(CHANGE_SCRUB_FILE, False, System.Text.Encoding.UTF8)
            ' header line: 11 columns + Selected
            Dim header = String.Join(",", CHANGE_HEADERS.Select(AddressOf CsvCellLocal).Concat({CsvCellLocal("Selected")}))
            sw.WriteLine(header)
            For Each r In rows
                Dim cells = New String() {
                r.Number, r.ShortDescription, r.Approval, r.Type, r.State,
                r.PlannedStart, r.PlannedEnd, r.AssignedTo, r.PhaseState,
                r.AffectedCIs, r.ImpactedServices,
                If(r.Selected, "true", "false")
            }
                sw.WriteLine(String.Join(",", cells.Select(AddressOf CsvCellLocal)))
            Next
        End Using
    End Sub

    Private Function LoadChangeScrubFromDisk() As List(Of ChangeScrubRow)
        Dim list As New List(Of ChangeScrubRow)
        If Not File.Exists(CHANGE_SCRUB_FILE) Then Return list

        Dim first As Boolean = True
        For Each line In File.ReadAllLines(CHANGE_SCRUB_FILE, System.Text.Encoding.UTF8)
            If first Then
                first = False : Continue For
            End If
            If String.IsNullOrWhiteSpace(line) Then Continue For

            ' simple CSV split with quotes support
            Dim parts As List(Of String) = ParseCsvLine(line)
            ' Expect 12 fields (11 data + selected)
            If parts.Count < 12 Then Continue For

            list.Add(New ChangeScrubRow With {
            .Number = parts(0),
            .ShortDescription = parts(1),
            .Approval = parts(2),
            .Type = parts(3),
            .State = parts(4),
            .PlannedStart = parts(5),
            .PlannedEnd = parts(6),
            .AssignedTo = parts(7),
            .PhaseState = parts(8),
            .AffectedCIs = parts(9),
            .ImpactedServices = parts(10),
            .Selected = parts(11).Trim().ToLowerInvariant() = "true"
        })
        Next

        Return list
    End Function

    ' Very small CSV parser that respects quotes and commas
    Private Function ParseCsvLine(line As String) As List(Of String)
        Dim res As New List(Of String)
        Dim cur As New System.Text.StringBuilder()
        Dim inQ As Boolean = False

        For i As Integer = 0 To line.Length - 1
            Dim ch = line(i)
            If inQ Then
                If ch = """"c Then
                    ' doubled quote -> literal quote
                    If i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                        cur.Append(""""c) : i += 1
                    Else
                        inQ = False
                    End If
                Else
                    cur.Append(ch)
                End If
            Else
                If ch = ","c Then
                    res.Add(cur.ToString()) : cur.Clear()
                ElseIf ch = """"c Then
                    inQ = True
                Else
                    cur.Append(ch)
                End If
            End If
        Next
        res.Add(cur.ToString())
        Return res
    End Function






    ' Parse pasted block: ignore lines without TABs (those are your vertical headers).
    ' Accept rows that have at least 11 TAB-separated columns.
    Private Function ParseChangeScrubFromText(pasted As String) As List(Of ChangeScrubRow)
        Dim rows As New List(Of ChangeScrubRow)
        If String.IsNullOrWhiteSpace(pasted) Then Return rows

        Dim lines = pasted.Split({vbCrLf, vbLf, vbCr}, StringSplitOptions.None)
        For Each ln In lines
            If String.IsNullOrWhiteSpace(ln) Then Continue For
            If Not ln.Contains(vbTab) Then Continue For ' skip the 11 vertical header lines

            Dim parts = ln.Split(vbTab).Select(Function(s) s.Trim()).ToArray()
            If parts.Length < 11 Then Continue For

            rows.Add(New ChangeScrubRow With {
            .Number = parts(0),
            .ShortDescription = parts(1),
            .Approval = parts(2),
            .Type = parts(3),
            .State = parts(4),
            .PlannedStart = parts(5),
            .PlannedEnd = parts(6),
            .AssignedTo = parts(7),
            .PhaseState = parts(8),
            .AffectedCIs = parts(9),
            .ImpactedServices = parts(10),
            .Selected = False ' default unchecked
        })
        Next

        Return rows
    End Function

    ' Build a fixed-columns table in a TLP with a trailing checkbox column.
    ' If interactive:=True, the checkboxes change the row.Selected live.
    Private Sub RenderChangeScrubToTable(tlp As TableLayoutPanel,
                                     rows As IList(Of ChangeScrubRow),
                                     Optional interactive As Boolean = False)
        tlp.SuspendLayout()
        tlp.Controls.Clear()
        tlp.RowStyles.Clear()
        tlp.ColumnStyles.Clear()

        tlp.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        tlp.AutoSize = True
        tlp.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlp.GrowStyle = TableLayoutPanelGrowStyle.AddRows
        tlp.ColumnCount = CHANGE_HEADERS.Length + 1 ' +1 for Include
        tlp.RowCount = 0

        ' Column widths (approximate to your screenshot).
        ' Adjust as desired; the last column is for the checkbox.
        Dim widths As Single() = {10, 26, 10, 9, 9, 12, 12, 10, 13, 7, 7, 6}
        For Each w In widths
            tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, w))
        Next

        ' Header row
        tlp.RowCount += 1
        tlp.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        For c = 0 To CHANGE_HEADERS.Length - 1
            Dim hdr As New Label() With {
            .Text = CHANGE_HEADERS(c),
            .AutoSize = True,
            .Font = New Font(Me.Font, FontStyle.Bold),
            .Margin = New Padding(3),
            .Dock = DockStyle.Fill
        }
            tlp.Controls.Add(hdr, c, 0)
        Next
        Dim hdrIncl As New Label() With {
        .Text = "Include",
        .AutoSize = True,
        .Font = New Font(Me.Font, FontStyle.Bold),
        .Margin = New Padding(3),
        .Dock = DockStyle.Fill
    }
        tlp.Controls.Add(hdrIncl, CHANGE_HEADERS.Length, 0)

        ' Data rows
        For r = 0 To rows.Count - 1
            Dim row = rows(r)
            Dim visualRow As Integer = r + 1
            tlp.RowCount += 1
            tlp.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            Dim values As String() = {
            row.Number, row.ShortDescription, row.Approval, row.Type, row.State,
            row.PlannedStart, row.PlannedEnd, row.AssignedTo, row.PhaseState,
            row.AffectedCIs, row.ImpactedServices
        }

            For c = 0 To values.Length - 1
                Dim lbl As New Label() With {
                .Text = values(c),
                .AutoSize = True,
                .Margin = New Padding(3),
                .Dock = DockStyle.Fill
            }
                tlp.Controls.Add(lbl, c, visualRow)
            Next

            Dim chk As New CheckBox() With {
            .Checked = row.Selected,
            .AutoSize = True,
            .Margin = New Padding(6, 3, 3, 3),
            .Enabled = interactive   ' read-only in Paste popup, interactive in Edit popup
        }

            If interactive Then
                AddHandler chk.CheckedChanged, Sub(sender, e)
                                                   row.Selected = DirectCast(sender, CheckBox).Checked
                                                   Dim liveSelected = _changeScrubRows.Where(Function(x) x.Selected).ToList()
                                                   Debug.WriteLine($"Selected now = {liveSelected.Count}")
                                                   RenderChangeScrubSelectionToPanel(liveSelected)
                                               End Sub
            End If


            tlp.Controls.Add(chk, CHANGE_HEADERS.Length, visualRow)
        Next

        tlp.ResumeLayout()
    End Sub


    ' --- Change Scrub helpers: append safely (prevents accidental duplicates by Number) ---
    Private Function CsKey(num As String) As String
        Return If(num, "").Trim().ToUpperInvariant()
    End Function

    Private Sub AppendChangeScrubRow(target As List(Of ChangeScrubRow), newRow As ChangeScrubRow)
        If target Is Nothing OrElse newRow Is Nothing Then Return

        Dim k As String = CsKey(newRow.Number)
        If k.Length = 0 Then Return ' require Number

        ' De-dupe by Number so Preview/Save won't double-add if user clicks multiple times.
        ' If you WANT to allow duplicates, comment this block out.
        If target.Any(Function(x) String.Equals(CsKey(x.Number), k, StringComparison.OrdinalIgnoreCase)) Then
            Return
        End If

        target.Add(newRow)
    End Sub


    ' Opens a dialog where user pastes the raw block, previews, and saves.
    ' UPDATED: supports manual single-row append + bulk append without overwriting existing rows.
    Private Sub ShowChangeScrubPasteDialog()
        Using dlg As New Form()
            dlg.Text = "Paste / Add Change Scrub"
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.FormBorderStyle = FormBorderStyle.Sizable
            dlg.MinimizeBox = False : dlg.MaximizeBox = True
            dlg.Size = New Size(1100, 750)

            ' ---- working copy of current rows (append into this; then assign back to _changeScrubRows) ----
            Dim workingRows As New List(Of ChangeScrubRow)
            If _changeScrubRows IsNot Nothing AndAlso _changeScrubRows.Count > 0 Then
                workingRows = _changeScrubRows.ToList()
            End If

            ' ---- top buttons ----
            Dim btnPanel As New FlowLayoutPanel() With {
            .Dock = DockStyle.Top, .Height = 44, .FlowDirection = FlowDirection.LeftToRight
        }
            Dim btnPreview As New Button() With {.Text = "Preview Paste", .Width = 120}
            Dim btnSave As New Button() With {.Text = "Save Pasted (Append)", .Width = 160}
            Dim btnCancel As New Button() With {.Text = "Close", .Width = 100, .DialogResult = DialogResult.Cancel}
            btnPanel.Controls.AddRange({btnPreview, btnSave, btnCancel})

            ' ---- paste textbox ----
            Dim txt As New TextBox() With {
            .Multiline = True, .ScrollBars = ScrollBars.Both,
            .Dock = DockStyle.Top, .Height = 160, .Font = New Font("Consolas", 10.0F)
        }

            ' ---- manual entry panel (bottom) ----
            Dim gbManual As New GroupBox() With {.Text = "Add Individual Entry (Append)", .Dock = DockStyle.Bottom, .Height = 190}
            Dim manual As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 5, .Padding = New Padding(10)}
            manual.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 18))
            manual.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32))
            manual.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 18))
            manual.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32))

            Dim tbNum As New TextBox() With {.Dock = DockStyle.Fill}
            Dim tbShort As New TextBox() With {.Dock = DockStyle.Fill}
            Dim tbType As New TextBox() With {.Dock = DockStyle.Fill}
            Dim tbState As New TextBox() With {.Dock = DockStyle.Fill}
            Dim tbStart As New TextBox() With {.Dock = DockStyle.Fill}
            Dim tbEnd As New TextBox() With {.Dock = DockStyle.Fill}
            Dim tbAssigned As New TextBox() With {.Dock = DockStyle.Fill}

            Dim btnPickStart As New Button() With {.Text = "Pick", .Width = 60}
            Dim btnPickEnd As New Button() With {.Text = "Pick", .Width = 60}
            Dim pnlPickStart As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight}
            Dim pnlPickEnd As New FlowLayoutPanel() With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight}
            pnlPickStart.Controls.AddRange({tbStart, btnPickStart})
            pnlPickEnd.Controls.AddRange({tbEnd, btnPickEnd})

            ' reuse your existing picker (formats TS_FORMAT)
            AddHandler btnPickStart.Click, Sub() ShowDateTimeDialogFor(tbStart)
            AddHandler btnPickEnd.Click, Sub() ShowDateTimeDialogFor(tbEnd)

            Dim btnAddOne As New Button() With {.Text = "Save Entry (Append)", .Width = 170, .Height = 32}

            ' layout
            manual.Controls.Add(New Label() With {.Text = "Number", .AutoSize = True}, 0, 0)
            manual.Controls.Add(tbNum, 1, 0)
            manual.Controls.Add(New Label() With {.Text = "Type", .AutoSize = True}, 2, 0)
            manual.Controls.Add(tbType, 3, 0)

            manual.Controls.Add(New Label() With {.Text = "Short Description", .AutoSize = True}, 0, 1)
            manual.Controls.Add(tbShort, 1, 1)
            manual.SetColumnSpan(tbShort, 3)

            manual.Controls.Add(New Label() With {.Text = "State", .AutoSize = True}, 0, 2)
            manual.Controls.Add(tbState, 1, 2)
            manual.Controls.Add(New Label() With {.Text = "Assigned To", .AutoSize = True}, 2, 2)
            manual.Controls.Add(tbAssigned, 3, 2)

            manual.Controls.Add(New Label() With {.Text = "Planned Start", .AutoSize = True}, 0, 3)
            manual.Controls.Add(pnlPickStart, 1, 3)
            manual.Controls.Add(New Label() With {.Text = "Planned End", .AutoSize = True}, 2, 3)
            manual.Controls.Add(pnlPickEnd, 3, 3)

            Dim pnlManualBtn As New FlowLayoutPanel() With {.Dock = DockStyle.Bottom, .Height = 42, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(10)}
            pnlManualBtn.Controls.Add(btnAddOne)

            gbManual.Controls.Add(manual)
            gbManual.Controls.Add(pnlManualBtn)

            ' ---- preview table ----
            Dim scrollHost As New Panel() With {.Dock = DockStyle.Fill, .AutoScroll = True}
            Dim tlp As New TableLayoutPanel() With {.Dock = DockStyle.Top, .AutoSize = True}
            scrollHost.Controls.Add(tlp)

            ' helper: render current working rows
            Dim renderWorking As Action =
            Sub()
                RenderChangeScrubToTable(tlp, workingRows, interactive:=False)
            End Sub

            ' show existing immediately
            renderWorking()

            dlg.Controls.Add(scrollHost)
            dlg.Controls.Add(gbManual)
            dlg.Controls.Add(txt)
            dlg.Controls.Add(btnPanel)

            ' holds rows parsed from paste textbox (not committed until Save)
            Dim pastedRows As List(Of ChangeScrubRow) = Nothing

            AddHandler btnPreview.Click,
            Sub(sender, e)
                pastedRows = ParseChangeScrubFromText(txt.Text)
                If pastedRows Is Nothing OrElse pastedRows.Count = 0 Then
                    MessageBox.Show("No data rows detected. Make sure rows are TAB-separated.",
                                    "Preview", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    renderWorking()
                    Return
                End If

                ' preview combined (do NOT commit into workingRows yet)
                Dim combined As New List(Of ChangeScrubRow)(workingRows)
                For Each r In pastedRows
                    AppendChangeScrubRow(combined, r)
                Next
                RenderChangeScrubToTable(tlp, combined, interactive:=False)
            End Sub

            AddHandler btnSave.Click,
            Sub(sender, e)
                If pastedRows Is Nothing Then
                    pastedRows = ParseChangeScrubFromText(txt.Text)
                End If
                If pastedRows Is Nothing OrElse pastedRows.Count = 0 Then
                    MessageBox.Show("Nothing to save. Click Preview first or paste valid data.",
                                    "Save", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' commit append
                For Each r In pastedRows
                    r.Selected = False
                    AppendChangeScrubRow(workingRows, r)
                Next

                _changeScrubRows = workingRows
                SaveChangeScrubToDisk(_changeScrubRows)

                ' refresh selection panel if any checked later
                RenderChangeScrubSelectionToPanel(_changeScrubRows.Where(Function(x) x.Selected).ToList())

                dlg.DialogResult = DialogResult.OK
                dlg.Close()
            End Sub

            AddHandler btnAddOne.Click,
            Sub(sender, e)
                Dim num = If(tbNum.Text, "").Trim()
                Dim sh = If(tbShort.Text, "").Trim()

                If num.Length = 0 OrElse sh.Length = 0 Then
                    MessageBox.Show("Please fill at least Number and Short Description.",
                                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim one As New ChangeScrubRow With {
                    .Number = num,
                    .ShortDescription = sh,
                    .Approval = "",              ' blank by design
                    .Type = If(tbType.Text, "").Trim(),
                    .State = If(tbState.Text, "").Trim(),
                    .PlannedStart = If(tbStart.Text, "").Trim(),
                    .PlannedEnd = If(tbEnd.Text, "").Trim(),
                    .AssignedTo = If(tbAssigned.Text, "").Trim(),
                    .PhaseState = "",            ' blank by design
                    .AffectedCIs = "",           ' blank by design
                    .ImpactedServices = "",      ' blank by design
                    .Selected = False
                }

                AppendChangeScrubRow(workingRows, one)

                _changeScrubRows = workingRows
                SaveChangeScrubToDisk(_changeScrubRows)

                ' update preview immediately
                renderWorking()

                ' clear inputs
                tbNum.Clear()
                tbShort.Clear()
                tbType.Clear()
                tbState.Clear()
                tbStart.Clear()
                tbEnd.Clear()
                tbAssigned.Clear()

                tbNum.Focus()
            End Sub

            dlg.AcceptButton = btnPreview
            dlg.CancelButton = btnCancel
            dlg.ShowDialog(Me)
        End Using
    End Sub





    ' Opens an edit dialog that loads saved rows; checkboxes are interactive.
    ' Checked rows are returned and stored in _changeScrubSelected.
    Private Sub ShowChangeScrubEditDialog()
        ' Always load the latest from disk
        '_changeScrubRows = LoadChangeScrubFromDisk()


        ' Use whatever is already in memory (imported from Excel or pasted).
        ' Only fall back to disk if memory is empty.
        'If _changeScrubRows Is Nothing OrElse _changeScrubRows.Count = 0 Then
        ' _changeScrubRows = LoadChangeScrubFromDisk()
        'End If


        Using dlg As New Form()
            dlg.Text = "Edit Change Scrub"
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.FormBorderStyle = FormBorderStyle.Sizable
            dlg.MinimizeBox = False : dlg.MaximizeBox = True
            dlg.Size = New Size(1100, 700)

            Dim btnPanel As New FlowLayoutPanel() With {
            .Dock = DockStyle.Top, .Height = 44, .FlowDirection = FlowDirection.LeftToRight
        }

            Dim btnSave As New Button() With {.Text = "OK", .Width = 100}
            Dim btnCancel As New Button() With {.Text = "Cancel", .Width = 100, .DialogResult = DialogResult.Cancel}
            Dim btnSaveToDisk As New Button() With {.Text = "Save To Disk", .Width = 120}

            btnPanel.Controls.AddRange({btnSave, btnSaveToDisk, btnCancel})

            Dim scrollHost As New Panel() With {.Dock = DockStyle.Fill, .AutoScroll = True}
            Dim tlp As New TableLayoutPanel() With {.Dock = DockStyle.Top, .AutoSize = True}
            scrollHost.Controls.Add(tlp)

            dlg.Controls.Add(scrollHost)
            dlg.Controls.Add(btnPanel)

            ' Render with interactive checkboxes
            RenderChangeScrubToTable(tlp, _changeScrubRows, interactive:=True)

            AddHandler btnSaveToDisk.Click, Sub(sender, e)
                                                SaveChangeScrubToDisk(_changeScrubRows)
                                                MessageBox.Show("Saved.", "Change Scrub", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                            End Sub


            AddHandler btnSave.Click, Sub(sender, e)
                                          _changeScrubSelected = _changeScrubRows.Where(Function(r) r.Selected).ToList()
                                          ' Final refresh after OK:
                                          RenderChangeScrubSelectionToPanel(_changeScrubSelected)
                                          dlg.DialogResult = DialogResult.OK
                                          dlg.Close()
                                      End Sub


            dlg.AcceptButton = btnSave
            dlg.CancelButton = btnCancel

            dlg.ShowDialog(Me)
        End Using
    End Sub


    Private Sub btnFindings_Click(sender As Object, e As EventArgs) Handles btnFindings.Click
        CommitFindingsRow()
    End Sub

    Private Sub FreezeCurrentRow(findingText As String)
        tlpFindings.SuspendLayout()

        ' Locate the row of the current input
        Dim pos = tlpFindings.GetPositionFromControl(currentInputBox)
        Dim r As Integer = pos.Row

        ' Replace TextBox with a compact read-only Label (tight layout)
        Dim lbl As New Label() With {
            .Text = findingText,
            .AutoEllipsis = False,
            .AutoSize = True,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(MARGIN_ALL, MARGIN_ALL, MARGIN_ALL + 2, MARGIN_ALL)
        }

        tlpFindings.Controls.Remove(currentInputBox)
        tlpFindings.Controls.Add(lbl, 0, r)

        ' Stamp current time (short format keeps column narrow)
        Dim curDate As Date = Date.Now
        Dim mst As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("US Mountain Standard Time")
        Dim pst As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time")
        Dim curTimeMST As Date = TimeZoneInfo.ConvertTime(curDate, mst)
        Dim curTimePST As Date = TimeZoneInfo.ConvertTime(curDate, pst)

        currentTsLabel.Text = curTimeMST.ToString("yyyy/MM/dd hh:mm:ss tt") ' or "yyyy-MM-dd HH:mm"

        ' Clear references to the completed row
        currentInputBox = Nothing
        currentTsLabel = Nothing

        tlpFindings.ResumeLayout()
    End Sub



    Private Sub tbStartTime_Click(sender As Object, e As EventArgs) Handles tbStartTime.Click
        ' Build a simple dialog on the fly
        Using dlg As New Form()
            dlg.Text = "Select Date & Time"
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.MinimizeBox = False
            dlg.MaximizeBox = False
            dlg.ShowInTaskbar = False
            dlg.ClientSize = New Size(360, 110)

            Dim dtp As New DateTimePicker() With {
                .Format = DateTimePickerFormat.Custom,
                .CustomFormat = "yyyy/MM/dd hh:mm:ss tt",
                .ShowUpDown = True,
                .Left = 12,
                .Top = 12,
                .Width = dlg.ClientSize.Width - 24,
                .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            }

            ' Initialize from current textbox if parseable
            Dim initial As DateTime = DateTime.Now
            Dim parsed As DateTime
            Dim txt As String = tbStartTime.Text.Trim()
            If DateTime.TryParseExact(txt, "yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None, parsed) Then
                initial = parsed
            ElseIf DateTime.TryParse(txt, parsed) Then
                initial = parsed
            End If
            dtp.Value = initial

            Dim btnOK As New Button() With {.Text = "OK", .DialogResult = DialogResult.OK, .Width = 80, .Height = 28}
            Dim btnCancel As New Button() With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .Width = 80, .Height = 28}

            ' Button positions (right-aligned)
            btnCancel.Left = dlg.ClientSize.Width - btnCancel.Width - 12
            btnOK.Left = btnCancel.Left - btnOK.Width - 8
            btnOK.Top = 50
            btnCancel.Top = 50

            dlg.Controls.Add(dtp)
            dlg.Controls.Add(btnOK)
            dlg.Controls.Add(btnCancel)
            dlg.AcceptButton = btnOK
            dlg.CancelButton = btnCancel

            If dlg.ShowDialog(Me) = DialogResult.OK Then
                tbStartTime.Text = dtp.Value.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
                ValidateAndStartIssueTimer()
            End If
            ValidateAndStartIssueTimer()
        End Using
    End Sub

    ' Optional: also show the dialog when the textbox receives focus via Tab
    Private Sub tbStartTime_Enter(sender As Object, e As EventArgs) Handles tbStartTime.Enter
        tbStartTime_Click(sender, e)
    End Sub



    ' When the user finishes editing tbStartTime (focus leaves), re-validate
    Private Sub tbStartTime_Leave(sender As Object, e As EventArgs) Handles tbStartTime.Leave
        ValidateAndStartIssueTimer()
    End Sub

    ' Central validation method: parses tbStartTime, starts/stops the timer accordingly
    Public Sub ValidateAndStartIssueTimer()
        Dim parsed As DateTime

        ' Try exact format first (matches your picker dialog format)
        Dim txt As String = tbStartTime.Text.Trim()
        Dim ok As Boolean =
            DateTime.TryParseExact(txt,
                                   "yyyy/MM/dd hh:mm:ss tt",
                                   CultureInfo.InvariantCulture,
                                   DateTimeStyles.None,
                                   parsed)

        ' Fallback to general parse if exact fails (optional; remove if you want strictness)
        If Not ok Then
            ok = DateTime.TryParse(txt, parsed)
        End If

        If ok Then
            _startFrom = parsed
            ' Basic sanity: if the time is in the future, display zero elapsed (or you can show negative, but we clamp to zero)
            If _startFrom > DateTime.Now Then
                ' You can choose to show "No Valid Start Time" instead if future is considered invalid in your case:
                ' ShowNoValidStartTime() : Return
                tmrIssueDuration.Start()
                UpdateIssueDurationLabel(TimeSpan.Zero)
            Else
                tmrIssueDuration.Start()
                ' Update immediately so user sees the value without waiting for the first tick
                UpdateIssueDurationLabel(DateTime.Now - _startFrom)
            End If
        Else
            ShowNoValidStartTime()
        End If
    End Sub

    Private Sub tmrIssueDuration_Tick(sender As Object, e As EventArgs) Handles tmrIssueDuration.Tick
        ' Only tick if we have a valid start time; otherwise, the timer should be stopped
        Dim elapsed As TimeSpan = DateTime.Now - _startFrom
        If elapsed < TimeSpan.Zero Then elapsed = TimeSpan.Zero ' guard if start is erroneously in the future
        UpdateIssueDurationLabel(elapsed)
    End Sub

    Private Sub UpdateIssueDurationLabel(elapsed As TimeSpan)
        ' Display as DDd HH:MM:SS if days exist; otherwise HH:MM:SS
        If elapsed.Days > 0 Then
            lblIssueDurationTimer.Text = $"{elapsed.Days}d {elapsed.Hours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}"
        Else
            lblIssueDurationTimer.Text = $"{CInt(elapsed.TotalHours):00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}"
        End If
    End Sub

    Private Sub ShowNoValidStartTime()
        tmrIssueDuration.Stop()
        lblIssueDurationTimer.Text = "No Valid Start Time"
    End Sub




    ' EXPORT: Save to shared drive and open in Excel
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            Dim path = ExportFormToExcel(Me)
            MessageBox.Show($"Exported to:{Environment.NewLine}{path}", "Export Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Open in Excel
            Process.Start(New ProcessStartInfo(path) With {.UseShellExecute = True})
        Catch ex As Exception
            MessageBox.Show("Export failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' OPEN/LOAD: Pick a workbook and load back into the form
    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
            ofd.InitialDirectory = SHARE_ROOT
            If ofd.ShowDialog(Me) = DialogResult.OK Then
                Try
                    LoadFormFromExcel(Me, ofd.FileName)
                    MessageBox.Show("Data loaded from: " & ofd.FileName, "Import Successful",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Load failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub


    Private Sub ResetTable(tlp As TableLayoutPanel)
        tlp.SuspendLayout()
        ' Dispose controls to avoid leaks
        For Each ctrl As Control In tlp.Controls.OfType(Of Control).ToList()
            ctrl.Dispose()
        Next
        tlp.Controls.Clear()
        tlp.RowStyles.Clear()
        tlp.RowCount = 0
        tlp.ResumeLayout()
    End Sub

    Private Sub ResetToInitialState()

        Try : Timer1.Enabled = False : Catch : End Try
        Try : tmrIssueDuration.Stop() : Catch : End Try
        Try : sw.Reset() : Catch : End Try
        Try : tmrActionItemSlaCheck.Stop() : Catch : End Try

        ' 2) Clear primary fields
        tbINC.Clear()
        tbDesc.Clear()
        rtbBusinessImpact.Clear()
        tbCommander.Clear()
        tbCommsLead.Clear()
        tbLogisticsLead.Clear()
        tbTechLead.Clear()
        tbStartTime.Clear()

        ' 3) Reset labels & toggles
        lblIssueDurationTimer.Text = "No Valid Start Time"
        lblCCEngagementDurationTimer.Text = "00:00:00"


        ' --- Change Scrub reset (memory) ---
        If _changeScrubRows IsNot Nothing Then _changeScrubRows.Clear()
        If _changeScrubSelected IsNot Nothing Then _changeScrubSelected.Clear()


        ' --- Change Scrub optional disk cleanup ---
        Try
            If File.Exists(CHANGE_SCRUB_FILE) Then
                File.Delete(CHANGE_SCRUB_FILE)
                ' Optionally delete the parent folder if you created a dedicated one
                Dim parentDir = Path.GetDirectoryName(CHANGE_SCRUB_FILE)
                If Directory.Exists(parentDir) AndAlso Directory.GetFiles(parentDir).Length = 0 AndAlso Directory.GetDirectories(parentDir).Length = 0 Then
                    Directory.Delete(parentDir, recursive:=False)
                End If
            End If
        Catch
            ' Ignore any IO errors on cleanup
        End Try



        showingImage1 = True
        showingImage2 = True

        pbPrio.Image = My.Resources.icon_P2
        btnPrio.Text = "Raise to P1"
        lblPrio.Text = "Priority"

        picboxMIState.Image = My.Resources.Non_MI
        btnPromoted.Text = "Promoted"

        ' 4) Rebuild dynamic sections in a consistent way
        InitializeAllSections()


        ApplyLabelStyles(10, False)      ' or (recommended) ApplyLabelStyles(10, False)
        StyleHeaderLabels()


        ' 5) Reset scrolls (optional / cosmetic)
        pnlFindings.AutoScrollPosition = New Point(0, 0)
        pnlActionItemsB.AutoScrollPosition = New Point(0, 0)
        pnlTeamEngaged.AutoScrollPosition = New Point(0, 0)

        ' 6) Re-validate timers/state like on load
        UpdateElapsedLabel(TimeSpan.Zero)
        ValidateAndStartIssueTimer()

        ' 7) Restart UI tick + stopwatch
        Timer1.Interval = 100
        Timer1.Enabled = True
        sw.Start()


        Try
            tmrActionItemSlaCheck.Start()
        Catch
        End Try


    End Sub


    Private Sub InitializeAllSections()
        ' Findings
        ResetTable(tlpFindings)
        InitFindingsTable()
        AddInputRow()  ' wires Enter -> btnFindings

        ' Action Items B
        ResetTable(tlpActionItemsB)
        InitActionItemsTable_B()
        AddInputRow_ActionItems_B() ' wires Enter -> btnAddActionItem

        ' Team Engaged
        ResetTable(tlpTeamEngaged)
        te2_IsInitialized = False   ' force hard re-init
        EnsureInitialized_TE2()

        ' Focus the first new input so Enter works immediately
        If currentInputBox IsNot Nothing Then
            pnlFindings.ScrollControlIntoView(currentInputBox)
            currentInputBox.Focus()
        End If


        'Change Scrub Section
        EnsureChangeScrubControlsCreated()   ' section 1A – skip if using Designer

        InitChangeScrubSelectionTable()
        If _changeScrubSelected IsNot Nothing AndAlso _changeScrubSelected.Count > 0 Then
            RenderChangeScrubSelectionToPanel(_changeScrubSelected)
        End If



    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Optional: confirm with the user
        ' If MessageBox.Show("Clear all data and reset the form?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Return

        ResetToInitialState()
    End Sub

    Private Sub btnChangeScrubAdd_Click(sender As Object, e As EventArgs) Handles btnChangeScrubAdd.Click
        ShowChangeScrubPasteDialog()
    End Sub

    Private Sub btnChangeScrubEdit_Click(sender As Object, e As EventArgs) Handles btnChangeScrubEdit.Click
        ShowChangeScrubEditDialog()
    End Sub
End Class
