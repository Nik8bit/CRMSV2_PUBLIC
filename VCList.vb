Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.IO



Public Class VCList
    Public databaseConn As New SQLiteConnection
    Public databaseCmd As New SQLiteCommand
    Public dataTable As New DataTable
    Public databaseReader As SQLite.SQLiteDataReader
    Dim DBReg As RegistryKey
    Private DbError As Integer

    Private Sub VCList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Normal
        MainForm.Refresh()
        Dim appPath As String = My.Application.Info.DirectoryPath
        Directory.SetCurrentDirectory(appPath)

        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("VCDB")

        If Not File.Exists(DBReg_DBPath) Then
            Dim myStream As Stream
            myStream = File.Create(DBReg_DBPath)
            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End If


        If File.Exists(DBReg_DBPath) Then
            databaseConn = New SQLiteConnection("Data Source=" + DBReg_DBPath + ";Version=3")
            databaseConn.Open()
            databaseCmd.Connection = databaseConn

        Else
            'MsgBox("DB not exists")
            Me.BeginInvoke(New MethodInvoker(AddressOf CloseIt))
            Return
        End If
        ToolStripStatusLabel_VCDBPATH.Text = "Loaded DB: " + DBReg_DBPath




        '========================================Date Read========================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT PARAM1 FROM MISC WHERE OPERATION = 'VCDATE'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            Label_Date.Text = "Date: " + dataTable.Rows(0).Item(0)

        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
            'System.Environment.Exit(0)

        End Try

        dataTable.Reset()


        '========================================PrevCount Read========================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT PARAM1 FROM MISC WHERE OPERATION = 'VCPCOUNT'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            Label_PREVCOUNT.Text = "Previous: " + dataTable.Rows(0).Item(0)

        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
            'System.Environment.Exit(0)

        End Try

        dataTable.Reset()




        '========================================COUNT Read========================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT COUNT(*) FROM VC"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            Label_Total.Text = "Total: " + dataTable.Rows(0).Item(0).ToString
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
            'System.Environment.Exit(0)
        End Try
        dataTable.Reset()


        '========================================COUNT DIFF READ========================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT COUNT (VCNUM)-(SELECT PARAM1 FROM MISC WHERE OPERATION = 'VCPCOUNT') FROM VC"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            Label_DIFF.Text = "Diff: " + dataTable.Rows(0).Item(0).ToString
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
            'System.Environment.Exit(0)
        End Try
        dataTable.Reset()



















        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT VCNUM FROM VC"

        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            Me.Close()
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try

        DataGridView_VC.DataSource = dataTable


        TextBox_VCSearch.Select()



    End Sub



    Private Sub TextBox_VCSearch_TextChanged(sender As Object, e As EventArgs) Handles TextBox_VCSearch.TextChanged
        If TextBox_VCSearch.Text.Contains("'") Then TextBox_VCSearch.Text = ""
        PopulateDB()
    End Sub
    Public Sub PopulateDB()
        Dim Ppl_VCNUM, Ppl_AnyStr As String
        Ppl_VCNUM = TextBox_VCSearch.Text

        If Ppl_VCNUM = "" Then Ppl_VCNUM = "%"

        If CheckBox_ANY.Checked Then
            Ppl_AnyStr = "%"
        Else
            Ppl_AnyStr = ""
        End If

        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn


        databaseCmd.CommandText = "SELECT VCNUM FROM VC WHERE VCNUM LIKE '" + Ppl_AnyStr + Ppl_VCNUM + "%'"



        dataTable.Clear()
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            DataGridView_VC.DataSource = dataTable
        Catch ex As Exception
            Dim DbError As Integer
            DbError = 1
        End Try
    End Sub

    Private Sub Button_UPLOAD_Click(sender As Object, e As EventArgs) Handles Button_UPLOAD.Click


        Dim openFileDialog1 As OpenFileDialog = New OpenFileDialog
        openFileDialog1.Title = "Please select a VC List file"
        openFileDialog1.InitialDirectory = "C:\"
        openFileDialog1.Filter = "VC Files (*.txt)|*.txt"
        If openFileDialog1.ShowDialog() = DialogResult.OK Then
        End If

        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("VCDB")





        If File.Exists(openFileDialog1.FileName) Then
            If File.Exists(DBReg_DBPath) Then
                databaseConn.Close()
                Dim Exec_arg As String = """" + openFileDialog1.FileName + """" + " " + """" + DBReg_DBPath + """"
                Try
                    Process.Start(My.Application.Info.DirectoryPath + "\VCwritter.exe", Exec_arg)
                    MsgBox("VC List Uploaded." + vbCrLf + "Please reopen VC list")
                    Me.Close()
                Catch
                    MsgBox("Cannot execute VC writter" & Chr(10) & "Please (Re)Install CRMS", MsgBoxStyle.Exclamation, "Error")
                End Try

            Else
                Dim myStream As Stream
                Dim saveFileDialog1 As New SaveFileDialog()

                saveFileDialog1.Filter = "VCDB file (*.vcdb)|*.vcdb"
                saveFileDialog1.FilterIndex = 2
                saveFileDialog1.RestoreDirectory = True
                saveFileDialog1.CheckPathExists = True

                If saveFileDialog1.ShowDialog() = DialogResult.OK Then
                    myStream = saveFileDialog1.OpenFile()
                    If (myStream IsNot Nothing) Then
                        DBReg.SetValue("VCDB", saveFileDialog1.FileName)
                        myStream.Close()
                    End If
                    Dim Exec_arg As String = """" + openFileDialog1.FileName + """" + " " + """" + DBReg_DBPath + """"
                    Try
                        Process.Start(My.Application.Info.DirectoryPath + "\VCwritter.exe", Exec_arg)
                        MsgBox("VC List Uploaded." + vbCrLf + "Please reopen VC list")
                        Me.Close()
                    Catch
                        MsgBox("Cannot execute VC writter" & Chr(10) & "Please (Re)Install CRMS", MsgBoxStyle.Exclamation, "Error")
                    End Try
                End If


                MsgBox("DB not exists")
                Me.Close()
                'Me.BeginInvoke(New MethodInvoker(AddressOf CloseIt))
                Return
            End If
        End If
















        'Dim filename As String = "C:\Users\Furiosa\Desktop\white.txt"
        'Dim allLines As String() = File.ReadAllLines(filename)

        'Dim query As String = "INSERT INTO VC VALUES (@VCNUM, @CAS)"
        'If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        'databaseCmd.Connection = databaseConn
        'databaseCmd.CommandText = query
        'Dim cmdDelVC As New SQLiteCommand
        'cmdDelVC.Connection = databaseConn
        'cmdDelVC.CommandText = ("DELETE FROM VC WHERE 1")
        'cmdDelVC.ExecuteNonQuery()

        'MsgBox("Start")
        'Dim cmdInsertVC As New SQLiteCommand(".import 'C:\Users\Furiosa\Desktop\white.txt' VC", databaseConn)
        'cmdInsertVC.ExecuteNonQuery()

        'For Each line In allLines
        '    Dim VCNUM As String
        '    VCNUM = line
        '    Dim cmdInsertVC As New SQLiteCommand("INSERT INTO VC (VCNUM, CAS) VALUES ('" + VCNUM + "', 'GOS')", databaseConn)
        '    cmdInsertVC.ExecuteNonQuery()

        'Next

    End Sub

    Private Sub CloseIt()
        Me.Close()
    End Sub

    Private Sub VCList_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

        If databaseConn.State = ConnectionState.Open Then
            'databaseReader.Close() 'Cause Error when no DB
            databaseConn.Close()
        End If



    End Sub

    Private Sub CheckBox_ANY_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_ANY.CheckedChanged
        PopulateDB()
    End Sub
End Class