Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.IO
Imports System.Net

Imports System.Environment
Imports System.Reflection
Imports System.Threading
Imports System.Text.RegularExpressions
Imports System.Text

Public Class ChannelDetails
    Public databaseConn As New SQLiteConnection
    Public databaseCmd As New SQLiteCommand
    Public dataTable As New DataTable
    Public databaseReader As SQLite.SQLiteDataReader
    Dim Var_AllowPopulate, Win_Loaded As Boolean
    Public Shared Count_Total_Items As String
    Dim DbError = 0

    Dim DBReg As RegistryKey
    Dim App_Settings_Reg As RegistryKey
    Public Global_Rowindex, Global_Columnindex
    ReadOnly AppdataDir = GetFolderPath(SpecialFolder.ApplicationData) & "\\NiksLab\\CRMS2"
    ReadOnly ChannelDetailIni = AppdataDir & "\\ColumnSize.ini"
    ReadOnly CheckboxIni = AppdataDir & "\\CheckBox.ini"




    Private Sub ChannelDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim appPath As String = My.Application.Info.DirectoryPath
        Directory.SetCurrentDirectory(appPath)

        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")
        Label_Loadeddb.Text = DBReg_DBPath

        If File.Exists(DBReg_DBPath) Then
            databaseConn = New SQLiteConnection("Data Source=" + DBReg_DBPath + ";Version=3;")
        Else
            MsgBox("DB not exists")
            Me.BeginInvoke(New MethodInvoker(AddressOf CloseIt))
            Return
        End If




        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")
        Dim App_Settings_RememberState As String = App_Settings_Reg.GetValue("RememState", "0")
        Dim App_Settings_Maximize As String = App_Settings_Reg.GetValue("Maximized", "0")


        If App_Settings_RememberState = 1 Then
            If App_Settings_Maximize = 1 Then
                Me.WindowState = FormWindowState.Maximized
            End If
        End If

        Dim ToolTip1 As ToolTip = New ToolTip()

        ToolTip1.AutoPopDelay = 5000
        ToolTip1.InitialDelay = 1000
        ToolTip1.ReshowDelay = 500

        'ToolTip1.SetToolTip(Me.CheckBox_MaxBR, "Maximum Alloted Bitrate in TS")
        ToolTip1.SetToolTip(Me.CheckBox_CBR, "Current Total Bitrate in TS")
        ToolTip1.SetToolTip(Me.CheckBox_TS, "TS and Frequency")
        ToolTip1.SetToolTip(Me.CheckBox_STATE, "Current State of Channel")
        ToolTip1.SetToolTip(Me.CheckBox_SAT, "Satellite")
        ToolTip1.SetToolTip(Me.CheckBox_CAS2AC, "Channel Type")


        Var_AllowPopulate = False
        Combo_Search.Items.Add("NAME")
        Combo_Search.Items.Add("LCN")
        Combo_Search.Items.Add("CHANNEL ID")
        Combo_Search.Items.Add("MULTICAST IP")
        Combo_Search.Items.Add("MULTICAST PORT")
        Combo_Search.Items.Add("ENCODER IP")
        Combo_Search.Items.Add("FREQUENCY AND TS")
        Combo_Search.Items.Add("MPTS")
        Combo_Search.Items.Add("PMT")
        Combo_Search.Items.Add("PCR")
        Combo_Search.Items.Add("VPID")
        Combo_Search.Items.Add("APID")
        Combo_Search.Items.Add("SATELLITE")
        Combo_Search.Items.Add("TP")
        Combo_Search.Items.Add("RACK")
        Combo_Search.Items.Add("BROADCASTER")
        Combo_Search.Items.Add("PACKAGES")
        Combo_Search.Items.Add("RATE")
        Combo_Search.Items.Add("CAS 1 PID")
        Combo_Search.Items.Add("CAS 2 PID")
        Combo_Search.Items.Add("DISH")
        Combo_Search.Items.Add("IRD SERIAL")
        Combo_Search.Items.Add("IRD VC")
        Combo_Search.Items.Add("ADDED DATE")
        Combo_Search.Items.Add("BOUQUET NO")
        Combo_Search.Items.Add("BOUQUET NAME")
        Combo_Search.Items.Add("PD NUMBER")
        Combo_Search.Items.Add("RF CABLE")
        Combo_Search.Items.Add("MANAGE CABLE")
        Combo_Search.Items.Add("DATA CABLE")
        Combo_Search.Items.Add("SWITCH")
        Combo_Search.Items.Add("CAS 1 AC")
        Combo_Search.Items.Add("CAS 2 AC")
        Combo_Search.Items.Add("CAS 1 ECM")
        Combo_Search.Items.Add("CAS 2 ECM")
        Combo_Search.SelectedItem = "NAME"

        Combo_HDSD.Items.Add("ANY")
        Combo_HDSD.SelectedIndex = 0

        Combo_TVRADIO.Items.Add("ANY")
        Combo_TVRADIO.SelectedIndex = 0


        ComboBox_Scramble.Items.Add("ANY")
        ComboBox_Scramble.Items.Add("YES")
        ComboBox_Scramble.Items.Add("NO")
        ComboBox_Scramble.SelectedIndex = 0

        Combo_EncoderType.Items.Add("ANY")
        'Combo_EncoderType.Items.Add("SD")
        'Combo_EncoderType.Items.Add("HD")
        'Combo_EncoderType.Items.Add("IRD")
        Combo_EncoderType.SelectedIndex = 0

        ComboBox_PayFta.Items.Add("ANY")
        ComboBox_PayFta.Items.Add("PAY")
        ComboBox_PayFta.Items.Add("FTA")
        ComboBox_PayFta.SelectedIndex = 0


        ComboBox_State.Items.Add("ANY")
        ComboBox_State.Items.Add("UP")
        ComboBox_State.Items.Add("DOWN")
        ComboBox_State.SelectedIndex = 0

        Combo_Codec.Items.Add("ANY")
        Combo_Codec.SelectedIndex = 0
        EnableDoubleBuffered(DataGridView1) ' Added to Speedup Datagridview

        FormDDdatas()




    End Sub

    Private Sub FormDDdatas()
        Dim CategoryAcList As New AutoCompleteStringCollection()
        With TextBox_Category
            .AutoCompleteCustomSource = CategoryAcList
            .AutoCompleteMode = AutoCompleteMode.SuggestAppend
            .AutoCompleteSource = AutoCompleteSource.CustomSource
        End With
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT CATEGORY FROM CR"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            For i = 0 To dataTable.Rows.Count - 1
                CategoryAcList.Add(dataTable.Rows(i).Item(0))
            Next
        Catch exception As Exception
            'Me.Close()
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try

        dataTable.Reset()



        '====================================CHTYPE=========
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT CHTYPE FROM CR"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            For i = 0 To dataTable.Rows.Count - 1
                If Not dataTable.Rows(i).Item(0) = "" Then
                    Combo_HDSD.Items.Add(dataTable.Rows(i).Item(0))
                End If
            Next
        Catch exception As Exception

            'Me.DialogResult = Windows.Forms.DialogResult.Cancel
            'Me.BeginInvoke(New MethodInvoker(AddressOf Me.CloseMe))
            'Me.Close()
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
            'System.Environment.Exit(0)

        End Try

        dataTable.Reset()



        '====================================CODEC=========
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT CODEC FROM CR"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            For i = 0 To dataTable.Rows.Count - 1
                If Not dataTable.Rows(i).Item(0) = "" Then
                    Combo_Codec.Items.Add(dataTable.Rows(i).Item(0))
                End If
            Next
        Catch exception As Exception

            'Me.DialogResult = Windows.Forms.DialogResult.Cancel
            'Me.BeginInvoke(New MethodInvoker(AddressOf Me.CloseMe))
            'Me.Close()
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
            'System.Environment.Exit(0)

        End Try

        dataTable.Reset()

        '====================================TV RADIO=========
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT TVRADIO FROM CR"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            For i = 0 To dataTable.Rows.Count - 1
                If Not dataTable.Rows(i).Item(0) = "" Then
                    Combo_TVRADIO.Items.Add(dataTable.Rows(i).Item(0))
                End If
            Next
        Catch exception As Exception

            'Me.DialogResult = Windows.Forms.DialogResult.Cancel
            'Me.BeginInvoke(New MethodInvoker(AddressOf Me.CloseMe))
            'Me.Close()
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
            'System.Environment.Exit(0)

        End Try

        dataTable.Reset()


        '====================================ENCTYPE=========
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT ENCTYPE FROM CR"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            For i = 0 To dataTable.Rows.Count - 1
                If Not dataTable.Rows(i).Item(0) = "" Then
                    Combo_EncoderType.Items.Add(dataTable.Rows(i).Item(0))
                End If
            Next
        Catch exception As Exception
            'Me.Close()
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try

        dataTable.Reset()
        databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT CHID, LCN, CHNAME, CATEGORY, BQNO, BQNAME, FREQTS, NMSIP, ENCNO, ENCPORT, ENCTYPE, MCASTIP, " &
