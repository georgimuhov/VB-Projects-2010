<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.WebBrowser1 = New System.Windows.Forms.WebBrowser
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.OpacityToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.NormalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator
        Me.UpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.DownToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ThemesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.OrangeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripSeparator
        Me.УвеличениеToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.X1ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.X2ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripMenuItem3 = New System.Windows.Forms.ToolStripSeparator
        Me.NozoomToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.UpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ToSiteToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripMenuItem4 = New System.Windows.Forms.ToolStripSeparator
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'WebBrowser1
        '
        Me.WebBrowser1.AllowNavigation = False
        Me.WebBrowser1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WebBrowser1.Location = New System.Drawing.Point(0, 25)
        Me.WebBrowser1.MinimumSize = New System.Drawing.Size(20, 20)
        Me.WebBrowser1.Name = "WebBrowser1"
        Me.WebBrowser1.Size = New System.Drawing.Size(950, 656)
        Me.WebBrowser1.TabIndex = 2
        Me.WebBrowser1.Url = New System.Uri("http://78.130.216.232:3000/", System.UriKind.Absolute)
        '
        'Timer1
        '
        Me.Timer1.Interval = 2000
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImage = Global.PlovdivCenterCamera1.My.Resources.Resources.Untitled7
        Me.MenuStrip1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.ToolsToolStripMenuItem, Me.HelpToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.MenuStrip1.Size = New System.Drawing.Size(950, 25)
        Me.MenuStrip1.TabIndex = 3
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(52, 21)
        Me.FileToolStripMenuItem.Text = "Файл"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.ExitToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.exit_menu_icon
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.ExitToolStripMenuItem.Text = "Изход"
        '
        'ToolsToolStripMenuItem
        '
        Me.ToolsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OpacityToolStripMenuItem, Me.ThemesToolStripMenuItem, Me.ToolStripMenuItem2, Me.УвеличениеToolStripMenuItem})
        Me.ToolsToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.ToolsToolStripMenuItem.Name = "ToolsToolStripMenuItem"
        Me.ToolsToolStripMenuItem.Size = New System.Drawing.Size(88, 21)
        Me.ToolsToolStripMenuItem.Text = "Настройки"
        '
        'OpacityToolStripMenuItem
        '
        Me.OpacityToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NormalToolStripMenuItem, Me.ToolStripMenuItem1, Me.UpToolStripMenuItem, Me.DownToolStripMenuItem})
        Me.OpacityToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(204, Byte))
        Me.OpacityToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.transperant_menu_icon
        Me.OpacityToolStripMenuItem.Name = "OpacityToolStripMenuItem"
        Me.OpacityToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.OpacityToolStripMenuItem.Text = "Прозрачност"
        '
        'NormalToolStripMenuItem
        '
        Me.NormalToolStripMenuItem.Enabled = False
        Me.NormalToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.normal_menu_icon
        Me.NormalToolStripMenuItem.Name = "NormalToolStripMenuItem"
        Me.NormalToolStripMenuItem.Size = New System.Drawing.Size(142, 22)
        Me.NormalToolStripMenuItem.Text = "Нормално"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(139, 6)
        '
        'UpToolStripMenuItem
        '
        Me.UpToolStripMenuItem.DoubleClickEnabled = True
        Me.UpToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.UpToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.up_menu_icon
        Me.UpToolStripMenuItem.Name = "UpToolStripMenuItem"
        Me.UpToolStripMenuItem.Size = New System.Drawing.Size(142, 22)
        Me.UpToolStripMenuItem.Text = "80%"
        '
        'DownToolStripMenuItem
        '
        Me.DownToolStripMenuItem.DoubleClickEnabled = True
        Me.DownToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.DownToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.down_menu_icon
        Me.DownToolStripMenuItem.Name = "DownToolStripMenuItem"
        Me.DownToolStripMenuItem.Size = New System.Drawing.Size(142, 22)
        Me.DownToolStripMenuItem.Text = "60%"
        '
        'ThemesToolStripMenuItem
        '
        Me.ThemesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.OrangeToolStripMenuItem})
        Me.ThemesToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.theme_icon
        Me.ThemesToolStripMenuItem.Name = "ThemesToolStripMenuItem"
        Me.ThemesToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.ThemesToolStripMenuItem.Text = "Теми"
        '
        'OrangeToolStripMenuItem
        '
        Me.OrangeToolStripMenuItem.Name = "OrangeToolStripMenuItem"
        Me.OrangeToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.OrangeToolStripMenuItem.Text = "Orange"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(156, 6)
        '
        'УвеличениеToolStripMenuItem
        '
        Me.УвеличениеToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.X1ToolStripMenuItem, Me.X2ToolStripMenuItem, Me.ToolStripMenuItem3, Me.NozoomToolStripMenuItem})
        Me.УвеличениеToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.zoom_in1
        Me.УвеличениеToolStripMenuItem.Name = "УвеличениеToolStripMenuItem"
        Me.УвеличениеToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.УвеличениеToolStripMenuItem.Text = "Увеличение"
        '
        'X1ToolStripMenuItem
        '
        Me.X1ToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.zmplus
        Me.X1ToolStripMenuItem.Name = "X1ToolStripMenuItem"
        Me.X1ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.X1ToolStripMenuItem.Text = "x1.5"
        '
        'X2ToolStripMenuItem
        '
        Me.X2ToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.zmplus
        Me.X2ToolStripMenuItem.Name = "X2ToolStripMenuItem"
        Me.X2ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.X2ToolStripMenuItem.Text = "x2"
        '
        'ToolStripMenuItem3
        '
        Me.ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        Me.ToolStripMenuItem3.Size = New System.Drawing.Size(149, 6)
        '
        'NozoomToolStripMenuItem
        '
        Me.NozoomToolStripMenuItem.Enabled = False
        Me.NozoomToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.zmnone
        Me.NozoomToolStripMenuItem.Name = "NozoomToolStripMenuItem"
        Me.NozoomToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.NozoomToolStripMenuItem.Text = "Нормално"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UpdateToolStripMenuItem, Me.ToSiteToolStripMenuItem1, Me.ToolStripMenuItem4, Me.AboutToolStripMenuItem})
        Me.HelpToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(67, 21)
        Me.HelpToolStripMenuItem.Text = "Помощ"
        '
        'UpdateToolStripMenuItem
        '
        Me.UpdateToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.update
        Me.UpdateToolStripMenuItem.Name = "UpdateToolStripMenuItem"
        Me.UpdateToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.UpdateToolStripMenuItem.Text = "Обновяване"
        '
        'ToSiteToolStripMenuItem1
        '
        Me.ToSiteToolStripMenuItem1.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.website_menu_icon
        Me.ToSiteToolStripMenuItem1.Name = "ToSiteToolStripMenuItem1"
        Me.ToSiteToolStripMenuItem1.Size = New System.Drawing.Size(178, 22)
        Me.ToSiteToolStripMenuItem1.Text = "Интернет Адрес"
        '
        'ToolStripMenuItem4
        '
        Me.ToolStripMenuItem4.Name = "ToolStripMenuItem4"
        Me.ToolStripMenuItem4.Size = New System.Drawing.Size(175, 6)
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Image = Global.PlovdivCenterCamera1.My.Resources.Resources.about_menu_icon
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.AboutToolStripMenuItem.Text = "Относно"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(950, 681)
        Me.Controls.Add(Me.WebBrowser1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Plovdiv Center Camera v1.3"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents WebBrowser1 As System.Windows.Forms.WebBrowser
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents FileToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OpacityToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UpToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents DownToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents NormalToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents УвеличениеToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents X1ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents X2ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents NozoomToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UpdateToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents ToSiteToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ThemesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents OrangeToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem

End Class
