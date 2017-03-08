Public Class done
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim chiudi As New Process
        With chiudi.StartInfo
            .FileName = ("close.bat")
            .WorkingDirectory = Application.StartupPath
        End With
        chiudi.Start()
        download.Close()
    End Sub

    Private Sub done_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        download.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim updatee As New Process
        With updatee.StartInfo
            .FileName = ("updatesearch.exe")
            .WorkingDirectory = Application.StartupPath
        End With
        updatee.Start()
        Dim timeOut As Integer = 1000
        Dim updateeinfo As New ProcessStartInfo With {
            .FileName = ("updater.bat"),
            .WorkingDirectory = Application.StartupPath,
            .WindowStyle = ProcessWindowStyle.Hidden
        }
        Dim i As Process = Process.Start(updateeinfo)
        Hide()
        If Not i.HasExited Then
            i.WaitForExit()
        End If
        i.Dispose()
        updatee.Kill()
        If My.Computer.FileSystem.FileExists(Application.StartupPath & "\updateinfo.txt") Then
            Dim updateverify As New System.IO.StreamReader(Application.StartupPath & "\updateinfo.txt")
            If updateverify.ReadLine = "1" Then
                MsgBox("AGGIORNAMENTO DISPONIBILE!", MsgBoxStyle.Exclamation
                   )
                If MessageBox.Show("Procedo con l'aggiornamento?", "AGGIORNAMENTO", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                    System.Windows.Forms.Application.Restart()
                Else
                    Show()
                End If
            Else
                MsgBox("Nessun aggiornamento disponibile...", MsgBoxStyle.Information)
                Show()
            End If
        Else
            MsgBox("Impossibile verificare aggiornamenti!", MsgBoxStyle.Critical)
            Show()
        End If
    End Sub
End Class