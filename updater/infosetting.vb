Imports System.IO
Imports System.Net
Public Class infosetting
    ' Cose per il pannello
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub panel_MouseDown() Handles Me.MouseDown, Label2.MouseDown, Label1.MouseDown
        drag = True
        mousex = Cursor.Position.X - Me.Left
        mousey = Cursor.Position.Y - Me.Top
        Cursor = Cursors.SizeAll
    End Sub
    Private Sub panel_MouseMove() Handles Me.MouseMove, Label2.MouseMove, Label1.MouseMove
        If drag Then
            Me.Top = Cursor.Position.Y - mousey
            Me.Left = Cursor.Position.X - mousex
        End If
    End Sub
    Private Sub panel_MouseUp() Handles Me.MouseUp, Label2.MouseUp, Label1.MouseUp
        drag = False
        Cursor = Cursors.Default
    End Sub
    ' Fine cose per il pannello

    Dim versionecorrente As String
    Private Sub infosetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Panel1.SendToBack()

        Dim temp As String = init.version
        Label2.Text = "Versione " & temp.Insert(1, ".")
        Dim upgradedetreader2 As New StreamReader(Application.StartupPath & "\upgradedet2.txt")
        If upgradedetreader2.ReadLine = "yes" Then
            CheckBox2.Checked = True
        Else
            CheckBox2.Checked = False
        End If
        Dim upgradedetreader As New StreamReader(Application.StartupPath & "\upgradedet.txt")
        If upgradedetreader.ReadLine = "yes" Then
            CheckBox1.Checked = True
        Else
            CheckBox1.Checked = False
        End If
        upgradedetreader2.Close()
        upgradedetreader.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            If CheckBox2.Checked = True Then
                Dim upgradedetwriter2 As New StreamWriter(Application.StartupPath & "\upgradedet2.txt")
                upgradedetwriter2.WriteLine("yes")
                upgradedetwriter2.Close()
            Else
                Dim upgradedetwriter2 As New StreamWriter(Application.StartupPath & "\upgradedet2.txt")
                upgradedetwriter2.WriteLine("no")
                upgradedetwriter2.Close()
            End If
            If CheckBox1.Checked = True Then
                Dim upgradedetwriter As New StreamWriter(Application.StartupPath & "\upgradedet.txt")
                upgradedetwriter.WriteLine("yes")
                upgradedetwriter.Close()
            Else
                Dim upgradedetwriter As New StreamWriter(Application.StartupPath & "\upgradedet.txt")
                upgradedetwriter.WriteLine("no")
                upgradedetwriter.Close()
            End If
        Catch
            MsgBox("Errore salvataggio impostazioni! File in uso, riprova tra qualche secondo.", MsgBoxStyle.Critical, "Errore Salvataggio!")
        End Try
        init.Show()
        Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Text = "Controllo..."
        Button1.Enabled = False
        CheckBox1.Enabled = False
        CheckBox2.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = False
        Panel1.Enabled = False
        Try
            Dim client As WebClient = New WebClient
            AddHandler client.DownloadFileCompleted, AddressOf Dopocontrollo
            client.DownloadFileAsync(New Uri("https://onedrive.live.com/download?cid=3781DC0B8F8FC809&resid=3781DC0B8F8FC809%2111520&authkey=ADom0Fd-VU_JvtA"), Application.StartupPath & "\updatercheck.txt")
        Catch
            Button1.Enabled = True
            CheckBox1.Enabled = True
            CheckBox2.Enabled = True
            Button2.Enabled = True
            Button3.Enabled = True
            Button4.Enabled = True
            Panel1.Enabled = True
            Button1.Text = "Controlla nuovamente"
            MsgBox("Errore controllo! Controlla la tua connessione o riprova dopo", MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Private Sub Dopocontrollo()
        Try
            Dim capiscoseaggiornamento As Integer = File.ReadAllText(Application.StartupPath & "\updatercheck.txt")
            If capiscoseaggiornamento > init.version Then
                updateprogram.Show()
                init.Hide()
                Close()
            Else
                Button1.Text = "Tutto aggiornato qui!"
                Button1.Enabled = True
                CheckBox1.Enabled = True
                CheckBox2.Enabled = True
                Button2.Enabled = True
                Button3.Enabled = True
                Button4.Enabled = True
                Panel1.Enabled = True
            End If
        Catch
            Button1.Text = "Errore controllo! Controlla la tua connessione o riprova dopo"
            Button1.Enabled = True
            CheckBox1.Enabled = True
            CheckBox2.Enabled = True
            Button2.Enabled = True
            Button3.Enabled = True
            Button4.Enabled = True
            Panel1.Enabled = True
        End Try
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        CheckBox1.Checked = True
        CheckBox2.Checked = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If Button4.Text.Contains("Visualizza") Then
            Button4.Text = "Nascondi le impostazioni avanzate"
            Panel1.BringToFront()
            Panel1.Visible = True

            versionecorrente = determinaversione("", True)
            uno.Text = ""
            due.Text = ""
            tre.Text = ""

            'Adesso leggi la versione nei textbox
            If versionecorrente.Length > 2 Then
                uno.Text = versionecorrente(0)
                due.Text = versionecorrente(2)
                If versionecorrente.Length > 4 Then
                    tre.Text = versionecorrente(4)
                End If
            End If

            CheckBox1.Visible = False
            CheckBox2.Visible = False
            Button4.Select()
        Else
            CheckBox1.Visible = True
            CheckBox2.Visible = True
            Button4.Text = "Visualizza le impostazioni avanzate"
            Panel1.SendToBack()
            Panel1.Visible = False
        End If
    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles uno.KeyPress, due.KeyPress, tre.KeyPress
        e.Handled = Not ((Char.IsDigit(e.KeyChar) And e.KeyChar.ToString.Length < 3) Or Asc(e.KeyChar) = 8)
    End Sub

    Private Sub Uno_TextChanged(sender As Object, e As EventArgs) Handles uno.TextChanged
        If uno.Text.Length = 2 Then
            due.Text = uno.Text(1)
            uno.Text = uno.Text.Substring(0, 1)
        End If
        If uno.Text.Length = 1 Then
            due.Text = ""
            due.Select()
        End If
    End Sub

    Private Sub Due_TextChanged(sender As Object, e As EventArgs) Handles due.TextChanged
        If due.Text.Length = 2 Then
            tre.Text = due.Text(1)
            due.Text = due.Text.Substring(0, 1)
        End If
        If due.Text.Length = 1 Then
            tre.Text = ""
            tre.Select()
        ElseIf due.Text.Length = 0 Then
            uno.Select()
        End If
    End Sub

    Private Sub Tre_TextChanged(sender As Object, e As EventArgs) Handles tre.TextChanged
        If tre.Text.Length = 0 Then
            due.Select()
        End If
    End Sub

    Private Sub CheckSalva(sender As Object, e As EventArgs) Handles uno.TextChanged, due.TextChanged, tre.TextChanged
        If uno.Text.Length = 1 And due.Text.Length = 1 Then
            If determinaversione(uno.Text & "." & due.Text & "." & tre.Text, False) <> versionecorrente Then
                Button5.Enabled = True
                Button5.Text = "Salva"
                Exit Sub
            Else
                Button5.Text = "Salvato"
            End If
        Else
            Button5.Text = "Non va bene"
        End If

        Button5.Enabled = False
    End Sub

    Public Function determinaversione(testo As String, filemode As Boolean) As String
        If filemode = True Then
            If File.Exists(Application.StartupPath & "\updater.bat") Then
                Try
                    Dim ue As String = File.ReadAllText(Application.StartupPath & "\updater.bat")
                    If ue.Replace(" ", "") = "" Then Return ""
                    Dim cicc() As String = Split(ue, "/UPDATER/")
                    cicc = Split(cicc(1), "/")
                    Return cicc(0)
                Catch
                End Try
            End If
        ElseIf testo.Length > 3 And testo.Length < 6 Then
                If testo.Length = 5 Then
                If testo(4) = "0" Then testo = testo.Substring(0, 3)
            ElseIf testo.Length = 4 Then
                testo = testo.Substring(0, 3)
            End If

            Return testo
        End If

        Return ""
    End Function

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim versione As String = determinaversione(uno.Text & "." & due.Text & "." & tre.Text, False)

        Try
            File.WriteAllText(Application.StartupPath & "\changelogdownload.bat", "del done.txt & del changelogdownload.txt & megatools get /Root/INSTALLER/UPDATER/" & versione & "/changelogdownload.txt --reload")
            File.WriteAllText(Application.StartupPath & "\updatedownload.bat", "del done.txt & del update.bat & megatools get /Root/INSTALLER/UPDATER/" & versione & "/update.bat --reload & update.bat")
            File.WriteAllText(Application.StartupPath & "\updater.bat", "del done.txt & del updateinfo.txt & megatools get /Root/INSTALLER/UPDATER/" & versione & "/updateinfo.txt --reload")

            Button5.Text = "Salvato"
            Button5.Enabled = False
            versionecorrente = versione
        Catch ep As Exception
            MsgBox("Errore durante la scrittura dei file d'aggiornamento!" & vbCrLf & ep.Message, MsgBoxStyle.Critical, "Errore!")
        End Try
    End Sub
End Class