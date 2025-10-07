Imports System.Windows.Forms
Imports System.Net

Public Class frmDownload
    Public WithEvents download As New WebClient
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        download = New WebClient
        download.DownloadFileAsync(New Uri("http://plovdivcamera.hit.bg/Setup.exe"), ("C:\PlovdivCamSetup.exe"))
        Button1.Enabled = False
    End Sub

    Private Sub download_DownloadProgressChanged(ByVal sender As Object, ByVal e As System.Net.DownloadProgressChangedEventArgs) Handles download.DownloadProgressChanged
        TextBox1.Text = Val(e.BytesReceived) / Val(1000000)
        TextBox2.Text = Val(e.TotalBytesToReceive) / Val(1000000)
        ProgressBar1.Value = e.ProgressPercentage
        Label2.Text = Microsoft.VisualBasic.Left(TextBox1.Text, 22 - 18) & " MB" & "/" & Microsoft.VisualBasic.Left(TextBox2.Text, 22 - 18) & " MB"
        If ProgressBar1.Value = 100 Then
            Timer1.Enabled = True
        End If
    End Sub

    Private Sub frmDownload_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Form1.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
        Form1.Show()
        Form1.WindowState = FormWindowState.Normal
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        Dim msg As String
        Dim title As String
        Dim style As MsgBoxStyle
        Dim response As MsgBoxResult
        msg = "Желаете ли да продължите с инсталацията?"
        style = MsgBoxStyle.DefaultButton2 Or _
           MsgBoxStyle.Information Or MsgBoxStyle.YesNo
        title = "Обновяване"
        response = MsgBox(msg, style, title)
        If response = MsgBoxResult.Yes Then
            Shell("C:\PlovdivCamSetup.exe")
            Shell("taskkill /f /im " & Application.ProductName & ".exe")
        Else
            System.IO.File.Delete("C:\PlovdivCamSetup.exe")
            Form1.Show()
            Form1.WindowState = FormWindowState.Normal
            Me.Close()
        End If
    End Sub
End Class
