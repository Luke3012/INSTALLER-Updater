Imports System.ComponentModel
Imports System.Threading
Imports System.IO
Imports System.Net
Public Class init
    ' Cose per il pannello
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub panel_MouseDown() Handles Me.MouseDown, Label4.MouseDown, Label1.MouseDown
        drag = True
        mousex = Cursor.Position.X - Me.Left
        mousey = Cursor.Position.Y - Me.Top
        Cursor = Cursors.SizeAll
    End Sub
    Private Sub panel_MouseMove() Handles Me.MouseMove, Label4.MouseMove, Label1.MouseMove
        If drag Then
            Me.Top = Cursor.Position.Y - mousey
            Me.Left = Cursor.Position.X - mousex
        End If
    End Sub
    Private Sub panel_MouseUp() Handles Me.MouseUp, Label4.MouseUp, Label1.MouseUp
        drag = False
        Cursor = Cursors.Default
    End Sub
    ' Fine cose per il pannello

    Public version As Integer = 68
    Dim threadchange As New Thread(AddressOf MyBackgroundThread)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer1.Stop()
        Timer2.Enabled = True
        LabelB2.Visible = False
        LabelB3.Visible = False

        TopMost = False
        Button2.Enabled = False
        Button1.Enabled = False
        Button3.Enabled = False
        infosetting.Close()
        Dim upgradedetreader2 As New StreamReader(Application.StartupPath & "\upgradedet2.txt")
        If upgradedetreader2.ReadLine = "yes" Then
            LabelB1.Text = "Controllo aggiornamenti Downloader..."
            Button1.Enabled = False
            Try
                Dim client As WebClient = New WebClient
                AddHandler client.DownloadFileCompleted, AddressOf wc_downloadCompletato
                client.DownloadFileAsync(New Uri("https://onedrive.live.com/download?cid=3781DC0B8F8FC809&resid=3781DC0B8F8FC809%2111520&authkey=ADom0Fd-VU_JvtA"), Application.StartupPath & "\updatercheck.txt")
            Catch
            End Try
        Else
            LabelB1.Text = "Scarico il Changelog..."
            threadchange = New System.Threading.Thread(AddressOf MyBackgroundThread)
            threadchange.Start()
        End If
        upgradedetreader2.Close()

        Label4.Select()
    End Sub
    Private Sub wc_downloadCompletato(sender As Object, e As AsyncCompletedEventArgs)
        Try
            Dim capiscoseaggiornamento As Integer = File.ReadAllText(Application.StartupPath & "\updatercheck.txt")
            If capiscoseaggiornamento > version Then
                updateprogram.Show()
                Hide()
            Else
                LabelB1.Text = "Nessun aggiornamento, scarico il Changelog..."
                If Not File.Exists(Application.StartupPath & "\changelogdownload.bat") Then
                    If File.Exists(Application.StartupPath & "\fastupdate.txt") Then File.Delete(Application.StartupPath & "\fastupdate.txt")
                    MsgBox("Errore! Programma di Aggiornamento Inesistente! Riavvia INSTALLER per risolvere il problema e assicurati di non aver spostato in un'altra cartella UPDATER.", MsgBoxStyle.Critical, "Errore!")
                    LabelB1.Text = "Aggiorna INSTALLER"
                    restorebuttons()
                    Exit Sub
                End If
                threadchange = New System.Threading.Thread(AddressOf MyBackgroundThread)
                threadchange.Start()
            End If
        Catch
            LabelB1.Text = "Errore, scarico il Changelog..."
            If Not File.Exists(Application.StartupPath & "\changelogdownload.bat") Then
                If File.Exists(Application.StartupPath & "\fastupdate.txt") Then File.Delete(Application.StartupPath & "\fastupdate.txt")
                MsgBox("Errore! Programma di Aggiornamento Inesistente! Riavvia INSTALLER per risolvere il problema e assicurati di non aver spostato in un'altra cartella UPDATER.", MsgBoxStyle.Critical, "Errore!")
                LabelB1.Text = "Aggiorna INSTALLER"
                restorebuttons()
                Exit Sub
            End If
            threadchange = New System.Threading.Thread(AddressOf MyBackgroundThread)
            threadchange.Start()
        End Try
    End Sub
    Private Sub MyBackgroundThread()
        If Not File.Exists(Application.StartupPath & "\fastupdate.txt") Then
            CheckForIllegalCrossThreadCalls = False
            Dim changelog As New ProcessStartInfo With {
                .FileName = ("changelogdownload.bat"),
                .WorkingDirectory = Application.StartupPath,
                .WindowStyle = ProcessWindowStyle.Hidden
            }
            Dim i As Process = Process.Start(changelog)
            i.WaitForExit()
        End If
        lol()
    End Sub

    Public str_ As String
    Public count_ As Integer
    Dim Button1Now As Integer
    Dim Button2Now As Integer
    Dim Button3Now As Integer
    Private Sub init_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Distanzia i bottoni
        Button1Now = Button1.Top
        Button2Now = Button2.Top
        Button3Now = Button3.Top
        Button1.Top = Height
        Button2.Top = Height
        Button3.Top = Height

        Dim temp As String = version
        Label1.Text = "Versione " & temp.Insert(1, ".")
        Label1.Hide()
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Label4.Text = ""
        count_ = 1
        str_ = "Updater di INSTALLER"
        Timer1.Enabled = True
        If Not My.Computer.FileSystem.FileExists(Application.StartupPath & "\upgradedet2.txt") Then
            Dim upgradedetwriter2 As New StreamWriter(Application.StartupPath & "\upgradedet2.txt")
            upgradedetwriter2.WriteLine("yes")
            upgradedetwriter2.Close()
        End If
        If Not My.Computer.FileSystem.FileExists(Application.StartupPath & "\upgradedet.txt") Then
            Dim upgradedetwriter As New StreamWriter(Application.StartupPath & "\upgradedet.txt")
            upgradedetwriter.WriteLine("yes")
            upgradedetwriter.Close()
        End If
        TopMost = True
    End Sub
    Private Delegate Sub lolok()
    Public Sub lol()
        If Me.InvokeRequired() Then
            Me.BeginInvoke(New lolok(AddressOf lol))
        End If
        threadchange.Abort()
        threadchange.Join()
        If My.Computer.FileSystem.FileExists(Application.StartupPath & "\changelogdownload.txt") Then
            'Se ha funzionato
            install.Show()
            Hide()
        Else
            'Se non ha funzionato
            If File.Exists(Application.StartupPath & "\fastupdate.txt") Then File.Delete(Application.StartupPath & "\fastupdate.txt")
            MsgBox("Errore ottenimento informazioni! Connessione ad internet non disponibile oppure aggiornamento non necessario!", MsgBoxStyle.Critical, "Errore!")
            LabelB1.Text = "Aggiorna INSTALLER"
        End If

        restorebuttons()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Timer1.Stop()
        TopMost = False
        infosetting.Close()
        infosetting.ShowDialog()
    End Sub

    Dim ShowButtonsMode As Boolean = False
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If ShowButtonsMode Then
            If Button1.Top >= Button1Now Then
                Button1.Location = New Point(Button1.Location.X, Button1.Location.Y - 5)
                Exit Sub
            End If
            If Button2.Top >= Button2Now Then
                Button2.Location = New Point(Button2.Location.X, Button2.Location.Y - 5)
                Exit Sub
            End If
            If Button3.Top >= Button3Now Then
                Button3.Location = New Point(Button3.Location.X, Button3.Location.Y - 5)
                Exit Sub
            End If
            Timer1.Enabled = False
            LabelB1.Visible = True
            LabelB2.Visible = True
            LabelB3.Visible = True
            Button1.Enabled = True
            Button2.Enabled = True
            Button3.Enabled = True
            If File.Exists(Application.StartupPath & "\fastupdate.txt") Then
                Button1.PerformClick()
            End If
            Exit Sub
        End If
        If Label4.Text.Length = str_.Length Then
            Label1.Show()
            Timer1.Interval = 10
            ShowButtonsMode = True
            Exit Sub
        End If
        Label4.Text = str_.Substring(0, count_)
        count_ = count_ + 1
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Timer1.Stop()
        TopMost = False
        Try
            File.Delete(Application.StartupPath & "\fastupdate.txt")
        Catch
        End Try
        Try
            Dim chiudi As New Process
            With chiudi.StartInfo
                .FileName = ("close.bat")
                .WorkingDirectory = Application.StartupPath
                .WindowStyle = ProcessWindowStyle.Hidden
            End With
            chiudi.Start()
            Close()
        Catch
            MsgBox("Errore! Impossibile trovare INSTALLER!", MsgBoxStyle.Critical, "Errore!")
            Close()
        End Try
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If Button2.Top < Height + 5 And Button3.Top < Height Then
            Button2.Location = New Point(Button2.Location.X, Button2.Location.Y + 5)
            Button3.Location = New Point(Button3.Location.X, Button3.Location.Y + 5)
            Exit Sub
        End If

        Timer2.Enabled = False
    End Sub

    Private Sub restorebuttons()
        'Ripristina i bottoni
        Label4.Select()
        Timer2.Enabled = False
        Button2.Top = Height
        Button3.Top = Height
        Timer1.Enabled = True
    End Sub
End Class