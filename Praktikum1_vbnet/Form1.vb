Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MessageBox.Show(NameBox.Text & vbCrLf & CmbGender.Text & vbCrLf & CmbProdi.Text, "Hasil isi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