"MCASTPORT, PDNO, RFCBL, MGMTCBL, DATACBL, SWITCH, SATELLITE, TP, DISH, RACK, MTS, ALBR, PMT, PCR, VPID, APID,TVRADIO, CODEC, STATE, PAY, BROADCASTER, PACKAGES, RATE, CAS1PID, " &
"CAS2PID, CAS1AC, CAS2AC, IRDSER, IRDVC, ADDDATE, CHTYPE, SCRAMBLE, CAS1ECM, CAS2ECM FROM CR ORDER BY LCN ASC"
        Try
            databaseReader = databaseCmd.ExecuteReader

            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            'Me.Close()
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try

        DataGridView1.DataSource = dataTable
        CheckBoxManage("Load")
        _UpdateDatagrid()
        TextBox_Name.Select()
        Var_AllowPopulate = True
        Count_Total_Items = dataTable.Rows.Count
        Label_Count.Text = DataGridView1.RowCount.ToString + " of " + Count_Total_Items
    End Sub











    Private Sub _UpdateDatagrid()
        With DataGridView1
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            '.RowHeadersVisible = False
            .RowHeadersWidth = 25
            .Columns(0).Width = 40  'SID
            .Columns(0).HeaderCell.Value = "SID"
            .Columns(1).Width = 40  'LCN
            .Columns(1).HeaderCell.Value = "LCN"
            .Columns(2).HeaderCell.Value = "CHANNEL NAME"
            .Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            .Columns(3).HeaderCell.Value = "CATEGORY"
            .Columns(4).HeaderCell.Value = "BOUQUET NO"
            '.Columns(4).Visible = 0
            ' .Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns(5).HeaderCell.Value = "BOUQUET NAME"
            .Columns(5).Width = 35
            '.Columns(6).HeaderCell.Value = "Curr Total Bitrate inTS"
            '.Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter
            '.Columns(6).Width = 40
            .Columns(6).HeaderCell.Value = "TS & FREQUENCY"
            .Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            .Columns(6).Width = 90
            .Columns(7).HeaderCell.Value = "MANAGEMENT IP"
            .Columns(7).Width = 20
            .Columns(8).HeaderCell.Value = "ENCODER NO"
            .Columns(8).Width = 20
            .Columns(9).HeaderCell.Value = "ENCODER PORT"
            .Columns(9).Width = 20
            .Columns(9).DefaultCellStyle.Format = "t"
            .Columns(10).HeaderCell.Value = "ENCODER TYPE"
            .Columns(10).Width = 30
            .Columns(11).HeaderCell.Value = "MULTICAST IP"
            .Columns(11).DefaultCellStyle.BackColor = Color.Aquamarine
            .Columns(11).Width = 80
            .Columns(12).HeaderCell.Value = "MULTICAST PORT"
            .Columns(12).Width = 35
            .Columns(12).Width = 60 '
            .Columns(13).HeaderCell.Value = "PD NO"
            .Columns(14).HeaderCell.Value = "RF CABLE"
            .Columns(14).Width = 30
            .Columns(15).HeaderCell.Value = "MGMT CABLE"
            .Columns(15).Width = 35
            .Columns(16).HeaderCell.Value = "DATA CABLE"
            .Columns(16).Width = 35
            .Columns(17).HeaderCell.Value = "SWITCH"
            .Columns(17).Width = 35
            .Columns(18).HeaderCell.Value = "SATELLITE"
            .Columns(18).Width = 35
            .Columns(19).Width = 100
            .Columns(19).HeaderCell.Value = "TP"
            .Columns(20).HeaderCell.Value = "DISH"
            .Columns(21).HeaderCell.Value = "RACK"
            .Columns(21).Width = 35
            .Columns(22).HeaderCell.Value = "MPTS/SPTS"
            .Columns(22).Width = 40
            .Columns(23).HeaderCell.Value = "BITRATE"
            .Columns(24).HeaderCell.Value = "PMT"
            .Columns(24).Width = 35
            .Columns(25).HeaderCell.Value = "PCR"
            .Columns(26).HeaderCell.Value = "VPID"
            .Columns(26).Width = 35
            .Columns(27).HeaderCell.Value = "APID"
            .Columns(27).Width = 35


            .Columns(28).HeaderCell.Value = "TV/RADIO"


            .Columns(29).HeaderCell.Value = "CODEC"
            .Columns(30).HeaderCell.Value = "STATE"
            .Columns(31).HeaderCell.Value = "PAY"
            .Columns(32).HeaderCell.Value = "BROADCASTER"
            .Columns(33).HeaderCell.Value = "PACKAGES"
            .Columns(34).HeaderCell.Value = "RATE"
            .Columns(35).HeaderCell.Value = "CAS 1 PID"
            .Columns(36).HeaderCell.Value = "CAS 2 PID"
            .Columns(37).HeaderCell.Value = "CAS 1 AC"
            .Columns(38).HeaderCell.Value = "CAS 2 AC"
            .Columns(39).HeaderCell.Value = "IRD SERIAL"
            .Columns(40).HeaderCell.Value = "IRD VC"
            .Columns(41).HeaderCell.Value = "ADDED DATE"
            .Columns(42).HeaderCell.Value = "HD/SD"
            .Columns(43).HeaderCell.Value = "SCRAMBLED"
            .Columns(44).HeaderCell.Value = "CAS1 ECM"
            .Columns(45).HeaderCell.Value = "CAS2 ECM"
        End With
        ReadColumnsize(DataGridView1.ColumnCount)
        'cwid = DataGridView1.Columns(26).Width
        'MsgBox("dd" & cwid, MsgBoxStyle.Information, "f")
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox_Name.TextChanged
        If TextBox_Name.Text.Contains("'") Then TextBox_Name.Text = ""
        PopulateDB()
    End Sub

    Public Sub PopulateDB()

        Dim Ppl_Keyword, Ppl_SrchColumn, Ppl_Category, Ppl_EncNo, Ppl_CHtype, Ppl_EncPort, Ppl_EncType, Ppl_AnyStr, Ppl_Chstate, Ppl_Codec, Ppl_TVradio, Ppl_Scramble, Ppl_PayFta As String
        Ppl_Keyword = TextBox_Name.Text
        Ppl_Category = TextBox_Category.Text
        Ppl_EncNo = TextBoxEncoderNo.Text
        Ppl_Codec = Combo_Codec.Text
        Ppl_CHtype = Combo_HDSD.Text
        Ppl_TVradio = Combo_TVRADIO.Text
        Ppl_EncPort = TextBox_EncoderPort.Text
        Ppl_EncType = Combo_EncoderType.Text
        Ppl_Scramble = ComboBox_Scramble.Text
        Ppl_PayFta = ComboBox_PayFta.Text
        Ppl_SrchColumn = _LookupTable(Combo_Search.Text)
        Ppl_Chstate = _LookupTable(ComboBox_State.Text)

        If Ppl_Keyword = "" Then Ppl_Keyword = "%"
        If Ppl_Category = "" Then Ppl_Category = "%"
        If Ppl_EncNo = "" Then Ppl_EncNo = "%"
        If Ppl_EncPort = "" Then Ppl_EncPort = "%"
        If Ppl_TVradio = "ANY" Then Ppl_TVradio = "%"
        If Ppl_Codec = "ANY" Then Ppl_Codec = "%"
        If Ppl_EncType = "ANY" Then Ppl_EncType = "%"
        If Ppl_CHtype = "ANY" Then Ppl_CHtype = "%"
        If Ppl_Scramble = "ANY" Then Ppl_Scramble = "%"
        If Ppl_PayFta = "ANY" Then Ppl_PayFta = "%"

        If CheckBox_KeywordAny.Checked Then
            Ppl_AnyStr = "%"
        Else
            Ppl_AnyStr = ""
        End If
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn


        'databaseCmd.CommandText = "SELECT CHID, LCN, CHNAME, CATEGORY, BQNO, BQNAME, FREQTS, NMSIP, ENCNO, ENCPORT, ENCTYPE, MCASTIP, " &
        '"MCASTPORT, PDNO, RFCBL, MGMTCBL, DATACBL, SWITCH, QPSK, DISH, RACK, MTS, ALBR, PMT, PCR, VPID, APID, CODEC, STATE, PAY, BROADCASTER, RATE, CAS1PID, " &
        '"CAS2PID, CAS1AC, CAS2AC, IRDSER, IRDVC, ADDDATE FROM CR WHERE " + Ppl_SrchColumn + " LIKE '" + Ppl_AnyStr + Ppl_Keyword + "%' AND ENCTYPE LIKE '" + Ppl_EncType + "'" +
        '" AND ENCNO LIKE '" + Ppl_EncNo + "'" + " AND CODEC LIKE '" + Ppl_Codec + "'" + " AND CATEGORY LIKE '%" + Ppl_Category + "%'" + " AND ENCPORT LIKE '" + Ppl_EncPort +
        '"' AND STATE LIKE '" + Ppl_Chstate + "' ORDER BY LCN ASC"
        databaseCmd.CommandText = "SELECT CHID, LCN, CHNAME, CATEGORY, BQNO, BQNAME, FREQTS, NMSIP, ENCNO, ENCPORT, ENCTYPE, MCASTIP, " &
        "MCASTPORT, PDNO, RFCBL, MGMTCBL, DATACBL, SWITCH, SATELLITE, TP, DISH, RACK, MTS, ALBR, PMT, PCR, VPID, APID, TVRADIO, CODEC, STATE, PAY, BROADCASTER, PACKAGES, RATE, CAS1PID, " &
        "CAS2PID, CAS1AC, CAS2AC, IRDSER, IRDVC, ADDDATE, CHTYPE, SCRAMBLE, CAS1ECM, CAS2ECM FROM CR WHERE " + Ppl_SrchColumn + " LIKE '" + Ppl_AnyStr + Ppl_Keyword + "%' AND ENCTYPE LIKE '" + Ppl_EncType + "'" +
        " AND ENCNO LIKE '" + Ppl_EncNo + "'" + " AND CODEC LIKE '" + Ppl_Codec + "'" + " AND CATEGORY LIKE '%" + Ppl_Category + "%'" + " AND ENCPORT LIKE '" + Ppl_EncPort + "' AND TVRADIO LIKE '" + Ppl_TVradio +
        "' AND STATE LIKE '" + Ppl_Chstate + "' AND CHTYPE LIKE'" + Ppl_CHtype + "' AND SCRAMBLE LIKE'" + Ppl_Scramble + "' AND PAY LIKE'" + Ppl_PayFta + "' ORDER BY LCN ASC"



        dataTable.Clear()
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            DataGridView1.DataSource = dataTable
        Catch ex As Exception
            DbError = 1
        End Try
        Label_Count.Text = DataGridView1.RowCount.ToString + " of " + Count_Total_Items
    End Sub

    Public Function _LookupTable(ByVal lookup_Input As String)
        Dim indexPop As Long
        Dim ArraySrc As String() = {"NAME", "LCN", "CHANNEL ID", "MULTICAST IP", "MULTICAST PORT", "ENCODER IP", "FREQUENCY AND TS", "MPTS",
         "PMT", "PCR", "VPID", "APID", "SATELLITE", "RACK", "ANY", "SD", "HD", "IRD", "UP", "DOWN", "BROADCASTER", "PACKAGES", "RATE", "CAS 1 PID", "CAS 2 PID",
         "CAS 1 AC", "CAS 2 AC", "BOUQUET NO", "BOUQUET NAME", "DISH", "PD NUMBER", "RF CABLE", "MANAGE CABLE", "DATA CABLE", "IRD SERIAL",
        "IRD VC", "ADDED DATE", "SWITCH", "CAS 1 ECM", "CAS 2 ECM"}

        Dim ArrayTGt As String() = {"CHNAME", "LCN", "CHID", "MCASTIP", "MCASTPORT", "NMSIP", "FREQTS", "MTS",
        "PMT", "PCR", "VPID", "APID", "SATELLITE", "RACK", "%", "SD", "HD", "IRD", "UP", "DOWN", "BROADCASTER", "PACKAGES", "RATE", "CAS1PID", "CAS2PID",
        "CAS1AC", "CAS2AC", "BQNO", "BQNAME", "DISH", "PDNO", "RFCBL", "MGMTCBL", "DATACBL", "IRDSER", "IRDVC", "ADDDATE", "SWITCH", "CAS1ECM", "CAS2ECM"}

        For indexPop = LBound(ArraySrc) To UBound(ArraySrc)
            If ArraySrc(indexPop) = lookup_Input Then
                Return ArrayTGt(indexPop)
            End If
        Next indexPop
        Return 0
    End Function

    Private Sub Combo_Search_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Combo_Search.SelectedIndexChanged
        If Var_AllowPopulate = True Then
            PopulateDB()
        End If


    End Sub

    Private Sub Combo_EncoderType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Combo_EncoderType.SelectedIndexChanged
        If Var_AllowPopulate = True Then
            PopulateDB()
        End If
    End Sub

    Private Sub TextBox_Category_TextChanged(sender As Object, e As EventArgs) Handles TextBox_Category.TextChanged
        If TextBox_Category.Text.Contains("'") Then TextBox_Category.Text = ""
        PopulateDB()
    End Sub

    Private Sub CheckBox_KeywordAny_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_KeywordAny.CheckedChanged
        PopulateDB()
        TextBox_Name.Select()
    End Sub

    Private Sub TextBoxEncoderNo_TextChanged(sender As Object, e As EventArgs) Handles TextBoxEncoderNo.TextChanged
        If TextBoxEncoderNo.Text.Contains("'") Then TextBoxEncoderNo.Text = ""
        PopulateDB()
    End Sub

    Private Sub TextBox_EncoderPort_TextChanged(sender As Object, e As EventArgs) Handles TextBox_EncoderPort.TextChanged
        If TextBox_EncoderPort.Text.Contains("'") Then TextBox_EncoderPort.Text = ""
        PopulateDB()
    End Sub

    Private Sub DataGridView1_KeyUp(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyUp, Combo_Search.KeyUp, Combo_EncoderType.KeyUp
        If e.KeyCode = Keys.Escape Then
            TextBox_Name.Text = ""
            TextBox_Name.Text = ""
            TextBox_Category.Text = ""
            TextBoxEncoderNo.Text = ""
            TextBox_EncoderPort.Text = ""
            TextBox_Name.Select()
            Combo_EncoderType.SelectedIndex = 0
        End If
    End Sub

    Private Sub ChannelDetails_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If DbError = 0 Then
            WriteColumnsize(DataGridView1.ColumnCount)
            CheckBoxManage("Save")
            If Me.WindowState = FormWindowState.Maximized Then
                App_Settings_Reg.SetValue("Maximized", "1")
            Else
                App_Settings_Reg.SetValue("Maximized", "0")
            End If
            Dispose()
        End If
    End Sub

    Private Sub DataGridView1_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentDoubleClick
        Dim mcast_arg As String
        If e.ColumnIndex = 11 Then
            'MsgBox(grid1.Rows(e.RowIndex).Cells(12).Value)
            mcast_arg = """" + "udp://@" + DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value + ":" + DataGridView1.Rows(e.RowIndex).Cells(12).Value + """"
            Try
                Process.Start("Potplayermini64", mcast_arg)
            Catch
                MsgBox("Cannot Open Potplayer" & Chr(10) & "Please (Re)Install PotPlayer", MsgBoxStyle.Exclamation, "Error")
            End Try

        ElseIf e.ColumnIndex = 7 Then
            mcast_arg = DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value
            Try
                Process.Start("Chrome", mcast_arg)
            Catch
                MsgBox("Cannot Open Chrome" & Chr(10) & "Please (Re)Install Chrome", MsgBoxStyle.Exclamation, "Error")
            End Try

        ElseIf e.ColumnIndex = 3 Then
            Dim Read_Cat As String
            Read_Cat = DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value
            TextBox_Category.Text = Read_Cat
            PopulateDB()
        End If
    End Sub

    Private Sub EditChannelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditChannelToolStripMenuItem.Click

        If Not MainForm.AdminPermission = 1 Then
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If


        If MainForm.AdminPermission = 1 Then
            'MsgBox(DataGridView1.SelectedCells(0).Value())
            'MsgBox(DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(0).Value) 'Get Channel ID
            ChannelEditor.MdiParent = MainForm
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            If DbError = 0 Then
                ChannelEditor.ChannelId = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(0).Value
                ChannelEditor.Show()
            Else
                Me.Enabled = True
            End If
        Else
            'MsgBox("No Admin Permission")
            'LoginWindow.MdiParent = MainForm
            'Me.WindowState = FormWindowState.Normal
            'Me.Enabled = False
            'LoginWindow.Show()
        End If


    End Sub

    Private Sub AddChannelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddChannelToolStripMenuItem.Click

        If Not MainForm.AdminPermission = 1 Then
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If

        If MainForm.AdminPermission = 1 Then
            ChannelEditor.MdiParent = MainForm
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            ChannelEditor.GuiMode = "ADD"
            ChannelEditor.Show()
        Else
            'MsgBox("No Admin Permission")
            'LoginWindow.MdiParent = MainForm
            'Me.WindowState = FormWindowState.Normal
            'Me.Enabled = False
            'LoginWindow.Show()
        End If
        Label_Count.Text = DataGridView1.RowCount.ToString + " of " + Count_Total_Items
    End Sub

    Private Sub DeleteChannelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteChannelToolStripMenuItem.Click

        If Not MainForm.AdminPermission = 1 Then
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If



        If MainForm.AdminPermission = 1 Then
            Dim D_CHID As String = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(0).Value
            Dim D_CHNAME As String = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(2).Value

            Dim Msgbox_Confirm As DialogResult = MsgBox("Do You want to delete " + D_CHNAME + "?" &
                                                        vbCrLf + "Action cannot be Undone.", MsgBoxStyle.YesNo, "Do you wish to continue?")
            If Msgbox_Confirm = DialogResult.Yes Then
                If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()

                Dim v1 As Integer
                Dim Backup As New SQLiteCommand("INSERT INTO CRDEL SELECT * FROM CR WHERE CHID = '" + D_CHID + "'", databaseConn)

                Dim commandLog As New SQLiteCommand("INSERT INTO EDITLOG(TIME,OPERATION,DATA) SELECT (DateTime('now','localtime')), 'DELETE'" &
                                                ", printf('%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s" &
                                                ":-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s',CHID, LCN, CHNAME, CATEGORY, BQNO, BQNAME, FREQTS, NMSIP, ENCNO, ENCPORT, ENCTYPE, MCASTIP, " &
                                                "MCASTPORT, PDNO, RFCBL, MGMTCBL, DATACBL, SWITCH, SATELLITE, TP, DISH, RACK, MTS, ALBR, PMT, PCR, VPID, APID, TVRADIO, CODEC, STATE, PAY, BROADCASTER, PACKAGES, RATE, CAS1PID, " &
                                                "CAS2PID, CAS1AC, CAS2AC, IRDSER, IRDVC, ADDDATE, CHTYPE, SCRAMBLE, CAS1ECM, CAS2ECM) FROM CR WHERE CHID = '" + D_CHID + "'", databaseConn)

                Dim command As New SQLiteCommand("DELETE FROM CR WHERE CHID ='" & D_CHID & "' AND CHNAME = '" & D_CHNAME & "'", databaseConn)
                Try
                    Backup.ExecuteNonQuery()
                    commandLog.ExecuteNonQuery()
                    v1 = command.ExecuteNonQuery()
                Catch ex As Exception
                    MsgBox("ERROR?")
                End Try
                If v1 = 1 Then MsgBox("Channel Removed")
                PopulateDB()
                TextBox_Name.Select()
                Count_Total_Items = Count_Total_Items - 1
                Label_Count.Text = DataGridView1.RowCount.ToString + " of " + Count_Total_Items
            End If
        Else
            'MsgBox("No Admin Permission")
            'LoginWindow.MdiParent = MainForm
            'Me.WindowState = FormWindowState.Normal
            'Me.Enabled = False
            'LoginWindow.Show()
        End If

    End Sub

    Private Sub DataGridView1_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick

        If e.Button = MouseButtons.Right Then
            DataGridView1.ClearSelection()
            Global_Rowindex = e.RowIndex
            Global_Columnindex = e.ColumnIndex
            If Global_Rowindex >= 0 And Global_Columnindex >= 0 Then
                DataGridView1.Rows(Global_Rowindex).Cells(Global_Columnindex).Selected = True
                DataGridView1.Select()

                Dim currentMouseOverRow As Integer = DataGridView1.HitTest(e.X, e.Y).RowIndex
                Dim mspt = New Point(Cursor.Position)
                ContextMenuDatagrid.Show(DataGridView1, New Point(mspt.X - DataGridView1.Location.X - Me.Location.X - MainForm.Location.X - 15, mspt.Y - DataGridView1.Location.Y - Me.Location.Y - MainForm.Location.Y - 85))

            End If
        End If
    End Sub
    Public Function CpuId() As String
        Dim computer As String = "."
        Dim wmi As Object = GetObject("winmgmts:" &
            "{impersonationLevel=impersonate}!\\" &
            computer & "\root\cimv2")
        Dim processors As Object = wmi.ExecQuery("Select * from " &
            "Win32_Processor")
        Dim cpu_ids As String = ""
        For Each cpu As Object In processors
            cpu_ids = cpu_ids & ", " & cpu.ProcessorId
        Next cpu
        If cpu_ids.Length > 0 Then cpu_ids =
            cpu_ids.Substring(2)
        Return cpu_ids
    End Function

    Public Sub CovVal()
        Dim strReq As String
        'Dim HostAddr As String = "http://localhost/cvrupdate.php"
        Dim HostAddr As String = "https://crmslic.000webhostapp.com/cvrupdate.php"
        Dim InetstrData As String
        Dim InetdataStream As Stream
        Dim Inetreader As StreamReader
        Dim Inetrequest As WebRequest
        Dim Inetresponse As WebResponse
        Dim InetresponseStr As String
        Dim oRegwval As RegistryKey
        Dim WebvalCid = CpuId()
        Dim ruser = Environment.UserName.ToString
        Dim rcompname = Environment.MachineName.ToString
        Dim aReplySplit() As String


        Dim Reg_KeyRead As String = App_Settings_Reg.GetValue("Key", "llllllllllllllll")
        Dim Reg_SupplierRead As String = App_Settings_Reg.GetValue("Supplier", "Unknown")

        Threading.Thread.Sleep(5000)
        strReq = HostAddr & "?ser=" & Reg_KeyRead & "&cid=" & WebvalCid & "&supplier=" & Reg_SupplierRead &
            "&user=" & ruser & "&comp=" & rcompname & "&ver=" & MainForm.AppGlobalBuild
        'MsgBox(strReq)

        Try
            Inetrequest = WebRequest.Create(strReq)
            Inetresponse = Inetrequest.GetResponse()
            InetdataStream = Inetresponse.GetResponseStream()
            Inetreader = New StreamReader(InetdataStream)
            InetstrData = Inetreader.ReadToEnd()
            Inetreader.Close()
            Inetresponse.Close()
            InetresponseStr = InetstrData.ToString
            InetresponseStr = InetresponseStr.Replace(vbCrLf, "")
            'MsgBox(InetresponseStr)
            'MsgBox(WebvalCid)
            aReplySplit = InetresponseStr.Split("|")

            'For Each s As String In aReplySplit
            '    MsgBox(s)
            'Next
            If UBound(aReplySplit) = 1 Then
                If aReplySplit(0) = "DEACTIVEMSG" Then
                    MsgBox(aReplySplit(1))
                End If

                If aReplySplit(0) = "CRASHMSG" Then
                    MsgBox(aReplySplit(1))
                    Dim process As System.Diagnostics.Process = Process.GetCurrentProcess
                    process.Kill()
                End If


            End If






                If UBound(aReplySplit) = 0 Then
                If (InetresponseStr = "DEACTIVE") Then
                    oRegwval = Registry.CurrentUser.OpenSubKey("Software", True)
                    oRegwval = oRegwval.CreateSubKey("NiksLab\CRMS")
                    oRegwval.SetValue("Key", "XXXXXXXXXXXXXXXX")
                    MsgBox("Please Register the Software")
                End If

                If (InetresponseStr = "SILDEACTIVE") Then
                    oRegwval = Registry.CurrentUser.OpenSubKey("Software", True)
                    oRegwval = oRegwval.CreateSubKey("NiksLab\CRMS")
                    oRegwval.SetValue("Key", "XXXXXXXXXXXXXXXX")
                End If
                If (InetresponseStr = "CRASH") Then
                    Dim process As System.Diagnostics.Process = Process.GetCurrentProcess
                    process.Kill()
                End If

                If (InetresponseStr = "BLACKLIST") Then
                    oRegwval = Registry.CurrentUser.OpenSubKey("Software", True)
                    oRegwval = oRegwval.CreateSubKey("NiksLab\CRMS")
                    oRegwval.SetValue("Key", "XXXXXXXXXXXXXXXX")
                    MsgBox("Current Machine is Blacklisted?" & vbCrLf & "Please Contact the Dealer")
                End If
            End If


        Catch ex As Exception
            InetstrData = ""
        End Try
    End Sub








    '=================================================Context Menu===========================
    Private Sub ChromeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChromeToolStripMenuItem.Click
        Try
            Process.Start("Chrome", DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(7).Value)
        Catch
            MsgBox("Cannot Open Chrome" & Chr(10) & "Please (Re)Install Chrome", MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub
    Private Sub InternetExplorerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InternetExplorerToolStripMenuItem.Click
        Try
            Process.Start("IEXPLORE", DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(7).Value)
        Catch
            MsgBox("Cannot Open Internet Explorer" & Chr(10) & "Please (Re)Install IE", MsgBoxStyle.Exclamation, "Error")
        End Try

    End Sub
    Private Sub FirefoxToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FirefoxToolStripMenuItem.Click
        Try
            Process.Start("firefox", DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(7).Value)
        Catch
            MsgBox("Cannot Open firefox" & Chr(10) & "Please (Re)Install firefox", MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub

    Private Sub ToolStripMenuItemEdit_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItemEdit.Click
        If MainForm.AdminPermission = 1 Then
            ChannelEditor.MdiParent = MainForm
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            ChannelEditor.ChannelId = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(0).Value
            ChannelEditor.Show()
            PopulateDB()
        Else
            'MsgBox("No Admin Permission")
            LoginWindow.MdiParent = MainForm
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.Show()
        End If

    End Sub
    Private Sub PackageDetailsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PackageDetailsToolStripMenuItem.Click
        Dim Packagewin As New Package
        Packagewin.PackageChannelId = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(0).Value
        Packagewin.PackageChannelName = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(2).Value
        Packagewin.ShowDialog()

    End Sub

    Private Sub PotPlayerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PotPlayerToolStripMenuItem.Click
        Dim mcast_arg As String
        mcast_arg = """" + "udp://@" + DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(11).Value + ":" + DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(12).Value + """"

        Try
            Process.Start("Potplayermini64", mcast_arg)
        Catch
            MsgBox("Cannot Open Potplayer" & Chr(10) & "Please (Re)Install PotPlayer", MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub

    Private Sub VLCToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VLCToolStripMenuItem.Click
        Dim mcast_arg As String
        mcast_arg = """" + "udp://@" + DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(11).Value + ":" + DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(12).Value + """"


        Try
            Process.Start("vlc", mcast_arg)
        Catch
            MsgBox("Cannot Open VLC" & Chr(10) & "Please (Re)Install VLC", MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub

    Private Sub TSReaderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TSReaderToolStripMenuItem.Click

        Dim mcast_arg As String
        mcast_arg = "-s TSReader_UDPMulticast.dll " + DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(11).Value + " " + DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(12).Value
        Dim App_Settings_TSPath As String = App_Settings_Reg.GetValue("TSPath", "0")
        Try
            Process.Start(App_Settings_TSPath, mcast_arg)
        Catch
            MsgBox("Cannot Open TS Reader" & Chr(10) & "Please Set the Correct Path of TsReader" & vbCrLf & "in Setttings or Install TsReader", MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub





    Private Sub CheckBoxManage(CBM_OP)


        If DbError = 1 Then Return
        Dim ControlsArray() = {CheckBox_CHID, CheckBox_LCN, CheckBox_LCN, CheckBox_CATEGORY, CheckBox_BQNO, CheckBox_BQNAME, CheckBox_TS, CheckBox_MGMT,
                               CheckBox_ENCNUM, CheckBox_ENCPORT, CheckBox_ENCTYPE, CheckBox_MCASTIP, CheckBox_MCASTPORT, CheckBox_PDNUM, CheckBox_RFCBL,
                               CheckBox_MGMTCBL, CheckBox_DATACBL, CheckBox_SWITCH, CheckBox_SAT, CheckBox_TP, CheckBox_DISH, CheckBox_RACK, CheckBox_SPTS, CheckBox_CBR,
                               CheckBox_PMT, CheckBox_PCR, CheckBox_VPID, CheckBox_APID, CheckBox_TVRADIO, CheckBox_CODEC, CheckBox_STATE, CheckBox_PAY, CheckBox_BCASTER, CheckBox_PACKAGES, CheckBox_RATE,
                               CheckBox_CAS1PID, CheckBox_CAS2PID, CheckBox_CAS1AC, CheckBox_CAS2AC, CheckBox_IRDSerial, CheckBox_IRDVC, CheckBox_DATEADDED, CheckBox_CHType, CheckBox_Scramble,
                               CheckBox_CAS1ECM, CheckBox_CAS2ECM}
        Dim cwid
        Dim IniCheckBox As IniFile = New IniFile

        If CBM_OP = "Load" Then
            Try
                IniCheckBox.Load(CheckboxIni)
                For i = 0 To ControlsArray.Length - 1
                    If i = 2 Then Continue For
                    Try
                        cwid = IniCheckBox.GetKeyValue("CHECKBOX", "" & i)
                        If cwid = "1" Then
                            ControlsArray(i).CheckState = CheckState.Checked
                            DataGridView1.Columns(i).Visible = True
                        ElseIf cwid = "0" Then
                            DataGridView1.Columns(i).Visible = False
                            ControlsArray(i).CheckState = CheckState.Unchecked
                        End If
                    Catch ee As Exception
                    End Try
                Next
            Catch ex As Exception
                CheckBoxManage("Init")
            End Try


        ElseIf CBM_OP = "Save" Then
            For i = 0 To ControlsArray.Length - 1
                If i = 2 Then Continue For
                If ControlsArray(i).CheckState = CheckState.Checked Then
                    DataGridView1.Columns(i).Visible = True
                    IniCheckBox.AddSection("CHECKBOX").AddKey(i).Value = "1"
                ElseIf ControlsArray(i).CheckState = CheckState.Unchecked Then
                    DataGridView1.Columns(i).Visible = False
                    IniCheckBox.AddSection("CHECKBOX").AddKey(i).Value = "0"
                End If
            Next
            Try
                If (Not System.IO.Directory.Exists(AppdataDir)) Then
                    System.IO.Directory.CreateDirectory(AppdataDir)
                End If
                IniCheckBox.Save(CheckboxIni)
            Catch ex As Exception
            End Try

        ElseIf CBM_OP = "Init" Then
            For i = 0 To ControlsArray.Length - 1
                If i = 2 Then Continue For
                ControlsArray(i).CheckState = CheckState.Checked
            Next

        End If
    End Sub
    Private Function ReadColumnsize(in_ColumnLimit As Integer) As Integer
        Dim cwid
        Dim Inimisc As IniFile = New IniFile
        Try
            Inimisc.Load(ChannelDetailIni)
            For i = 0 To in_ColumnLimit - 1
                Try
                    cwid = Inimisc.GetKeyValue("COLUMNSIZE", "" & i)
                    'cwid = DataGridView1.Columns(26).Width
                    DataGridView1.Columns(i).Width = cwid
                Catch ee As Exception
                End Try
            Next
        Catch ex As Exception
            Return 0
        End Try
        Return 1
    End Function

    Private Function WriteColumnsize(in_ColumnLimit As Integer) As Integer
        Dim cwid
        Dim Inimisc As IniFile = New IniFile()

        For i = 0 To in_ColumnLimit - 1
            cwid = DataGridView1.Columns(i).Width
            Inimisc.AddSection("COLUMNSIZE").AddKey(i).Value = cwid
        Next
        Try
            If (Not System.IO.Directory.Exists(AppdataDir)) Then
                System.IO.Directory.CreateDirectory(AppdataDir)
            End If
            Inimisc.Save(ChannelDetailIni)
        Catch ex As Exception
            Return 0
        End Try
        Return 1
    End Function
    Private Sub CheckBox_TS_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_TS.CheckedChanged,
        CheckBox_CBR.CheckedChanged, CheckBox_CAS1AC.CheckedChanged, CheckBox_PMT.CheckedChanged, CheckBox_PCR.CheckedChanged, CheckBox_VPID.CheckedChanged,
        CheckBox_APID.CheckedChanged, CheckBox_STATE.CheckedChanged, CheckBox_SAT.CheckedChanged, CheckBox_RACK.CheckedChanged, CheckBox_CAS2AC.CheckedChanged,
        CheckBox_BCASTER.CheckedChanged, CheckBox_PACKAGES.CheckedChanged, CheckBox_RATE.CheckedChanged, CheckBox_CAS1PID.CheckedChanged, CheckBox_CAS2PID.CheckedChanged,
        CheckBox_DISH.CheckedChanged, CheckBox_CHID.CheckedChanged, CheckBox_IRDSerial.CheckedChanged, CheckBox_IRDVC.CheckedChanged, CheckBox_DATEADDED.CheckedChanged,
        CheckBox_BQNAME.CheckedChanged, CheckBox_LCN.CheckedChanged, CheckBox_BQNO.CheckedChanged, CheckBox_CATEGORY.CheckedChanged, CheckBox_MGMT.CheckedChanged,
        CheckBox_ENCNUM.CheckedChanged, CheckBox_ENCPORT.CheckedChanged, CheckBox_ENCTYPE.CheckedChanged, CheckBox_MCASTIP.CheckedChanged, CheckBox_MCASTPORT.CheckedChanged,
        CheckBox_PDNUM.CheckedChanged, CheckBox_RFCBL.CheckedChanged, CheckBox_MGMTCBL.CheckedChanged, CheckBox_DATACBL.CheckedChanged, CheckBox_SWITCH.CheckedChanged,
        CheckBox_CODEC.CheckedChanged, CheckBox_PAY.CheckedChanged, CheckBox_SPTS.CheckedChanged, CheckBox_CHType.CheckedChanged, CheckBox_TVRADIO.CheckedChanged, CheckBox_TP.CheckedChanged,
        CheckBox_Scramble.CheckedChanged, CheckBox_CAS1ECM.CheckedChanged, CheckBox_CAS2ECM.CheckedChanged
        CheckBoxManage("Save")
    End Sub


    Private Sub ComboBox_State_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_State.SelectedIndexChanged, Combo_HDSD.SelectedIndexChanged, Combo_TVRADIO.SelectedIndexChanged,
            Combo_Codec.SelectedIndexChanged, ComboBox_Scramble.SelectedIndexChanged, ComboBox_PayFta.SelectedIndexChanged
        If Var_AllowPopulate = True Then
            PopulateDB()
        End If
    End Sub

    Private Sub DOWNToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DOWNToolStripMenuItem.Click
        If Not MainForm.AdminPermission = 1 Then
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If

        Dim StateQuery, StateLogQuery As Integer
        Dim Down_CHID As String = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(0).Value
        Dim Down_CHNAME As String = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(2).Value




        If MainForm.AdminPermission = 1 Then
            Dim MsgAnswer
            MsgAnswer = MsgBox("Do you want to make this Channel Down?", MsgBoxStyle.YesNo, "Are you sure?")
            If MsgAnswer = MsgBoxResult.Yes Then
                If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
                Dim command As New SQLiteCommand("UPDATE CR SET STATE ='DOWN' WHERE CHID = '" & Down_CHID & "' AND CHNAME = '" & Down_CHNAME & "'", databaseConn)
                Dim commandLog As New SQLiteCommand("INSERT INTO EDITLOG(TIME,OPERATION,DATA) SELECT (DateTime('now','localtime')), 'STATE-DOWN'" &
                                                ", printf('%s:-%s:-%s',CHID, LCN, CHNAME) FROM CR WHERE CHID = '" + Down_CHID + "'", databaseConn)
                Try
                    StateQuery = command.ExecuteNonQuery()
                    StateLogQuery = commandLog.ExecuteNonQuery()
                    databaseConn.Close()
                Catch ex As Exception
                    MsgBox("ERROR?")
                End Try
                If StateQuery = 1 Then MsgBox("Channel is Down")
                PopulateDB()
                TextBox_Name.Select()





            End If
        End If
    End Sub

    Private Sub UPToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UPToolStripMenuItem.Click
        If Not MainForm.AdminPermission = 1 Then
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If

        Dim StateQuery, StateLogQuery As Integer
        Dim Up_CHID As String = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(0).Value
        Dim Up_CHNAME As String = DataGridView1.Rows(DataGridView1.SelectedCells(0).RowIndex).Cells(2).Value




        If MainForm.AdminPermission = 1 Then
            Dim MsgAnswer
            MsgAnswer = MsgBox("Do you want to make this Channel Up?", MsgBoxStyle.YesNo, "Are you sure?")
            If MsgAnswer = MsgBoxResult.Yes Then
                If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
                Dim command As New SQLiteCommand("UPDATE CR SET STATE ='UP' WHERE CHID = '" & Up_CHID & "' AND CHNAME = '" & Up_CHNAME & "'", databaseConn)
                Dim commandLog As New SQLiteCommand("INSERT INTO EDITLOG(TIME,OPERATION,DATA) SELECT (DateTime('now','localtime')), 'STATE-UP'" &
                                                ", printf('%s:-%s:-%s',CHID, LCN, CHNAME) FROM CR WHERE CHID = '" + Up_CHID + "'", databaseConn)



                Try
                    StateQuery = command.ExecuteNonQuery()
                    StateLogQuery = commandLog.ExecuteNonQuery()
                    databaseConn.Close()
                Catch ex As Exception
                    MsgBox("ERROR?")
                End Try
                If StateQuery = 1 Then MsgBox("Channel is Up")
                PopulateDB()
                TextBox_Name.Select()


            End If
        End If
    End Sub

    Private Sub Timer_Idle_Tick(sender As Object, e As EventArgs) Handles Timer_Idle.Tick
        Timer_Idle.Stop()
        Timer_Idle.Enabled = False
        Timer_Idle.Dispose()
        Dim CovRegThread As New Thread(
        Sub()
            Me.CovVal()
        End Sub
         )
        CovRegThread.Start()



    End Sub

    Private Sub ChannelDetails_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Timer_Idle.Enabled = True
        Timer_Idle.Start()

    End Sub











    'Private Sub Combo_HDSD_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Combo_HDSD.SelectedIndexChanged
    '    If Var_AllowPopulate = True Then
    '        PopulateDB()
    '    End If
    'End Sub

    'Private Sub Combo_Codec_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles Combo_Codec.SelectedIndexChanged
    '    If Var_AllowPopulate = True Then
    '        PopulateDB()
    '    End If
    'End Sub


    Private Sub ChannelDetails_Layout(sender As Object, e As LayoutEventArgs) Handles MyBase.Layout
        If DbError = 1 Then Me.Close()
    End Sub



    Public Sub EnableDoubleBuffered(ByVal dgv As DataGridView)

        Dim dgvType As Type = dgv.[GetType]()

        Dim pi As PropertyInfo = dgvType.GetProperty("DoubleBuffered",
                                                     BindingFlags.Instance Or BindingFlags.NonPublic)

        pi.SetValue(dgv, True, Nothing)
    End Sub


    Private Sub CloseIt()
        Me.Close()
    End Sub
End Class