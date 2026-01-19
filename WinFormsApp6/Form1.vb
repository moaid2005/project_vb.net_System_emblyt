


Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1



    Private Sub lblexit1_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub lblregister_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub lblexit1_Click_1(sender As Object, e As EventArgs) Handles lblexit1.Click
        Me.Close()
    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub Login()

    End Sub
    Private Sub CheckBox1_viewpass_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1_viewpass.CheckedChanged
        If CheckBox1_viewpass.Checked = False Then
            TextBox1.PasswordChar = "*"
        Else
            TextBox1.PasswordChar = ""
        End If
    End Sub


    Private Sub btnforget_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnsubmit_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub RetrieveSecurityQuestion()

    End Sub

    Private Sub CheckAnswer()
    End Sub

    Private Sub Txtpass_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtusername_TextChanged(sender As Object, e As EventArgs) Handles txtusername.TextChanged

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If txtusername.Text = "moaid" And TextBox1.Text = "0000" Then
            Hide()
            Form2.Show()
        Else
            MessageBox.Show("البيانات المدخلة غير صحيحة. يرجى المحاولة مرة أخرى.", "فشل تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TextBox1.Clear()
            txtusername.Clear()
            txtusername.Focus()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Application.Exit()
    End Sub
End Class

