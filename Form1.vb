Imports WF = System.Windows.Forms
Imports System
Imports System.Diagnostics
Imports System.Windows.Forms
Imports System.ComponentModel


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

    'Image Related
    Private _noteIndex As Integer = 0
    Private showingImage1 As Boolean = True
    Private showingImage2 As Boolean = True

    'Date Picker for Start Time
    Private WithEvents dtPicker As New WF.DateTimePicker() With {
        .Visible = False,
        .Format = WF.DateTimePickerFormat.Custom,
        .CustomFormat = "yyyy-MM-dd HH:mm"
    }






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





    ' Track the live input row controls
    Private currentInputBox As TextBox
    Private currentTsLabel As Label

    ' ====== Recommended constants you can tweak ======
    Private Const TIMESTAMP_COL_WIDTH As Single = 140.0F  ' Narrow timestamp column
    Private Const INPUT_HEIGHT As Integer = 26            ' Compact single-line TextBox height
    Private Const MARGIN_ALL As Integer = 2               ' Tight margins
    ' ==================================================

    Private Sub YourForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitFindingsTable()
        AddInputRow() ' Initial empty row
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
        tlpFindings.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, TIMESTAMP_COL_WIDTH)) ' timestamp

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

















End Class
