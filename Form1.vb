Imports WF = System.Windows.Forms
Imports System
Imports System.Diagnostics
Imports System.Windows.Forms
Imports System.ComponentModel


Public Class Form1


    ' === Globals ===

    'Timers
    Private curDate As Date = Date.Now
    Private mst As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("US Mountain Standard Time")
    Private pst As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time")
    Private mnl As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila")
    Private curTimeMST As Date = TimeZoneInfo.ConvertTime(curDate, mst)
    Private curTimePST As Date = TimeZoneInfo.ConvertTime(curDate, pst)
    Private curTimeMNL As Date = TimeZoneInfo.ConvertTime(curDate, mnl)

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

        Dim nowUtc As Date = Date.UtcNow
        Dim mstNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, mst)
        Dim pstNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, pst)
        Dim mnlNow As Date = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, mnl)

    End Sub


End Class
