Imports System
Imports System.IO
Imports System.Text
Public Class download

    Private Sub download_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim changelog As New ProcessStartInfo With {
            .FileName = ("changelogdownload.bat"),
            .WorkingDirectory = Application.StartupPath,
            .WindowStyle = ProcessWindowStyle.Hidden
        }
        Dim i As Process = Process.Start(changelog)
        If Not i.HasExited Then
            i.WaitForExit()
        End If
        i.Dispose()
        If My.Computer.FileSystem.FileExists(Application.StartupPath & "\changelogdownload.txt") Then
            RichTextBox1.Text = My.Computer.FileSystem.ReadAllText(Application.StartupPath & "\changelogdownload.txt")
            Label1.Hide()
        Else
            Label1.Text = "ERRORE CONNESSIONE!"
            Button1.Text = "ESCI DAL PROGRAMMA"
            Button2.Hide()
        End If
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Hide()
        install.Show()
    End Sub
End Class
