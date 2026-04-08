Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.Text.RegularExpressions

Public Class ChannelEditor
    Public databaseConn As New SQLiteConnection
    Public databaseCmd As New SQLiteCommand
    Public dataTable As New DataTable
    Public databaseReader As SQLite.SQLiteDataReader
    Public Property ChannelId As String
    Public Property GuiMode As String
    Public Empty_Flag As Int16 = 0
    Dim DbError = 0
    Private Sub ChannelEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        MainForm.MenuStrip.Enabled = False
        ChannelDetails.Enabled = False
        StockDetails.Enabled = False
        SettingsForm.Enabled = False
        VCList.Enabled = False
        Summary.Enabled = False

        ComboBox_HDSD.Items.Add("SD")
        ComboBox_HDSD.Items.Add("HD")
        ComboBox_HDSD.SelectedIndex = 0

        ComboBox_Scramble.Items.Add("YES")
        ComboBox_Scramble.Items.Add("NO")
        ComboBox_Scramble.SelectedIndex = 0


        ComboBox_State.Items.Add("UP")
        ComboBox_State.Items.Add("DOWN")
        ComboBox_State.SelectedIndex = 0

        ComboBox_PAYFTA.Items.Add("FTA")
        ComboBox_PAYFTA.Items.Add("PAY")
        ComboBox_PAYFTA.SelectedIndex = 0
        Dim ToolTip1 As ToolTip = New ToolTip()

        ToolTip1.AutoPopDelay = 5000
        ToolTip1.InitialDelay = 1000
        ToolTip1.ReshowDelay = 500
        ToolTip1.SetToolTip(Me.Button_LOAD, "LOAD CURRENT CHANNEL ID")



        Dim DBReg As RegistryKey
        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")
        databaseConn = New SQLiteConnection("Data Source=" + DBReg_DBPath + ";Version=3")

        '=======================AUTOCOMPLETE BROADCASTER====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT BROADCASTER FROM CR"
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
        ComboBox_BROADCASTER.Items.Add("FTA")
        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then
                If Not dataTable.Rows(i).Item(0) = "FTA" Then
                    ComboBox_BROADCASTER.Items.Add(dataTable.Rows(i).Item(0))
                End If
            End If
        Next
        ComboBox_BROADCASTER.SelectedIndex = 0
        ComboBox_BROADCASTER.SelectedItem = "FTA"
        dataTable.Reset()


        '=======================AUTOCOMPLETE CATEGORY====================
        Dim CategoryAcList As New AutoCompleteStringCollection()
        With TextBox_CATEGORY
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
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        For i = 0 To dataTable.Rows.Count - 1
            CategoryAcList.Add(dataTable.Rows(i).Item(0))
        Next
        dataTable.Reset()

        '=======================AUTOCOMPLETE SATELLITE====================
        Dim SatelliteAcList As New AutoCompleteStringCollection()
        With TextBox_SATELLITE
            .AutoCompleteCustomSource = SatelliteAcList
            .AutoCompleteMode = AutoCompleteMode.SuggestAppend
            .AutoCompleteSource = AutoCompleteSource.CustomSource
        End With
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT SATELLITE FROM CR"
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
            SatelliteAcList.Add(dataTable.Rows(i).Item(0))
        Next
        dataTable.Reset()


        '=======================AUTOCOMPLETE PACKAGES====================
        Dim PackagesAcList As New AutoCompleteStringCollection()
        With TextBox_PACKAGES
            .AutoCompleteCustomSource = PackagesAcList
            .AutoCompleteMode = AutoCompleteMode.Suggest
            .AutoCompleteSource = AutoCompleteSource.CustomSource
        End With
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT PACKAGES FROM CR"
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
            PackagesAcList.Add(dataTable.Rows(i).Item(0))
        Next
        dataTable.Reset()

        '=======================AUTOCOMPLETE TS====================
        Dim TsAcList As New AutoCompleteStringCollection()


        With ComboBox_FREQTS
            .AutoCompleteCustomSource = TsAcList
            .AutoCompleteMode = AutoCompleteMode.SuggestAppend
            .AutoCompleteSource = AutoCompleteSource.CustomSource
        End With


        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT FREQTS FROM CR"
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
                TsAcList.Add(dataTable.Rows(i).Item(0))
                ComboBox_FREQTS.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        'ComboBox_FREQTS.SelectedIndex = 0
        dataTable.Reset()



        '=======================AUTOCOMPLETE CODEC====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT CODEC FROM CR"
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
                ComboBox_CODEC.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        'ComboBox_CODEC.SelectedIndex = 0
        dataTable.Reset()

        '=======================AUTOCOMPLETE TVRADIO====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT TVRADIO FROM CR"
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
                ComboBox_TVRad.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        ComboBox_TVRad.SelectedIndex = 0
        dataTable.Reset()


        '=======================AUTOCOMPLETE ENCODER TYPE====================
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT ENCTYPE FROM CR"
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
                ComboBox_ENCTYPE.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        'ComboBox_ENCTYPE.SelectedIndex = 0
        dataTable.Reset()


        If GuiMode = "ADD" Then
            Button_EDIT.Enabled = False
            Button_LOAD.Enabled = False
        Else
            Button_ADD.Enabled = False
            LoadCHID()
        End If


    End Sub

    Private Sub Button_Edit_Click(sender As Object, e As EventArgs) Handles Button_EDIT.Click
        Dim N_CHID, N_LCN, N_CHNAME, N_CAT, N_FTS, N_NMS, N_ENCNO, N_ENCPO, N_ENCTYP, N_MCIP, N_MCPO, N_MTS As String
        Dim N_PMT, N_PCR, N_VPID, N_APID, N_STATE, N_QPSK, N_RACK, N_PAY, N_BCSTR, N_PACKAGES, N_RATE, N_CAS1PID, N_CAS2PID, N_DISH As String
        Dim N_BOXSER, N_BOXVC, N_DATEADD, N_BOUQNO, N_BOUQNAME, N_CAS1AC, N_CAS2AC, N_CODEC, N_BITRATE, N_PDNO, N_RFCBL, N_MGMTCBL As String
        Dim N_DATACBL, N_SWITCH, N_CHTYPE, N_TVRAD, N_TP, N_SCRAMBLE, N_CAS1ECM, N_CAS2ECM

        Empty_Flag = 0

        N_CHID = Filter_Chars(TextBox_CHID.Text)
        N_LCN = Filter_Chars(TextBox_LCN.Text)
        N_CHNAME = Filter_Chars(TextBox_CHNAME.Text)
        N_CAT = Filter_Chars(TextBox_CATEGORY.Text)

        N_FTS = Filter_Chars(ComboBox_FREQTS.Text)
        N_NMS = Filter_Chars(TextBox_NMS.Text)
        N_ENCNO = Filter_Chars(TextBox_ENCNO.Text)
        N_ENCPO = Filter_Chars(TextBox_ENCPORT.Text)
        N_ENCTYP = Filter_Chars(ComboBox_ENCTYPE.Text)
        N_TVRAD = Filter_Chars(ComboBox_TVRad.Text)
        N_SCRAMBLE = Filter_Chars(ComboBox_Scramble.Text)

        N_MCIP = Filter_Chars(TextBox_MCAST.Text)
        N_MCPO = Filter_Chars(TextBox_MCASTPORT.Text)
        N_MTS = Filter_Chars(TextBox_MTS.Text)

        N_PMT = Filter_Chars(TextBox_PMT.Text)
        N_PCR = Filter_Chars(TextBox_PCR.Text)
        N_VPID = Filter_Chars(TextBox_VPID.Text)
        N_APID = Filter_Chars(TextBox_APID.Text)
        N_STATE = Filter_Chars(ComboBox_State.Text)
        N_CHTYPE = Filter_Chars(ComboBox_HDSD.Text)
        N_QPSK = Filter_Chars(TextBox_SATELLITE.Text)
        N_TP = Filter_Chars(TextBox_TP.Text)
        N_RACK = Filter_Chars(TextBox_RACK.Text)
        N_PAY = Filter_Chars(ComboBox_PAYFTA.Text)
        N_BCSTR = Filter_Chars(ComboBox_BROADCASTER.Text)
        N_PACKAGES = Filter_Chars(TextBox_PACKAGES.Text)
        N_RATE = Filter_Chars(TextBox_RATE.Text)
        N_CAS1PID = Filter_Chars(TextBox_CAS1PID.Text)
        N_CAS2PID = Filter_Chars(TextBox_CAS2PID.Text)
        N_DISH = Filter_Chars(TextBox_DISH.Text)
        N_BOXSER = Filter_Chars(TextBox_IRDSER.Text)
        N_BOXVC = Filter_Chars(TextBox_IRDVC.Text)

        N_BOUQNO = Filter_Chars(TextBox_BOUQNO.Text)
        N_BOUQNAME = Filter_Chars(TextBox_BOUQNAME.Text)
        N_CAS1AC = Filter_Chars(TextBox_CAS1AC.Text)
        N_CAS2AC = Filter_Chars(TextBox_CAS2AC.Text)
        N_CODEC = Filter_Chars(ComboBox_CODEC.Text)
        N_BITRATE = Filter_Chars(TextBox_BITRATE.Text)
        N_PDNO = Filter_Chars(TextBox_PDNO.Text)
        N_RFCBL = Filter_Chars(TextBox_RFCBL.Text)
        N_MGMTCBL = Filter_Chars(TextBox_MGMTCBL.Text)
        N_DATACBL = Filter_Chars(TextBox_DATACBL.Text)
        N_SWITCH = Filter_Chars(TextBox_SWITCH.Text)
        N_CAS1ECM = Filter_Chars(TextBox_CAS1ECM.Text)
        N_CAS2ECM = Filter_Chars(TextBox_CAS2ECM.Text)



        Dim DtDt As Date
        DtDt = DateTimePicker1.Value
        'MsgBox(DtDt.ToShortDateString)
        N_DATEADD = Filter_Chars(DtDt.ToShortDateString)
        If Empty_Flag = 1 Then
            MsgBox("Please Fill all Entries")
            Return
        End If

        If Not Regex.IsMatch(N_CHID, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Channel ID")
            Return
        ElseIf Not Regex.IsMatch(N_LCN, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid LCN")
            Return
        ElseIf Not Regex.IsMatch(N_ENCNO, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Encoder Number")
            Return
        ElseIf Not Regex.IsMatch(N_ENCPO, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Encoder Port Number")
            Return
        ElseIf Not Regex.IsMatch(N_MCPO, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Multicast Port")
            Return
        ElseIf Not Regex.IsMatch(N_MCIP, "[\d\.]+") Then
            MsgBox("Enter a Valid Multicast IP")
            Return
        ElseIf Not Regex.IsMatch(N_RATE, "[\d\.]+") Then
            MsgBox("Enter a Valid Rate")
            Return
        ElseIf Not Regex.IsMatch(N_NMS, "[\d\.]+") Then
            MsgBox("Enter a Valid NMS IP")
            Return
        ElseIf Not Regex.IsMatch(N_BITRATE, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Bitrate")
            Return
        End If





        Dim Msgbox_Confirm As DialogResult = MsgBox("Do you wish to continue?", MsgBoxStyle.YesNo, "Prompt")
        If Msgbox_Confirm = DialogResult.Yes Then

            If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
            'databaseCmd.CommandText = "UPDATE CR SET LCN = '" + N_LCN + "', CHNAME = '" + N_CHNAME + "' , " & _
            '"CATEGORY = '" + N_CAT + "' WHERE CHID = '" + N_CHID + "'"
            databaseCmd.CommandText = "UPDATE CR SET LCN = '" + N_LCN + "', CHNAME = '" + N_CHNAME + "', CATEGORY = '" &
            N_CAT + "', FREQTS = '" + N_FTS + "', NMSIP = '" + N_NMS + "', ENCNO = '" + N_ENCNO + "', ENCPORT = '" + N_ENCPO + "', ENCTYPE = '" &
            N_ENCTYP + "', MCASTIP = '" + N_MCIP + "', MCASTPORT = '" + N_MCPO + "', MTS = '" + N_MTS + "', PMT = '" + N_PMT + "', PCR = '" &
            N_PCR + "', VPID = '" + N_VPID + "', APID = '" + N_APID + "', TVRADIO = '" + N_TVRAD + "', STATE = '" + N_STATE + "', SATELLITE = '" + N_QPSK + "', TP = '" + N_TP + "', RACK = '" &
            N_RACK + "', PAY = '" + N_PAY + "', BROADCASTER = '" + N_BCSTR + "', PACKAGES = '" + N_PACKAGES + "', RATE = '" + N_RATE + "', CAS1PID = '" + N_CAS1PID + "', CAS2PID = '" &
            N_CAS2PID + "', DISH = '" + N_DISH + "', IRDSER = '" + N_BOXSER + "', IRDVC = '" + N_BOXVC + "', ADDDATE = '" + N_DATEADD + "', BQNO = '" + N_BOUQNO + "', BQNAME = '" &
            N_BOUQNAME + "', PDNO = '" + N_PDNO + "', RFCBL = '" + N_RFCBL + "', MGMTCBL = '" + N_MGMTCBL + "', DATACBL = '" + N_DATACBL + "', SWITCH = '" &
            N_SWITCH + "', CAS1AC = '" + N_CAS1AC + "', CAS2AC = '" + N_CAS2AC + "', CODEC = '" + N_CODEC + "', ALBR = '" + N_BITRATE + "', CHTYPE = '" &
            N_CHTYPE + "', SCRAMBLE = '" + N_SCRAMBLE + "', CAS1ECM = '" + N_CAS1ECM + "', CAS2ECM = '" + N_CAS2ECM + "' WHERE CHID = '" + N_CHID + "'"

            Dim commandLog As New SQLiteCommand("INSERT INTO EDITLOG(TIME,OPERATION,DATA) SELECT (DateTime('now','localtime')), 'MODIFY'" &
                                                ", printf('%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s" &
                                                ":-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s',CHID, LCN, CHNAME, CATEGORY, BQNO, BQNAME, FREQTS, NMSIP, ENCNO, ENCPORT, ENCTYPE, MCASTIP, " &
                                                "MCASTPORT, PDNO, RFCBL, MGMTCBL, DATACBL, SWITCH, SATELLITE, TP, DISH, RACK, MTS, ALBR, PMT, PCR, VPID, APID, TVRADIO, CODEC, STATE, PAY, BROADCASTER, PACKAGES, RATE, CAS1PID, " &
                                                "CAS2PID, CAS1AC, CAS2AC, IRDSER, IRDVC, ADDDATE, CHTYPE, SCRAMBLE, CAS1ECM, CAS2ECM) FROM CR WHERE CHID = '" + N_CHID + "'", databaseConn)
            Dim ChmodStat As Integer
            Try
                commandLog.ExecuteNonQuery()  '39
                ChmodStat = databaseCmd.ExecuteNonQuery()
                databaseConn.Close()

            Catch exception As Exception
                Me.Close()
                MsgBox("ERROR?")
                Return
            End Try
            If ChmodStat = 1 Then MsgBox("Modified Succesfully", MsgBoxStyle.Information, "Success")
            ChannelDetails.PopulateDB()
            Me.Close()
            ChannelDetails.Enabled = True
        End If
    End Sub

    Private Sub Button_ADD_Click(sender As Object, e As EventArgs) Handles Button_ADD.Click
        Dim N_CHID, N_LCN, N_CHNAME, N_CAT, N_FTS, N_NMS, N_ENCNO, N_ENCPO, N_ENCTYP, N_MCIP, N_MCPO, N_MTS As String
        Dim N_PMT, N_PCR, N_VPID, N_APID, N_STATE, N_QPSK, N_RACK, N_PAY, N_BCSTR, N_PACKAGES, N_RATE, N_CAS1PID, N_CAS2PID, N_DISH As String
        Dim N_BOXSER, N_BOXVC, N_DATEADD, N_BOUQNO, N_BOUQNAME, N_CAS1AC, N_CAS2AC, N_CODEC, N_BITRATE, N_PDNO, N_RFCBL, N_MGMTCBL As String
        Dim N_DATACBL, N_SWITCH, N_CHTYPE, N_TVRAD, N_TP, N_SCRAMBLE, N_CAS1ECEM, N_CAS2ECM

        Empty_Flag = 0

        N_CHID = Filter_Chars(TextBox_CHID.Text)
        N_LCN = Filter_Chars(TextBox_LCN.Text)
        N_CHNAME = Filter_Chars(TextBox_CHNAME.Text)
        N_CAT = Filter_Chars(TextBox_CATEGORY.Text)

        N_FTS = Filter_Chars(ComboBox_FREQTS.Text)
        N_NMS = Filter_Chars(TextBox_NMS.Text)
        N_ENCNO = Filter_Chars(TextBox_ENCNO.Text)
        N_ENCPO = Filter_Chars(TextBox_ENCPORT.Text)
        N_ENCTYP = Filter_Chars(ComboBox_ENCTYPE.Text)
        N_TVRAD = Filter_Chars(ComboBox_TVRad.Text)
        N_SCRAMBLE = Filter_Chars(ComboBox_Scramble.Text)


        N_MCIP = Filter_Chars(TextBox_MCAST.Text)
        N_MCPO = Filter_Chars(TextBox_MCASTPORT.Text)
        N_MTS = Filter_Chars(TextBox_MTS.Text)

        N_PMT = Filter_Chars(TextBox_PMT.Text)
        N_PCR = Filter_Chars(TextBox_PCR.Text)
        N_VPID = Filter_Chars(TextBox_VPID.Text)
        N_APID = Filter_Chars(TextBox_APID.Text)
        N_STATE = Filter_Chars(ComboBox_State.Text)
        N_CHTYPE = Filter_Chars(ComboBox_HDSD.Text)
        N_QPSK = Filter_Chars(TextBox_SATELLITE.Text)
        N_TP = Filter_Chars(TextBox_TP.Text)
        N_RACK = Filter_Chars(TextBox_RACK.Text)
        N_PAY = Filter_Chars(ComboBox_PAYFTA.Text)
        N_BCSTR = Filter_Chars(ComboBox_BROADCASTER.Text)
        N_PACKAGES = Filter_Chars(TextBox_PACKAGES.Text)
        N_RATE = Filter_Chars(TextBox_RATE.Text)
        N_CAS1PID = Filter_Chars(TextBox_CAS1PID.Text)
        N_CAS2PID = Filter_Chars(TextBox_CAS2PID.Text)
        N_DISH = Filter_Chars(TextBox_DISH.Text)
        N_BOXSER = Filter_Chars(TextBox_IRDSER.Text)
        N_BOXVC = Filter_Chars(TextBox_IRDVC.Text)

        N_BOUQNO = Filter_Chars(TextBox_BOUQNO.Text)
        N_BOUQNAME = Filter_Chars(TextBox_BOUQNAME.Text)
        N_CAS1AC = Filter_Chars(TextBox_CAS1AC.Text)
        N_CAS2AC = Filter_Chars(TextBox_CAS2AC.Text)
        N_CODEC = Filter_Chars(ComboBox_CODEC.Text)
        N_BITRATE = Filter_Chars(TextBox_BITRATE.Text)
        N_PDNO = Filter_Chars(TextBox_PDNO.Text)
        N_RFCBL = Filter_Chars(TextBox_RFCBL.Text)
        N_MGMTCBL = Filter_Chars(TextBox_MGMTCBL.Text)
        N_DATACBL = Filter_Chars(TextBox_DATACBL.Text)
        N_SWITCH = Filter_Chars(TextBox_SWITCH.Text)
        N_CAS1ECEM = Filter_Chars(TextBox_CAS1ECM.Text)
        N_CAS2ECM = Filter_Chars(TextBox_CAS2ECM.Text)

        Dim DtDt As Date
        DtDt = DateTimePicker1.Value
        'MsgBox(DtDt.ToShortDateString)
        N_DATEADD = Filter_Chars(DtDt.ToShortDateString)
        If Empty_Flag = 1 Then
            MsgBox("Please Fill all Entries")
            Return
        End If

        If Not Regex.IsMatch(N_CHID, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Channel ID")
            Return
        ElseIf Not Regex.IsMatch(N_LCN, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid LCN")
            Return
        ElseIf Not Regex.IsMatch(N_ENCNO, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Encoder Number")
            Return
        ElseIf Not Regex.IsMatch(N_ENCPO, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Encoder Port Number")
            Return
        ElseIf Not Regex.IsMatch(N_MCPO, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Multicast Port")
            Return
        ElseIf Not Regex.IsMatch(N_MCIP, "[\d\.]+") Then
            MsgBox("Enter a Valid Multicast IP")
            Return
        ElseIf Not Regex.IsMatch(N_RATE, "[\d\.]+") Then
            MsgBox("Enter a Valid Rate")
            Return
        ElseIf Not Regex.IsMatch(N_NMS, "[\d\.]+") Then
            MsgBox("Enter a Valid NMS IP")
            Return
        ElseIf Not Regex.IsMatch(N_BITRATE, "^[0-9 ]+$") Then
            MsgBox("Enter a Valid Bitrate")
            Return
        End If


        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        dataTable.Reset()
        databaseCmd.CommandText = "SELECT * FROM CR WHERE CHID = '" + N_CHID + "'"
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



        If dataTable.Rows.Count > 0 Then
            MsgBox("Duplicate Channel ID Exists" + vbCrLf + "Please input an Unused Channel ID")
        Else
            Dim Msgbox_Confirm As DialogResult = MsgBox("Do you wish to continue?", MsgBoxStyle.YesNo, "Prompt")
            If Msgbox_Confirm = DialogResult.Yes Then

                If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
                databaseCmd.Connection = databaseConn
                Dim command1 As New SQLiteCommand("INSERT INTO CR (CHID, LCN, CHNAME, CATEGORY, BQNO, BQNAME, FREQTS, NMSIP, ENCNO, ENCPORT, ENCTYPE, MCASTIP, " &
                    "MCASTPORT, PDNO, RFCBL, MGMTCBL, DATACBL, SWITCH, SATELLITE, TP, DISH, RACK, MTS, ALBR, PMT, PCR, VPID, APID, TVRADIO, CODEC, STATE, PAY, BROADCASTER, PACKAGES, RATE, CAS1PID, " &
                    "CAS2PID, CAS1AC, CAS2AC, IRDSER, IRDVC, ADDDATE, CHTYPE, SCRAMBLE, CAS1ECM, CAS2ECM) VALUES (" + N_CHID + ", " + N_LCN + ", '" + N_CHNAME + "" &
                    "', '" + N_CAT + "', '" + N_BOUQNO + "', '" + N_BOUQNAME + "', '" + N_FTS + "', '" + N_NMS + "', '" + N_ENCNO + "', '" + N_ENCPO + "', '" + N_ENCTYP &
                    "', '" + N_MCIP + "', '" + N_MCPO + "', '" + N_PDNO + "', '" + N_RFCBL + "', '" + N_MGMTCBL + "', '" + N_DATACBL + "', '" + N_SWITCH + "', '" + N_QPSK + "', '" + N_TP &
                    "', '" + N_DISH + "', '" + N_RACK + "', '" + N_MTS + "', '" + N_BITRATE + "" &
                    "', '" + N_PMT + "', '" + N_PCR + "', '" + N_VPID + "', '" + N_APID + "', '" + N_TVRAD + "', '" + N_CODEC + "', '" + N_STATE + "', '" + N_PAY + "', '" + N_BCSTR + "', '" + N_PACKAGES + "" &
                    "', '" + N_RATE + "', '" + N_CAS1PID + "', '" + N_CAS2PID + "', '" + N_CAS1AC + "', '" + N_CAS2AC &
                    "', '" + N_BOXSER + "', '" + N_BOXVC + "', '" + N_DATEADD + "', '" + N_CHTYPE + "', '" + N_SCRAMBLE + "', '" + N_CAS1ECEM + "', '" + N_CAS2ECM + "' )", databaseConn)


                Dim commandLog As New SQLiteCommand("INSERT INTO EDITLOG(TIME,OPERATION,DATA) SELECT (DateTime('now','localtime')), 'ADD'" &
                                                    ", printf('%s:-%s:-%s', '" + N_CHID + "', '" + N_LCN + "' ,'" + N_CHNAME + "')", databaseConn)
                Dim ChmodStat As Integer
                Try
                    commandLog.ExecuteNonQuery()
                    ChmodStat = command1.ExecuteNonQuery()
                    databaseReader.Close()
                    databaseConn.Close()
                Catch exception As Exception
                    'MessageBox.Show(String.Format("Error: {0}", exception.Message)) '========================================DELETE THIS
                    Return
                End Try
                If ChmodStat = 1 Then MsgBox("Added Succesfully", MsgBoxStyle.Information, "Success")
                If ChmodStat = 1 Then ChannelDetails.Count_Total_Items += 1

                If Not ChmodStat = 1 Then MsgBox("Something went bad", MsgBoxStyle.Critical, "Error")
                Me.Close()
                ChannelDetails.PopulateDB()
                ChannelDetails.Enabled = True
            End If
        End If
    End Sub

    Public Function Filter_Chars(ByVal Inputstr As String)
        Dim clean As String
        clean = Inputstr
        clean = clean.Replace("'", "")
        If String.IsNullOrEmpty(clean) Then
            Empty_Flag = 1
        End If
        'clean = clean.Replace("_", "")
        'clean = clean.Replace("%", "")
        Return clean
    End Function

    Private Sub ChannelEditor_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ChannelDetails.Enabled = True
        StockDetails.Enabled = True
        SettingsForm.Enabled = True
        VCList.Enabled = True
        Summary.Enabled = True
        MainForm.MenuStrip.Enabled = True

    End Sub

    Private Sub LoadCHID()
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.CommandText = "SELECT CHID, LCN, CHNAME, CATEGORY, BQNO, BQNAME, FREQTS, NMSIP, ENCNO, ENCPORT, ENCTYPE, MCASTIP, " &
"MCASTPORT, PDNO, RFCBL, MGMTCBL, DATACBL, SWITCH, SATELLITE, TP, DISH, RACK, MTS, ALBR, PMT, PCR, VPID, APID, TVRADIO, CODEC, STATE, PAY, BROADCASTER, RATE, CAS1PID, " &
"CAS2PID, CAS1AC, CAS2AC, IRDSER, IRDVC, ADDDATE, CHTYPE, SCRAMBLE, PACKAGES, CAS1ECM, CAS2ECM FROM CR WHERE CHID = '" + ChannelId + "'"

        '"SELECT CHID,LCN,CHNAME,CATEGORY,FREQTS,NMSIP,ENCNO,ENCPORT,ENCTYPE,MCASTIP," & _
        '        "MCASTPORT, MTS, PMT, PCR, VPID, APID, STATE, QPSK, RACK, PAY, BROADCASTER, RATE, CAS1PID, CAS2PID, DISH, IRDSER, IRDVC, ADDDATE FROM CR WHERE CHID = '" + ChannelId + "'"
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
        If dataTable.Rows.Count = 0 Then
            MsgBox("Invalid Channel ID")
            Return
        End If

        'Dim DataType As String = dataTable.Rows(0).Item(2)
        TextBox_CHID.Text = dataTable.Rows(0).Item(0)
        TextBox_LCN.Text = dataTable.Rows(0).Item(1)
        TextBox_CHNAME.Text = dataTable.Rows(0).Item(2)
        TextBox_CATEGORY.Text = dataTable.Rows(0).Item(3)
        TextBox_BOUQNO.Text = dataTable.Rows(0).Item(4)
        TextBox_BOUQNAME.Text = dataTable.Rows(0).Item(5)

        ComboBox_FREQTS.Text = dataTable.Rows(0).Item(6)
        TextBox_NMS.Text = dataTable.Rows(0).Item(7)
        TextBox_ENCNO.Text = dataTable.Rows(0).Item(8)
        TextBox_ENCPORT.Text = dataTable.Rows(0).Item(9)
        ComboBox_ENCTYPE.SelectedItem = dataTable.Rows(0).Item(10)
        TextBox_MCAST.Text = dataTable.Rows(0).Item(11)
        TextBox_MCASTPORT.Text = dataTable.Rows(0).Item(12)

        TextBox_PDNO.Text = dataTable.Rows(0).Item(13)
        TextBox_RFCBL.Text = dataTable.Rows(0).Item(14)
        TextBox_MGMTCBL.Text = dataTable.Rows(0).Item(15)
        TextBox_DATACBL.Text = dataTable.Rows(0).Item(16)
        TextBox_SWITCH.Text = dataTable.Rows(0).Item(17)
        TextBox_SATELLITE.Text = dataTable.Rows(0).Item(18)
        TextBox_TP.Text = dataTable.Rows(0).Item(19)
        TextBox_DISH.Text = dataTable.Rows(0).Item(20)
        TextBox_RACK.Text = dataTable.Rows(0).Item(21)

        TextBox_MTS.Text = dataTable.Rows(0).Item(22)
        TextBox_BITRATE.Text = dataTable.Rows(0).Item(23)
        TextBox_PMT.Text = dataTable.Rows(0).Item(24)
        TextBox_PCR.Text = dataTable.Rows(0).Item(25)
        TextBox_VPID.Text = dataTable.Rows(0).Item(26)
        TextBox_APID.Text = dataTable.Rows(0).Item(27)
        ComboBox_TVRad.SelectedItem = dataTable.Rows(0).Item(28)
        ComboBox_CODEC.SelectedItem = dataTable.Rows(0).Item(29)
        ComboBox_State.SelectedItem = dataTable.Rows(0).Item(30)
        ComboBox_PAYFTA.SelectedItem = dataTable.Rows(0).Item(31)

        ComboBox_BROADCASTER.SelectedItem = dataTable.Rows(0).Item(32)
        TextBox_RATE.Text = dataTable.Rows(0).Item(33)
        TextBox_CAS1PID.Text = dataTable.Rows(0).Item(34)
        TextBox_CAS2PID.Text = dataTable.Rows(0).Item(35)
        TextBox_CAS1AC.Text = dataTable.Rows(0).Item(36)
        TextBox_CAS2AC.Text = dataTable.Rows(0).Item(37)

        TextBox_IRDSER.Text = dataTable.Rows(0).Item(38)
        TextBox_IRDVC.Text = dataTable.Rows(0).Item(39)
        ComboBox_HDSD.SelectedItem = dataTable.Rows(0).Item(41)
        ComboBox_Scramble.SelectedItem = dataTable.Rows(0).Item(42)
        TextBox_PACKAGES.Text = dataTable.Rows(0).Item(43)
        TextBox_CAS1ECM.Text = dataTable.Rows(0).Item(44)
        TextBox_CAS2ECM.Text = dataTable.Rows(0).Item(45)







        DateTimePicker1.CustomFormat = "dd-MM-yyyy"
        'Dim iDate As String = "05/02/2005"
        Dim expenddt As Date
        Dim iDate As String = dataTable.Rows(0).Item(40)
        iDate = iDate.Replace("-", "/")
        Try
            expenddt = Date.ParseExact(iDate, "dd/MM/yyyy",
                System.Globalization.DateTimeFormatInfo.InvariantInfo)
        Catch ex As Exception
            MsgBox("Invalid Date", MsgBoxStyle.Exclamation, "Warning")
            expenddt = Now.Date
        End Try

        'MsgBox(expenddt.Day.ToString)
        DateTimePicker1.Value = New Date(expenddt.Year, expenddt.Month, expenddt.Day)

    End Sub

    Private Sub Button_LOAD_Click(sender As Object, e As EventArgs) Handles Button_LOAD.Click
        ChannelId = TextBox_CHID.Text
        'MsgBox(ChannelId)
        dataTable.Reset()
        LoadCHID()
    End Sub


    Private Sub ComboBox_BROADCASTER_TextChanged(sender As Object, e As EventArgs) Handles ComboBox_BROADCASTER.TextChanged
        Dim selectionStart As Integer = Me.ComboBox_BROADCASTER.SelectionStart
        Me.ComboBox_BROADCASTER.Text = Me.ComboBox_BROADCASTER.Text.ToUpper()
        Me.ComboBox_BROADCASTER.SelectionStart = selectionStart
    End Sub



    Private Sub ComboBox_ENCTYPE_TextChanged(sender As Object, e As EventArgs) Handles ComboBox_ENCTYPE.TextChanged
        Dim selectionStart As Integer = Me.ComboBox_ENCTYPE.SelectionStart
        Me.ComboBox_ENCTYPE.Text = Me.ComboBox_ENCTYPE.Text.ToUpper()
        Me.ComboBox_ENCTYPE.SelectionStart = selectionStart


    End Sub

    Private Sub ComboBox_CODEC_TextChanged(sender As Object, e As EventArgs) Handles ComboBox_CODEC.TextChanged
        Dim selectionStart As Integer = Me.ComboBox_CODEC.SelectionStart
        Me.ComboBox_CODEC.Text = Me.ComboBox_CODEC.Text.ToUpper()
        Me.ComboBox_CODEC.SelectionStart = selectionStart
    End Sub

    Private Sub Label46_Click(sender As Object, e As EventArgs) Handles Label46.Click

    End Sub
End Class