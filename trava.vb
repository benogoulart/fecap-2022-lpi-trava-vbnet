Public Class frmlogin

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtuser.TextChanged

    End Sub

    Private Sub btnentrar_Click(sender As Object, e As EventArgs) Handles btnentrar.Click
        If txtuser.Text = "a" Then
            If txtsenha.Text = "1" Then
                frmcadastro.Show()
                frmlogin.Hide()
            Else
                MessageBox.Show("Senha ou usuário incorreto!")
            End If
        Else
            MessageBox.Show("Senha ou usuário incorreto!")
        End If
    End Sub

    Private Sub frmlogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
