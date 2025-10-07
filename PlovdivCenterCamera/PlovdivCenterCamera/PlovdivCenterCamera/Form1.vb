Public Class Form1
    Private Enum Exec
        OLECMDID_OPTICAL_ZOOM = 63
    End Enum

    Private Enum ExecOpt
        OLECMDEXECOPT_DODEFAULT = 0
        OLECMDEXECOPT_PROMPTUSER = 1
        OLECMDEXECOPT_DONTPROMPTUSER = 2
        OLECMDEXECOPT_SHOWHELP = 3
    End Enum

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        MsgBox("Направено от eventoZz", MsgBoxStyle.Information, "Относно")
    End Sub

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        End
    End Sub

    Private Sub NormalToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NormalToolStripMenuItem.Click
        Me.Opacity = 1.0
        UpToolStripMenuItem.Enabled = True
        NormalToolStripMenuItem.Enabled = False
        DownToolStripMenuItem.Enabled = True
    End Sub

    Private Sub UpToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpToolStripMenuItem.Click
        Me.Opacity = 0.8
        UpToolStripMenuItem.Enabled = False
        NormalToolStripMenuItem.Enabled = True
        DownToolStripMenuItem.Enabled = True
    End Sub

    Private Sub DownToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DownToolStripMenuItem.Click
        Me.Opacity = 0.6
        UpToolStripMenuItem.Enabled = True
        NormalToolStripMenuItem.Enabled = True
        DownToolStripMenuItem.Enabled = False
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim request As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create("http://www.fileden.com/files/2012/6/17/3317063/update.txt")
        Dim response As System.Net.HttpWebResponse = request.GetResponse()

        Dim sr As System.IO.StreamReader = New System.IO.StreamReader(response.GetResponseStream())

        Dim newestversion As String = sr.ReadToEnd()
        Dim currentversion As String = Application.ProductVersion
        Timer1.Enabled = False
        If newestversion.Contains(currentversion) Then
            MsgBox("Няма нови версии!", MsgBoxStyle.Information, "Проверка за обновяване")
        Else
            MsgBox("Налична е нова версия!", MsgBoxStyle.Information, "Обновяване")
            Timer1.Enabled = False
            Me.Hide()
            frmDownload.Show()
        End If
    End Sub

    Private Sub NozoomToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NozoomToolStripMenuItem.Click
        NozoomToolStripMenuItem.Enabled = False
        X1ToolStripMenuItem.Enabled = True
        Try
            Dim Res As Object = Nothing
            Dim MyWeb As Object
            MyWeb = Me.WebBrowser1.ActiveXInstance
            MyWeb.ExecWB(Exec.OLECMDID_OPTICAL_ZOOM, _
            ExecOpt.OLECMDEXECOPT_PROMPTUSER, 100, IntPtr.Zero)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub X1ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles X1ToolStripMenuItem.Click
        NozoomToolStripMenuItem.Enabled = True
        X1ToolStripMenuItem.Enabled = False
        Try
            Dim Res As Object = Nothing
            Dim MyWeb As Object
            MyWeb = Me.WebBrowser1.ActiveXInstance
            MyWeb.ExecWB(Exec.OLECMDID_OPTICAL_ZOOM, _
            ExecOpt.OLECMDEXECOPT_PROMPTUSER, 150, IntPtr.Zero)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub UpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateToolStripMenuItem.Click
        Timer1.Enabled = True
    End Sub

    Private Sub ToSiteToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToSiteToolStripMenuItem1.Click
        Process.Start("http://plovdivcamera.wix.com/index")
    End Sub

    Private Sub NoneToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OrangeToolStripMenuItem.Click
        MenuStrip1.BackgroundImage = PlovdivCenterCamera1.My.Resources.Untitled6
    End Sub

    Private Sub X1ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles X1ToolStripMenuItem1.Click
        WebBrowser2.Navigate("http://78.130.216.232:3000/control/click.cgi?zoomrel=250")
    End Sub

    Private Sub X1ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles X1ToolStripMenuItem2.Click
        WebBrowser2.Navigate("http://78.130.216.232:3000/control/click.cgi?zoomrel=-250")
    End Sub

    Private Sub NormalToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NormalToolStripMenuItem1.Click
        WebBrowser2.Navigate("http://78.130.216.232:3000/control/click.cgi?zoom=1000")
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Timer2.Start()
    End Sub

    Private Sub Timer2_Tick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        ToolStripProgressBar1.Increment(5)
        If ToolStripProgressBar1.Value = ToolStripProgressBar1.Maximum Then
            Timer2.Stop()
        End If
    End Sub
End Class
