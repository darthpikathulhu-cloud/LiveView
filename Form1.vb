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
Imports Excel = Microsoft.Office.Interop.Excel
Imports WF = System.Windows.Forms




Module ExportImport

    ' ======== CONFIG: set your shared path here ========
    'Public Const SHARE_ROOT As String = "C:\Users\rroda03\Safeway, Inc\Safeway, Inc - LiveView Repository"
    Public ReadOnly Property SHARE_ROOT As String =
    Path.Combine("C:\Users", Environment.UserName, "Safeway, Inc", "Safeway, Inc - LiveView Repository")

    ' Save everything to one XLSX (3 sheets) and return the full path


    ' Old version hates spaces :D

    'Private Function ToSafeFileSegment(input As String, Optional maxLen As Integer = 40) As String
    '    If String.IsNullOrWhiteSpace(input) Then Return String.Empty

    '    ' Remove or replace invalid filename characters
    '    Dim invalid = IO.Path.GetInvalidFileNameChars()
    '    Dim cleaned = New String(input.
    '                         Select(Function(ch) If(invalid.Contains(ch), "_"c, ch)).
    '                         ToArray())

    '    ' Collapse whitespace
    '    cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, "\s+", " ").Trim()

    '    ' Optional: replace spaces with underscores to keep things tidy
    '    cleaned = cleaned.Replace(" "c, "_"c)

    '    ' Truncate to avoid overly long names
    '    If cleaned.Length > maxLen Then
    '        cleaned = cleaned.Substring(0, maxLen)
    '    End If

    '    Return cleaned
    'End Function



    ' -- version includes spaces, above converts them to underscore '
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
        Dim filePath As String = IO.Path.Combine(SHARE_ROOT, fileName)


        'Dim filePath As String = Path.Combine(SHARE_ROOT, $"INC_{stamp}.xlsx")




        Dim xlApp As Excel.Application = Nothing
        Dim wb As Excel.Workbook = Nothing
        Dim wsSummary As Excel.Worksheet = Nothing
        Dim wsFindings As Excel.Worksheet = Nothing
        Dim wsActions As Excel.Worksheet = Nothing
        Dim wsTeams As Excel.Worksheet = Nothing

        Try
            ' Collect data from the form
            Dim summary As List(Of (String, String)) = CollectSummary(f)
            Dim findings As List(Of String()) = CollectFindings(f)
            Dim actions As List(Of String()) = CollectActionItemsB(f)
            Dim teams As List(Of String()) = CollectTeamEngaged(f)

            ' Create workbook
            xlApp = New Excel.Application()
            wb = xlApp.Workbooks.Add()

            ' Keep only 1 default sheet then add ours
            For i = wb.Worksheets.Count To 2 Step -1
                CType(wb.Worksheets(i), Excel.Worksheet).Delete()
            Next

            wsSummary = CType(wb.Worksheets(1), Excel.Worksheet)
            wsSummary.Name = "Summary"
            wsFindings = CType(wb.Worksheets.Add(After:=wsSummary), Excel.Worksheet)
            wsFindings.Name = "Findings"
            wsActions = CType(wb.Worksheets.Add(After:=wsFindings), Excel.Worksheet)
            wsActions.Name = "Action Items"
            wsTeams = CType(wb.Worksheets.Add(After:=wsActions), Excel.Worksheet)
            wsTeams.Name = "Teams Engaged"

            ' Write Summary (Key/Value)
            wsSummary.Cells(1, 1).Value = "Key"
            wsSummary.Cells(1, 2).Value = "Value"
            For r = 0 To summary.Count - 1
                wsSummary.Cells(r + 2, 1).Value = summary(r).Item1
                wsSummary.Cells(r + 2, 2).Value = summary(r).Item2
            Next
            CType(wsSummary.Columns("A:B"), Excel.Range).AutoFit()

            ' Write Findings
            WriteWithHeader(wsFindings,
                            {"Finding/Notes", "Time Stamp (MST)"},
                            findings)

            ' Write Action Items (B)
            WriteWithHeader(wsActions,
                            {"Team", "Action Plan", "Time Started", "ETA", "Status/Reason"},
                            actions)

            ' Write Team Engaged
            WriteWithHeader(wsTeams,
                            {"Team", "Time Engaged"},
                            teams)

            ' Save
            wb.SaveAs(filePath)
            wb.Close(SaveChanges:=False)
            xlApp.Quit()

            Dim screenshotPath As String = SaveFormScreenshotNextToSpreadsheet(f, filePath)

            Return filePath

        Catch ex As Exception
            ' Optional: CSV fallback if Excel is not installed or COM fails
            Dim csvFolder = Path.Combine(SHARE_ROOT, "CSV_Fallback_" & DateTime.Now.ToString("yyyyMMdd"))
            Directory.CreateDirectory(csvFolder)
            File.WriteAllLines(Path.Combine(csvFolder, "Summary.csv"), ToCsvLines(CollectSummary(f)))
            File.WriteAllLines(Path.Combine(csvFolder, "Findings.csv"), ToCsvLines(CollectFindings(f)))
            File.WriteAllLines(Path.Combine(csvFolder, "ActionItemsB.csv"), ToCsvLines(CollectActionItemsB(f)))
            File.WriteAllLines(Path.Combine(csvFolder, "TeamEngaged.csv"), ToCsvLines(CollectTeamEngaged(f)))
            Throw New ApplicationException("Excel export failed; CSV fallback saved to: " & csvFolder, ex)
        Finally
            ' Release COM objects to avoid orphaned EXCEL.EXE
            ReleaseCom(wsSummary) : ReleaseCom(wsFindings) : ReleaseCom(wsActions) : ReleaseCom(wsTeams)
            ReleaseCom(wb) : ReleaseCom(xlApp)
        End Try



    End Function

    ' Load data from a workbook previously exported by ExportFormToExcel
    Public Sub LoadFormFromExcel(f As Form1, filePath As String)
        Dim xlApp As Excel.Application = Nothing
        Dim wb As Excel.Workbook = Nothing

        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException("File not found.", filePath)
        End If

        Try
            xlApp = New Excel.Application()
            wb = xlApp.Workbooks.Open(filePath, [ReadOnly]:=True)

            ' 1) Summary
            Dim wsSummary = CType(wb.Worksheets("Summary"), Excel.Worksheet)
            Dim kv = ReadSheet(wsSummary)
            ApplySummaryToForm(f, kv)

            ' 2) Findings
            Dim wsFindings = CType(wb.Worksheets("Findings"), Excel.Worksheet)
            Dim findings = ReadSheet(wsFindings, hasHeader:=True) ' returns List(Of String())
            ApplyFindingsToForm(f, findings)

            ' 3) Action Items B
            Dim wsActions = CType(wb.Worksheets("Action Items"), Excel.Worksheet)
            Dim actions = ReadSheet(wsActions, hasHeader:=True)
            ApplyActionItemsBToForm(f, actions)

            ' 4) Team Engaged
            Dim wsTeams = CType(wb.Worksheets("Teams Engaged"), Excel.Worksheet)
            Dim teams = ReadSheet(wsTeams, hasHeader:=True)
            ApplyTeamEngagedToForm(f, teams)

        Finally
            If wb IsNot Nothing Then wb.Close(SaveChanges:=False)
            If xlApp IsNot Nothing Then xlApp.Quit()
            ReleaseCom(wb) : ReleaseCom(xlApp)
        End Try
    End Sub

    ' ========= INTERNAL HELPERS =========

    Private Sub WriteWithHeader(ws As Excel.Worksheet, headers() As String, rows As List(Of String()))
        ' Header
        For c = 0 To headers.Length - 1
            ws.Cells(1, c + 1).Value = headers(c)
        Next

        ' Data
        For r = 0 To rows.Count - 1
            Dim row = rows(r)
            For c = 0 To row.Length - 1
                ws.Cells(r + 2, c + 1).Value = row(c)
            Next
        Next

        ' Format
        Dim used As Excel.Range = ws.UsedRange
        used.Columns.AutoFit()
        ReleaseCom(used)
    End Sub

    Private Function ReadSheet(ws As Excel.Worksheet, Optional hasHeader As Boolean = False) As List(Of String())
        Dim list As New List(Of String())()
        Dim used As Excel.Range = ws.UsedRange
        Dim rows As Integer = used.Rows.Count
        Dim cols As Integer = used.Columns.Count

        Dim startRow As Integer = If(hasHeader, 2, 1)
        For r = startRow To rows
            Dim row(cols - 1) As String
            Dim hasAny As Boolean = False
            For c = 1 To cols
                Dim v = TryCast(CType(used.Cells(r, c), Excel.Range).Value2, Object)
                Dim s As String = If(v Is Nothing, "", v.ToString())
                row(c - 1) = s
                If s.Length > 0 Then hasAny = True
            Next
            If hasAny Then list.Add(row)
        Next

        ReleaseCom(used)
        Return list
    End Function

    Private Function CollectSummary(f As Form1) As List(Of (String, String))
        Dim s As New List(Of (String, String))()
        ' Add whatever high-level fields you want to persist
        s.Add(("Exported At", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")))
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


        ' Parse and convert datetime to correct format

        If f.tbStartTime.Text IsNot "" Then
            f.tbStartTime.Text = map("Start Time")
            Dim raw As String = f.tbStartTime.Text.Trim()
            Dim serial As Double = Double.Parse(raw, System.Globalization.CultureInfo.InvariantCulture)

            Dim dt As DateTime = DateTime.FromOADate(serial)

            f.tbStartTime.Text = dt.ToString("yyyy/MM/dd hh:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture)

        Else
            f.tbStartTime.Text = Date.Now.AddHours(-1).ToString("yyyy/MM/dd hh:mm:ss tt")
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
                f.picboxMIState.Image = My.Resources.Proposed_to_MI
                f.btnPromoted.Text = "Demoted"
            ElseIf map("MI State") = "Non-MI" Then
                f.picboxMIState.Image = My.Resources.Non_MI
                f.btnPromoted.Text = "Promoted"
            End If

        End If

        If map.ContainsKey("CC Engagement Time") Then f.lblCCEngagementDurationTimer.Text = map("CC Engagement Time")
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
            'Dim ts As String = If(row.Length > 1, row(1), "")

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

            Dim cells(4) As TextBox
            For c = 0 To 4



                Dim raw As String = If(c < row.Length, row(c), String.Empty)

                ' Normalize only for columns 3 & 4 (0-based: 2 and 3)
                Dim display As String =
                If(c = 2 OrElse c = 3, NormalizeTs(raw), raw)



                Dim tb As New TextBox() With {
                    .AutoSize = False,
                    .Multiline = False,
                    .Height = 26,
                    .Dock = DockStyle.Fill,
                    .BorderStyle = BorderStyle.None,
                    .Margin = New Padding(2),
                    .ReadOnly = True,
                    .Text = display
                }
                cells(c) = tb
                f.tlpActionItemsB.Controls.Add(tb, c, r)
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
                .ReadOnly = True, .Text = If(row.Length > 0, row(0), "")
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

    Private Sub ReleaseCom(obj As Object)
        Try
            If obj IsNot Nothing Then Marshal.FinalReleaseComObject(obj)
        Catch
        Finally
            obj = Nothing
        End Try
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


    'Private Function NormalizeTs(raw As String) As String
    '    If String.IsNullOrWhiteSpace(raw) Then Return String.Empty

    '    Dim s As String = raw.Trim()
    '    Dim dt As DateTime

    '    ' 1) Try Excel serial (OADate) first
    '    Dim serial As Double
    '    If Double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, serial) Then
    '        Try
    '            dt = DateTime.FromOADate(serial)
    '            Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
    '        Catch
    '            ' If FromOADate throws, fall through to string parsing
    '        End Try
    '    End If

    '    ' 2) Try explicit formats you expect to see
    '    Dim formats As String() = {
    '    "yyyy/MM/dd HH:mm:ss",
    '    "yyyy/MM/dd hh:mm:ss tt",
    '    "yyyy-MM-dd HH:mm:ss",
    '    "yyyy-MM-dd hh:mm:ss tt",
    '    "M/d/yyyy h:mm tt",
    '    "M/d/yyyy H:mm",
    '    "MM/dd/yyyy hh:mm:ss tt",
    '    "MM/dd/yyyy HH:mm:ss",
    '    "MM/dd/yyyy",
    '    "yyyy-MM-dd",
    '    "yyyy/MM/dd",
    '    "h:mm tt",
    '    "H:mm"
    '}

    '    If DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture,
    '                          DateTimeStyles.AllowWhiteSpaces Or DateTimeStyles.AssumeLocal, dt) Then
    '        Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
    '    End If

    '    ' 3) Last resort: general TryParse with current culture (if you want this)
    '    If DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, dt) Then
    '        Return dt.ToString("yyyy/MM/dd hh:mm:ss tt", CultureInfo.InvariantCulture)
    '    End If

    '    ' 4) Could not parse
    '    Return String.Empty
    'End Function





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







