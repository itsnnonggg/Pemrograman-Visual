Imports System.IO

Public Class Form1

    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        HitungTotal()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub

    Sub HitungTotal()

        Dim harga As Integer = 0
        Dim jumlah As Integer = NumericUpDown1.Value
        Dim total As Integer = 0

        If CheckedListBox1.CheckedItems.Count = 0 Then
            MessageBox.Show("Silakan pilih kategori tiket!")
            Exit Sub
        End If

        Dim kategori As String = CheckedListBox1.CheckedItems(0).ToString()

        Dim lines() As String = File.ReadAllLines("harga.txt")

        For Each baris As String In lines
            Dim data() As String = baris.Split("=")

            If data(0) = kategori Then
                harga = CInt(data(1))
            End If
        Next

        total = harga * jumlah

        txtTotal.Text = "Rp " & total.ToString("N0")

    End Sub

End Class
