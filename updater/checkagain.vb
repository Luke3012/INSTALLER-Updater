Imports System.IO
Imports System.Threading
Public Class checkagain
    ' Cose per il pannello
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub panel_MouseDown() Handles Me.MouseDown, Label4.MouseDown, Label1.MouseDown, Label2.MouseDown, Immagine.MouseDown
        drag = True
        mousex = Cursor.Position.X - Me.Left
        mousey = Cursor.Position.Y - Me.Top
        Cursor = Cursors.SizeAll
    End Sub
    Private Sub panel_MouseMove() Handles Me.MouseMove, Label4.MouseMove, Label1.MouseMove, Label2.MouseMove, Immagine.MouseMove
        If drag Then
            Me.Top = Cursor.Position.Y - mousey
            Me.Left = Cursor.Position.X - mousex
        End If
    End Sub
    Private Sub panel_MouseUp() Handles Me.MouseUp, Label4.MouseUp, Label1.MouseUp, Label2.MouseUp, Immagine.MouseUp
        drag = False
        Cursor = Cursors.Default
    End Sub

    ' Fine cose per il pannello

    Public chiudisino As Boolean = False
    Private Sub Chiusura(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Not chiudisino Then e.Cancel = True
    End Sub

    Dim Rovescio As Integer
    Dim threadcheck As New Thread(AddressOf checkagainst)
    Private Sub checkagain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        chiudisino = False
        Try
            File.Delete(Application.StartupPath & "\updateinfo.txt")
        Catch
        End Try
        Try
            Dim upgradedetwriter2 As New StreamWriter(Application.StartupPath & "\updateinfo.txt")
            upgradedetwriter2.Write("0")
            upgradedetwriter2.Close()
        Catch
        End Try
        Button1.Hide()
        Button2.Hide()
        threadcheck.Start()
    End Sub
    Private Sub checkagainst()
        Try
            Dim updateeinfo As New ProcessStartInfo With {
            .FileName = ("updater.bat"),
            .WorkingDirectory = Application.StartupPath,
            .WindowStyle = ProcessWindowStyle.Hidden
        }
            Dim i As Process = Process.Start(updateeinfo)
            If Not i.HasExited Then
                i.WaitForExit()
            End If
            i.Dispose()
        Catch
        End Try
        If My.Computer.FileSystem.FileExists(Application.StartupPath & "\updateinfo.txt") Then
            Dim updateverify As New System.IO.StreamReader(Application.StartupPath & "\updateinfo.txt")
            If updateverify.ReadLine = "1" Then
                Try
                    Dim changelog As New ProcessStartInfo With
                        {
                .FileName = ("changelogdownload.bat"),
                .WorkingDirectory = Application.StartupPath,
                .WindowStyle = ProcessWindowStyle.Hidden
                         }
                    Dim i2 As Process = Process.Start(changelog)
                    i2.WaitForExit()
                Catch
                End Try
                afterdownload()
            Else
                afterdownload2()
                Close()
            End If
        Else
            afterdownload2()
            Close()
        End If
    End Sub
    Private Delegate Sub checkcheck()
    Private Sub afterdownload()
        If Me.InvokeRequired() Then
            Me.BeginInvoke(New checkcheck(AddressOf afterdownload))
        End If
        threadcheck.Abort()
        threadcheck.Join()
        If My.Computer.FileSystem.FileExists(Application.StartupPath & "\changelogdownload.txt") Then
            Dim lines() As String = IO.File.ReadAllLines(Application.StartupPath & "\changelogdownload.txt")
            Label4.Text = "Agg. OTA " & lines(0) & " trovato!"
        End If
        If Label4.Text = "Cercando nuove versioni..." Then
            afterdownload2()
            Close()
        End If
        Rovescio = 10
        Text = "Nuovo Aggiornamento trovato!"
        Label1.Text = "Aggiornamento disponibile!"
        Label2.Text = "Tra " & Rovescio & " secondi aggiorno..."
        Button1.Show()
        Button2.Show()
        cancelupdate.Hide()

        If File.Exists(Application.StartupPath & "\fastupdate.txt") Then
            Button2.PerformClick()
            Exit Sub
        End If
        Timer1.Start()
        Timer2.Start()
    End Sub
    Private Delegate Sub checkcheck2()
    Private Sub afterdownload2()
        If Me.InvokeRequired() Then
            Me.BeginInvoke(New checkcheck2(AddressOf afterdownload2))
        End If
        threadcheck.Abort()
        threadcheck.Join()

        chiudisino = True

        done.Show()
        If File.Exists(Application.StartupPath & "\fastupdate.txt") Then
            Try
                File.Delete(Application.StartupPath & "\fastupdate.txt")
                done.Button1.PerformClick()
            Catch
            End Try
        End If
        install.Close()
        Close()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        chiudisino = True
        install.chiudisino = True
        install.Close()
        install.Show()
        Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        chiudisino = True
        Timer1.Stop()
        install.chiudisino = True
        install.Close()
        Close()
        done.Show()
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Rovescio = Rovescio - 1
        If Not Rovescio = 1 Then
            Label2.Text = "Tra " & Rovescio & " secondi aggiorno..."
        Else
            Label2.Text = "Tra " & Rovescio & " secondo aggiorno..."
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        chiudisino = True
        Timer1.Stop()
        install.chiudisino = True
        install.Close()
        install.Show()
        Close()
    End Sub

    Private Sub cancelupdate_Click(sender As Object, e As EventArgs) Handles cancelupdate.Click
        TerminateProcess()
        TerminateProcess()
        TerminateProcess()
    End Sub

    Public Sub TerminateProcess()
        Try
            Process.GetProcessesByName("megatools")(0).Kill()
        Catch
        End Try
        Try
            Process.GetProcessesByName("megaget")(0).Kill()
        Catch
        End Try
        Try
            Process.GetProcessesByName("versioncheck")(0).Kill()
        Catch
        End Try

        cancelupdate.Hide()
    End Sub
End Class