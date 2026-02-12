Imports WF = System.Windows.Forms
Imports System
Imports System.Diagnostics
Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Globalization



Public Class Form1


    ' === Globals ===

    'Timers
    'Private curDate As Date = Date.Now
    'Private mst As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("US Mountain Standard Time")
    'Private pst As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time")
    'Private mnl As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila")
    'Private curTimeMST As Date = TimeZoneInfo.ConvertTime(curDate, mst)
    'Private curTimePST As Date = TimeZoneInfo.ConvertTime(curDate, pst)
    'Private curTimeMNL As Date = TimeZoneInfo.ConvertTime(curDate, mnl)

    Private sw As New Stopwatch()

    'Image Related
    Private _noteIndex As Integer = 0
    Private showingImage1 As Boolean = True
    Private showingImage2 As Boolean = True


    ' Keep the parsed start time here when valid
    Private _startFrom As DateTime


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        'Dim nowUtc As Date = Date.UtcNow
        'Dim mstNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, mst)
        'Dim pstNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, pst)
        'Dim mnlNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, mnl)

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
        Else
            pbPrio.Image = My.Resources.icon_P2
            btnPrio.Text = "Raise to P1"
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


    Private Sub InitFindingsTable()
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

    Private Sub AddInputRow()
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
    Private Sub InitActionItemsTable_B()
        tlpActionItemsB.SuspendLayout()

        tlpActionItemsB.GrowStyle = TableLayoutPanelGrowStyle.AddRows
        tlpActionItemsB.AutoSize = True
        tlpActionItemsB.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tlpActionItemsB.Dock = DockStyle.Top
        tlpActionItemsB.Padding = New Padding(0)
        tlpActionItemsB.Margin = New Padding(0)
        tlpActionItemsB.CellBorderStyle = TableLayoutPanelCellBorderStyle.None

        ' 5 percent-based columns: 20% | 50% | 10% | 10% | 10%
        tlpActionItemsB.ColumnCount = 5
        tlpActionItemsB.ColumnStyles.Clear()
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F)) ' Team
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F)) ' Action Plan
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10.0F)) ' Time Started
        tlpActionItemsB.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10.0F)) ' ETA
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
    Private Sub AddInputRow_ActionItems_B()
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
    Private Sub InitTeamEngagedTable_TE2()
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
    Private Sub AddInputRow_TeamEngaged_TE2()
        tlpTeamEngaged.SuspendLayout()

        Dim r As Integer = tlpTeamEngaged.RowCount
        tlpTeamEngaged.RowCount += 1
        tlpTeamEngaged.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        te2_TeamTB = CreateCellTextBox_TE2()
        te2_TimeTB = CreateCellTextBox_TE2()

        ' Optional: let Enter in Time Engaged submit
        AddHandler te2_TeamTB.KeyDown, AddressOf TE2_SubmitOnEnter
        AddHandler te2_TimeTB.KeyDown, AddressOf TE2_SubmitOnEnter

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
    Private Sub ValidateAndStartIssueTimer()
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
















End Class
