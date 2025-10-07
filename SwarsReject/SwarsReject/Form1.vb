Public Class Form1

    Private Sub NotifyIcon1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles NotifyIcon1.MouseClick
        If e.Button = MouseButtons.Right Then NotifyIcon1.ContextMenuStrip.Show()
    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        Me.Show()
        Me.WindowState = FormWindowState.Normal
    End Sub

    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        Process.Start("http://www.sofiawars.com/police/fine")
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Timer1.Start()
        Button1.Enabled = False
        Button1.Text = "In Progress!"
        NotifyIcon1.ShowBalloonTip(0)
    End Sub

    Private Sub TextBox1_TextChanged(sender As System.Object, e As System.EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text = "" Then TextBox1.Text = "1200000"
        If TextBox1.Text = "0" Then TextBox1.Text = "1200000"
        Timer1.Interval = TextBox1.Text
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = "3600000"
        Button2.Enabled = False
        Button3.Enabled = True
    End Sub

    Private Sub Button3_Click(sender As System.Object, e As System.EventArgs) Handles Button3.Click
        TextBox1.Text = "1800000"
        Button3.Enabled = False
        Button2.Enabled = True
    End Sub

    Private Sub Form1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Timer1.Interval = TextBox1.Text

    End Sub

    Private Sub Form1_Resize1(sender As Object, e As System.EventArgs) Handles Me.Resize
        If Me.WindowState = FormWindowState.Minimized Then
            Me.Hide()
        End If
    End Sub

    Private Sub Button4_Click(sender As System.Object, e As System.EventArgs) Handles Button4.Click
        Dim testMsg As Integer

        testMsg = MsgBox("Want to Load 100 Pages?", vbYesNo + vbQuestion, "Page Loader")
        If testMsg = 6 Then
            timer2.start()
        ElseIf testMsg = 7 Then
            Timer2.stop()
        End If
    End Sub

    Private Sub Timer2_Tick(sender As System.Object, e As System.EventArgs) Handles Timer2.Tick
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Process.Start("http://www.sofiawars.com/alley/search/again/")
        Timer2.Stop()
    End Sub
End Class
