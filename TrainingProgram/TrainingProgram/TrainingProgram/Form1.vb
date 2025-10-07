Public Class Form1

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        TextBox1.Text = TimeOfDay.ToShortTimeString
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox4.Text = TimeOfDay.Hour
        TextBox7.Text = TimeOfDay.Hour
        TextBox5.Text = TimeOfDay.Minute
        TextBox6.Text = TimeOfDay.Minute
        TextBox10.Text = TimeOfDay.Hour
        NotifyIcon1.ContextMenuStrip = ContextMenuStrip1
    End Sub

    Private Sub NotifyIcon1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles NotifyIcon1.MouseClick
        If e.Button = MouseButtons.Right Then NotifyIcon1.ContextMenuStrip.Show()
    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        Me.Show()
        Me.WindowState = FormWindowState.Normal
    End Sub

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        NotifyIcon1.Visible = False
        End
    End Sub

    Private Sub NumericUpDown1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NumericUpDown1.ValueChanged
        TextBox2.Text = NumericUpDown1.Value
    End Sub

    Private Sub TextBox6_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox6.TextChanged
        If TextBox6.Text = "60" Then
            TextBox7.Text = (Integer.Parse(TextBox7.Text) + "1")
            TextBox6.Text = "0"
        End If

        TextBox3.Text = TextBox7.Text + ":" + TextBox6.Text

        If TextBox6.Text = "0" Then
            TextBox6.Text = "00"
        End If
        If TextBox6.Text = "1" Then
            TextBox6.Text = "01"
        End If
        If TextBox6.Text = "2" Then
            TextBox6.Text = "02"
        End If
        If TextBox6.Text = "3" Then
            TextBox6.Text = "03"
        End If
        If TextBox6.Text = "4" Then
            TextBox6.Text = "04"
        End If
        If TextBox6.Text = "5" Then
            TextBox6.Text = "05"
        End If
        If TextBox6.Text = "6" Then
            TextBox6.Text = "06"
        End If
        If TextBox6.Text = "7" Then
            TextBox6.Text = "07"
        End If
        If TextBox6.Text = "8" Then
            TextBox6.Text = "08"
        End If
        If TextBox6.Text = "9" Then
            TextBox6.Text = "09"
        End If

    End Sub

    Private Sub TextBox7_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox7.TextChanged
        If TextBox7.Text = "24" Then
            TextBox7.Text = "0"
        End If
    End Sub

    Private Sub RestoreToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RestoreToolStripMenuItem.Click
        Me.Show()
        Me.WindowState = FormWindowState.Normal
    End Sub

    Private Sub TextBox1_TextChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        If Form2.CheckBox1.Checked = True Then
            Dim rndnumber As Random
            Dim number, mxnum As Integer
            mxnum = NumericUpDown3.Value + 1
            rndnumber = New Random
            number = rndnumber.Next(NumericUpDown2.Value, mxnum)
            TextBox8.Text = number
        End If
        If TextBox1.Text = TextBox3.Text Then
            NotifyIcon1.ShowBalloonTip(100, "Информация", "Вие трябва да направите " + TextBox8.Text + " лицеви опори!", ToolTipIcon.Info)
            MsgBox("Вие трябва да направите " + TextBox8.Text + " лицеви опори!", vbInformation, "Информация")
            Timer2.Enabled = True
        End If
        TextBox4.Text = TimeOfDay.Hour
        TextBox5.Text = TimeOfDay.Minute
        TextBox10.Text = TimeOfDay.Hour

    End Sub

    Private Sub ExitToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem1.Click
        NotifyIcon1.Visible = False
        End
    End Sub

    Private Sub NumberToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GeneratorToolStripMenuItem.Click
        Form2.Show()
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        TextBox9.Text = (Integer.Parse(TextBox5.Text) + Integer.Parse(TextBox2.Text))
        TextBox3.Text = TextBox10.Text + ":" + TextBox9.Text
        Timer2.Enabled = False
    End Sub

    Private Sub TextBox9_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox9.TextChanged
        If (TextBox9.Text >= "59") Then
            TextBox9.Text = (Integer.Parse(TextBox9.Text) - "59")
            TextBox10.Text = (Integer.Parse(TextBox10.Text) + "1")
        End If

        If TextBox9.Text = "0" Then
            TextBox9.Text = "00"
        End If
        If TextBox9.Text = "1" Then
            TextBox9.Text = "01"
        End If
        If TextBox9.Text = "2" Then
            TextBox9.Text = "02"
        End If
        If TextBox9.Text = "3" Then
            TextBox9.Text = "03"
        End If
        If TextBox9.Text = "4" Then
            TextBox9.Text = "04"
        End If
        If TextBox9.Text = "5" Then
            TextBox9.Text = "05"
        End If
        If TextBox9.Text = "6" Then
            TextBox9.Text = "06"
        End If
        If TextBox9.Text = "7" Then
            TextBox9.Text = "07"
        End If
        If TextBox9.Text = "8" Then
            TextBox9.Text = "08"
        End If
        If TextBox9.Text = "9" Then
            TextBox9.Text = "09"
        End If
    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        If EnglishToolStripMenuItem.Enabled = False Then
            MsgBox("Created by eventoZz!", vbInformation, "About")
        Else
            MsgBox("Направено от eventoZz!", vbInformation, "Относно")
        End If
    End Sub

    Private Sub TextBox5_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox5.TextChanged

        If TextBox5.Text = "0" Then
            TextBox5.Text = "00"
        End If
        If TextBox5.Text = "1" Then
            TextBox5.Text = "01"
        End If
        If TextBox5.Text = "2" Then
            TextBox5.Text = "02"
        End If
        If TextBox5.Text = "3" Then
            TextBox5.Text = "03"
        End If
        If TextBox5.Text = "4" Then
            TextBox5.Text = "04"
        End If
        If TextBox5.Text = "5" Then
            TextBox5.Text = "05"
        End If
        If TextBox5.Text = "6" Then
            TextBox5.Text = "06"
        End If
        If TextBox5.Text = "7" Then
            TextBox5.Text = "07"
        End If
        If TextBox5.Text = "8" Then
            TextBox5.Text = "08"
        End If
        If TextBox5.Text = "9" Then
            TextBox5.Text = "09"
        End If
    End Sub

    Private Sub БългарскиToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles БългарскиToolStripMenuItem.Click
        FileToolStripMenuItem.Text = "Файл"
        ExitToolStripMenuItem.Text = "Изход"
        ExitToolStripMenuItem1.Text = "Изход"
        RestoreToolStripMenuItem.Text = "Възстанови"
        StopToolStripMenuItem.Text = "Спри"
        OptionsToolStripMenuItem.Text = "Опции"
        LangToolStripMenuItem.Text = "Език"
        GeneratorToolStripMenuItem.Text = "Генератор"
        HelpToolStripMenuItem.Text = "Помощ"
        AboutToolStripMenuItem.Text = "Относно"
        GroupBox1.Text = "Часът в момента"
        GroupBox2.Text = "Тренировка"
        GroupBox3.Text = "Тренировка в"
        Label1.Text = "минути"
        Label2.Text = "Брой в серия:"
        Button1.Text = "Старт"
        Button2.Text = "Стоп"

        Form2.GroupBox1.Text = "Генериране"
        Form2.Label1.Text = "Мин. Число:"
        Form2.Label2.Text = "Макс. Число:"
        Form2.Label3.Text = "Числото е:"
        Form2.Button1.Text = "Генериране"
        Form2.Button2.Text = "Затвори"
        Form2.CheckBox1.Text = "Различен брой за всяка серия"

        EnglishToolStripMenuItem.Enabled = True
        БългарскиToolStripMenuItem.Enabled = False

    End Sub

    Private Sub EnglishToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnglishToolStripMenuItem.Click
        FileToolStripMenuItem.Text = "File"
        ExitToolStripMenuItem.Text = "Exit"
        ExitToolStripMenuItem1.Text = "Exit"
        RestoreToolStripMenuItem.Text = "Restore"
        StopToolStripMenuItem.Text = "Stop"
        OptionsToolStripMenuItem.Text = "Options"
        LangToolStripMenuItem.Text = "Language"
        GeneratorToolStripMenuItem.Text = "Generator"
        HelpToolStripMenuItem.Text = "Help"
        AboutToolStripMenuItem.Text = "About"
        GroupBox1.Text = "Current Time"
        GroupBox2.Text = "Training"
        GroupBox3.Text = "Training in"
        Label1.Text = "minutes"
        Label2.Text = "Total in series:"
        Button1.Text = "Stat"
        Button2.Text = "Stop"

        Form2.GroupBox1.Text = "Auto Generate"
        Form2.Label1.Text = "Minimum Number:"
        Form2.Label2.Text = "Maximum Number:"
        Form2.Label3.Text = "Number is:"
        Form2.Button1.Text = "Random Generate"
        Form2.Button2.Text = "Cancel"
        Form2.CheckBox1.Text = "Different number for each series"

        EnglishToolStripMenuItem.Enabled = False
        БългарскиToolStripMenuItem.Enabled = True

    End Sub

    Private Sub StopToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StopToolStripMenuItem.Click
        If EnglishToolStripMenuItem.Enabled = False Then
            StopToolStripMenuItem.Text = "Start"
        Else
            StopToolStripMenuItem.Text = "Пусни"
        End If

        StopToolStripMenuItem.Image = TrainingProgram.My.Resources.player_play
    End Sub

    Private Sub Form1_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        If Me.WindowState = FormWindowState.Minimized Then
            Me.Hide()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Timer1.Enabled = True
        NumericUpDown1.Enabled = False
        TextBox9.Text = (Integer.Parse(TextBox5.Text) + Integer.Parse(TextBox2.Text))
        TextBox3.Text = TextBox10.Text + ":" + TextBox9.Text
        Button1.Visible = False
        Button2.Visible = True
        TextBox8.TabStop = False
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Timer1.Enabled = False
        NumericUpDown1.Enabled = True
        Button2.Visible = False
        Button1.Visible = True
    End Sub

    Private Sub NumericUpDown2_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NumericUpDown2.ValueChanged
        Form2.NumericUpDown1.Value = NumericUpDown2.Value
    End Sub
End Class