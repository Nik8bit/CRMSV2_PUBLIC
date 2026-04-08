<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StockDetails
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(StockDetails))
        Me.DataGridStock = New System.Windows.Forms.DataGridView()
        Me.TextBox_StbModel = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ContextMenuStock = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuStock_Automate = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.DataGridStock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStock.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataGridStock
        '
        Me.DataGridStock.AllowUserToAddRows = False
        Me.DataGridStock.AllowUserToDeleteRows = False
        Me.DataGridStock.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridStock.Location = New System.Drawing.Point(3, 42)
        Me.DataGridStock.Name = "DataGridStock"
        Me.DataGridStock.ReadOnly = True
        Me.DataGridStock.Size = New System.Drawing.Size(871, 289)
        Me.DataGridStock.TabIndex = 0
        '
        'TextBox_StbModel
        '
        Me.TextBox_StbModel.Location = New System.Drawing.Point(57, 12)
        Me.TextBox_StbModel.Name = "TextBox_StbModel"
        Me.TextBox_StbModel.Size = New System.Drawing.Size(111, 20)
        Me.TextBox_StbModel.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Model:"
        '
        'ContextMenuStock
        '
        Me.ContextMenuStock.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuStock_Automate, Me.DeleteToolStripMenuItem, Me.AddToolStripMenuItem})
        Me.ContextMenuStock.Name = "ContextMenuStrip1"
        Me.ContextMenuStock.Size = New System.Drawing.Size(153, 92)
        '
        'ToolStripMenuStock_Automate
        '
        Me.ToolStripMenuStock_Automate.Name = "ToolStripMenuStock_Automate"
        Me.ToolStripMenuStock_Automate.Size = New System.Drawing.Size(152, 22)
        Me.ToolStripMenuStock_Automate.Text = "Send To SMS"
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'AddToolStripMenuItem
        '
        Me.AddToolStripMenuItem.Name = "AddToolStripMenuItem"
        Me.AddToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.AddToolStripMenuItem.Text = "Add"
        '
        'StockDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(876, 334)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBox_StbModel)
        Me.Controls.Add(Me.DataGridStock)
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "StockDetails"
        Me.Text = "StockDetails"
        CType(Me.DataGridStock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStock.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridStock As System.Windows.Forms.DataGridView
    Friend WithEvents TextBox_StbModel As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ContextMenuStock As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ToolStripMenuStock_Automate As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddToolStripMenuItem As ToolStripMenuItem
End Class
