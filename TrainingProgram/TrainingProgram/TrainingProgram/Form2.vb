Public Class Form2

    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim rndnumber As Random
        Dim number, mxnum As Integer
        mxnum = NumericUpDown2.Value + 1
        rndnumber = New Random
        number = rndnumber.Next(NumericUpDown1.Value, mxnum)
        TextBox1.Text = number
        Randomize()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim rndnumber As Random
        Dim number, mxnum As Integer
        mxnum = NumericUpDown2.Value + 1
        rndnumber = New Random
        number = rndnumber.Next(NumericUpDown1.Value, mxnum)
        TextBox1.Text = number
        Form1.TextBox8.Text = TextBox1.Text
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Hide()
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            CheckBox1.CheckState = CheckState.Checked
        Else
            CheckBox1.CheckState = CheckState.Unchecked
        End If
    End Sub
End Class