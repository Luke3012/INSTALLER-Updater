Imports System.IO
Imports System.Net
Public Class updateprogram
    ' Cose per il pannello
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub panel_MouseDown() Handles Me.MouseDown, Label4.MouseDown, PictureBox1.MouseDown
        drag = True
        mousex = Cursor.Position.X - Me.Left
        mousey = Cursor.Position.Y - Me.Top
        Cursor = Cursors.SizeAll
    End Sub
    Private Sub panel_MouseMove() Handles Me.MouseMove, Label4.MouseMove, PictureBox1.MouseMove
        If drag Then
            Me.Top = Cursor.Position.Y - mousey
            Me.Left = Cursor.Position.X - mousex
        End If
    End Sub
    Private Sub panel_MouseUp() Handles Me.MouseUp, Label4.MouseUp, PictureBox1.MouseUp
        drag = False
        Cursor = Cursors.Default
    End Sub
    ' Fine cose per il pannello

    Public chiudisino As Boolean = False
    Private Sub Chiusura(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Not chiudisino Then e.Cancel = True
    End Sub

    Dim conteggio As Integer = 10
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If Label1.Text = "0" Then
            Timer1.Stop()
            Label1.Hide()
            Button2.Enabled = False
            Button2.Text = "Aggiorno..."
            Button1.Enabled = False
            Scaricando()
        Else
            conteggio = conteggio - 1
            Label1.Text = conteggio
        End If
    End Sub
    Private Sub wc_downloadCompleto()
        Dim upgradelink As String = File.ReadAllText(Application.StartupPath & "\updaternew.txt")
        Try
            Label4.Text = ""
            count_ = 1
            str_ = "Scarico l'Aggiornamento ..."
            Timer2.Enabled = True

            Dim client As WebClient = New WebClient
            AddHandler client.DownloadFileCompleted, AddressOf wc_downloadCompleto2
            client.DownloadFileAsync(New Uri(upgradelink), Application.StartupPath & "\updaternew.exe")
        Catch
            MsgBox("Aggiornamento non riuscito.", MsgBoxStyle.Exclamation)
            System.Windows.Forms.Application.Restart()
        End Try
    End Sub
    Private Sub wc_downloadCompleto2()
        'MsgBox("Se qualcosa va storto e il download è corrotto, puoi ripristinare il backup di Updater nelle impostazioni di INSTALLER", MsgBoxStyle.Information)
        Dim chiudieaggiorna As New Process
        With chiudieaggiorna.StartInfo
            .FileName = ("closeandupdate.bat")
            .WorkingDirectory = Application.StartupPath
            .WindowStyle = ProcessWindowStyle.Hidden
        End With

        chiudisino = True

        Try
            chiudieaggiorna.Start()
        Catch
            MsgBox("Non è stato possibile aggiornare Updater di INSTALLER, configurazione esterna mancante! Configura nuovamente INSTALLER se il problema dovesse persistere.", MsgBoxStyle.Critical, "Aggiornamento di UPDATER fallito!")
        End Try
        init.Close()
    End Sub
    Private Sub Scaricando()
        Try
            Label4.Text = ""
            count_ = 1
            str_ = "Recupero informazioni Aggiornamento ..."
            Timer2.Enabled = True
            Dim client As WebClient = New WebClient
            AddHandler client.DownloadFileCompleted, AddressOf wc_downloadCompleto
            client.DownloadFileAsync(New Uri("https://onedrive.live.com/download?cid=3781DC0B8F8FC809&resid=3781DC0B8F8FC809%2111521&authkey=ABmbWGC9TJby-Qc"), Application.StartupPath & "\updaternew.txt")
        Catch
            chiudisino = True

            MsgBox("Aggiornamento non riuscito.", MsgBoxStyle.Exclamation)
            System.Windows.Forms.Application.Restart()
        End Try
    End Sub

    Public str_ As String
    Public count_ As Integer
    Dim PictureBox1Now As Integer
    Private Sub updateprogram_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label4.Text = ""
        count_ = 1
        str_ = "Aggiornamento Downloader disponibile!"
        Timer2.Enabled = True
        PictureBox1Now = PictureBox1.Top
        PictureBox1.Top = Height
        PictureBox1.Visible = True
        Timer3.Enabled = True
        If File.Exists(Application.StartupPath & "\fastupdate.txt") Then
            Button2.PerformClick()
            Exit Sub
        End If
        Timer1.Start()
        Label1.Text = 10
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim chiudi As New Process
            With chiudi.StartInfo
                .FileName = ("close.bat")
                .WorkingDirectory = Application.StartupPath
            End With
            chiudi.Start()
        Catch
        End Try

        chiudisino = True
        init.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click, Label1.Click
        Timer1.Stop()
        Label1.Hide()
        Button2.Enabled = False
        Button2.Text = "Aggiorno..."
        Button1.Enabled = False
        Scaricando()
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If Label4.Text.Length = str_.Length Then
            Timer2.Enabled = False
            Exit Sub
        End If
        Label4.Text = str_.Substring(0, count_)
        count_ = count_ + 1
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        If PictureBox1.Top >= PictureBox1Now Then
            PictureBox1.Location = New Point(PictureBox1.Location.X, PictureBox1.Location.Y - 5)
        Else
            Timer3.Enabled = False
        End If
    End Sub
End Class