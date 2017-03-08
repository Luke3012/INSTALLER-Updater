Public Class install
    Private Sub Install_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim updatee As New Process
        With updatee.StartInfo
            .FileName = ("updateinstall.exe")
            .WorkingDirectory = Application.StartupPath
        End With
        updatee.Start()
        Hide()
        Dim updatedownload As New ProcessStartInfo With {
            .FileName = ("updatedownload.bat"),
            .WorkingDirectory = Application.StartupPath,
            .WindowStyle = ProcessWindowStyle.Hidden
        }
        Dim i As Process = Process.Start(updatedownload)
        If Not i.HasExited Then
            i.WaitForExit()
        End If
        i.Dispose()
        If My.Computer.FileSystem.FileExists(Application.StartupPath & "\done.txt") Then
            MsgBox("INSTALLAZIONE COMPLETATA CON SUCCESSO!", MsgBoxStyle.Information)
            updatee.Kill()
            Close()
            done.Show()
        Else
            MsgBox("INSTALLAZIONE NON RIUSCITA!", MsgBoxStyle.Exclamation)
            MsgBox("CONSIGLIABILE REINSTALLARE IL PROGRAMMA... TROVERAI MOLTI ERRORI!", MsgBoxStyle.Information)
            updatee.Kill()
            download.Close()
        End If
    End Sub
End Class