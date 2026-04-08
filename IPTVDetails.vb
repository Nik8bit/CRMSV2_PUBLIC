Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.IO
Imports System.Net

Imports System.Environment
Imports System.Reflection
Imports System.Threading
Imports System.Text.RegularExpressions
Imports System.Text
Public Class IPTVDetails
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
    Dim AppdataDir = GetFolderPath(SpecialFolder.ApplicationData) & "\\NiksLab\\CRMS2"
    Dim ChannelDetailIni = AppdataDir & "\\ColumnSizeIP.ini"
    Dim CheckboxIni = AppdataDir & "\\CheckBoxIP.ini"

    Private Sub IPTVDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        Dim App_Settings_Maximize As String = App_Settings_Reg.GetValue("IPMaximized", "0")



        Var_AllowPopulate = False
        Combo_Search.Items.Add("NAME")
        Combo_Search.Items.Add("LCN")
        Combo_Search.Items.Add("MULTICAST IP")
        Combo_Search.Items.Add("MULTICAST PORT")
        Combo_Search.Items.Add("STREAM URL")
        Combo_Search.Items.Add("MEDIA SERVER")
        Combo_Search.Items.Add("SWITCH")
        Combo_Search.Items.Add("BROADCASTER")
        Combo_Search.Items.Add("PACKAGES")
        Combo_Search.Items.Add("RATE")
        Combo_Search.Items.Add("ADDED DATE")
        Combo_Search.SelectedItem = "NAME"

        Combo_HDSD.Items.Add("ANY")
        Combo_HDSD.SelectedIndex = 0

        Combo_TVRADIO.Items.Add("ANY")
        Combo_TVRADIO.SelectedIndex = 0

        ComboBox_PayFta.Items.Add("ANY")
        ComboBox_PayFta.Items.Add("PAY")
        ComboBox_PayFta.Items.Add("FTA")
        ComboBox_PayFta.SelectedIndex = 0

        ComboBox_State.Items.Add("ANY")
        ComboBox_State.Items.Add("UP")
        ComboBox_State.Items.Add("DOWN")
        ComboBox_State.SelectedIndex = 0

        EnableDoubleBuffered(DataGridView_IPTV) ' Added to Speedup Datagridview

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
        databaseCmd.CommandText = "SELECT DISTINCT CATEGORY FROM IPTV"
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
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT TVRADIO FROM IPTV"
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

        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT DISTINCT HD FROM IPTV"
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


        databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT LCN, NAME, CATEGORY, RATE, STREAMURL, MCASTIP, MCASTPORT, HD, LANG, MEDIASRV, SWITCH, " &
        "STATE, BROADCASTER, PACKAGE, ADDDATE, DRM, TVRADIO, PAYFTA FROM IPTV ORDER BY LCN"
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

        DataGridView_IPTV.DataSource = dataTable
        CheckBoxManage("Load")
        _UpdateDatagrid()
        TextBox_Name.Select()
        Var_AllowPopulate = True
        Count_Total_Items = dataTable.Rows.Count
        Label_Count.Text = DataGridView_IPTV.RowCount.ToString + " of " + Count_Total_Items
    End Sub

    Private Sub _UpdateDatagrid()
        With DataGridView_IPTV
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            '.RowHeadersVisible = False
            .RowHeadersWidth = 25
            .Columns(0).Width = 40  'SID
            .Columns(0).HeaderCell.Value = "LCN"
            .Columns(1).HeaderCell.Value = "NAME"
            .Columns(2).HeaderCell.Value = "CATEGORY"
            .Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            .Columns(3).HeaderCell.Value = "RATE"
            .Columns(4).HeaderCell.Value = "STREAM URL"
            .Columns(4).DefaultCellStyle.BackColor = Color.Aquamarine
            .Columns(5).HeaderCell.Value = "MULTICAST IP"
            .Columns(6).HeaderCell.Value = "MULTICAST PORT"
            .Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            .Columns(7).HeaderCell.Value = "HD/SD"
            .Columns(8).HeaderCell.Value = "LANGUAGE"
            .Columns(9).HeaderCell.Value = "MEDIA SERVER"
            .Columns(9).DefaultCellStyle.Format = "t"
            .Columns(10).HeaderCell.Value = "SWITCH"
            .Columns(11).HeaderCell.Value = "STATE"
            .Columns(12).HeaderCell.Value = "BROADCASTER"
            .Columns(13).HeaderCell.Value = "PACKAGE"
            .Columns(14).HeaderCell.Value = "ADDED DATE"
            .Columns(15).HeaderCell.Value = "DRM"
            .Columns(16).HeaderCell.Value = "TV/RADIO"
            .Columns(17).HeaderCell.Value = "PAY/FTA"

        End With
        ReadColumnsize(DataGridView_IPTV.ColumnCount)
        'cwid = DataGridView1.Columns(26).Width
        'MsgBox("dd" & cwid, MsgBoxStyle.Information, "f")
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox_Name.TextChanged, TextBox_Category.TextChanged, CheckBox_KeywordAny.CheckedChanged
        If TextBox_Name.Text.Contains("'") Then TextBox_Name.Text = ""
        If TextBox_Category.Text.Contains("'") Then TextBox_Category.Text = ""
        PopulateDB()
    End Sub

    Private Sub ComboBox_State_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_PayFta.SelectedIndexChanged, Combo_Search.SelectedIndexChanged, ComboBox_State.SelectedIndexChanged, Combo_HDSD.SelectedIndexChanged, Combo_TVRADIO.SelectedIndexChanged
        If Var_AllowPopulate = True Then
            PopulateDB()
        End If
    End Sub

    Public Sub PopulateDB()

        Dim Ppl_Keyword, Ppl_SrchColumn, Ppl_Category, Ppl_CHtype, Ppl_AnyStr, Ppl_Chstate, Ppl_TVradio, Ppl_PayFta As String
        Ppl_Keyword = TextBox_Name.Text
        Ppl_Category = TextBox_Category.Text
        Ppl_CHtype = Combo_HDSD.Text
        Ppl_TVradio = Combo_TVRADIO.Text
        Ppl_PayFta = ComboBox_PayFta.Text


        If Ppl_Keyword = "" Then Ppl_Keyword = "%"
        If Ppl_Category = "" Then Ppl_Category = "%"
        If Ppl_TVradio = "ANY" Then Ppl_TVradio = "%"
        If Ppl_CHtype = "ANY" Then Ppl_CHtype = "%"
        If Ppl_PayFta = "ANY" Then Ppl_PayFta = "%"

        Ppl_SrchColumn = LookupTable(Combo_Search.Text)
        Ppl_Chstate = LookupTable(ComboBox_State.Text)

        If CheckBox_KeywordAny.Checked Then
            Ppl_AnyStr = "%"
        Else
            Ppl_AnyStr = ""
        End If
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn

        databaseCmd.CommandText = "SELECT LCN, NAME, CATEGORY, RATE, STREAMURL, MCASTIP, MCASTPORT, HD, LANG, MEDIASRV, SWITCH, " &
        "STATE, BROADCASTER, PACKAGE, ADDDATE, DRM, TVRADIO, PAYFTA FROM IPTV WHERE " + Ppl_SrchColumn + " LIKE '" + Ppl_AnyStr + Ppl_Keyword + "%'" +
        " AND CATEGORY LIKE '%" + Ppl_Category + "%'" + " AND TVRADIO LIKE '" + Ppl_TVradio +
        "' AND STATE LIKE '" + Ppl_Chstate + "' AND HD LIKE '" + Ppl_CHtype + "' AND PAYFTA LIKE '" + Ppl_PayFta + "' ORDER BY LCN ASC"
        Clipboard.SetText(databaseCmd.CommandText)


        dataTable.Clear()
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
            DataGridView_IPTV.DataSource = dataTable
        Catch ex As Exception
            DbError = 1
        End Try
        Label_Count.Text = DataGridView_IPTV.RowCount.ToString + " of " + Count_Total_Items
    End Sub

    Public Function LookupTable(ByVal lookup_Input As String)
        Dim indexPop As Long
        Dim ArraySrc As String() = {"NAME", "LCN", "MULTICAST IP", "MULTICAST PORT", "STREAM URL",
         "ANY", "UP", "DOWN", "BROADCASTER", "PACKAGE", "RATE", "HD/SD", "LANGUAGE",
         "ADDED DATE", "SWITCH", "DRM"}

        Dim ArrayTGt As String() = {"NAME", "LCN", "MCASTIP", "MCASTPORT", "STREAMURL",
        "%", "UP", "DOWN", "BROADCASTER", "PACKAGE", "RATE", "HD", "LANG",
        "ADDDATE", "SWITCH", "DRM"}

        For indexPop = LBound(ArraySrc) To UBound(ArraySrc)
            If ArraySrc(indexPop) = lookup_Input Then
                Return ArrayTGt(indexPop)
            End If
        Next indexPop
        Return 0
    End Function

    Private Sub CheckBoxManage(CBM_OP)

        If DbError = 1 Then Return
        Dim ControlsArray() = {CheckBox_LCN, CheckBox_CATEGORY, CheckBox_CATEGORY, CheckBox_RATE, CheckBox_STREAMURL,
                                 CheckBox_MCASTIP, CheckBox_MCASTPORT, CheckBox_CHType, CheckBox_LANG, CheckBox_MEDIASERV,
                                 CheckBox_SWITCH, CheckBox_STATE, CheckBox_BCASTER, CheckBox_PACKAGES, CheckBox_DATEADDED,
                                 CheckBox_DRM, CheckBox_TVRADIO, CheckBox_PAYFTA}
        Dim cwid
        Dim IniCheckBox As IniFile = New IniFile

        If CBM_OP = "Load" Then
            Try
                IniCheckBox.Load(CheckboxIni)
                For i = 0 To ControlsArray.Length - 1
                    If i = 1 Then Continue For
                    Try
                        cwid = IniCheckBox.GetKeyValue("CHECKBOX", "" & i)
                        If cwid = "1" Then
                            ControlsArray(i).CheckState = CheckState.Checked
                            DataGridView_IPTV.Columns(i).Visible = True
                        ElseIf cwid = "0" Then
                            DataGridView_IPTV.Columns(i).Visible = False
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
                If i = 1 Then Continue For
                If ControlsArray(i).CheckState = CheckState.Checked Then
                    DataGridView_IPTV.Columns(i).Visible = True
                    IniCheckBox.AddSection("CHECKBOX").AddKey(i).Value = "1"
                ElseIf ControlsArray(i).CheckState = CheckState.Unchecked Then
                    DataGridView_IPTV.Columns(i).Visible = False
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
                If i = 1 Then Continue For
                ControlsArray(i).CheckState = CheckState.Checked
            Next

        End If
    End Sub

    Private Sub CheckBox_TS_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_LCN.CheckedChanged, CheckBox_CATEGORY.CheckedChanged, CheckBox_CATEGORY.CheckedChanged,
                                CheckBox_RATE.CheckedChanged, CheckBox_CHType.CheckedChanged, CheckBox_LANG.CheckedChanged,
                                CheckBox_MCASTIP.CheckedChanged, CheckBox_MCASTPORT.CheckedChanged, CheckBox_STREAMURL.CheckedChanged, CheckBox_MEDIASERV.CheckedChanged,
                                CheckBox_SWITCH.CheckedChanged, CheckBox_STATE.CheckedChanged, CheckBox_DRM.CheckedChanged, CheckBox_TVRADIO.CheckedChanged,
                               CheckBox_BCASTER.CheckedChanged, CheckBox_PACKAGES.CheckedChanged, CheckBox_DATEADDED.CheckedChanged, CheckBox_PAYFTA.CheckedChanged
        CheckBoxManage("Save")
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
                    DataGridView_IPTV.Columns(i).Width = cwid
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
            cwid = DataGridView_IPTV.Columns(i).Width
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

    Private Sub DataGridView_IPTV_KeyUp(sender As Object, e As KeyEventArgs) Handles DataGridView_IPTV.KeyUp, Combo_Search.KeyUp
        If e.KeyCode = Keys.Escape Then
            TextBox_Name.Text = ""
            TextBox_Name.Text = ""
            TextBox_Category.Text = ""
            TextBox_Name.Select()
        End If
    End Sub

    Private Sub IPTV_Layout(sender As Object, e As LayoutEventArgs) Handles MyBase.Layout
        If DbError = 1 Then Me.Close()
    End Sub

    Private Sub IPTVDetails_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If DbError = 0 Then
            WriteColumnsize(DataGridView_IPTV.ColumnCount)
            CheckBoxManage("Save")
            If Me.WindowState = FormWindowState.Maximized Then
                App_Settings_Reg.SetValue("IPMaximized", "1")
            Else
                App_Settings_Reg.SetValue("IPMaximized", "0")
            End If
            Dispose()
        End If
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