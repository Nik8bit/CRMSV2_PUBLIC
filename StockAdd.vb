Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.Text.RegularExpressions

Public Class StockAdd
    Public databaseConn As New SQLiteConnection
    Public databaseCmd As New SQLiteCommand
    Public dataTable As New DataTable
    Public databaseReader As SQLite.SQLiteDataReader
    Public Property GuiMode As String
    Public Empty_Flag As Int16 = 0
    Dim DbError = 0

    Private Sub StockAdd_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MainForm.MenuStrip.Enabled = False
        ChannelDetails.Enabled = False
        StockDetails.Enabled = False
        SettingsForm.Enabled = False

        Dim DBReg As RegistryKey
        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")
        databaseConn = New SQLiteConnection("Data Source=" + DBReg_DBPath + ";Version=3")

        '=======================AUTOCOMPLETE MAKE====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT MAKE FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                ComboBox_MAKE.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        ComboBox_MAKE.SelectedIndex = 0
        dataTable.Reset()


        '=======================AUTOCOMPLETE MODEL====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT MODEL FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                ComboBox_MODEL.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        ComboBox_MODEL.SelectedIndex = 0
        dataTable.Reset()



        '=======================AUTOCOMPLETE WARRANTY IN====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT WARRANTYIN FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                ComboBox_WARRIN.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        ComboBox_WARRIN.SelectedIndex = 0
        dataTable.Reset()
        '=======================AUTOCOMPLETE WARRANTY IN====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT WARRANTYIN FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                ComboBox_WARRIN.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        ComboBox_WARRIN.SelectedIndex = 0
        dataTable.Reset()


        '=======================AUTOCOMPLETE SERVER TYPE====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT SERVERTYPE FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                If Not dataTable.Rows(i).Item(0) = "FTA" Then
                    ComboBox_SERVERTYPE.Items.Add(dataTable.Rows(i).Item(0))
                End If
            End If
        Next
        ComboBox_SERVERTYPE.SelectedIndex = 0
        dataTable.Reset()


        '=======================AUTOCOMPLETE STB TYPE====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT STBTYPE FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                If Not dataTable.Rows(i).Item(0) = "FTA" Then
                    ComboBox_STBTYPE.Items.Add(dataTable.Rows(i).Item(0))
                End If
            End If
        Next
        ComboBox_STBTYPE.SelectedIndex = 0
        dataTable.Reset()


        '=======================AUTOCOMPLETE STB TYPE====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT EZMODEL FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                If Not dataTable.Rows(i).Item(0) = "FTA" Then
                    ComboBox_EZYMODEL.Items.Add(dataTable.Rows(i).Item(0))
                End If
            End If
        Next
        ComboBox_EZYMODEL.SelectedIndex = 0
        dataTable.Reset()









    End Sub

    Private Sub Button_ADD_Click(sender As Object, e As EventArgs) Handles Button_ADD.Click

        Dim N_PO, N_INVOICE, N_PRICE, N_MAKE, N_MODEL, N_PURCHASEDATE, N_BATNO, N_BATDATE, N_WARRIN, N_WARRPER, N_SERVERTYPE, N_STBTYPE, N_EZYMODEL As String


        N_PO = TextBox_PO.Text
        N_INVOICE = TextBox_INVOICE.Text
        N_PRICE = TextBox_PRICE.Text
        N_MAKE = ComboBox_MAKE.Text
        N_MODEL = ComboBox_MODEL.Text

        Dim DtDt As Date
        DtDt = DateTimePicker_PD.Value
        N_PURCHASEDATE = DtDt.ToString("dd'/'MM'/'yy")
        N_BATNO = TextBox_BATCHNO.Text
        DtDt = DateTimePicker_BD.Value
        N_BATDATE = DtDt.ToString("dd'/'MM'/'yy")
        N_WARRIN = ComboBox_WARRIN.Text
        N_WARRPER = TextBox_WARPERIOD.Text
        N_SERVERTYPE = ComboBox_SERVERTYPE.Text
        N_STBTYPE = ComboBox_STBTYPE.Text
        N_EZYMODEL = ComboBox_EZYMODEL.Text



        Dim Msgbox_Confirm As DialogResult = MsgBox("Do you wish to continue?", MsgBoxStyle.YesNo, "Prompt")
        If Msgbox_Confirm = DialogResult.Yes Then

            If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
            databaseCmd.Connection = databaseConn
            Dim AddQuery = "INSERT INTO STBSTOCK (PO, INVOICE, PRICE, MAKE, MODEL, PURCHASEDATE, BATCHNO, BATCHDATE, WARRANTYIN, WARRANTYPERIOD, SERVERTYPE, STBTYPE, " &
                "EZMODEL) VALUES ('" + N_PO + "', '" + N_INVOICE + "', '" + N_PRICE + "" &
                "', '" + N_MAKE + "', '" + N_MODEL + "', '" + N_PURCHASEDATE + "', '" + N_BATNO + "', '" + N_BATDATE + "', '" + N_WARRIN + "', '" + N_WARRPER + "', '" + N_SERVERTYPE &
                "', '" + N_STBTYPE + "', '" + N_EZYMODEL + "' )"

            Dim command1 As New SQLiteCommand(AddQuery, databaseConn)


            Dim commandLog As New SQLiteCommand("INSERT INTO EDITLOG(TIME,OPERATION,DATA) SELECT (DateTime('now','localtime')), 'STBADD'" &
                                                ", printf('%s:-%s:-%s', '" + N_MAKE + "', '" + N_MODEL + "' ,'" + N_PO + "')", databaseConn)
            Dim ChmodStat As Integer
            Try
                commandLog.ExecuteNonQuery()
                ChmodStat = command1.ExecuteNonQuery()
                databaseReader.Close()
                databaseConn.Close()
            Catch exception As Exception
                'MessageBox.Show(String.Format("Error: {0}", exception.Message)) '========================================DELETE THIS
                MsgBox("Something Went wrong", MsgBoxStyle.Critical, "Error")
                Return
            End Try
            If ChmodStat = 1 Then MsgBox("STB Added Succesfully", MsgBoxStyle.Information, "Success")

            If Not ChmodStat = 1 Then MsgBox("Something went bad", MsgBoxStyle.Critical, "Error")
            Me.Close()
            StockDetails.PopulateDB()
            StockDetails.Enabled = True

        End If

    End Sub

    Private Sub StockAdd_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ChannelDetails.Enabled = True
        StockDetails.Enabled = True
        SettingsForm.Enabled = True
        MainForm.MenuStrip.Enabled = True
    End Sub
End Class