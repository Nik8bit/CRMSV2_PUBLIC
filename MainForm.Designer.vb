<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.MenuStrip = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.WindowsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChannelDetailsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.IPTVToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StockDetailsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SUMMToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LicenceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label_User = New System.Windows.Forms.Label()
        Me.VClistToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Button_Logout = New System.Windows.Forms.Button()
        Me.Button_Login = New System.Windows.Forms.Button()
        Me.HelpToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip
        '
        Me.MenuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.WindowsToolStripMenuItem, Me.HelpToolStripMenuItem})
        Me.MenuStrip.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip.Name = "MenuStrip"
        Me.MenuStrip.Size = New System.Drawing.Size(1079, 24)
        Me.MenuStrip.TabIndex = 1
        Me.MenuStrip.Text = "MenuStrip"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem, Me.ExitToolStripMenuItem1})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(116, 22)
        Me.ExitToolStripMenuItem.Text = "Settings"
        '
        'ExitToolStripMenuItem1
        '
        Me.ExitToolStripMenuItem1.Name = "ExitToolStripMenuItem1"
        Me.ExitToolStripMenuItem1.Size = New System.Drawing.Size(116, 22)
        Me.ExitToolStripMenuItem1.Text = "Exit"
        '
        'WindowsToolStripMenuItem
        '
        Me.WindowsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ChannelDetailsToolStripMenuItem, Me.IPTVToolStripMenuItem, Me.StockDetailsToolStripMenuItem, Me.SUMMToolStripMenuItem, Me.VClistToolStripMenuItem})
        Me.WindowsToolStripMenuItem.Name = "WindowsToolStripMenuItem"
        Me.WindowsToolStripMenuItem.Size = New System.Drawing.Size(68, 20)
        Me.WindowsToolStripMenuItem.Text = "Windows"
        '
        'ChannelDetailsToolStripMenuItem
        '
        Me.ChannelDetailsToolStripMenuItem.Name = "ChannelDetailsToolStripMenuItem"
        Me.ChannelDetailsToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
        Me.ChannelDetailsToolStripMenuItem.Text = "Channel Details"
        '
        'IPTVToolStripMenuItem
        '
        Me.IPTVToolStripMenuItem.Name = "IPTVToolStripMenuItem"
        Me.IPTVToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
        Me.IPTVToolStripMenuItem.Text = "IPTV"
        '
        'StockDetailsToolStripMenuItem
        '
        Me.StockDetailsToolStripMenuItem.Name = "StockDetailsToolStripMenuItem"
        Me.StockDetailsToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
        Me.StockDetailsToolStripMenuItem.Text = "Stock Details"
        '
        'SUMMToolStripMenuItem
        '
        Me.SUMMToolStripMenuItem.Name = "SUMMToolStripMenuItem"
        Me.SUMMToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
        Me.SUMMToolStripMenuItem.Text = "Summary"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HelpToolStripMenuItem1, Me.AboutToolStripMenuItem, Me.LicenceToolStripMenuItem})
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(44, 20)
        Me.HelpToolStripMenuItem.Text = "Help"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(114, 22)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'LicenceToolStripMenuItem
        '
        Me.LicenceToolStripMenuItem.Name = "LicenceToolStripMenuItem"
        Me.LicenceToolStripMenuItem.Size = New System.Drawing.Size(114, 22)
        Me.LicenceToolStripMenuItem.Text = "Licence"
        '
        'Label_User
        '
        Me.Label_User.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label_User.AutoSize = True
        Me.Label_User.BackColor = System.Drawing.SystemColors.Window
        Me.Label_User.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_User.Location = New System.Drawing.Point(954, 6)
        Me.Label_User.Name = "Label_User"
        Me.Label_User.Size = New System.Drawing.Size(60, 13)
        Me.Label_User.TabIndex = 3
        Me.Label_User.Text = "User : User"
        '
        'VClistToolStripMenuItem
        '
        Me.VClistToolStripMenuItem.Name = "VClistToolStripMenuItem"
        Me.VClistToolStripMenuItem.Size = New System.Drawing.Size(156, 22)
        Me.VClistToolStripMenuItem.Text = "VC List"
        '
        'Button_Logout
        '
        Me.Button_Logout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button_Logout.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Button_Logout.BackgroundImage = CType(resources.GetObject("Button_Logout.BackgroundImage"), System.Drawing.Image)
        Me.Button_Logout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button_Logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button_Logout.Location = New System.Drawing.Point(934, 2)
        Me.Button_Logout.Name = "Button_Logout"
        Me.Button_Logout.Size = New System.Drawing.Size(20, 20)
        Me.Button_Logout.TabIndex = 6
        Me.Button_Logout.UseVisualStyleBackColor = False
        '
        'Button_Login
        '
        Me.Button_Login.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button_Login.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Button_Login.BackgroundImage = CType(resources.GetObject("Button_Login.BackgroundImage"), System.Drawing.Image)
        Me.Button_Login.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button_Login.FlatAppearance.BorderSize = 0
        Me.Button_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button_Login.Location = New System.Drawing.Point(912, 2)
        Me.Button_Login.Name = "Button_Login"
        Me.Button_Login.Size = New System.Drawing.Size(20, 20)
        Me.Button_Login.TabIndex = 5
        Me.Button_Login.UseVisualStyleBackColor = False
        '
        'HelpToolStripMenuItem1
        '
        Me.HelpToolStripMenuItem1.Image = Global.CRMS_V2.My.Resources.re.help
        Me.HelpToolStripMenuItem1.Name = "HelpToolStripMenuItem1"
        Me.HelpToolStripMenuItem1.Size = New System.Drawing.Size(114, 22)
        Me.HelpToolStripMenuItem1.Text = "Help"
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1079, 664)
        Me.Controls.Add(Me.Button_Logout)
        Me.Controls.Add(Me.Button_Login)
        Me.Controls.Add(Me.Label_User)
        Me.Controls.Add(Me.MenuStrip)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CRMS"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip.ResumeLayout(False)
        Me.MenuStrip.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip As System.Windows.Forms.MenuStrip
    Friend WithEvents FileToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents WindowsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ChannelDetailsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents StockDetailsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LicenceToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents IPTVToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Label_User As Label
    Friend WithEvents SUMMToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button_Login As Button
    Friend WithEvents Button_Logout As Button
    Friend WithEvents VClistToolStripMenuItem As ToolStripMenuItem
End Class
