Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.IO
Public Class StockDetails
    Public databaseConn As New SQLiteConnection
    Public databaseCmd As New SQLiteCommand
    Public dataTable As New DataTable
    Public databaseReader As SQLite.SQLiteDataReader
    Dim DBReg As RegistryKey
    Dim App_Settings_Reg As RegistryKey
    Public Global_StockRowindex, Global_StockColumnindex
    Private Sub StockDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Shown


        Dim appPath As String = My.Application.Info.DirectoryPath
        Directory.SetCurrentDirectory(appPath)

        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")
        databaseConn = New SQLiteConnection("Data Source=" + DBReg_DBPath + ";Version=3")

        databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT * FROM STBSTOCK"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            Me.Close()
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try

        DataGridStock.DataSource = dataTable


        With DataGridStock
            '.RowHeadersVisible = False
            .RowHeadersWidth = 20
            .Columns(0).Width = 40
            .Columns(0).HeaderCell.Value = "PO"
            .Columns(1).Width = 100
            .Columns(1).HeaderCell.Value = "Invoice"
            .Columns(2).Width = 40
            .Columns(2).HeaderCell.Value = "Price"
            .Columns(3).Width = 65
            .Columns(3).HeaderCell.Value = "Make"
            .Columns(4).Width = 65
            .Columns(4).HeaderCell.Value = "Model"
            .Columns(5).Width = 65
            .Columns(5).HeaderCell.Value = "Purchase Date"
            .Columns(6).Width = 65
            .Columns(6).HeaderCell.Value = "Batch No."
            .Columns(7).Width = 65
            .Columns(7).HeaderCell.Value = "Batch Date"
            .Columns(8).Width = 65
            .Columns(8).HeaderCell.Value = "Warranty In"
            .Columns(9).Width = 30
            .Columns(9).HeaderCell.Value = "Warranty Period"
            .Columns(10).Width = 65
            .Columns(10).HeaderCell.Value = "Server Type"
            .Columns(11).Width = 65
            .Columns(11).HeaderCell.Value = "STB Type"
            .Columns(12).Width = 90
            .Columns(12).HeaderCell.Value = "EZY MODEL"

            ' .Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            '.Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter

            '.Columns(7).DefaultCellStyle.BackColor = Color.Aquamarine

            ' .Columns(9).DefaultCellStyle.Format = "t"
        End With



        TextBox_StbModel.Select()
    End Sub
    Public Sub PopulateDB()
        Dim Ppl_Keyword As String
        Ppl_Keyword = TextBox_StbModel.Text


        If Ppl_Keyword = "" Then Ppl_Keyword = "%"

        databaseConn.Open()
        databaseCmd.Connection = databaseConn


        databaseCmd.CommandText = "SELECT * FROM STBSTOCK WHERE MODEL LIKE '%" + Ppl_Keyword + "%'"
        dataTable.Clear()
        databaseReader = databaseCmd.ExecuteReader
        dataTable.Load(databaseReader)
        databaseReader.Close()
        databaseConn.Close()
        DataGridStock.DataSource = dataTable
    End Sub


    Private Sub TextBox_StbModel_TextChanged(sender As Object, e As EventArgs) Handles TextBox_StbModel.TextChanged
        PopulateDB()
    End Sub

    Private Sub StockDetails_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dispose()
    End Sub

    Private Sub StockDetails_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

  
    Private Sub DataGridStock_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridStock.CellDoubleClick
        Dim commaString, SendString As String
        commaString = """ """
        If e.ColumnIndex >= 0 Then
            SendString = """" & DataGridStock.Rows(e.RowIndex).Cells(0).Value & commaString & DataGridStock.Rows(e.RowIndex).Cells(1).Value & _
                  commaString & DataGridStock.Rows(e.RowIndex).Cells(2).Value & commaString & DataGridStock.Rows(e.RowIndex).Cells(3).Value & _
                  commaString & DataGridStock.Rows(e.RowIndex).Cells(12).Value & commaString & DataGridStock.Rows(e.RowIndex).Cells(6).Value & _
                  commaString & DataGridStock.Rows(e.RowIndex).Cells(10).Value & commaString & DataGridStock.Rows(e.RowIndex).Cells(11).Value & _
                  commaString & DataGridStock.Rows(e.RowIndex).Cells(5).Value & commaString & DataGridStock.Rows(e.RowIndex).Cells(7).Value & """"

            Try
                Process.Start("OverlayApp.exe", SendString)
            Catch
                MsgBox("Cannot Open Automater" & Chr(10) & "Please (Re)Install Automater", MsgBoxStyle.Exclamation, "Error")
            End Try

        End If
    End Sub

    Private Sub DataGridStock_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridStock.CellMouseClick
        If e.Button = MouseButtons.Right Then
            DataGridStock.ClearSelection()
            Global_StockRowindex = e.RowIndex
            Global_StockColumnindex = e.ColumnIndex
            If Global_StockRowindex >= 0 And Global_StockColumnindex >= 0 Then
                DataGridStock.Rows(Global_StockRowindex).Cells(Global_StockColumnindex).Selected = True
                DataGridStock.Select()

                Dim currentMouseOverRow As Integer = DataGridStock.HitTest(e.X, e.Y).RowIndex
                Dim mspt = New Point(Cursor.Position)
                ContextMenuStock.Show(DataGridStock, New Point(mspt.X - DataGridStock.Location.X - Me.Location.X - MainForm.Location.X - 15, mspt.Y - DataGridStock.Location.Y - Me.Location.Y - MainForm.Location.Y - 85))

            End If
        End If
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click

        If Not MainForm.AdminPermission = 1 Then
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If



        If MainForm.AdminPermission = 1 Then
            Dim delPO = DataGridStock.Rows(Global_StockRowindex).Cells(0).Value
            Dim delINVOICE = DataGridStock.Rows(Global_StockRowindex).Cells(1).Value
            Dim delModel = DataGridStock.Rows(Global_StockRowindex).Cells(4).Value
            Dim delPURCDT = DataGridStock.Rows(Global_StockRowindex).Cells(5).Value
            Dim delBatNo = DataGridStock.Rows(Global_StockRowindex).Cells(6).Value


            Dim Msgbox_Confirm As DialogResult = MsgBox("Do You want to delete " + delModel + " (" + delINVOICE + ")?" &
                                                        vbCrLf + "Action cannot be Undone.", MsgBoxStyle.YesNo, "Do you wish to continue?")
            If Msgbox_Confirm = DialogResult.Yes Then
                If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()


                Dim v1 As Integer
                Dim delBakQuery = "INSERT INTO STBDEL SELECT * FROM STBSTOCK WHERE PO = '" + delPO + "' AND INVOICE = '" + delINVOICE _
                                                + "' AND MODEL = '" + delModel + "' AND PURCHASEDATE = '" + delPURCDT + "' AND BATCHNO = '" + delBatNo + "'"
                Dim Backup As New SQLiteCommand(delBakQuery, databaseConn)

                Dim delLogQuery = "INSERT INTO EDITLOG(TIME,OPERATION,DATA) SELECT (DateTime('now','localtime')), 'DELETESTB'" &
                                                ", printf('%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s:-%s'" &
                                                ",PO ,INVOICE ,PRICE ,MAKE ,MODEL ,PURCHASEDATE ,BATCHNO ,BATCHDATE ,WARRANTYIN ,WARRANTYPERIOD ,SERVERTYPE ,STBTYPE ,EZMODEL" &
                                                ") FROM STBSTOCK WHERE PO = '" + delPO + "' AND INVOICE = '" + delINVOICE _
                                                + "' AND MODEL = '" + delModel + "' AND PURCHASEDATE = '" + delPURCDT + "' AND BATCHNO = '" + delBatNo + "'"
                Dim commandLog As New SQLiteCommand(delLogQuery, databaseConn)
                Dim delQuery = "DELETE FROM STBSTOCK WHERE PO = '" + delPO + "' AND INVOICE = '" + delINVOICE _
                                                + "' AND MODEL = '" + delModel + "' AND PURCHASEDATE = '" + delPURCDT + "' AND BATCHNO = '" + delBatNo + "'"

                Dim command As New SQLiteCommand(delQuery, databaseConn)
                Try
                    Backup.ExecuteNonQuery()
                    commandLog.ExecuteNonQuery()
                    'v1 = Command.ExecuteNonQuery()
                Catch ex As Exception
                    MsgBox("ERROR?")
                End Try
                If v1 = 1 Then MsgBox("STB Removed")
                databaseConn.Close()
                PopulateDB()

            End If
        Else

        End If
    End Sub
    '=================================ADD CONTEXT==========================================
    Private Sub AddToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddToolStripMenuItem.Click
        If Not MainForm.AdminPermission = 1 Then
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If

        If MainForm.AdminPermission = 1 Then
            StockAdd.MdiParent = MainForm
            Me.WindowState = FormWindowState.Normal
            Me.Enabled = False
            StockAdd.Show()
        Else
            'MsgBox("No Admin Permission")

        End If
    End Sub
    '=================================DELETE CONTEXT==========================================
    Private Sub ToolStripMenuStock_Automate_Click(sender As Object, e As EventArgs) Handles ToolStripMenuStock_Automate.Click
        Dim commaString, SendString As String
        commaString = """ """
        If Global_StockColumnindex >= 0 Then
            SendString = """" & DataGridStock.Rows(Global_StockRowindex).Cells(0).Value & commaString & DataGridStock.Rows(Global_StockRowindex).Cells(1).Value &
                  commaString & DataGridStock.Rows(Global_StockRowindex).Cells(2).Value & commaString & DataGridStock.Rows(Global_StockRowindex).Cells(3).Value &
                  commaString & DataGridStock.Rows(Global_StockRowindex).Cells(12).Value & commaString & DataGridStock.Rows(Global_StockRowindex).Cells(6).Value &
                  commaString & DataGridStock.Rows(Global_StockRowindex).Cells(10).Value & commaString & DataGridStock.Rows(Global_StockRowindex).Cells(11).Value &
                  commaString & DataGridStock.Rows(Global_StockRowindex).Cells(5).Value & commaString & DataGridStock.Rows(Global_StockRowindex).Cells(7).Value & """"

            Try
                Process.Start("OverlayApp.exe", SendString)
            Catch
                MsgBox("Cannot Open Automater" & Chr(10) & "Please (Re)Install Automater", MsgBoxStyle.Exclamation, "Error")
            End Try

        End If
    End Sub
End Class