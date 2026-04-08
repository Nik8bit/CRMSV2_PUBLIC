<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VCList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VCList))
        Me.DataGridView_VC = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBox_VCSearch = New System.Windows.Forms.TextBox()
        Me.Button_UPLOAD = New System.Windows.Forms.Button()
        Me.Label_Total = New System.Windows.Forms.Label()
        Me.Label_Date = New System.Windows.Forms.Label()
        Me.Label_PREVCOUNT = New System.Windows.Forms.Label()
        Me.Label_DIFF = New System.Windows.Forms.Label()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel_VCDBPATH = New System.Windows.Forms.ToolStripStatusLabel()
        Me.CheckBox_ANY = New System.Windows.Forms.CheckBox()
        CType(Me.DataGridView_VC, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataGridView_VC
        '
        Me.DataGridView_VC.AllowUserToAddRows = False
        Me.DataGridView_VC.AllowUserToDeleteRows = False
        Me.DataGridView_VC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView_VC.Location = New System.Drawing.Point(0, 37)
        Me.DataGridView_VC.Name = "DataGridView_VC"
        Me.DataGridView_VC.ReadOnly = True
        Me.DataGridView_VC.Size = New System.Drawing.Size(787, 356)
        Me.DataGridView_VC.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(2, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "VC Number:"
        '
        'TextBox_VCSearch
        '
        Me.TextBox_VCSearch.Location = New System.Drawing.Point(69, 7)
        Me.TextBox_VCSearch.Name = "TextBox_VCSearch"
        Me.TextBox_VCSearch.Size = New System.Drawing.Size(190, 20)
        Me.TextBox_VCSearch.TabIndex = 2
        '
        'Button_UPLOAD
        '
        Me.Button_UPLOAD.Location = New System.Drawing.Point(704, 6)
        Me.Button_UPLOAD.Name = "Button_UPLOAD"
        Me.Button_UPLOAD.Size = New System.Drawing.Size(75, 23)
        Me.Button_UPLOAD.TabIndex = 3
        Me.Button_UPLOAD.Text = "Upload VC"
        Me.Button_UPLOAD.UseVisualStyleBackColor = True
        '
        'Label_Total
        '
        Me.Label_Total.AutoSize = True
        Me.Label_Total.Location = New System.Drawing.Point(393, 11)
        Me.Label_Total.Name = "Label_Total"
        Me.Label_Total.Size = New System.Drawing.Size(43, 13)
        Me.Label_Total.TabIndex = 4
        Me.Label_Total.Text = "Total: 0"
        '
        'Label_Date
        '
        Me.Label_Date.AutoSize = True
        Me.Label_Date.Location = New System.Drawing.Point(529, 11)
        Me.Label_Date.Name = "Label_Date"
        Me.Label_Date.Size = New System.Drawing.Size(94, 13)
        Me.Label_Date.TabIndex = 5
        Me.Label_Date.Text = "Date: 01/08/2021"
        '
        'Label_PREVCOUNT
        '
        Me.Label_PREVCOUNT.AutoSize = True
        Me.Label_PREVCOUNT.Location = New System.Drawing.Point(307, 11)
        Me.Label_PREVCOUNT.Name = "Label_PREVCOUNT"
        Me.Label_PREVCOUNT.Size = New System.Drawing.Size(60, 13)
        Me.Label_PREVCOUNT.TabIndex = 6
        Me.Label_PREVCOUNT.Text = "Previous: 0"
        '
        'Label_DIFF
        '
        Me.Label_DIFF.AutoSize = True
        Me.Label_DIFF.Location = New System.Drawing.Point(473, 11)
        Me.Label_DIFF.Name = "Label_DIFF"
        Me.Label_DIFF.Size = New System.Drawing.Size(35, 13)
        Me.Label_DIFF.TabIndex = 7
        Me.Label_DIFF.Text = "Diff: 0"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel_VCDBPATH})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 384)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(787, 28)
        Me.StatusStrip1.TabIndex = 8
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel_VCDBPATH
        '
        Me.ToolStripStatusLabel_VCDBPATH.Name = "ToolStripStatusLabel_VCDBPATH"
        Me.ToolStripStatusLabel_VCDBPATH.Size = New System.Drawing.Size(102, 23)
        Me.ToolStripStatusLabel_VCDBPATH.Text = "Loaded DB: "
        Me.ToolStripStatusLabel_VCDBPATH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'CheckBox_ANY
        '
        Me.CheckBox_ANY.AutoSize = True
        Me.CheckBox_ANY.Location = New System.Drawing.Point(265, 9)
        Me.CheckBox_ANY.Name = "CheckBox_ANY"
        Me.CheckBox_ANY.Size = New System.Drawing.Size(44, 17)
        Me.CheckBox_ANY.TabIndex = 9
        Me.CheckBox_ANY.Text = "Any"
        Me.CheckBox_ANY.UseVisualStyleBackColor = True
        '
        'VCList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(787, 412)
        Me.Controls.Add(Me.CheckBox_ANY)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Label_DIFF)
        Me.Controls.Add(Me.Label_PREVCOUNT)
        Me.Controls.Add(Me.Label_Date)
        Me.Controls.Add(Me.Label_Total)
        Me.Controls.Add(Me.Button_UPLOAD)
        Me.Controls.Add(Me.TextBox_VCSearch)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DataGridView_VC)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "VCList"
        Me.Text = "VCList"
        CType(Me.DataGridView_VC, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridView_VC As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox_VCSearch As TextBox
    Friend WithEvents Button_UPLOAD As Button
    Friend WithEvents Label_Total As Label
    Friend WithEvents Label_Date As Label
    Friend WithEvents Label_PREVCOUNT As Label
    Friend WithEvents Label_DIFF As Label
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel_VCDBPATH As ToolStripStatusLabel
    Friend WithEvents CheckBox_ANY As CheckBox
End Class
