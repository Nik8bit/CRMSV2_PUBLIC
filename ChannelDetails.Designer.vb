<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChannelDetails
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChannelDetails))
        Me.Label_Count = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.TextBox_Name = New System.Windows.Forms.TextBox()
        Me.TextBox_Category = New System.Windows.Forms.TextBox()
        Me.TextBoxEncoderNo = New System.Windows.Forms.TextBox()
        Me.CheckBox_KeywordAny = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Combo_Search = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBox_EncoderPort = New System.Windows.Forms.TextBox()
        Me.Combo_EncoderType = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.ComboBox_PayFta = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.ComboBox_Scramble = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Combo_TVRADIO = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Combo_HDSD = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Combo_Codec = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ComboBox_State = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label_Loadeddb = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.EditToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddChannelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditChannelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteChannelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuDatagrid = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItemPlay = New System.Windows.Forms.ToolStripMenuItem()
        Me.PotPlayerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VLCToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TSReaderToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItemManage = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChromeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InternetExplorerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FirefoxToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChangeStateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UPToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DOWNToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItemEdit = New System.Windows.Forms.ToolStripMenuItem()
        Me.PackageDetailsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CheckBox_CAS2ECM = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CAS1ECM = New System.Windows.Forms.CheckBox()
        Me.CheckBox_PACKAGES = New System.Windows.Forms.CheckBox()
        Me.CheckBox_Scramble = New System.Windows.Forms.CheckBox()
        Me.CheckBox_TP = New System.Windows.Forms.CheckBox()
        Me.CheckBox_TVRADIO = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CHType = New System.Windows.Forms.CheckBox()
        Me.CheckBox_PAY = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CODEC = New System.Windows.Forms.CheckBox()
        Me.CheckBox_SPTS = New System.Windows.Forms.CheckBox()
        Me.CheckBox_SWITCH = New System.Windows.Forms.CheckBox()
        Me.CheckBox_DATACBL = New System.Windows.Forms.CheckBox()
        Me.CheckBox_MGMTCBL = New System.Windows.Forms.CheckBox()
        Me.CheckBox_RFCBL = New System.Windows.Forms.CheckBox()
        Me.CheckBox_PDNUM = New System.Windows.Forms.CheckBox()
        Me.CheckBox_MCASTPORT = New System.Windows.Forms.CheckBox()
        Me.CheckBox_MCASTIP = New System.Windows.Forms.CheckBox()
        Me.CheckBox_ENCTYPE = New System.Windows.Forms.CheckBox()
        Me.CheckBox_ENCPORT = New System.Windows.Forms.CheckBox()
        Me.CheckBox_ENCNUM = New System.Windows.Forms.CheckBox()
        Me.CheckBox_MGMT = New System.Windows.Forms.CheckBox()
        Me.CheckBox_BQNAME = New System.Windows.Forms.CheckBox()
        Me.CheckBox_BQNO = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CATEGORY = New System.Windows.Forms.CheckBox()
        Me.CheckBox_LCN = New System.Windows.Forms.CheckBox()
        Me.CheckBox_DATEADDED = New System.Windows.Forms.CheckBox()
        Me.CheckBox_IRDVC = New System.Windows.Forms.CheckBox()
        Me.CheckBox_IRDSerial = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CHID = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CAS2PID = New System.Windows.Forms.CheckBox()
        Me.CheckBox_DISH = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CAS1PID = New System.Windows.Forms.CheckBox()
        Me.CheckBox_RATE = New System.Windows.Forms.CheckBox()
        Me.CheckBox_BCASTER = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CAS2AC = New System.Windows.Forms.CheckBox()
        Me.CheckBox_RACK = New System.Windows.Forms.CheckBox()
        Me.CheckBox_SAT = New System.Windows.Forms.CheckBox()
        Me.CheckBox_STATE = New System.Windows.Forms.CheckBox()
        Me.CheckBox_APID = New System.Windows.Forms.CheckBox()
        Me.CheckBox_VPID = New System.Windows.Forms.CheckBox()
        Me.CheckBox_PCR = New System.Windows.Forms.CheckBox()
        Me.CheckBox_PMT = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CAS1AC = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CBR = New System.Windows.Forms.CheckBox()
        Me.CheckBox_TS = New System.Windows.Forms.CheckBox()
        Me.Timer_Idle = New System.Windows.Forms.Timer(Me.components)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.ContextMenuDatagrid.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label_Count
        '
        Me.Label_Count.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label_Count.AutoSize = True
        Me.Label_Count.Location = New System.Drawing.Point(69, 465)
        Me.Label_Count.Name = "Label_Count"
        Me.Label_Count.Size = New System.Drawing.Size(16, 13)
        Me.Label_Count.TabIndex = 37
        Me.Label_Count.Text = "0 "
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(1, 135)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.Size = New System.Drawing.Size(1101, 327)
        Me.DataGridView1.TabIndex = 12
        '
        'TextBox_Name
        '
        Me.TextBox_Name.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_Name.Location = New System.Drawing.Point(6, 25)
        Me.TextBox_Name.Name = "TextBox_Name"
        Me.TextBox_Name.Size = New System.Drawing.Size(140, 20)
        Me.TextBox_Name.TabIndex = 1
        '
        'TextBox_Category
        '
        Me.TextBox_Category.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_Category.Location = New System.Drawing.Point(329, 25)
        Me.TextBox_Category.Name = "TextBox_Category"
        Me.TextBox_Category.Size = New System.Drawing.Size(143, 20)
        Me.TextBox_Category.TabIndex = 7
        '
        'TextBoxEncoderNo
        '
        Me.TextBoxEncoderNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBoxEncoderNo.Location = New System.Drawing.Point(478, 25)
        Me.TextBoxEncoderNo.Name = "TextBoxEncoderNo"
        Me.TextBoxEncoderNo.Size = New System.Drawing.Size(64, 20)
        Me.TextBoxEncoderNo.TabIndex = 3
        '
        'CheckBox_KeywordAny
        '
        Me.CheckBox_KeywordAny.AutoSize = True
        Me.CheckBox_KeywordAny.Location = New System.Drawing.Point(279, 26)
        Me.CheckBox_KeywordAny.Name = "CheckBox_KeywordAny"
        Me.CheckBox_KeywordAny.Size = New System.Drawing.Size(44, 17)
        Me.CheckBox_KeywordAny.TabIndex = 2
        Me.CheckBox_KeywordAny.Text = "Any"
        Me.CheckBox_KeywordAny.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(328, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 13)
        Me.Label2.TabIndex = 44
        Me.Label2.Text = "Category"
        '
        'Combo_Search
        '
        Me.Combo_Search.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo_Search.FormattingEnabled = True
        Me.Combo_Search.Location = New System.Drawing.Point(152, 24)
        Me.Combo_Search.Name = "Combo_Search"
        Me.Combo_Search.Size = New System.Drawing.Size(121, 21)
        Me.Combo_Search.Sorted = True
        Me.Combo_Search.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(475, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 13)
        Me.Label1.TabIndex = 46
        Me.Label1.Text = "Encoder No."
        '
        'TextBox_EncoderPort
        '
        Me.TextBox_EncoderPort.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_EncoderPort.Location = New System.Drawing.Point(548, 25)
        Me.TextBox_EncoderPort.Name = "TextBox_EncoderPort"
        Me.TextBox_EncoderPort.Size = New System.Drawing.Size(66, 20)
        Me.TextBox_EncoderPort.TabIndex = 4
        '
        'Combo_EncoderType
        '
        Me.Combo_EncoderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo_EncoderType.FormattingEnabled = True
        Me.Combo_EncoderType.Location = New System.Drawing.Point(620, 24)
        Me.Combo_EncoderType.Name = "Combo_EncoderType"
        Me.Combo_EncoderType.Size = New System.Drawing.Size(74, 21)
        Me.Combo_EncoderType.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(545, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(69, 13)
        Me.Label3.TabIndex = 49
        Me.Label3.Text = "Encoder Port"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(620, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 13)
        Me.Label4.TabIndex = 50
        Me.Label4.Text = "Encoder Type"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(5, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(48, 13)
        Me.Label5.TabIndex = 51
        Me.Label5.Text = "Keyword"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.ComboBox_PayFta)
        Me.GroupBox2.Controls.Add(Me.Label15)
        Me.GroupBox2.Controls.Add(Me.ComboBox_Scramble)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Controls.Add(Me.Combo_TVRADIO)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.Combo_HDSD)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.Combo_Codec)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.ComboBox_State)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Combo_EncoderType)
        Me.GroupBox2.Controls.Add(Me.TextBox_EncoderPort)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.Combo_Search)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.CheckBox_KeywordAny)
        Me.GroupBox2.Controls.Add(Me.TextBoxEncoderNo)
        Me.GroupBox2.Controls.Add(Me.TextBox_Category)
        Me.GroupBox2.Controls.Add(Me.TextBox_Name)
        Me.GroupBox2.Location = New System.Drawing.Point(1, -7)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1101, 51)
        Me.GroupBox2.TabIndex = 53
        Me.GroupBox2.TabStop = False
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(1034, 8)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(53, 13)
        Me.Label16.TabIndex = 63
        Me.Label16.Text = "PAY/FTA"
        '
        'ComboBox_PayFta
        '
        Me.ComboBox_PayFta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_PayFta.FormattingEnabled = True
        Me.ComboBox_PayFta.Location = New System.Drawing.Point(1034, 24)
        Me.ComboBox_PayFta.Name = "ComboBox_PayFta"
        Me.ComboBox_PayFta.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ComboBox_PayFta.Size = New System.Drawing.Size(63, 21)
        Me.ComboBox_PayFta.TabIndex = 62
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(963, 8)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(51, 13)
        Me.Label15.TabIndex = 61
        Me.Label15.Text = "Scramble"
        '
        'ComboBox_Scramble
        '
        Me.ComboBox_Scramble.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_Scramble.FormattingEnabled = True
        Me.ComboBox_Scramble.Location = New System.Drawing.Point(963, 24)
        Me.ComboBox_Scramble.Name = "ComboBox_Scramble"
        Me.ComboBox_Scramble.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ComboBox_Scramble.Size = New System.Drawing.Size(63, 21)
        Me.ComboBox_Scramble.TabIndex = 60
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(894, 8)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(54, 13)
        Me.Label14.TabIndex = 59
        Me.Label14.Text = "TV/Radio"
        '
        'Combo_TVRADIO
        '
        Me.Combo_TVRADIO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo_TVRADIO.FormattingEnabled = True
        Me.Combo_TVRADIO.Location = New System.Drawing.Point(894, 24)
        Me.Combo_TVRADIO.Name = "Combo_TVRADIO"
        Me.Combo_TVRADIO.Size = New System.Drawing.Size(63, 21)
        Me.Combo_TVRADIO.TabIndex = 58
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(839, 8)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(43, 13)
        Me.Label13.TabIndex = 57
        Me.Label13.Text = "HD/SD"
        '
        'Combo_HDSD
        '
        Me.Combo_HDSD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo_HDSD.FormattingEnabled = True
        Me.Combo_HDSD.Location = New System.Drawing.Point(839, 24)
        Me.Combo_HDSD.Name = "Combo_HDSD"
        Me.Combo_HDSD.Size = New System.Drawing.Size(49, 21)
        Me.Combo_HDSD.TabIndex = 56
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(755, 8)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(38, 13)
        Me.Label12.TabIndex = 55
        Me.Label12.Text = "Codec"
        '
        'Combo_Codec
        '
        Me.Combo_Codec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo_Codec.FormattingEnabled = True
        Me.Combo_Codec.Location = New System.Drawing.Point(755, 24)
        Me.Combo_Codec.Name = "Combo_Codec"
        Me.Combo_Codec.Size = New System.Drawing.Size(78, 21)
        Me.Combo_Codec.TabIndex = 54
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(697, 9)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(37, 13)
        Me.Label10.TabIndex = 53
        Me.Label10.Text = "Status"
        '
        'ComboBox_State
        '
        Me.ComboBox_State.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_State.FormattingEnabled = True
        Me.ComboBox_State.Location = New System.Drawing.Point(700, 24)
        Me.ComboBox_State.Name = "ComboBox_State"
        Me.ComboBox_State.Size = New System.Drawing.Size(44, 21)
        Me.ComboBox_State.TabIndex = 52
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(1020, 464)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 13)
        Me.Label6.TabIndex = 54
        Me.Label6.Text = "--=[ZEDNA]=--"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'Label9
        '
        Me.Label9.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(3, 464)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(69, 13)
        Me.Label9.TabIndex = 55
        Me.Label9.Text = "No. Of Items:"
        '
        'Label11
        '
        Me.Label11.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(165, 464)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(64, 13)
        Me.Label11.TabIndex = 57
        Me.Label11.Text = "Loaded DB:"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label_Loadeddb
        '
        Me.Label_Loadeddb.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label_Loadeddb.AutoSize = True
        Me.Label_Loadeddb.Location = New System.Drawing.Point(228, 464)
        Me.Label_Loadeddb.Name = "Label_Loadeddb"
        Me.Label_Loadeddb.Size = New System.Drawing.Size(0, 13)
        Me.Label_Loadeddb.TabIndex = 58
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EditToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.MenuStrip1.Size = New System.Drawing.Size(1105, 31)
        Me.MenuStrip1.TabIndex = 59
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'EditToolStripMenuItem
        '
        Me.EditToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddChannelToolStripMenuItem, Me.EditChannelToolStripMenuItem, Me.DeleteChannelToolStripMenuItem})
        Me.EditToolStripMenuItem.Name = "EditToolStripMenuItem"
        Me.EditToolStripMenuItem.Size = New System.Drawing.Size(51, 27)
        Me.EditToolStripMenuItem.Text = "&Edit"
        '
        'AddChannelToolStripMenuItem
        '
        Me.AddChannelToolStripMenuItem.Name = "AddChannelToolStripMenuItem"
        Me.AddChannelToolStripMenuItem.Size = New System.Drawing.Size(197, 28)
        Me.AddChannelToolStripMenuItem.Text = "&Add Channel"
        '
        'EditChannelToolStripMenuItem
        '
        Me.EditChannelToolStripMenuItem.Name = "EditChannelToolStripMenuItem"
        Me.EditChannelToolStripMenuItem.Size = New System.Drawing.Size(197, 28)
        Me.EditChannelToolStripMenuItem.Text = "&Edit Channel"
        '
        'DeleteChannelToolStripMenuItem
        '
        Me.DeleteChannelToolStripMenuItem.Name = "DeleteChannelToolStripMenuItem"
        Me.DeleteChannelToolStripMenuItem.Size = New System.Drawing.Size(197, 28)
        Me.DeleteChannelToolStripMenuItem.Text = "&Delete Channel"
        '
        'ContextMenuDatagrid
        '
        Me.ContextMenuDatagrid.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuDatagrid.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItemPlay, Me.ToolStripMenuItemManage, Me.ChangeStateToolStripMenuItem, Me.ToolStripMenuItemEdit, Me.PackageDetailsToolStripMenuItem})
        Me.ContextMenuDatagrid.Name = "ContextMenuDatagrid"
        Me.ContextMenuDatagrid.Size = New System.Drawing.Size(199, 144)
        '
        'ToolStripMenuItemPlay
        '
        Me.ToolStripMenuItemPlay.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PotPlayerToolStripMenuItem, Me.VLCToolStripMenuItem, Me.TSReaderToolStripMenuItem})
        Me.ToolStripMenuItemPlay.Name = "ToolStripMenuItemPlay"
        Me.ToolStripMenuItemPlay.Size = New System.Drawing.Size(198, 28)
        Me.ToolStripMenuItemPlay.Text = "Play with"
        '
        'PotPlayerToolStripMenuItem
        '
        Me.PotPlayerToolStripMenuItem.Name = "PotPlayerToolStripMenuItem"
        Me.PotPlayerToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.PotPlayerToolStripMenuItem.Text = "Pot Player"
        '
        'VLCToolStripMenuItem
        '
        Me.VLCToolStripMenuItem.Name = "VLCToolStripMenuItem"
        Me.VLCToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.VLCToolStripMenuItem.Text = "VLC"
        '
        'TSReaderToolStripMenuItem
        '
        Me.TSReaderToolStripMenuItem.Name = "TSReaderToolStripMenuItem"
        Me.TSReaderToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.TSReaderToolStripMenuItem.Text = "TS Reader"
        '
        'ToolStripMenuItemManage
        '
        Me.ToolStripMenuItemManage.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ChromeToolStripMenuItem, Me.InternetExplorerToolStripMenuItem, Me.FirefoxToolStripMenuItem})
        Me.ToolStripMenuItemManage.Name = "ToolStripMenuItemManage"
        Me.ToolStripMenuItemManage.Size = New System.Drawing.Size(198, 28)
        Me.ToolStripMenuItemManage.Text = "Manage with"
        '
        'ChromeToolStripMenuItem
        '
        Me.ChromeToolStripMenuItem.Name = "ChromeToolStripMenuItem"
        Me.ChromeToolStripMenuItem.Size = New System.Drawing.Size(208, 28)
        Me.ChromeToolStripMenuItem.Text = "Chrome"
        '
        'InternetExplorerToolStripMenuItem
        '
        Me.InternetExplorerToolStripMenuItem.Name = "InternetExplorerToolStripMenuItem"
        Me.InternetExplorerToolStripMenuItem.Size = New System.Drawing.Size(208, 28)
        Me.InternetExplorerToolStripMenuItem.Text = "Internet Explorer"
        '
        'FirefoxToolStripMenuItem
        '
        Me.FirefoxToolStripMenuItem.Name = "FirefoxToolStripMenuItem"
        Me.FirefoxToolStripMenuItem.Size = New System.Drawing.Size(208, 28)
        Me.FirefoxToolStripMenuItem.Text = "Firefox"
        '
        'ChangeStateToolStripMenuItem
        '
        Me.ChangeStateToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UPToolStripMenuItem, Me.DOWNToolStripMenuItem})
        Me.ChangeStateToolStripMenuItem.Name = "ChangeStateToolStripMenuItem"
        Me.ChangeStateToolStripMenuItem.Size = New System.Drawing.Size(198, 28)
        Me.ChangeStateToolStripMenuItem.Text = "Change State"
        '
        'UPToolStripMenuItem
        '
        Me.UPToolStripMenuItem.Name = "UPToolStripMenuItem"
        Me.UPToolStripMenuItem.Size = New System.Drawing.Size(134, 28)
        Me.UPToolStripMenuItem.Text = "UP"
        '
        'DOWNToolStripMenuItem
        '
        Me.DOWNToolStripMenuItem.Name = "DOWNToolStripMenuItem"
        Me.DOWNToolStripMenuItem.Size = New System.Drawing.Size(134, 28)
        Me.DOWNToolStripMenuItem.Text = "DOWN"
        '
        'ToolStripMenuItemEdit
        '
        Me.ToolStripMenuItemEdit.Name = "ToolStripMenuItemEdit"
        Me.ToolStripMenuItemEdit.Size = New System.Drawing.Size(198, 28)
        Me.ToolStripMenuItemEdit.Text = "Edit"
        '
        'PackageDetailsToolStripMenuItem
        '
        Me.PackageDetailsToolStripMenuItem.Name = "PackageDetailsToolStripMenuItem"
        Me.PackageDetailsToolStripMenuItem.Size = New System.Drawing.Size(198, 28)
        Me.PackageDetailsToolStripMenuItem.Text = "Package Details"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CAS2ECM)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CAS1ECM)
        Me.GroupBox1.Controls.Add(Me.CheckBox_PACKAGES)
        Me.GroupBox1.Controls.Add(Me.CheckBox_Scramble)
        Me.GroupBox1.Controls.Add(Me.CheckBox_TP)
        Me.GroupBox1.Controls.Add(Me.CheckBox_TVRADIO)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CHType)
        Me.GroupBox1.Controls.Add(Me.CheckBox_PAY)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CODEC)
        Me.GroupBox1.Controls.Add(Me.CheckBox_SPTS)
        Me.GroupBox1.Controls.Add(Me.CheckBox_SWITCH)
        Me.GroupBox1.Controls.Add(Me.CheckBox_DATACBL)
        Me.GroupBox1.Controls.Add(Me.CheckBox_MGMTCBL)
        Me.GroupBox1.Controls.Add(Me.CheckBox_RFCBL)
        Me.GroupBox1.Controls.Add(Me.CheckBox_PDNUM)
        Me.GroupBox1.Controls.Add(Me.CheckBox_MCASTPORT)
        Me.GroupBox1.Controls.Add(Me.CheckBox_MCASTIP)
        Me.GroupBox1.Controls.Add(Me.CheckBox_ENCTYPE)
        Me.GroupBox1.Controls.Add(Me.CheckBox_ENCPORT)
        Me.GroupBox1.Controls.Add(Me.CheckBox_ENCNUM)
        Me.GroupBox1.Controls.Add(Me.CheckBox_MGMT)
        Me.GroupBox1.Controls.Add(Me.CheckBox_BQNAME)
        Me.GroupBox1.Controls.Add(Me.CheckBox_BQNO)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CATEGORY)
        Me.GroupBox1.Controls.Add(Me.CheckBox_LCN)
        Me.GroupBox1.Controls.Add(Me.CheckBox_DATEADDED)
        Me.GroupBox1.Controls.Add(Me.CheckBox_IRDVC)
        Me.GroupBox1.Controls.Add(Me.CheckBox_IRDSerial)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CHID)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CAS2PID)
        Me.GroupBox1.Controls.Add(Me.CheckBox_DISH)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CAS1PID)
        Me.GroupBox1.Controls.Add(Me.CheckBox_RATE)
        Me.GroupBox1.Controls.Add(Me.CheckBox_BCASTER)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CAS2AC)
        Me.GroupBox1.Controls.Add(Me.CheckBox_RACK)
        Me.GroupBox1.Controls.Add(Me.CheckBox_SAT)
        Me.GroupBox1.Controls.Add(Me.CheckBox_STATE)
        Me.GroupBox1.Controls.Add(Me.CheckBox_APID)
        Me.GroupBox1.Controls.Add(Me.CheckBox_VPID)
        Me.GroupBox1.Controls.Add(Me.CheckBox_PCR)
        Me.GroupBox1.Controls.Add(Me.CheckBox_PMT)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CAS1AC)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CBR)
        Me.GroupBox1.Controls.Add(Me.CheckBox_TS)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 39)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1099, 94)
        Me.GroupBox1.TabIndex = 60
        Me.GroupBox1.TabStop = False
        '
        'CheckBox_CAS2ECM
        '
        Me.CheckBox_CAS2ECM.AutoSize = True
        Me.CheckBox_CAS2ECM.Location = New System.Drawing.Point(237, 71)
        Me.CheckBox_CAS2ECM.Name = "CheckBox_CAS2ECM"
        Me.CheckBox_CAS2ECM.Size = New System.Drawing.Size(79, 17)
        Me.CheckBox_CAS2ECM.TabIndex = 122
        Me.CheckBox_CAS2ECM.Text = "CAS2 ECM"
        Me.CheckBox_CAS2ECM.UseVisualStyleBackColor = True
        '
        'CheckBox_CAS1ECM
        '
        Me.CheckBox_CAS1ECM.AutoSize = True
        Me.CheckBox_CAS1ECM.Location = New System.Drawing.Point(155, 71)
        Me.CheckBox_CAS1ECM.Name = "CheckBox_CAS1ECM"
        Me.CheckBox_CAS1ECM.Size = New System.Drawing.Size(79, 17)
        Me.CheckBox_CAS1ECM.TabIndex = 121
        Me.CheckBox_CAS1ECM.Text = "CAS1 ECM"
        Me.CheckBox_CAS1ECM.UseVisualStyleBackColor = True
        '
        'CheckBox_PACKAGES
        '
        Me.CheckBox_PACKAGES.AutoSize = True
        Me.CheckBox_PACKAGES.Location = New System.Drawing.Point(292, 52)
        Me.CheckBox_PACKAGES.Name = "CheckBox_PACKAGES"
        Me.CheckBox_PACKAGES.Size = New System.Drawing.Size(83, 17)
        Me.CheckBox_PACKAGES.TabIndex = 120
        Me.CheckBox_PACKAGES.Text = "PACKAGES"
        Me.CheckBox_PACKAGES.UseVisualStyleBackColor = True
        '
        'CheckBox_Scramble
        '
        Me.CheckBox_Scramble.AutoSize = True
        Me.CheckBox_Scramble.Location = New System.Drawing.Point(67, 71)
        Me.CheckBox_Scramble.Name = "CheckBox_Scramble"
        Me.CheckBox_Scramble.Size = New System.Drawing.Size(84, 17)
        Me.CheckBox_Scramble.TabIndex = 119
        Me.CheckBox_Scramble.Text = "SCRAMBLE"
        Me.CheckBox_Scramble.UseVisualStyleBackColor = True
        '
        'CheckBox_TP
        '
        Me.CheckBox_TP.AutoSize = True
        Me.CheckBox_TP.Location = New System.Drawing.Point(435, 32)
        Me.CheckBox_TP.Name = "CheckBox_TP"
        Me.CheckBox_TP.Size = New System.Drawing.Size(40, 17)
        Me.CheckBox_TP.TabIndex = 118
        Me.CheckBox_TP.Text = "TP"
        Me.CheckBox_TP.UseVisualStyleBackColor = True
        '
        'CheckBox_TVRADIO
        '
        Me.CheckBox_TVRADIO.AutoSize = True
        Me.CheckBox_TVRADIO.Location = New System.Drawing.Point(940, 32)
        Me.CheckBox_TVRADIO.Name = "CheckBox_TVRADIO"
        Me.CheckBox_TVRADIO.Size = New System.Drawing.Size(79, 17)
        Me.CheckBox_TVRADIO.TabIndex = 117
        Me.CheckBox_TVRADIO.Text = "TV/RADIO"
        Me.CheckBox_TVRADIO.UseVisualStyleBackColor = True
        '
        'CheckBox_CHType
        '
        Me.CheckBox_CHType.AutoSize = True
        Me.CheckBox_CHType.Location = New System.Drawing.Point(3, 71)
        Me.CheckBox_CHType.Name = "CheckBox_CHType"
        Me.CheckBox_CHType.Size = New System.Drawing.Size(62, 17)
        Me.CheckBox_CHType.TabIndex = 116
        Me.CheckBox_CHType.Text = "HD/SD"
        Me.CheckBox_CHType.UseVisualStyleBackColor = True
        '
        'CheckBox_PAY
        '
        Me.CheckBox_PAY.AutoSize = True
        Me.CheckBox_PAY.Location = New System.Drawing.Point(131, 52)
        Me.CheckBox_PAY.Name = "CheckBox_PAY"
        Me.CheckBox_PAY.Size = New System.Drawing.Size(47, 17)
        Me.CheckBox_PAY.TabIndex = 115
        Me.CheckBox_PAY.Text = "PAY"
        Me.CheckBox_PAY.UseVisualStyleBackColor = True
        '
        'CheckBox_CODEC
        '
        Me.CheckBox_CODEC.AutoSize = True
        Me.CheckBox_CODEC.Location = New System.Drawing.Point(3, 52)
        Me.CheckBox_CODEC.Name = "CheckBox_CODEC"
        Me.CheckBox_CODEC.Size = New System.Drawing.Size(63, 17)
        Me.CheckBox_CODEC.TabIndex = 114
        Me.CheckBox_CODEC.Text = "CODEC"
        Me.CheckBox_CODEC.UseVisualStyleBackColor = True
        '
        'CheckBox_SPTS
        '
        Me.CheckBox_SPTS.AutoSize = True
        Me.CheckBox_SPTS.Location = New System.Drawing.Point(591, 32)
        Me.CheckBox_SPTS.Name = "CheckBox_SPTS"
        Me.CheckBox_SPTS.Size = New System.Drawing.Size(54, 17)
        Me.CheckBox_SPTS.TabIndex = 113
        Me.CheckBox_SPTS.Text = "SPTS"
        Me.CheckBox_SPTS.UseVisualStyleBackColor = True
        '
        'CheckBox_SWITCH
        '
        Me.CheckBox_SWITCH.AutoSize = True
        Me.CheckBox_SWITCH.Location = New System.Drawing.Point(277, 32)
        Me.CheckBox_SWITCH.Name = "CheckBox_SWITCH"
        Me.CheckBox_SWITCH.Size = New System.Drawing.Size(69, 17)
        Me.CheckBox_SWITCH.TabIndex = 112
        Me.CheckBox_SWITCH.Text = "SWITCH"
        Me.CheckBox_SWITCH.UseVisualStyleBackColor = True
        '
        'CheckBox_DATACBL
        '
        Me.CheckBox_DATACBL.AutoSize = True
        Me.CheckBox_DATACBL.Location = New System.Drawing.Point(182, 32)
        Me.CheckBox_DATACBL.Name = "CheckBox_DATACBL"
        Me.CheckBox_DATACBL.Size = New System.Drawing.Size(92, 17)
        Me.CheckBox_DATACBL.TabIndex = 111
        Me.CheckBox_DATACBL.Text = "DATA CABLE"
        Me.CheckBox_DATACBL.UseVisualStyleBackColor = True
        '
        'CheckBox_MGMTCBL
        '
        Me.CheckBox_MGMTCBL.AutoSize = True
        Me.CheckBox_MGMTCBL.Location = New System.Drawing.Point(83, 32)
        Me.CheckBox_MGMTCBL.Name = "CheckBox_MGMTCBL"
        Me.CheckBox_MGMTCBL.Size = New System.Drawing.Size(96, 17)
        Me.CheckBox_MGMTCBL.TabIndex = 110
        Me.CheckBox_MGMTCBL.Text = "MGMT CABLE"
        Me.CheckBox_MGMTCBL.UseVisualStyleBackColor = True
        '
        'CheckBox_RFCBL
        '
        Me.CheckBox_RFCBL.AutoSize = True
        Me.CheckBox_RFCBL.Location = New System.Drawing.Point(3, 32)
        Me.CheckBox_RFCBL.Name = "CheckBox_RFCBL"
        Me.CheckBox_RFCBL.Size = New System.Drawing.Size(77, 17)
        Me.CheckBox_RFCBL.TabIndex = 109
        Me.CheckBox_RFCBL.Text = "RF CABLE"
        Me.CheckBox_RFCBL.UseVisualStyleBackColor = True
        '
        'CheckBox_PDNUM
        '
        Me.CheckBox_PDNUM.AutoSize = True
        Me.CheckBox_PDNUM.Location = New System.Drawing.Point(938, 13)
        Me.CheckBox_PDNUM.Name = "CheckBox_PDNUM"
        Me.CheckBox_PDNUM.Size = New System.Drawing.Size(63, 17)
        Me.CheckBox_PDNUM.TabIndex = 108
        Me.CheckBox_PDNUM.Text = "PD NO."
        Me.CheckBox_PDNUM.UseVisualStyleBackColor = True
        '
        'CheckBox_MCASTPORT
        '
        Me.CheckBox_MCASTPORT.AutoSize = True
        Me.CheckBox_MCASTPORT.Location = New System.Drawing.Point(839, 13)
        Me.CheckBox_MCASTPORT.Name = "CheckBox_MCASTPORT"
        Me.CheckBox_MCASTPORT.Size = New System.Drawing.Size(96, 17)
        Me.CheckBox_MCASTPORT.TabIndex = 107
        Me.CheckBox_MCASTPORT.Text = "MCAST PORT"
        Me.CheckBox_MCASTPORT.UseVisualStyleBackColor = True
        '
        'CheckBox_MCASTIP
        '
        Me.CheckBox_MCASTIP.AutoSize = True
        Me.CheckBox_MCASTIP.Location = New System.Drawing.Point(760, 13)
        Me.CheckBox_MCASTIP.Name = "CheckBox_MCASTIP"
        Me.CheckBox_MCASTIP.Size = New System.Drawing.Size(76, 17)
        Me.CheckBox_MCASTIP.TabIndex = 106
        Me.CheckBox_MCASTIP.Text = "MCAST IP"
        Me.CheckBox_MCASTIP.UseVisualStyleBackColor = True
        '
        'CheckBox_ENCTYPE
        '
        Me.CheckBox_ENCTYPE.AutoSize = True
        Me.CheckBox_ENCTYPE.Location = New System.Drawing.Point(678, 13)
        Me.CheckBox_ENCTYPE.Name = "CheckBox_ENCTYPE"
        Me.CheckBox_ENCTYPE.Size = New System.Drawing.Size(79, 17)
        Me.CheckBox_ENCTYPE.TabIndex = 105
        Me.CheckBox_ENCTYPE.Text = "ENC TYPE"
        Me.CheckBox_ENCTYPE.UseVisualStyleBackColor = True
        '
        'CheckBox_ENCPORT
        '
        Me.CheckBox_ENCPORT.AutoSize = True
        Me.CheckBox_ENCPORT.Location = New System.Drawing.Point(594, 13)
        Me.CheckBox_ENCPORT.Name = "CheckBox_ENCPORT"
        Me.CheckBox_ENCPORT.Size = New System.Drawing.Size(81, 17)
        Me.CheckBox_ENCPORT.TabIndex = 104
        Me.CheckBox_ENCPORT.Text = "ENC PORT"
        Me.CheckBox_ENCPORT.UseVisualStyleBackColor = True
        '
        'CheckBox_ENCNUM
        '
        Me.CheckBox_ENCNUM.AutoSize = True
        Me.CheckBox_ENCNUM.Location = New System.Drawing.Point(521, 13)
        Me.CheckBox_ENCNUM.Name = "CheckBox_ENCNUM"
        Me.CheckBox_ENCNUM.Size = New System.Drawing.Size(70, 17)
        Me.CheckBox_ENCNUM.TabIndex = 103
        Me.CheckBox_ENCNUM.Text = "ENC NO."
        Me.CheckBox_ENCNUM.UseVisualStyleBackColor = True
        '
        'CheckBox_MGMT
        '
        Me.CheckBox_MGMT.AutoSize = True
        Me.CheckBox_MGMT.Location = New System.Drawing.Point(459, 13)
        Me.CheckBox_MGMT.Name = "CheckBox_MGMT"
        Me.CheckBox_MGMT.Size = New System.Drawing.Size(59, 17)
        Me.CheckBox_MGMT.TabIndex = 102
        Me.CheckBox_MGMT.Text = "MGMT"
        Me.CheckBox_MGMT.UseVisualStyleBackColor = True
        '
        'CheckBox_BQNAME
        '
        Me.CheckBox_BQNAME.AutoSize = True
        Me.CheckBox_BQNAME.Location = New System.Drawing.Point(300, 13)
        Me.CheckBox_BQNAME.Name = "CheckBox_BQNAME"
        Me.CheckBox_BQNAME.Size = New System.Drawing.Size(113, 17)
        Me.CheckBox_BQNAME.TabIndex = 101
        Me.CheckBox_BQNAME.Text = "BOUQUET NAME"
        Me.CheckBox_BQNAME.UseVisualStyleBackColor = True
        '
        'CheckBox_BQNO
        '
        Me.CheckBox_BQNO.AutoSize = True
        Me.CheckBox_BQNO.Location = New System.Drawing.Point(196, 13)
        Me.CheckBox_BQNO.Name = "CheckBox_BQNO"
        Me.CheckBox_BQNO.Size = New System.Drawing.Size(101, 17)
        Me.CheckBox_BQNO.TabIndex = 100
        Me.CheckBox_BQNO.Text = "BOUQUET NO."
        Me.CheckBox_BQNO.UseVisualStyleBackColor = True
        '
        'CheckBox_CATEGORY
        '
        Me.CheckBox_CATEGORY.AutoSize = True
        Me.CheckBox_CATEGORY.Location = New System.Drawing.Point(108, 13)
        Me.CheckBox_CATEGORY.Name = "CheckBox_CATEGORY"
        Me.CheckBox_CATEGORY.Size = New System.Drawing.Size(85, 17)
        Me.CheckBox_CATEGORY.TabIndex = 99
        Me.CheckBox_CATEGORY.Text = "CATEGORY"
        Me.CheckBox_CATEGORY.UseVisualStyleBackColor = True
        '
        'CheckBox_LCN
        '
        Me.CheckBox_LCN.AutoSize = True
        Me.CheckBox_LCN.Location = New System.Drawing.Point(58, 13)
        Me.CheckBox_LCN.Name = "CheckBox_LCN"
        Me.CheckBox_LCN.Size = New System.Drawing.Size(47, 17)
        Me.CheckBox_LCN.TabIndex = 98
        Me.CheckBox_LCN.Text = "LCN"
        Me.CheckBox_LCN.UseVisualStyleBackColor = True
        '
        'CheckBox_DATEADDED
        '
        Me.CheckBox_DATEADDED.AutoSize = True
        Me.CheckBox_DATEADDED.Location = New System.Drawing.Point(882, 52)
        Me.CheckBox_DATEADDED.Name = "CheckBox_DATEADDED"
        Me.CheckBox_DATEADDED.Size = New System.Drawing.Size(96, 17)
        Me.CheckBox_DATEADDED.TabIndex = 97
        Me.CheckBox_DATEADDED.Text = "ADDED DATE"
        Me.CheckBox_DATEADDED.UseVisualStyleBackColor = True
        '
        'CheckBox_IRDVC
        '
        Me.CheckBox_IRDVC.AutoSize = True
        Me.CheckBox_IRDVC.Location = New System.Drawing.Point(818, 52)
        Me.CheckBox_IRDVC.Name = "CheckBox_IRDVC"
        Me.CheckBox_IRDVC.Size = New System.Drawing.Size(62, 17)
        Me.CheckBox_IRDVC.TabIndex = 96
        Me.CheckBox_IRDVC.Text = "IRD VC"
        Me.CheckBox_IRDVC.UseVisualStyleBackColor = True
        '
        'CheckBox_IRDSerial
        '
        Me.CheckBox_IRDSerial.AutoSize = True
        Me.CheckBox_IRDSerial.Location = New System.Drawing.Point(730, 52)
        Me.CheckBox_IRDSerial.Name = "CheckBox_IRDSerial"
        Me.CheckBox_IRDSerial.Size = New System.Drawing.Size(86, 17)
        Me.CheckBox_IRDSerial.TabIndex = 95
        Me.CheckBox_IRDSerial.Text = "IRD SERIAL"
        Me.CheckBox_IRDSerial.UseVisualStyleBackColor = True
        '
        'CheckBox_CHID
        '
        Me.CheckBox_CHID.AutoSize = True
        Me.CheckBox_CHID.Location = New System.Drawing.Point(3, 13)
        Me.CheckBox_CHID.Name = "CheckBox_CHID"
        Me.CheckBox_CHID.Size = New System.Drawing.Size(52, 17)
        Me.CheckBox_CHID.TabIndex = 94
        Me.CheckBox_CHID.Text = "CHID"
        Me.CheckBox_CHID.UseVisualStyleBackColor = True
        '
        'CheckBox_CAS2PID
        '
        Me.CheckBox_CAS2PID.AutoSize = True
        Me.CheckBox_CAS2PID.Location = New System.Drawing.Point(510, 52)
        Me.CheckBox_CAS2PID.Name = "CheckBox_CAS2PID"
        Me.CheckBox_CAS2PID.Size = New System.Drawing.Size(74, 17)
        Me.CheckBox_CAS2PID.TabIndex = 93
        Me.CheckBox_CAS2PID.Text = "CAS2 PID"
        Me.CheckBox_CAS2PID.UseVisualStyleBackColor = True
        '
        'CheckBox_DISH
        '
        Me.CheckBox_DISH.AutoSize = True
        Me.CheckBox_DISH.Location = New System.Drawing.Point(478, 32)
        Me.CheckBox_DISH.Name = "CheckBox_DISH"
        Me.CheckBox_DISH.Size = New System.Drawing.Size(52, 17)
        Me.CheckBox_DISH.TabIndex = 92
        Me.CheckBox_DISH.Text = "DISH"
        Me.CheckBox_DISH.UseVisualStyleBackColor = True
        '
        'CheckBox_CAS1PID
        '
        Me.CheckBox_CAS1PID.AutoSize = True
        Me.CheckBox_CAS1PID.Location = New System.Drawing.Point(434, 52)
        Me.CheckBox_CAS1PID.Name = "CheckBox_CAS1PID"
        Me.CheckBox_CAS1PID.Size = New System.Drawing.Size(74, 17)
        Me.CheckBox_CAS1PID.TabIndex = 90
        Me.CheckBox_CAS1PID.Text = "CAS1 PID"
        Me.CheckBox_CAS1PID.UseVisualStyleBackColor = True
        '
        'CheckBox_RATE
        '
        Me.CheckBox_RATE.AutoSize = True
        Me.CheckBox_RATE.Location = New System.Drawing.Point(377, 52)
        Me.CheckBox_RATE.Name = "CheckBox_RATE"
        Me.CheckBox_RATE.Size = New System.Drawing.Size(55, 17)
        Me.CheckBox_RATE.TabIndex = 89
        Me.CheckBox_RATE.Text = "RATE"
        Me.CheckBox_RATE.UseVisualStyleBackColor = True
        '
        'CheckBox_BCASTER
        '
        Me.CheckBox_BCASTER.AutoSize = True
        Me.CheckBox_BCASTER.Location = New System.Drawing.Point(180, 52)
        Me.CheckBox_BCASTER.Name = "CheckBox_BCASTER"
        Me.CheckBox_BCASTER.Size = New System.Drawing.Size(107, 17)
        Me.CheckBox_BCASTER.TabIndex = 88
        Me.CheckBox_BCASTER.Text = "BROADCASTER"
        Me.CheckBox_BCASTER.UseVisualStyleBackColor = True
        '
        'CheckBox_CAS2AC
        '
        Me.CheckBox_CAS2AC.AutoSize = True
        Me.CheckBox_CAS2AC.Location = New System.Drawing.Point(658, 52)
        Me.CheckBox_CAS2AC.Name = "CheckBox_CAS2AC"
        Me.CheckBox_CAS2AC.Size = New System.Drawing.Size(70, 17)
        Me.CheckBox_CAS2AC.TabIndex = 87
        Me.CheckBox_CAS2AC.Text = "CAS2 AC"
        Me.CheckBox_CAS2AC.UseVisualStyleBackColor = True
        '
        'CheckBox_RACK
        '
        Me.CheckBox_RACK.AutoSize = True
        Me.CheckBox_RACK.Location = New System.Drawing.Point(533, 32)
        Me.CheckBox_RACK.Name = "CheckBox_RACK"
        Me.CheckBox_RACK.Size = New System.Drawing.Size(55, 17)
        Me.CheckBox_RACK.TabIndex = 86
        Me.CheckBox_RACK.Text = "RACK"
        Me.CheckBox_RACK.UseVisualStyleBackColor = True
        '
        'CheckBox_SAT
        '
        Me.CheckBox_SAT.AutoSize = True
        Me.CheckBox_SAT.Location = New System.Drawing.Point(349, 32)
        Me.CheckBox_SAT.Name = "CheckBox_SAT"
        Me.CheckBox_SAT.Size = New System.Drawing.Size(83, 17)
        Me.CheckBox_SAT.TabIndex = 85
        Me.CheckBox_SAT.Text = "SATELLITE"
        Me.CheckBox_SAT.UseVisualStyleBackColor = True
        '
        'CheckBox_STATE
        '
        Me.CheckBox_STATE.AutoSize = True
        Me.CheckBox_STATE.Location = New System.Drawing.Point(68, 52)
        Me.CheckBox_STATE.Name = "CheckBox_STATE"
        Me.CheckBox_STATE.Size = New System.Drawing.Size(61, 17)
        Me.CheckBox_STATE.TabIndex = 84
        Me.CheckBox_STATE.Text = "STATE"
        Me.CheckBox_STATE.UseVisualStyleBackColor = True
        '
        'CheckBox_APID
        '
        Me.CheckBox_APID.AutoSize = True
        Me.CheckBox_APID.Location = New System.Drawing.Point(880, 32)
        Me.CheckBox_APID.Name = "CheckBox_APID"
        Me.CheckBox_APID.Size = New System.Drawing.Size(51, 17)
        Me.CheckBox_APID.TabIndex = 83
        Me.CheckBox_APID.Text = "APID"
        Me.CheckBox_APID.UseVisualStyleBackColor = True
        '
        'CheckBox_VPID
        '
        Me.CheckBox_VPID.AutoSize = True
        Me.CheckBox_VPID.Location = New System.Drawing.Point(826, 32)
        Me.CheckBox_VPID.Name = "CheckBox_VPID"
        Me.CheckBox_VPID.Size = New System.Drawing.Size(51, 17)
        Me.CheckBox_VPID.TabIndex = 82
        Me.CheckBox_VPID.Text = "VPID"
        Me.CheckBox_VPID.UseVisualStyleBackColor = True
        '
        'CheckBox_PCR
        '
        Me.CheckBox_PCR.AutoSize = True
        Me.CheckBox_PCR.Location = New System.Drawing.Point(775, 32)
        Me.CheckBox_PCR.Name = "CheckBox_PCR"
        Me.CheckBox_PCR.Size = New System.Drawing.Size(48, 17)
        Me.CheckBox_PCR.TabIndex = 81
        Me.CheckBox_PCR.Text = "PCR"
        Me.CheckBox_PCR.UseVisualStyleBackColor = True
        '
        'CheckBox_PMT
        '
        Me.CheckBox_PMT.AutoSize = True
        Me.CheckBox_PMT.Location = New System.Drawing.Point(723, 32)
        Me.CheckBox_PMT.Name = "CheckBox_PMT"
        Me.CheckBox_PMT.Size = New System.Drawing.Size(49, 17)
        Me.CheckBox_PMT.TabIndex = 80
        Me.CheckBox_PMT.Text = "PMT"
        Me.CheckBox_PMT.UseVisualStyleBackColor = True
        '
        'CheckBox_CAS1AC
        '
        Me.CheckBox_CAS1AC.AutoSize = True
        Me.CheckBox_CAS1AC.Location = New System.Drawing.Point(586, 52)
        Me.CheckBox_CAS1AC.Name = "CheckBox_CAS1AC"
        Me.CheckBox_CAS1AC.Size = New System.Drawing.Size(70, 17)
        Me.CheckBox_CAS1AC.TabIndex = 79
        Me.CheckBox_CAS1AC.Text = "CAS1 AC"
        Me.CheckBox_CAS1AC.UseVisualStyleBackColor = True
        '
        'CheckBox_CBR
        '
        Me.CheckBox_CBR.AutoSize = True
        Me.CheckBox_CBR.Location = New System.Drawing.Point(648, 32)
        Me.CheckBox_CBR.Name = "CheckBox_CBR"
        Me.CheckBox_CBR.Size = New System.Drawing.Size(72, 17)
        Me.CheckBox_CBR.TabIndex = 78
        Me.CheckBox_CBR.Text = "BITRATE"
        Me.CheckBox_CBR.UseVisualStyleBackColor = True
        '
        'CheckBox_TS
        '
        Me.CheckBox_TS.AutoSize = True
        Me.CheckBox_TS.Location = New System.Drawing.Point(416, 13)
        Me.CheckBox_TS.Name = "CheckBox_TS"
        Me.CheckBox_TS.Size = New System.Drawing.Size(40, 17)
        Me.CheckBox_TS.TabIndex = 76
        Me.CheckBox_TS.Text = "TS"
        Me.CheckBox_TS.UseVisualStyleBackColor = True
        '
        'Timer_Idle
        '
        Me.Timer_Idle.Interval = 60000
        '
        'ChannelDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1105, 480)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label_Loadeddb)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label_Count)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ChannelDetails"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ContextMenuDatagrid.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label_Count As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents TextBox_Name As System.Windows.Forms.TextBox
    Friend WithEvents TextBox_Category As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxEncoderNo As System.Windows.Forms.TextBox
    Friend WithEvents CheckBox_KeywordAny As System.Windows.Forms.CheckBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Combo_Search As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextBox_EncoderPort As System.Windows.Forms.TextBox
    Friend WithEvents Combo_EncoderType As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label_Loadeddb As System.Windows.Forms.Label
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents EditToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AddChannelToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditChannelToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteChannelToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ContextMenuDatagrid As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ToolStripMenuItemPlay As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItemManage As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItemEdit As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents CheckBox_CAS1PID As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_RATE As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_BCASTER As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_RACK As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_SAT As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_STATE As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_APID As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_VPID As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_PCR As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_PMT As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_CAS1AC As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_CBR As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_TS As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_DISH As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_CAS2PID As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_CHID As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_DATEADDED As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_IRDVC As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_IRDSerial As System.Windows.Forms.CheckBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents ComboBox_State As System.Windows.Forms.ComboBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Combo_Codec As System.Windows.Forms.ComboBox
    Friend WithEvents CheckBox_LCN As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_BQNAME As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_BQNO As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_CATEGORY As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_MGMT As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_MCASTPORT As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_MCASTIP As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_ENCTYPE As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_ENCPORT As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_ENCNUM As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_CODEC As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_SPTS As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_SWITCH As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_DATACBL As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_MGMTCBL As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_RFCBL As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_PDNUM As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_PAY As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBox_CAS2AC As System.Windows.Forms.CheckBox
    Friend WithEvents ChromeToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents InternetExplorerToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents FirefoxToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PotPlayerToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents VLCToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Label13 As Label
    Friend WithEvents Combo_HDSD As ComboBox
    Friend WithEvents CheckBox_CHType As CheckBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Combo_TVRADIO As ComboBox
    Friend WithEvents CheckBox_TVRADIO As CheckBox
    Friend WithEvents CheckBox_TP As CheckBox
    Friend WithEvents Label15 As Label
    Friend WithEvents ComboBox_Scramble As ComboBox
    Friend WithEvents CheckBox_Scramble As CheckBox
    Friend WithEvents ChangeStateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UPToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DOWNToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TSReaderToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Timer_Idle As Timer
    Friend WithEvents PackageDetailsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CheckBox_PACKAGES As CheckBox
    Friend WithEvents CheckBox_CAS2ECM As CheckBox
    Friend WithEvents CheckBox_CAS1ECM As CheckBox
    Friend WithEvents Label16 As Label
    Friend WithEvents ComboBox_PayFta As ComboBox
End Class
