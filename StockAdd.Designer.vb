<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StockAdd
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextBox_PO = New System.Windows.Forms.TextBox()
        Me.TextBox_PRICE = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TextBox_WARPERIOD = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TextBox_INVOICE = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.DateTimePicker_PD = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePicker_BD = New System.Windows.Forms.DateTimePicker()
        Me.TextBox_BATCHNO = New System.Windows.Forms.TextBox()
        Me.Button_ADD = New System.Windows.Forms.Button()
        Me.ComboBox_MAKE = New System.Windows.Forms.ComboBox()
        Me.ComboBox_MODEL = New System.Windows.Forms.ComboBox()
        Me.ComboBox_WARRIN = New System.Windows.Forms.ComboBox()
        Me.ComboBox_SERVERTYPE = New System.Windows.Forms.ComboBox()
        Me.ComboBox_STBTYPE = New System.Windows.Forms.ComboBox()
        Me.ComboBox_EZYMODEL = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(53, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PO NUMBER:"
        '
        'TextBox_PO
        '
        Me.TextBox_PO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_PO.Location = New System.Drawing.Point(134, 32)
        Me.TextBox_PO.Name = "TextBox_PO"
        Me.TextBox_PO.Size = New System.Drawing.Size(141, 20)
        Me.TextBox_PO.TabIndex = 1
        '
        'TextBox_PRICE
        '
        Me.TextBox_PRICE.Location = New System.Drawing.Point(134, 80)
        Me.TextBox_PRICE.Name = "TextBox_PRICE"
        Me.TextBox_PRICE.Size = New System.Drawing.Size(141, 20)
        Me.TextBox_PRICE.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(86, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "PRICE:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(88, 107)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "MAKE:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(80, 135)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(48, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "MODEL:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(27, 160)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(101, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "PURCHASE DATE:"
        '
        'TextBox_WARPERIOD
        '
        Me.TextBox_WARPERIOD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_WARPERIOD.Location = New System.Drawing.Point(426, 81)
        Me.TextBox_WARPERIOD.Name = "TextBox_WARPERIOD"
        Me.TextBox_WARPERIOD.Size = New System.Drawing.Size(141, 20)
        Me.TextBox_WARPERIOD.TabIndex = 10
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(32, 185)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(96, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "BATCH NUMBER:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(342, 35)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(78, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "BATCH DATE:"
        '
        'TextBox_INVOICE
        '
        Me.TextBox_INVOICE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_INVOICE.Location = New System.Drawing.Point(134, 56)
        Me.TextBox_INVOICE.Name = "TextBox_INVOICE"
        Me.TextBox_INVOICE.Size = New System.Drawing.Size(141, 20)
        Me.TextBox_INVOICE.TabIndex = 2
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(75, 60)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(53, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "INVOICE:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(303, 85)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(117, 13)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "WARRANTY PERIOD:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(333, 60)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(87, 13)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "WARRANTY IN:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(338, 110)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(82, 13)
        Me.Label11.TabIndex = 18
        Me.Label11.Text = "SERVER TYPE"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(358, 135)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(62, 13)
        Me.Label12.TabIndex = 19
        Me.Label12.Text = "STB TYPE:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(348, 160)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(72, 13)
        Me.Label13.TabIndex = 20
        Me.Label13.Text = "EZY MODEL:"
        '
        'DateTimePicker_PD
        '
        Me.DateTimePicker_PD.Location = New System.Drawing.Point(134, 154)
        Me.DateTimePicker_PD.Name = "DateTimePicker_PD"
        Me.DateTimePicker_PD.Size = New System.Drawing.Size(141, 20)
        Me.DateTimePicker_PD.TabIndex = 6
        '
        'DateTimePicker_BD
        '
        Me.DateTimePicker_BD.Location = New System.Drawing.Point(426, 32)
        Me.DateTimePicker_BD.Name = "DateTimePicker_BD"
        Me.DateTimePicker_BD.Size = New System.Drawing.Size(141, 20)
        Me.DateTimePicker_BD.TabIndex = 8
        '
        'TextBox_BATCHNO
        '
        Me.TextBox_BATCHNO.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox_BATCHNO.Location = New System.Drawing.Point(134, 178)
        Me.TextBox_BATCHNO.Name = "TextBox_BATCHNO"
        Me.TextBox_BATCHNO.Size = New System.Drawing.Size(141, 20)
        Me.TextBox_BATCHNO.TabIndex = 7
        '
        'Button_ADD
        '
        Me.Button_ADD.Location = New System.Drawing.Point(238, 230)
        Me.Button_ADD.Name = "Button_ADD"
        Me.Button_ADD.Size = New System.Drawing.Size(97, 27)
        Me.Button_ADD.TabIndex = 27
        Me.Button_ADD.Text = "ADD"
        Me.Button_ADD.UseVisualStyleBackColor = True
        '
        'ComboBox_MAKE
        '
        Me.ComboBox_MAKE.FormattingEnabled = True
        Me.ComboBox_MAKE.Location = New System.Drawing.Point(134, 104)
        Me.ComboBox_MAKE.Name = "ComboBox_MAKE"
        Me.ComboBox_MAKE.Size = New System.Drawing.Size(141, 21)
        Me.ComboBox_MAKE.Sorted = True
        Me.ComboBox_MAKE.TabIndex = 4
        '
        'ComboBox_MODEL
        '
        Me.ComboBox_MODEL.FormattingEnabled = True
        Me.ComboBox_MODEL.Location = New System.Drawing.Point(134, 129)
        Me.ComboBox_MODEL.Name = "ComboBox_MODEL"
        Me.ComboBox_MODEL.Size = New System.Drawing.Size(141, 21)
        Me.ComboBox_MODEL.Sorted = True
        Me.ComboBox_MODEL.TabIndex = 5
        '
        'ComboBox_WARRIN
        '
        Me.ComboBox_WARRIN.FormattingEnabled = True
        Me.ComboBox_WARRIN.Location = New System.Drawing.Point(426, 56)
        Me.ComboBox_WARRIN.Name = "ComboBox_WARRIN"
        Me.ComboBox_WARRIN.Size = New System.Drawing.Size(141, 21)
        Me.ComboBox_WARRIN.Sorted = True
        Me.ComboBox_WARRIN.TabIndex = 9
        '
        'ComboBox_SERVERTYPE
        '
        Me.ComboBox_SERVERTYPE.FormattingEnabled = True
        Me.ComboBox_SERVERTYPE.Location = New System.Drawing.Point(426, 105)
        Me.ComboBox_SERVERTYPE.Name = "ComboBox_SERVERTYPE"
        Me.ComboBox_SERVERTYPE.Size = New System.Drawing.Size(141, 21)
        Me.ComboBox_SERVERTYPE.Sorted = True
        Me.ComboBox_SERVERTYPE.TabIndex = 11
        '
        'ComboBox_STBTYPE
        '
        Me.ComboBox_STBTYPE.FormattingEnabled = True
        Me.ComboBox_STBTYPE.Location = New System.Drawing.Point(426, 130)
        Me.ComboBox_STBTYPE.Name = "ComboBox_STBTYPE"
        Me.ComboBox_STBTYPE.Size = New System.Drawing.Size(141, 21)
        Me.ComboBox_STBTYPE.Sorted = True
        Me.ComboBox_STBTYPE.TabIndex = 12
        '
        'ComboBox_EZYMODEL
        '
        Me.ComboBox_EZYMODEL.FormattingEnabled = True
        Me.ComboBox_EZYMODEL.Location = New System.Drawing.Point(426, 157)
        Me.ComboBox_EZYMODEL.Name = "ComboBox_EZYMODEL"
        Me.ComboBox_EZYMODEL.Size = New System.Drawing.Size(141, 21)
        Me.ComboBox_EZYMODEL.Sorted = True
        Me.ComboBox_EZYMODEL.TabIndex = 13
        '
        'StockAdd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(612, 295)
        Me.Controls.Add(Me.ComboBox_EZYMODEL)
        Me.Controls.Add(Me.ComboBox_STBTYPE)
        Me.Controls.Add(Me.ComboBox_SERVERTYPE)
        Me.Controls.Add(Me.ComboBox_WARRIN)
        Me.Controls.Add(Me.ComboBox_MODEL)
        Me.Controls.Add(Me.ComboBox_MAKE)
        Me.Controls.Add(Me.Button_ADD)
        Me.Controls.Add(Me.TextBox_BATCHNO)
        Me.Controls.Add(Me.DateTimePicker_BD)
        Me.Controls.Add(Me.DateTimePicker_PD)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.TextBox_INVOICE)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TextBox_WARPERIOD)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TextBox_PRICE)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TextBox_PO)
        Me.Controls.Add(Me.Label1)
        Me.MaximizeBox = False
        Me.Name = "StockAdd"
        Me.ShowIcon = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.Text = "Add STB"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox_PO As TextBox
    Friend WithEvents TextBox_PRICE As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox_WARPERIOD As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBox_INVOICE As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents DateTimePicker_PD As DateTimePicker
    Friend WithEvents DateTimePicker_BD As DateTimePicker
    Friend WithEvents TextBox_BATCHNO As TextBox
    Friend WithEvents Button_ADD As Button
    Friend WithEvents ComboBox_MAKE As ComboBox
    Friend WithEvents ComboBox_MODEL As ComboBox
    Friend WithEvents ComboBox_WARRIN As ComboBox
    Friend WithEvents ComboBox_SERVERTYPE As ComboBox
    Friend WithEvents ComboBox_STBTYPE As ComboBox
    Friend WithEvents ComboBox_EZYMODEL As ComboBox
End Class
