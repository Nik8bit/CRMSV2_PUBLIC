<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Package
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
        Me.ListBox_PACKAGE = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'ListBox_PACKAGE
        '
        Me.ListBox_PACKAGE.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ListBox_PACKAGE.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox_PACKAGE.FormattingEnabled = True
        Me.ListBox_PACKAGE.ItemHeight = 16
        Me.ListBox_PACKAGE.Location = New System.Drawing.Point(2, 2)
        Me.ListBox_PACKAGE.Name = "ListBox_PACKAGE"
        Me.ListBox_PACKAGE.Size = New System.Drawing.Size(497, 180)
        Me.ListBox_PACKAGE.TabIndex = 0
        '
        'Package
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDark
        Me.ClientSize = New System.Drawing.Size(500, 183)
        Me.Controls.Add(Me.ListBox_PACKAGE)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.Name = "Package"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Packages"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ListBox_PACKAGE As ListBox
End Class
