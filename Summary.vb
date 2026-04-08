Imports System.Data.SQLite
Imports Microsoft.Win32
Public Class Summary
    Public databaseConn As New SQLiteConnection
    Public databaseCmd As New SQLiteCommand
    Public dataTable As New DataTable
    Public databaseReader As SQLite.SQLiteDataReader
    Public Property ChannelId As String
    Public Property GuiMode As String
    Public Empty_Flag As Int16 = 0
    Dim DbError = 0

    Private Sub Summary_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim DBReg As RegistryKey
        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")
        databaseConn = New SQLiteConnection("Data Source=" + DBReg_DBPath + ";Version=3")
        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        '=========================TOTAL=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            'databaseConn.Close()
            Label_Total.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL TV=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            'databaseConn.Close()
            Label_TotalTV.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL TV UP=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND STATE = 'UP'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            'databaseConn.Close()
            Label_TotalTVUP.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL TV DOWN=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND STATE = 'DOWN'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalTVDown.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()


        '=========================TOTAL RADIO=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'RADIO'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            'databaseConn.Close()
            Label_TotalRadio.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL RADIO UP=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'RADIO' AND STATE = 'UP'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            'databaseConn.Close()
            Label_TotalRadioUP.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL RADIO DOWN=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'RADIO' AND STATE = 'DOWN'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalRadioDown.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL FTA=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'FTA'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalFTA.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL FTA DOWN =======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'FTA' AND STATE = 'DOWN'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalFTAdown.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL IRD=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND ENCTYPE = 'IRD'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TOTALIRD.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()


        '=========================TOTAL IRD DOWN=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND ENCTYPE = 'IRD' AND STATE = 'DOWN'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalIRDdown.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL PAY=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'PAY'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalPay.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()


        '=========================TOTAL PAY DOWN=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'PAY' AND STATE = 'DOWN'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalPaydown.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()



        '=========================TOTAL HD=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND CHTYPE = 'HD'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalHD.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()

        '=========================TOTAL HD DOWN=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND CHTYPE = 'HD' AND STATE = 'DOWN'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalHDdown.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()



        '=========================TOTAL SD=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND CHTYPE = 'SD'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalSD.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()


        '=========================TOTAL SD DOWN=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND CHTYPE = 'SD' AND STATE = 'DOWN'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalSDdown.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()


        '=========================TOTAL PAY SD=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'PAY' AND CHTYPE = 'SD'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TOTAL_PAYSD.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()


        '=========================TOTAL PAY HD=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'PAY' AND CHTYPE = 'HD'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TOTAL_PAYHD.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()



        '=========================TOTAL FTA SD=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'FTA' AND CHTYPE = 'SD'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TOTAL_FTASD.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()


        '=========================TOTAL FTA HD=======================
        databaseCmd.CommandText = "SELECT COUNT(CHID) FROM CR WHERE TVRADIO = 'TV' AND PAY = 'FTA' AND CHTYPE = 'HD'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TOTAL_FTAHD.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()























        '=========================TOTAL TS=======================
        databaseCmd.CommandText = "SELECT COUNT(DISTINCT FREQTS) FROM CR"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()

            Label_TotalTS.Text = dataTable.Rows(0).Item(0)
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            Return
        End Try
        dataTable.Reset()
















        databaseConn.Close()
    End Sub


End Class