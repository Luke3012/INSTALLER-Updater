Imports System.Threading
Imports System.IO
Public Class install
    ' Cose per il pannello
    Dim drag As Boolean
    Dim mousex As Integer
    Dim mousey As Integer
    Private Sub panel_MouseDown() Handles Me.MouseDown, stato.MouseDown, Immagine.MouseDown, Label1.MouseDown
        drag = True
        mousex = Cursor.Position.X - Me.Left
        mousey = Cursor.Position.Y - Me.Top
        Cursor = Cursors.SizeAll
    End Sub
    Private Sub panel_MouseMove() Handles Me.MouseMove, stato.MouseMove, Immagine.MouseMove, Label1.MouseMove
        If drag Then
            Me.Top = Cursor.Position.Y - mousey
            Me.Left = Cursor.Position.X - mousex
        End If
    End Sub
    Private Sub panel_MouseUp() Handles Me.MouseUp, stato.MouseUp, Immagine.MouseUp, Label1.MouseUp
        drag = False
        Cursor = Cursors.Default
    End Sub
    ' Fine cose per il pannello

    Public chiudisino As Boolean = False
    Private Sub Chiusura(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If Not chiudisino Then e.Cancel = True
    End Sub

    Dim thread As New Thread(AddressOf Threadinstall)
    Private Sub Threadinstall()
        Try
            Dim updatedownload As New ProcessStartInfo With {
            .FileName = ("updatedownload.bat"),
            .WorkingDirectory = Application.StartupPath,
            .WindowStyle = ProcessWindowStyle.Hidden
            }
            Dim i As Process = Process.Start(updatedownload)
            If Not i.HasExited Then
                i.WaitForExit()
            End If
        Catch
        End Try
        afterdownload()
    End Sub

    Dim cur As Integer = 0
    Dim max As Integer = 0
    Dim maxHeight As Integer
    Private Sub Install_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        chiudisino = False

        'Adatta il Form alla grandezza giusta
        maxHeight = Height
        Height = Label2.Bottom + ((RichTextBox2.Top - Label2.Bottom) / 2)
        CenterToScreen()

        'Imposta il testo
        Try
            Dim lines() As String = IO.File.ReadAllLines(Application.StartupPath & "\changelogdownload.txt")
            Label1.Text = "Aggiornamento INSTALLER in corso ... (" & lines(0).ToLower & ")"
        Catch
        End Try

        cur = 0
        max = 20
        message = "Inizializzo l'Aggiornamento ..."
        Timer3.Start()
        Try
            RichTextBox2.Text = My.Computer.FileSystem.ReadAllText(Application.StartupPath & "\changelogdownload.txt", System.Text.Encoding.Default)
            Try
                File.Copy(Application.StartupPath & "\changelog.txt", Application.StartupPath & "\changelogtemp.txt", True)
                Dim changelogwriter As New StreamWriter(Application.StartupPath & "\changelog.txt", False, System.Text.Encoding.Default)
                changelogwriter.WriteLine("-----------------------------")
                changelogwriter.WriteLine(RichTextBox2.Text)
                changelogwriter.Close()
                RichTextBox2.Text = My.Computer.FileSystem.ReadAllText(Application.StartupPath & "\changelogtemp.txt", System.Text.Encoding.Default)
                Dim changelogwriter2 As New StreamWriter(Application.StartupPath & "\changelog.txt", True, System.Text.Encoding.Default)
                changelogwriter2.WriteLine(RichTextBox2.Text)
                changelogwriter2.Close()
                RichTextBox2.Text = My.Computer.FileSystem.ReadAllText(Application.StartupPath & "\changelogdownload.txt", System.Text.Encoding.Default)
            Catch
                RichTextBox2.Text = My.Computer.FileSystem.ReadAllText(Application.StartupPath & "\changelogdownload.txt", System.Text.Encoding.Default)
                Dim changelogwriter2 As New StreamWriter(Application.StartupPath & "\changelog.txt", False, System.Text.Encoding.Default)
                changelogwriter2.WriteLine("-----------------------------")
                changelogwriter2.WriteLine(RichTextBox2.Text)
                changelogwriter2.Close()
            End Try
        Catch
        End Try
        uno = False
        due = False
        tre = False
        Try
            If File.Exists(Application.StartupPath & "\download.txt") Then File.Delete(Application.StartupPath & "\download.txt")
        Catch
        End Try
        Try
            If File.Exists(Application.StartupPath & "\install.txt") Then File.Delete(Application.StartupPath & "\install.txt")
        Catch
        End Try
        Try
            If File.Exists(Application.StartupPath & "\done.txt") Then File.Delete(Application.StartupPath & "\done.txt")
        Catch
        End Try
        Try
            If File.Exists(Application.StartupPath & "\finish.txt") Then File.Delete(Application.StartupPath & "\finish.txt")
        Catch
        End Try
        thread.Start()
        Timer1.Start()
    End Sub
    Private Delegate Sub afdown()
    Private Sub afterdownload()
        If Me.InvokeRequired() Then
            Me.BeginInvoke(New afdown(AddressOf afterdownload))
        End If
        thread.Abort()
        thread.Join()
        Timer1.Stop()
        Timer3.Stop()
        chiudisino = True

        If File.Exists(Application.StartupPath & "\done.txt") And File.Exists(Application.StartupPath & "\install.txt") = False Then
            If File.Exists(Application.StartupPath & "\finish.txt") Then File.Delete(Application.StartupPath & "\finish.txt")
            ProgressBar1.Value = 100
            Dim upgradedetreader As New StreamReader(Application.StartupPath & "\upgradedet.txt")
            If upgradedetreader.ReadLine = "yes" Then
                checkagain.Show()
                message = "Controllo altri Aggiornamenti ..."
                stato.Text = "[100%] " & message
            Else
                done.Show()
                If File.Exists(Application.StartupPath & "\fastupdate.txt") Then
                    Try
                        File.Delete(Application.StartupPath & "\fastupdate.txt")
                        done.Button1.PerformClick()
                        Exit Sub
                    Catch
                    End Try
                End If
                Close()
            End If
            upgradedetreader.Close()
        Else
            done.Text = "INSTALLAZIONE FALLITA"
            done.Show()
            done.aggiornamentofallito()
            Close()
        End If
    End Sub
    Dim uno As Boolean
    Dim due As Boolean
    Dim tre As Boolean
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            If File.Exists(Application.StartupPath & "\download.txt") Then
                message = "Scarico l'Aggiornamento ..."
                If uno = False Then
                    cur = 19
                    max = 50
                    uno = True
                End If
            End If
            If File.Exists(Application.StartupPath & "\install.txt") Then
                File.Delete(Application.StartupPath & "\download.txt")
                message = "Installo l'Aggiornamento ..."
                If due = False Then
                    cur = 49
                    max = 80
                    due = True
                End If
            End If
            If File.Exists(Application.StartupPath & "\finish.txt") Then
                File.Delete(Application.StartupPath & "\install.txt")
                message = "Applico gli Ultimi Aggiustamenti ..."
                If tre = False Then
                    cur = 79
                    max = 99
                    tre = True
                End If
            End If
        Catch
        End Try
    End Sub

    Dim message As String
    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        If cur < max Then
            cur += 1
            stato.Text = "[" & cur & "%] " & message
            ProgressBar1.Value = cur
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click, Label2.Click
        If Height <> maxHeight Then
            Button1.BackgroundImage = My.Resources.up
            Height = maxHeight
            Label2.Text = "Nascondi"
        Else
            Button1.BackgroundImage = My.Resources.down
            Height = Label2.Bottom + ((RichTextBox2.Top - Label2.Bottom) / 2)
            Label2.Text = "Mostra"
        End If
    End Sub
    Private Sub Label2_MouseEnter(sender As Object, e As EventArgs) Handles Label2.MouseEnter
        Label2.BackColor = Color.FromArgb(255, 231, 231, 231)
        Button1.BackColor = Label2.BackColor
    End Sub
    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        Label2.BackColor = Color.FromArgb(255, 231, 231, 231)
    End Sub
    Private Sub Label2_MouseLeave(sender As Object, e As EventArgs) Handles Label2.MouseLeave, Button1.MouseLeave
        Label2.BackColor = Color.Transparent
        Button1.BackColor = Label2.BackColor
    End Sub
End Class