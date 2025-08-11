Imports System.IO
Public Class done
    ' Cose per il pannello
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub panel_MouseDown() Handles Me.MouseDown, Immagine.MouseDown, Label1.MouseDown
        drag = True
        mousex = Cursor.Position.X - Me.Left
        mousey = Cursor.Position.Y - Me.Top
        Cursor = Cursors.SizeAll
    End Sub
    Private Sub panel_MouseMove() Handles Me.MouseMove, Immagine.MouseMove, Label1.MouseMove
        If drag Then
            Me.Top = Cursor.Position.Y - mousey
            Me.Left = Cursor.Position.X - mousex
        End If
    End Sub
    Private Sub panel_MouseUp() Handles Me.MouseUp, Immagine.MouseUp, Label1.MouseUp
        drag = False
        Cursor = Cursors.Default
    End Sub
    ' Fine cose per il pannello

    Dim chiudisino As Boolean = True
    Private Sub Chiusura(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Not chiudisino Then e.Cancel = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            File.Delete(Application.StartupPath & "\fastupdate.txt")
        Catch
        End Try
        delete()

        Try
            Dim chiudi As New Process
            With chiudi.StartInfo
                .FileName = ("close.bat")
                .WorkingDirectory = Application.StartupPath
                .WindowStyle = ProcessWindowStyle.Hidden
            End With
            chiudi.Start()
        Catch
            MsgBox("Non è stato possibile avviare INSTALLER, configurazione esterna mancante! Configura nuovamente INSTALLER se il problema dovesse persistere.", MsgBoxStyle.Critical, "Errore!")
        End Try

        chiudisino = True
        init.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        delete()
        Try
            File.Delete(Application.StartupPath & "\fastupdate.txt")
        Catch
        End Try

        chiudisino = True
        init.Close()
    End Sub

    Public str_ As String
    Public count_ As Integer
    Dim ImmagineDef As Integer
    Private Sub done_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        chiudisino = False

        ImmagineDef = Immagine.Top
        If File.Exists(Application.StartupPath & "\fastupdate.txt") = False Then
            Button1.Hide()
            Button2.Hide()
            Immagine.Top = Height
            Timer1.Enabled = True
            Timer2.Enabled = True
        End If
        Label1.Text = ""
        count_ = 1
        str_ = "Aggiornamento completato"
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If Label1.Text.Length = str_.Length Then
            Timer1.Enabled = False
            Button1.Show()
            Button2.Show()
            Exit Sub
        End If
        Label1.Text = str_.Substring(0, count_)
        count_ = count_ + 1
    End Sub

    Dim failed As Boolean = False
    Public Sub aggiornamentofallito()
        str_ = "Aggiornamento fallito"
        failed = True
        Immagine.Image = My.Resources.failed
    End Sub

    Private Sub delete()
        Try
            If failed = False Then
                Dim strFile As String

                Dim sr As New System.IO.StreamReader(Application.StartupPath & "\changelog.txt", System.Text.Encoding.Default)
                strFile = sr.ReadToEnd
                sr.Close()

                strFile = strFile.Substring(strFile.IndexOf(vbCrLf) + 1)

                Dim sw As New System.IO.StreamWriter(Application.StartupPath & "\changelog.txt", False, System.Text.Encoding.Default)
                sw.WriteLine(strFile)
                sw.Close()
            End If
        Catch
        End Try
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If Immagine.Top > ImmagineDef Then
            Immagine.Location = New Point(Immagine.Location.X, Immagine.Location.Y - 5)
            Exit Sub
        End If

        Timer2.Enabled = False
    End Sub
End Class