Public Class Form1

    ' === Globals === '

    Private sw As New Stopwatch()

    'Image Related
    Private _noteIndex As Integer = 0
    Private showingImage1 As Boolean = True
    Private showingImage2 As Boolean = True
    Public prio As String = ""


    ' Keep the parsed start time here when valid
    Private _startFrom As DateTime


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        'Dim nowUtc As Date = Date.UtcNow
        'Dim mstNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, mst)
        'Dim pstNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, pst)
        'Dim mnlNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, mnl)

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






    Private Sub btnPromoted_Click(sender As Object, e As EventArgs) Handles btnPromoted.Click
        If showingImage1 Then
            picboxMIState.Image = My.Resources.Proposed_to_MI
            btnPromoted.Text = "Demoted"
        Else
            picboxMIState.Image = My.Resources.Non_MI
            btnPromoted.Text = "Promoted"
        End If
        showingImage1 = Not showingImage1
    End Sub

    Private Sub btnPrio_Click(sender As Object, e As EventArgs) Handles btnPrio.Click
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

    End Sub

    ' == Findings Section == '

    ' Track the live input row controls
    Private currentInputBox As TextBox
    Private currentTsLabel As Label

    ' ====== Recommended constants you can tweak ======
    'Private Const TIMESTAMP_COL_WIDTH As Single = 140.0F  ' Narrow timestamp column
    Private Const INPUT_HEIGHT As Integer = 26            ' Compact single-line TextBox height
    Private Const MARGIN_ALL As Integer = 2               ' Tight margins
    ' ==================================================









    Private Sub YourForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitFindingsTable()
        AddInputRow() ' Initial empty row

        InitActionItemsTable_B()
        AddInputRow_ActionItems_B()

        EnsureInitialized_TE2()

        ValidateAndStartIssueTimer()

        UpdateElapsedLabel(TimeSpan.Zero)

        Timer1.Interval = 100 ' refresh rate (ms)
        Timer1.Enabled = True

        sw.Start()

    End Sub


    Private Sub tmrUi_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        UpdateElapsedLabel(sw.Elapsed)
    End Sub

    Private Sub UpdateElapsedLabel(ts As TimeSpan)
        ' Format: HH:MM:SS — shows hours even when 0 (e.g., 00:00:03)
        lblCCEngagementDurationTimer.Text = $"{CInt(ts.TotalHours):00}:{ts.Minutes:00}:{ts.Seconds:00}"
    End Sub


    Public Sub InitFindingsTable()
        tlpFindings.SuspendLayout()

        ' Tight overall layout
        tlpFindings.GrowStyle = TableLayoutPanelGrowStyle.AddRows
        tlpFindings.AutoSize = True
        tlpFindings.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpFindings.Dock = DockStyle.Top
        tlpFindings.Padding = New Padding(0)          ' minimal padding
        tlpFindings.Margin = New Padding(0)
        tlpFindings.CellBorderStyle = TableLayoutPanelCellBorderStyle.None

        ' Columns: text (percent) + timestamp (absolute)
        tlpFindings.ColumnCount = 2
        tlpFindings.ColumnStyles.Clear()
        tlpFindings.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70.0F))             ' text
        tlpFindings.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0F)) ' timestamp

        tlpFindings.RowCount = 0
        tlpFindings.RowStyles.Clear()

        ' Optional: header row
        AddHeaderRow()

        tlpFindings.ResumeLayout()
    End Sub

    Private Sub AddHeaderRow()
        Dim hdrFinding As New Label() With {
            .Text = "Findings/Notes",
            .AutoSize = True,
            .Margin = New Padding(MARGIN_ALL, 0, MARGIN_ALL, MARGIN_ALL)
        }

        Dim hdrTime As New Label() With {
            .Text = "Time Stamp (MST)",
            .AutoSize = True,
            .Margin = New Padding(MARGIN_ALL, 0, MARGIN_ALL, MARGIN_ALL)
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

        ' Column 2: timestamp placeholder
        Dim ts As New Label() With {
            .Text = "—",
            .AutoSize = True,
            .TextAlign = ContentAlignment.MiddleRight,
            .Margin = New Padding(0, MARGIN_ALL + 2, MARGIN_ALL, MARGIN_ALL)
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
            btnFindings.PerformClick()
        End If
    End Sub



    ' == Action Items Section == '"


    Private Const AI_B_MARGIN As Integer = 2
    Private Const AI_B_INPUT_HEIGHT As Integer = 26

    ' ====== live input row (distinct names) ======
    Private aiB_Team As TextBox
    Private aiB_ActionPlan As TextBox
    Private aiB_TimeStarted As TextBox
    Private aiB_ETA As TextBox
    Private aiB_StatusReason As TextBox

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
                .Margin = New Padding(AI_B_MARGIN, 0, AI_B_MARGIN, AI_B_MARGIN)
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
        aiB_StatusReason = CreateCellTextBox_B()

        ' (Optional) Pre-fill Time Started with current local time in a readable format
        ' aiB_TimeStarted.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm tt")

        ' Let Enter in Action Plan submit the row (optional)
        AddHandler aiB_Team.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_ActionPlan.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_TimeStarted.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_ETA.KeyDown, AddressOf AI_B_SubmitOnEnter
        AddHandler aiB_StatusReason.KeyDown, AddressOf AI_B_SubmitOnEnter


        ' Add these after creating aiB_TimeStarted and aiB_ETA
        AddHandler aiB_TimeStarted.DoubleClick, Sub(s, e) ShowDateTimeDialogFor(aiB_TimeStarted)
        AddHandler aiB_ETA.DoubleClick, Sub(s, e) ShowDateTimeDialogFor(aiB_ETA)
        'AddHandler aiB_TimeStarted.Enter, Sub(s, e) ShowDateTimeDialogFor(aiB_TimeStarted)
        'AddHandler aiB_ETA.Enter, Sub(s, e) ShowDateTimeDialogFor(aiB_ETA)

        ' Optional: F4 opens the picker (like many date editors)
        AddHandler aiB_TimeStarted.KeyDown, Sub(s, e)
                                                If e.KeyCode = Keys.F4 Then
                                                    e.SuppressKeyPress = True
                                                    ShowDateTimeDialogFor(aiB_TimeStarted)
                                                End If
                                            End Sub

        AddHandler aiB_ETA.KeyDown, Sub(s, e)
                                        If e.KeyCode = Keys.F4 Then
                                            e.SuppressKeyPress = True
                                            ShowDateTimeDialogFor(aiB_ETA)
                                        End If
                                    End Sub

        ' Optional: clicking the textbox also opens the picker
        ' (Comment these if you prefer single‑click to place caret)
        'AddHandler aiB_TimeStarted.Click, Sub(s, e) ShowDateTimeDialogFor(aiB_TimeStarted)
        'AddHandler aiB_ETA.Click, Sub(s, e) ShowDateTimeDialogFor(aiB_ETA)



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

    ' Optional: Press Enter in Action Plan to submit (Shift+Enter would be newline if Multiline=True)
    Private Sub AI_B_SubmitOnEnter(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter AndAlso Not e.Shift Then
            e.SuppressKeyPress = True
            btnAddActionItem.PerformClick()
        End If
    End Sub

    ' -------------------------------------------------
    ' Button click: VALIDATE, freeze current row, add new row
    ' -------------------------------------------------
#Disable Warning IDE1006 ' Naming Styles
    Private Sub btnAddActionItem_Click(sender As Object, e As EventArgs) Handles btnAddActionItem.Click
#Enable Warning IDE1006 ' Naming Styles
        ' Validate all fields are non-empty
        If Not ValidateRow_B(aiB_Team, "Team") Then Exit Sub
        If Not ValidateRow_B(aiB_ActionPlan, "Action Plan") Then Exit Sub
        If Not ValidateRow_B(aiB_TimeStarted, "Time Started") Then Exit Sub
        If Not ValidateRow_B(aiB_ETA, "ETA") Then Exit Sub
        If Not ValidateRow_B(aiB_StatusReason, "Status/Reason") Then Exit Sub

        FreezeCurrentRow_ActionItems_B()
        AddInputRow_ActionItems_B()
    End Sub

    Private Function ValidateRow_B(tb As TextBox, fieldName As String) As Boolean
        If tb Is Nothing Then Return False
        If String.IsNullOrWhiteSpace(tb.Text) Then
            MessageBox.Show($"Please enter a value for '{fieldName}'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            tb.Focus()
            Return False
        End If

        ' Optional: lightweight date/time validation for Time Started and ETA
        'If fieldName = "Time Started" OrElse fieldName = "ETA" Then
        'Dim parsed As DateTime
        'If Not DateTime.TryParse(tb.Text, parsed) Then
        'MessageBox.Show($"'{fieldName}' must be a valid date/time (e.g., 2026/02/12 03:45 PM).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'tb.Focus()
        'tb.SelectAll()
        'Return False
        'End If
        'End If

        Return True
    End Function

    ' -------------------------------------------------
    ' Freeze the current live row by making TextBoxes read-only
    ' -------------------------------------------------
    Private Sub FreezeCurrentRow_ActionItems_B()
        If aiB_Team Is Nothing Then Return

        tlpActionItemsB.SuspendLayout()

        MakeReadOnly_B(aiB_Team)
        MakeReadOnly_B(aiB_ActionPlan)
        MakeReadOnly_B(aiB_TimeStarted)
        MakeReadOnly_B(aiB_ETA)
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

    ' =========================
    ' A) Initialize on load
    ' =========================
    'Private Sub YourForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    ' This ensures headers + the FIRST input row are created immediately.

    'End Sub

    ' =========================
    ' (Alternative) B) Initialize in constructor:
    ' Public Sub New()
    '     InitializeComponent()
    '     EnsureInitialized_TE2()
    ' End Sub
    ' =========================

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
            .Margin = New Padding(TE2_MARGIN, 0, TE2_MARGIN, TE2_MARGIN)
        }
        Dim hdrTime As New Label() With {
            .Text = "Time Engaged",
            .AutoSize = True,
            .Font = New Font(Me.Font, FontStyle.Bold),
            .Margin = New Padding(TE2_MARGIN, 0, TE2_MARGIN, TE2_MARGIN)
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

    ' Optional: Press Enter in Time Engaged to submit (Shift+Enter would be newline if Multiline=True)
    Private Sub TE2_SubmitOnEnter(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter AndAlso Not e.Shift Then
            e.SuppressKeyPress = True
            btnTeamEngaged.PerformClick()
        End If
    End Sub

    ' -------------------------------------------------
    ' Button click: VALIDATE, freeze current row, add new row
    ' -------------------------------------------------
    Private Sub btnTeamEngaged_Click(sender As Object, e As EventArgs) Handles btnTeamEngaged.Click
        ' Make sure table is initialized even if user clicks immediately
        EnsureInitialized_TE2()

        ' Validate both fields are non-empty
        If Not ValidateNotEmpty_TE2(te2_TeamTB, "Team") Then Exit Sub
        If Not ValidateNotEmpty_TE2(te2_TimeTB, "Time Engaged") Then Exit Sub

        FreezeCurrentRow_TeamEngaged_TE2()
        AddInputRow_TeamEngaged_TE2()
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




    Private Sub btnFindings_Click(sender As Object, e As EventArgs) Handles btnFindings.Click
        If currentInputBox Is Nothing Then Return

        Dim text As String = currentInputBox.Text.Trim()
        If text.Length = 0 Then
            currentInputBox.Focus()
            Return
        End If

        FreezeCurrentRow(text)
        AddInputRow()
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
        Dim mnl As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila")
        Dim curTimeMST As Date = TimeZoneInfo.ConvertTime(curDate, mst)
        Dim curTimePST As Date = TimeZoneInfo.ConvertTime(curDate, pst)
        Dim curTimeMNL As Date = TimeZoneInfo.ConvertTime(curDate, mnl)

        currentTsLabel.Text = curTimeMST.ToString("yyyy/MM/dd HH:mm:ss tt") ' or "yyyy-MM-dd HH:mm"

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

    ' (Optional) If you want to validate on every text change, uncomment:
    'Private Sub tbStartTime_TextChanged(sender As Object, e As EventArgs) Handles tbStartTime.TextChanged
    '    ValidateAndStartIssueTimer()
    'End Sub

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
        ' 1) Stop timers and reset stopwatch
        Try
            Timer1.Enabled = False
            tmrIssueDuration.Stop()
        Catch
        End Try
        Try
            sw.Reset()
        Catch
        End Try

        ' 2) Clear primary text fields
        tbINC.Clear()
        tbDesc.Clear()
        rtbBusinessImpact.Clear()
        tbCommander.Clear()
        tbCommsLead.Clear()
        tbLogisticsLead.Clear()
        tbTechLead.Clear()
        tbStartTime.Clear()

        ' Reset duration labels
        lblIssueDurationTimer.Text = "No Valid Start Time"
        lblCCEngagementDurationTimer.Text = "00:00:00"

        ' 3) Reset toggle visuals back to initial intent
        ' Adjust these to whatever your "initial execution" looked like in the designer.
        showingImage1 = True
        showingImage2 = True

        ' Priority defaults
        pbPrio.Image = My.Resources.icon_P2
        btnPrio.Text = "Raise to P1"
        lblPrio.Text = "Priority"

        ' MI state defaults
        picboxMIState.Image = My.Resources.Non_MI
        btnPromoted.Text = "Promoted"

        ' 4) Clear dynamic tables and re-initialize like first load

        ' --- Findings ---
        ResetTable(tlpFindings)
        InitFindingsTable()   ' adds header
        AddInputRow()         ' adds the first editable row
        currentInputBox = Nothing
        currentTsLabel = Nothing

        ' --- Action Items B ---
        ResetTable(tlpActionItemsB)
        InitActionItemsTable_B()    ' adds header
        AddInputRow_ActionItems_B() ' adds the first editable row
        aiB_Team = Nothing
        aiB_ActionPlan = Nothing
        aiB_TimeStarted = Nothing
        aiB_ETA = Nothing
        aiB_StatusReason = Nothing

        ' --- Team Engaged (TE2) ---
        ResetTable(tlpTeamEngaged)
        ' EnsureInitialized_TE2() guards against double init, but we want a hard re-init
        te2_IsInitialized = False
        InitTeamEngagedTable_TE2()  ' adds header
        AddInputRow_TeamEngaged_TE2()
        te2_TeamTB = Nothing
        te2_TimeTB = Nothing

        ' 5) Reset scroll position (optional)
        pnlFindings.AutoScrollPosition = New Point(0, 0)
        pnlActionItemsB.AutoScrollPosition = New Point(0, 0)
        pnlTeamEngaged.AutoScrollPosition = New Point(0, 0)

        ' 6) Re-validate timers/state like on load
        UpdateElapsedLabel(TimeSpan.Zero)
        ValidateAndStartIssueTimer() ' will show "No Valid Start Time" until tbStartTime is set

        ' 7) Restart UI tick + stopwatch if you want the running clock again
        Timer1.Interval = 100
        Timer1.Enabled = True

        sw.Start()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Optional: confirm with the user
        ' If MessageBox.Show("Clear all data and reset the form?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Return

        ResetToInitialState()
    End Sub














End Class
