Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles prod.Click
        res.Text() = Val(nbr1.Text) * Val(nbr2.Text)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles nbr2.TextChanged


    End Sub

    Private Sub plus_Click(sender As Object, e As EventArgs) Handles plus.Click
        res.Text() = Val(nbr1.Text) + Val(nbr2.Text)
    End Sub

    Private Sub moins_Click(sender As Object, e As EventArgs) Handles moins.Click
        res.Text() = Val(nbr1.Text) - Val(nbr2.Text)
    End Sub

    Private Sub div_Click(sender As Object, e As EventArgs) Handles div.Click
        res.Text() = Val(nbr1.Text) / Val(nbr2.Text)
    End Sub
End Class
