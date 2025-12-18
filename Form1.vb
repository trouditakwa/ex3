Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nom As String
        Dim moy As Double
        If Double.TryParse(txtmoy.Text, moy) Then
            If moy >= 0 AndAlso moy <= 20 Then
                If moy >= 10 Then
                    MessageBox.Show("admis")
                ElseIf moy >= 8 AndAlso moy < 10 Then
                    MessageBox.Show("rattrapage")
                Else
                    MessageBox.Show("réfusé")
                End If
            Else
                MessageBox.Show("errur")
            End If
        End If
    End Sub
End Class
