<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class IPTVDetails
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(IPTVDetails))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CheckBox_PAYFTA = New System.Windows.Forms.CheckBox()
        Me.CheckBox_TVRADIO = New System.Windows.Forms.CheckBox()
        Me.CheckBox_DRM = New System.Windows.Forms.CheckBox()
        Me.CheckBox_PACKAGES = New System.Windows.Forms.CheckBox()
        Me.CheckBox_MEDIASERV = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CHType = New System.Windows.Forms.CheckBox()
        Me.CheckBox_SWITCH = New System.Windows.Forms.CheckBox()
        Me.CheckBox_STREAMURL = New System.Windows.Forms.CheckBox()
        Me.CheckBox_MCASTPORT = New System.Windows.Forms.CheckBox()
        Me.CheckBox_MCASTIP = New System.Windows.Forms.CheckBox()
        Me.CheckBox_CATEGORY = New System.Windows.Forms.CheckBox()
        Me.CheckBox_LCN = New System.Windows.Forms.CheckBox()
        Me.CheckBox_DATEADDED = New System.Windows.Forms.CheckBox()
        Me.CheckBox_RATE = New System.Windows.Forms.CheckBox()
        Me.CheckBox_BCASTER = New System.Windows.Forms.CheckBox()
        Me.CheckBox_LANG = New System.Windows.Forms.CheckBox()
        Me.CheckBox_STATE = New System.Windows.Forms.CheckBox()
        Me.PackageDetailsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItemEdit = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.ComboBox_PayFta = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Combo_TVRADIO = New System.Windows.Forms.ComboBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Combo_HDSD = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.ComboBox_State = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Combo_Search = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CheckBox_KeywordAny = New System.Windows.Forms.CheckBox()
        Me.TextBox_Category = New System.Windows.Forms.TextBox()
        Me.TextBox_Name = New System.Windows.Forms.TextBox()
        Me.DataGridView_IPTV = New System.Windows.Forms.DataGridView()
        Me.Label_Count = New System.Windows.Forms.Label()
        Me.DOWNToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label_Loadeddb = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.UPToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChangeStateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TSReaderToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VLCToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PotPlayerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItemPlay = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuDatagrid = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.EditToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddChannelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditChannelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteChannelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DataGridView_IPTV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuDatagrid.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.CheckBox_PAYFTA)
        Me.GroupBox1.Controls.Add(Me.CheckBox_TVRADIO)
        Me.GroupBox1.Controls.Add(Me.CheckBox_DRM)
        Me.GroupBox1.Controls.Add(Me.CheckBox_PACKAGES)
        Me.GroupBox1.Controls.Add(Me.CheckBox_MEDIASERV)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CHType)
        Me.GroupBox1.Controls.Add(Me.CheckBox_SWITCH)
        Me.GroupBox1.Controls.Add(Me.CheckBox_STREAMURL)
        Me.GroupBox1.Controls.Add(Me.CheckBox_MCASTPORT)
        Me.GroupBox1.Controls.Add(Me.CheckBox_MCASTIP)
        Me.GroupBox1.Controls.Add(Me.CheckBox_CATEGORY)
        Me.GroupBox1.Controls.Add(Me.CheckBox_LCN)
        Me.GroupBox1.Controls.Add(Me.CheckBox_DATEADDED)
        Me.GroupBox1.Controls.Add(Me.CheckBox_RATE)
        Me.GroupBox1.Controls.Add(Me.CheckBox_BCASTER)
        Me.GroupBox1.Controls.Add(Me.CheckBox_LANG)
        Me.GroupBox1.Controls.Add(Me.CheckBox_STATE)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 51)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1099, 71)
        Me.GroupBox1.TabIndex = 69
        Me.GroupBox1.TabStop = False
        '
        'CheckBox_PAYFTA
        '
        Me.CheckBox_PAYFTA.AutoSize = True
        Me.CheckBox_PAYFTA.Location = New System.Drawing.Point(234, 42)
        Me.CheckBox_PAYFTA.Name = "CheckBox_PAYFTA"
        Me.CheckBox_PAYFTA.Size = New System.Drawing.Size(72, 17)
        Me.CheckBox_PAYFTA.TabIndex = 124
        Me.CheckBox_PAYFTA.Text = "PAY/FTA"
        Me.CheckBox_PAYFTA.UseVisualStyleBackColor = True
        '
        'CheckBox_TVRADIO
        '
        Me.CheckBox_TVRADIO.AutoSize = True
        Me.CheckBox_TVRADIO.Location = New System.Drawing.Point(155, 42)
        Me.CheckBox_TVRADIO.Name = "CheckBox_TVRADIO"
        Me.CheckBox_TVRADIO.Size = New System.Drawing.Size(79, 17)
        Me.CheckBox_TVRADIO.TabIndex = 123
        Me.CheckBox_TVRADIO.Text = "TV/RADIO"
        Me.CheckBox_TVRADIO.UseVisualStyleBackColor = True
        '
        'CheckBox_DRM
        '
        Me.CheckBox_DRM.AutoSize = True
        Me.CheckBox_DRM.Location = New System.Drawing.Point(104, 42)
        Me.CheckBox_DRM.Name = "CheckBox_DRM"
        Me.CheckBox_DRM.Size = New System.Drawing.Size(51, 17)
        Me.CheckBox_DRM.TabIndex = 122
        Me.CheckBox_DRM.Text = "DRM"
        Me.CheckBox_DRM.UseVisualStyleBackColor = True
        '
        'CheckBox_PACKAGES
        '
        Me.CheckBox_PACKAGES.AutoSize = True
        Me.CheckBox_PACKAGES.Location = New System.Drawing.Point(1006, 19)
        Me.CheckBox_PACKAGES.Name = "CheckBox_PACKAGES"
        Me.CheckBox_PACKAGES.Size = New System.Drawing.Size(83, 17)
        Me.CheckBox_PACKAGES.TabIndex = 120
        Me.CheckBox_PACKAGES.Text = "PACKAGES"
        Me.CheckBox_PACKAGES.UseVisualStyleBackColor = True
        '
        'CheckBox_MEDIASERV
        '
        Me.CheckBox_MEDIASERV.AutoSize = True
        Me.CheckBox_MEDIASERV.Location = New System.Drawing.Point(642, 19)
        Me.CheckBox_MEDIASERV.Name = "CheckBox_MEDIASERV"
        Me.CheckBox_MEDIASERV.Size = New System.Drawing.Size(107, 17)
        Me.CheckBox_MEDIASERV.TabIndex = 118
        Me.CheckBox_MEDIASERV.Text = "MEDIA SERVER"
        Me.CheckBox_MEDIASERV.UseVisualStyleBackColor = True
        '
        'CheckBox_CHType
        '
        Me.CheckBox_CHType.AutoSize = True
        Me.CheckBox_CHType.Location = New System.Drawing.Point(490, 19)
        Me.CheckBox_CHType.Name = "CheckBox_CHType"
        Me.CheckBox_CHType.Size = New System.Drawing.Size(62, 17)
        Me.CheckBox_CHType.TabIndex = 116
        Me.CheckBox_CHType.Text = "HD/SD"
        Me.CheckBox_CHType.UseVisualStyleBackColor = True
        '
        'CheckBox_SWITCH
        '
        Me.CheckBox_SWITCH.AutoSize = True
        Me.CheckBox_SWITCH.Location = New System.Drawing.Point(753, 19)
        Me.CheckBox_SWITCH.Name = "CheckBox_SWITCH"
        Me.CheckBox_SWITCH.Size = New System.Drawing.Size(69, 17)
        Me.CheckBox_SWITCH.TabIndex = 112
        Me.CheckBox_SWITCH.Text = "SWITCH"
        Me.CheckBox_SWITCH.UseVisualStyleBackColor = True
        '
        'CheckBox_STREAMURL
        '
        Me.CheckBox_STREAMURL.AutoSize = True
        Me.CheckBox_STREAMURL.Location = New System.Drawing.Point(209, 19)
        Me.CheckBox_STREAMURL.Name = "CheckBox_STREAMURL"
        Me.CheckBox_STREAMURL.Size = New System.Drawing.Size(96, 17)
        Me.CheckBox_STREAMURL.TabIndex = 108
        Me.CheckBox_STREAMURL.Text = "STREAM URL"
        Me.CheckBox_STREAMURL.UseVisualStyleBackColor = True
        '
        'CheckBox_MCASTPORT
        '
        Me.CheckBox_MCASTPORT.AutoSize = True
        Me.CheckBox_MCASTPORT.Location = New System.Drawing.Point(388, 19)
        Me.CheckBox_MCASTPORT.Name = "CheckBox_MCASTPORT"
        Me.CheckBox_MCASTPORT.Size = New System.Drawing.Size(96, 17)
        Me.CheckBox_MCASTPORT.TabIndex = 107
        Me.CheckBox_MCASTPORT.Text = "MCAST PORT"
        Me.CheckBox_MCASTPORT.UseVisualStyleBackColor = True
        '
        'CheckBox_MCASTIP
        '
        Me.CheckBox_MCASTIP.AutoSize = True
        Me.CheckBox_MCASTIP.Location = New System.Drawing.Point(308, 19)
        Me.CheckBox_MCASTIP.Name = "CheckBox_MCASTIP"
        Me.CheckBox_MCASTIP.Size = New System.Drawing.Size(76, 17)
        Me.CheckBox_MCASTIP.TabIndex = 106
        Me.CheckBox_MCASTIP.Text = "MCAST IP"
        Me.CheckBox_MCASTIP.UseVisualStyleBackColor = True
        '
        'CheckBox_CATEGORY
        '
        Me.CheckBox_CATEGORY.AutoSize = True
        Me.CheckBox_CATEGORY.Location = New System.Drawing.Point(59, 19)
        Me.CheckBox_CATEGORY.Name = "CheckBox_CATEGORY"
        Me.CheckBox_CATEGORY.Size = New System.Drawing.Size(85, 17)
        Me.CheckBox_CATEGORY.TabIndex = 99
        Me.CheckBox_CATEGORY.Text = "CATEGORY"
        Me.CheckBox_CATEGORY.UseVisualStyleBackColor = True
        '
        'CheckBox_LCN
        '
        Me.CheckBox_LCN.AutoSize = True
        Me.CheckBox_LCN.Location = New System.Drawing.Point(8, 19)
        Me.CheckBox_LCN.Name = "CheckBox_LCN"
        Me.CheckBox_LCN.Size = New System.Drawing.Size(47, 17)
        Me.CheckBox_LCN.TabIndex = 98
        Me.CheckBox_LCN.Text = "LCN"
        Me.CheckBox_LCN.UseVisualStyleBackColor = True
        '
        'CheckBox_DATEADDED
        '
        Me.CheckBox_DATEADDED.AutoSize = True
        Me.CheckBox_DATEADDED.Location = New System.Drawing.Point(8, 42)
        Me.CheckBox_DATEADDED.Name = "CheckBox_DATEADDED"
        Me.CheckBox_DATEADDED.Size = New System.Drawing.Size(96, 17)
        Me.CheckBox_DATEADDED.TabIndex = 97
        Me.CheckBox_DATEADDED.Text = "ADDED DATE"
        Me.CheckBox_DATEADDED.UseVisualStyleBackColor = True
        '
        'CheckBox_RATE
        '
        Me.CheckBox_RATE.AutoSize = True
        Me.CheckBox_RATE.Location = New System.Drawing.Point(148, 19)
        Me.CheckBox_RATE.Name = "CheckBox_RATE"
        Me.CheckBox_RATE.Size = New System.Drawing.Size(55, 17)
        Me.CheckBox_RATE.TabIndex = 89
        Me.CheckBox_RATE.Text = "RATE"
        Me.CheckBox_RATE.UseVisualStyleBackColor = True
        '
        'CheckBox_BCASTER
        '
        Me.CheckBox_BCASTER.AutoSize = True
        Me.CheckBox_BCASTER.Location = New System.Drawing.Point(893, 19)
        Me.CheckBox_BCASTER.Name = "CheckBox_BCASTER"
        Me.CheckBox_BCASTER.Size = New System.Drawing.Size(107, 17)
        Me.CheckBox_BCASTER.TabIndex = 88
        Me.CheckBox_BCASTER.Text = "BROADCASTER"
        Me.CheckBox_BCASTER.UseVisualStyleBackColor = True
        '
        'CheckBox_LANG
        '
        Me.CheckBox_LANG.AutoSize = True
        Me.CheckBox_LANG.Location = New System.Drawing.Point(551, 19)
        Me.CheckBox_LANG.Name = "CheckBox_LANG"
        Me.CheckBox_LANG.Size = New System.Drawing.Size(85, 17)
        Me.CheckBox_LANG.TabIndex = 85
        Me.CheckBox_LANG.Text = "LANGUAGE"
        Me.CheckBox_LANG.UseVisualStyleBackColor = True
        '
        'CheckBox_STATE
        '
        Me.CheckBox_STATE.AutoSize = True
        Me.CheckBox_STATE.Location = New System.Drawing.Point(826, 19)
        Me.CheckBox_STATE.Name = "CheckBox_STATE"
        Me.CheckBox_STATE.Size = New System.Drawing.Size(61, 17)
        Me.CheckBox_STATE.TabIndex = 84
        Me.CheckBox_STATE.Text = "STATE"
        Me.CheckBox_STATE.UseVisualStyleBackColor = True
        '
        'PackageDetailsToolStripMenuItem
        '
        Me.PackageDetailsToolStripMenuItem.Name = "PackageDetailsToolStripMenuItem"
        Me.PackageDetailsToolStripMenuItem.Size = New System.Drawing.Size(198, 28)
        Me.PackageDetailsToolStripMenuItem.Text = "Package Details"
        '
        'ToolStripMenuItemEdit
        '
        Me.ToolStripMenuItemEdit.Name = "ToolStripMenuItemEdit"
        Me.ToolStripMenuItemEdit.Size = New System.Drawing.Size(198, 28)
        Me.ToolStripMenuItemEdit.Text = "Edit"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Controls.Add(Me.ComboBox_PayFta)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Controls.Add(Me.Combo_TVRADIO)
        Me.GroupBox2.Controls.Add(Me.Label13)
        Me.GroupBox2.Controls.Add(Me.Combo_HDSD)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.ComboBox_State)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Combo_Search)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.CheckBox_KeywordAny)
        Me.GroupBox2.Controls.Add(Me.TextBox_Category)
        Me.GroupBox2.Controls.Add(Me.TextBox_Name)
        Me.GroupBox2.Location = New System.Drawing.Point(3, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1101, 51)
        Me.GroupBox2.TabIndex = 63
        Me.GroupBox2.TabStop = False
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(660, 9)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(53, 13)
        Me.Label16.TabIndex = 63
        Me.Label16.Text = "PAY/FTA"
        '
        'ComboBox_PayFta
        '
        Me.ComboBox_PayFta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_PayFta.FormattingEnabled = True
        Me.ComboBox_PayFta.Location = New System.Drawing.Point(660, 25)
        Me.ComboBox_PayFta.Name = "ComboBox_PayFta"
        Me.ComboBox_PayFta.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ComboBox_PayFta.Size = New System.Drawing.Size(63, 21)
        Me.ComboBox_PayFta.TabIndex = 62
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(591, 9)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(54, 13)
        Me.Label14.TabIndex = 59
        Me.Label14.Text = "TV/Radio"
        '
        'Combo_TVRADIO
        '
        Me.Combo_TVRADIO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo_TVRADIO.FormattingEnabled = True
        Me.Combo_TVRADIO.Location = New System.Drawing.Point(591, 25)
        Me.Combo_TVRADIO.Name = "Combo_TVRADIO"
        Me.Combo_TVRADIO.Size = New System.Drawing.Size(63, 21)
        Me.Combo_TVRADIO.TabIndex = 58
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(537, 9)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(43, 13)
        Me.Label13.TabIndex = 57
        Me.Label13.Text = "HD/SD"
        '
        'Combo_HDSD
        '
        Me.Combo_HDSD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Combo_HDSD.FormattingEnabled = True
        Me.Combo_HDSD.Location = New System.Drawing.Point(537, 25)
        Me.Combo_HDSD.Name = "Combo_HDSD"
        Me.Combo_HDSD.Size = New System.Drawing.Size(49, 21)
        Me.Combo_HDSD.TabIndex = 56
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(475, 9)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(37, 13)
        Me.Label10.TabIndex = 53
        Me.Label10.Text = "Status"
        '
        'ComboBox_State
        '
        Me.ComboBox_State.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_State.FormattingEnabled = True
        Me.ComboBox_State.Location = New System.Drawing.Point(478, 24)
        Me.ComboBox_State.Name = "ComboBox_State"
        Me.ComboBox_State.Size = New System.Drawing.Size(52, 21)
        Me.ComboBox_State.TabIndex = 52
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
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(328, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 13)
        Me.Label2.TabIndex = 44
        Me.Label2.Text = "Category"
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
        'TextBox_Category
        '
        Me.TextBox_Category.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_Category.Location = New System.Drawing.Point(329, 25)
        Me.TextBox_Category.Name = "TextBox_Category"
        Me.TextBox_Category.Size = New System.Drawing.Size(143, 20)
        Me.TextBox_Category.TabIndex = 7
        '
        'TextBox_Name
        '
        Me.TextBox_Name.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_Name.Location = New System.Drawing.Point(6, 25)
        Me.TextBox_Name.Name = "TextBox_Name"
        Me.TextBox_Name.Size = New System.Drawing.Size(140, 20)
        Me.TextBox_Name.TabIndex = 1
        '
        'DataGridView_IPTV
        '
        Me.DataGridView_IPTV.AllowUserToAddRows = False
        Me.DataGridView_IPTV.AllowUserToDeleteRows = False
        Me.DataGridView_IPTV.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView_IPTV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView_IPTV.Location = New System.Drawing.Point(6, 128)
        Me.DataGridView_IPTV.Name = "DataGridView_IPTV"
        Me.DataGridView_IPTV.ReadOnly = True
        Me.DataGridView_IPTV.RowHeadersWidth = 62
        Me.DataGridView_IPTV.Size = New System.Drawing.Size(1101, 380)
        Me.DataGridView_IPTV.TabIndex = 61
        '
        'Label_Count
        '
        Me.Label_Count.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label_Count.AutoSize = True
        Me.Label_Count.Location = New System.Drawing.Point(69, 517)
        Me.Label_Count.Name = "Label_Count"
        Me.Label_Count.Size = New System.Drawing.Size(16, 13)
        Me.Label_Count.TabIndex = 62
        Me.Label_Count.Text = "0 "
        '
        'DOWNToolStripMenuItem
        '
        Me.DOWNToolStripMenuItem.Name = "DOWNToolStripMenuItem"
        Me.DOWNToolStripMenuItem.Size = New System.Drawing.Size(134, 28)
        Me.DOWNToolStripMenuItem.Text = "DOWN"
        '
        'Label_Loadeddb
        '
        Me.Label_Loadeddb.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label_Loadeddb.AutoSize = True
        Me.Label_Loadeddb.Location = New System.Drawing.Point(228, 516)
        Me.Label_Loadeddb.Name = "Label_Loadeddb"
        Me.Label_Loadeddb.Size = New System.Drawing.Size(0, 13)
        Me.Label_Loadeddb.TabIndex = 67
        '
        'Label11
        '
        Me.Label11.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(165, 516)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(64, 13)
        Me.Label11.TabIndex = 66
        Me.Label11.Text = "Loaded DB:"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label9
        '
        Me.Label9.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(3, 516)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(69, 13)
        Me.Label9.TabIndex = 65
        Me.Label9.Text = "No. Of Items:"
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(1020, 516)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 13)
        Me.Label6.TabIndex = 64
        Me.Label6.Text = "--=[ZEDNA]=--"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'UPToolStripMenuItem
        '
        Me.UPToolStripMenuItem.Name = "UPToolStripMenuItem"
        Me.UPToolStripMenuItem.Size = New System.Drawing.Size(134, 28)
        Me.UPToolStripMenuItem.Text = "UP"
        '
        'ChangeStateToolStripMenuItem
        '
        Me.ChangeStateToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UPToolStripMenuItem, Me.DOWNToolStripMenuItem})
        Me.ChangeStateToolStripMenuItem.Name = "ChangeStateToolStripMenuItem"
        Me.ChangeStateToolStripMenuItem.Size = New System.Drawing.Size(198, 28)
        Me.ChangeStateToolStripMenuItem.Text = "Change State"
        '
        'TSReaderToolStripMenuItem
        '
        Me.TSReaderToolStripMenuItem.Name = "TSReaderToolStripMenuItem"
        Me.TSReaderToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.TSReaderToolStripMenuItem.Text = "TS Reader"
        '
        'VLCToolStripMenuItem
        '
        Me.VLCToolStripMenuItem.Name = "VLCToolStripMenuItem"
        Me.VLCToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.VLCToolStripMenuItem.Text = "VLC"
        '
        'PotPlayerToolStripMenuItem
        '
        Me.PotPlayerToolStripMenuItem.Name = "PotPlayerToolStripMenuItem"
        Me.PotPlayerToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.PotPlayerToolStripMenuItem.Text = "Pot Player"
        '
        'ToolStripMenuItemPlay
        '
        Me.ToolStripMenuItemPlay.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PotPlayerToolStripMenuItem, Me.VLCToolStripMenuItem, Me.TSReaderToolStripMenuItem})
        Me.ToolStripMenuItemPlay.Name = "ToolStripMenuItemPlay"
        Me.ToolStripMenuItemPlay.Size = New System.Drawing.Size(198, 28)
        Me.ToolStripMenuItemPlay.Text = "Play with"
        '
        'ContextMenuDatagrid
        '
        Me.ContextMenuDatagrid.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuDatagrid.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItemPlay, Me.ChangeStateToolStripMenuItem, Me.ToolStripMenuItemEdit, Me.PackageDetailsToolStripMenuItem})
        Me.ContextMenuDatagrid.Name = "ContextMenuDatagrid"
        Me.ContextMenuDatagrid.Size = New System.Drawing.Size(199, 116)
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
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EditToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.MenuStrip1.Size = New System.Drawing.Size(1113, 31)
        Me.MenuStrip1.TabIndex = 68
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'IPTVDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1113, 533)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.DataGridView_IPTV)
        Me.Controls.Add(Me.Label_Count)
        Me.Controls.Add(Me.Label_Loadeddb)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "IPTVDetails"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "IPTV Details"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.DataGridView_IPTV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuDatagrid.ResumeLayout(False)
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CheckBox_DRM As CheckBox
    Friend WithEvents CheckBox_PACKAGES As CheckBox
    Friend WithEvents CheckBox_MEDIASERV As CheckBox
    Friend WithEvents CheckBox_CHType As CheckBox
    Friend WithEvents CheckBox_SWITCH As CheckBox
    Friend WithEvents CheckBox_STREAMURL As CheckBox
    Friend WithEvents CheckBox_MCASTPORT As CheckBox
    Friend WithEvents CheckBox_MCASTIP As CheckBox
    Friend WithEvents CheckBox_CATEGORY As CheckBox
    Friend WithEvents CheckBox_LCN As CheckBox
    Friend WithEvents CheckBox_DATEADDED As CheckBox
    Friend WithEvents CheckBox_RATE As CheckBox
    Friend WithEvents CheckBox_BCASTER As CheckBox
    Friend WithEvents CheckBox_LANG As CheckBox
    Friend WithEvents CheckBox_STATE As CheckBox
    Friend WithEvents PackageDetailsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItemEdit As ToolStripMenuItem
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label16 As Label
    Friend WithEvents ComboBox_PayFta As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Combo_TVRADIO As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Combo_HDSD As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents ComboBox_State As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Combo_Search As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents CheckBox_KeywordAny As CheckBox
    Friend WithEvents TextBox_Category As TextBox
    Friend WithEvents TextBox_Name As TextBox
    Friend WithEvents DataGridView_IPTV As DataGridView
    Friend WithEvents Label_Count As Label
    Friend WithEvents DOWNToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label_Loadeddb As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents UPToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangeStateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TSReaderToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VLCToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PotPlayerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItemPlay As ToolStripMenuItem
    Friend WithEvents ContextMenuDatagrid As ContextMenuStrip
    Friend WithEvents CheckBox_TVRADIO As CheckBox
    Friend WithEvents CheckBox_PAYFTA As CheckBox
    Friend WithEvents EditToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddChannelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditChannelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeleteChannelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MenuStrip1 As MenuStrip
End Class
