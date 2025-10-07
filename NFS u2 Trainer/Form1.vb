Public Class Form1

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        Dim money As String = TextBox1.Text
        Try
            WriteInteger("iw5sp", 894138, money)
        Catch ex As Exception

        End Try
        'NotifyIcon1.ShowBalloonTip(1)
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        NotifyIcon1.BalloonTipText = TextBox1.Text + "$ are transferred to your account!"
    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click
        End
    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        MsgBox("Created by eventoZz!", vbInformation, "About")
    End Sub

    Private Sub WebToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WebToolStripMenuItem.Click
        Process.Start("http://plovdivcamera.wix.com/index")
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim money As String = TextBox1.Text
        Try
            WriteInteger("iw5sp", 894138, money)
        Catch ex As Exception

        End Try
    End Sub
End Class
