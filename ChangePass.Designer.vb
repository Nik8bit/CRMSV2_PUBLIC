<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChangePass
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChangePass))
        Me.TextBox_OldPass = New System.Windows.Forms.TextBox()
        Me.ComboBox_Username = New System.Windows.Forms.ComboBox()
        Me.TextBox_NewPass = New System.Windows.Forms.TextBox()
        Me.TextBox_ConfirmPass = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Button_Change = New System.Windows.Forms.Button()
        Me.Label_Info = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'TextBox_OldPass
        '
        Me.TextBox_OldPass.Location = New System.Drawing.Point(133, 44)
        Me.TextBox_OldPass.Name = "TextBox_OldPass"
        Me.TextBox_OldPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TextBox_OldPass.Size = New System.Drawing.Size(194, 20)
        Me.TextBox_OldPass.TabIndex = 1
        '
        'ComboBox_Username
        '
        Me.ComboBox_Username.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox_Username.FormattingEnabled = True
        Me.ComboBox_Username.Location = New System.Drawing.Point(133, 17)
        Me.ComboBox_Username.Name = "ComboBox_Username"
        Me.ComboBox_Username.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox_Username.TabIndex = 0
        '
        'TextBox_NewPass
        '
        Me.TextBox_NewPass.Location = New System.Drawing.Point(133, 70)
        Me.TextBox_NewPass.Name = "TextBox_NewPass"
        Me.TextBox_NewPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TextBox_NewPass.Size = New System.Drawing.Size(194, 20)
        Me.TextBox_NewPass.TabIndex = 2
        '
        'TextBox_ConfirmPass
        '
        Me.TextBox_ConfirmPass.Location = New System.Drawing.Point(133, 96)
        Me.TextBox_ConfirmPass.Name = "TextBox_ConfirmPass"
        Me.TextBox_ConfirmPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TextBox_ConfirmPass.Size = New System.Drawing.Size(194, 20)
        Me.TextBox_ConfirmPass.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(95, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(32, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "User:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(52, 47)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Old Password:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(46, 73)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "New Password:"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 99)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(119, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Confirm New Password:"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Button_Change
        '
        Me.Button_Change.Location = New System.Drawing.Point(133, 130)
        Me.Button_Change.Name = "Button_Change"
        Me.Button_Change.Size = New System.Drawing.Size(75, 23)
        Me.Button_Change.TabIndex = 4
        Me.Button_Change.Text = "Change"
        Me.Button_Change.UseVisualStyleBackColor = True
        '
        'Label_Info
        '
        Me.Label_Info.AutoSize = True
        Me.Label_Info.Location = New System.Drawing.Point(12, 160)
        Me.Label_Info.Name = "Label_Info"
        Me.Label_Info.Size = New System.Drawing.Size(0, 13)
        Me.Label_Info.TabIndex = 9
        Me.Label_Info.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ChangePass
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(344, 182)
        Me.Controls.Add(Me.Label_Info)
        Me.Controls.Add(Me.Button_Change)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBox_ConfirmPass)
        Me.Controls.Add(Me.TextBox_NewPass)
        Me.Controls.Add(Me.ComboBox_Username)
        Me.Controls.Add(Me.TextBox_OldPass)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "ChangePass"
        Me.Text = "ChangePass"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TextBox_OldPass As System.Windows.Forms.TextBox
    Friend WithEvents ComboBox_Username As System.Windows.Forms.ComboBox
    Friend WithEvents TextBox_NewPass As System.Windows.Forms.TextBox
    Friend WithEvents TextBox_ConfirmPass As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Button_Change As System.Windows.Forms.Button
    Friend WithEvents Label_Info As System.Windows.Forms.Label
End Class
