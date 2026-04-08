Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.Text.RegularExpressions

Public Class Package
    Public Property PackageChannelId As String
    Public databaseConn As New SQLiteConnection
    Public databaseCmd As New SQLiteCommand
    Public dataTable As New DataTable
    Public dataTableHighlight As New DataTable
    Public databaseReader As SQLite.SQLiteDataReader
    Public Property ChannelId As String
    Public Property PackageChannelName As String
    Public Property GuiMode As String
    Public Empty_Flag As Int16 = 0
    Dim DbError = 0
    Dim aHighlight(,) As String
    Private Sub Package_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ShowIcon = False

        Me.Text = PackageChannelName

        Dim DBReg As RegistryKey
        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")
        databaseConn = New SQLiteConnection("Data Source=" + DBReg_DBPath + ";Version=3")


        '===========================HighlightCode==============


        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT PARAM1, PARAM2 FROM MISC WHERE OPERATION = 'HIGHLIGHTPACKAGE'"
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTableHighlight.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()


            'Count the number of rows

        Catch exception As Exception
            'DbError = 1
            'Return
        End Try
        If dataTableHighlight.Rows.Count = 0 Then
            MsgBox("Invalid Channel ID")
            'Return
        End If










        If (databaseConn.State = ConnectionState.Closed) Then databaseConn.Open()
        databaseCmd.Connection = databaseConn
        databaseCmd.CommandText = "SELECT PACKAGES FROM CR WHERE CHID = " + PackageChannelId
        Try
            databaseReader = databaseCmd.ExecuteReader
            dataTable.Load(databaseReader)
            databaseReader.Close()
            databaseConn.Close()
        Catch exception As Exception
            DbError = 1
            MsgBox("Corrupted/Invalid Database?")
            'Return
        End Try
        If dataTable.Rows.Count = 0 Then
            MsgBox("Invalid Channel ID")
            'Return
        End If












        Dim Str_Item As String
        Dim Arr_Str_Item() As String
        Dim count As Integer

        For i = 0 To dataTable.Rows.Count - 1
            If Not dataTable.Rows(i).Item(0) = "" Then

                Str_Item = dataTable.Rows(i).Item(0)
                Arr_Str_Item = Str_Item.Split(",")
                For count = 0 To Arr_Str_Item.Length - 1
                    'MsgBox(Arr_Str_Item(count))
                    ListBox_PACKAGE.Items.Add(Arr_Str_Item(count))
                Next


                'ListBox_PACKAGE.Items.Add(dataTable.Rows(i).Item(0))
            End If
        Next
        dataTable.Reset()




    End Sub

    Private Sub ListBox1_DrawItem(sender As System.Object, e As System.Windows.Forms.DrawItemEventArgs) Handles ListBox_PACKAGE.DrawItem
        'SET DrawMode of the list box to "OwnerDrawFixed" 
        e.DrawBackground()
        Dim Brush_List As Brush
        Brush_List = Brushes.Brown


        Dim iHighlighttotal As Integer = dataTableHighlight.Rows.Count

        If iHighlighttotal > 0 Then
            For i = 0 To iHighlighttotal - 1

                If ListBox_PACKAGE.Items(e.Index).ToString() = dataTableHighlight.Rows(i)(0) Then
                    Brush_List = _ValidateLookupTable(dataTableHighlight.Rows(i)(1).ToString)
                    e.Graphics.FillRectangle(Brush_List, e.Bounds)
                End If
                e.Graphics.DrawString(ListBox_PACKAGE.Items(e.Index).ToString(), e.Font, Brushes.Black, New System.Drawing.PointF(e.Bounds.X, e.Bounds.Y))
                e.DrawFocusRectangle()
                'MsgBox(dataTableHighlight.Rows(i)(1))

            Next
        End If

    End Sub

    Public Function _ValidateLookupTable(ByVal lookup_Input As String)
        Dim indexPop As Long
        Dim ArraySrc As String() = {"AliceBlue", "AntiqueWhite", "Aqua", "Aquamarine", "Azure", "Beige", "Bisque", "Black", "BlanchedAlmond", "Blue", "BlueViolet", "Brown", "BurlyWood", "CadetBlue", "Chartreuse",
            "Chocolate", "Coral", "CornflowerBlue", "Cornsilk", "Crimson", "Cyan", "DarkBlue", "DarkCyan", "DarkGoldenrod", "DarkGray", "DarkGreen", "DarkKhaki", "DarkMagenta", "DarkOliveGreen", "DarkOrange",
            "DarkOrchid", "DarkRed", "DarkSalmon", "DarkSeaGreen", "DarkSlateBlue", "DarkSlateGray", "DarkTurquoise", "DarkViolet", "DeepPink", "DeepSkyBlue", "DimGray", "DodgerBlue", "Firebrick", "FloralWhite",
            "ForestGreen", "Fuchsia", "Gainsboro", "GhostWhite", "Gold", "Goldenrod", "Gray", "Green", "GreenYellow", "Honeydew", "HotPink", "IndianRed", "Indigo", "Ivory", "Khaki", "Lavender", "LavenderBlush",
            "LawnGreen", "LemonChiffon", "LightBlue", "LightCoral", "LightCyan", "LightGoldenrodYellow", "LightGray", "LightGreen", "LightPink", "LightSalmon", "LightSeaGreen", "LightSkyBlue", "LightSlateGray",
            "LightSteelBlue", "LightYellow", "Lime", "LimeGreen", "Linen", "Magenta", "Maroon", "MediumAquamarine", "MediumBlue", "MediumOrchid", "MediumPurple", "MediumSeaGreen", "MediumSlateBlue", "MediumSpringGreen",
            "MediumTurquoise", "MediumVioletRed", "MidnightBlue", "MintCream", "MistyRose", "Moccasin", "NavajoWhite", "Navy", "OldLace", "Olive", "OliveDrab", "Orange", "OrangeRed", "Orchid", "PaleGoldenrod", "PaleGreen",
            "PaleTurquoise", "PaleVioletRed", "PapayaWhip", "PeachPuff", "Peru", "Pink", "Plum", "PowderBlue", "Purple", "Red", "RosyBrown", "RoyalBlue", "SaddleBrown", "Salmon", "SandyBrown", "SeaGreen", "SeaShell", "Sienna",
            "Silver", "SkyBlue", "SlateBlue", "SlateGray", "Snow", "SpringGreen", "SteelBlue", "Tan", "Teal", "Thistle", "Tomato", "Transparent", "Turquoise", "Violet", "Wheat", "White", "WhiteSmoke", "Yellow", "YellowGreen"}

        Dim ArrayDest As Brush() = {Brushes.AliceBlue, Brushes.AntiqueWhite, Brushes.Aqua, Brushes.Aquamarine, Brushes.Azure, Brushes.Beige, Brushes.Bisque, Brushes.Black, Brushes.BlanchedAlmond,
            Brushes.Blue, Brushes.BlueViolet, Brushes.Brown, Brushes.BurlyWood, Brushes.CadetBlue, Brushes.Chartreuse, Brushes.Chocolate, Brushes.Coral, Brushes.CornflowerBlue, Brushes.Cornsilk,
            Brushes.Crimson, Brushes.Cyan, Brushes.DarkBlue, Brushes.DarkCyan, Brushes.DarkGoldenrod, Brushes.DarkGray, Brushes.DarkGreen, Brushes.DarkKhaki, Brushes.DarkMagenta, Brushes.DarkOliveGreen,
            Brushes.DarkOrange, Brushes.DarkOrchid, Brushes.DarkRed, Brushes.DarkSalmon, Brushes.DarkSeaGreen, Brushes.DarkSlateBlue, Brushes.DarkSlateGray, Brushes.DarkTurquoise, Brushes.DarkViolet,
            Brushes.DeepPink, Brushes.DeepSkyBlue, Brushes.DimGray, Brushes.DodgerBlue, Brushes.Firebrick, Brushes.FloralWhite, Brushes.ForestGreen, Brushes.Fuchsia, Brushes.Gainsboro, Brushes.GhostWhite,
            Brushes.Gold, Brushes.Goldenrod, Brushes.Gray, Brushes.Green, Brushes.GreenYellow, Brushes.Honeydew, Brushes.HotPink, Brushes.IndianRed, Brushes.Indigo, Brushes.Ivory, Brushes.Khaki,
            Brushes.Lavender, Brushes.LavenderBlush, Brushes.LawnGreen, Brushes.LemonChiffon, Brushes.LightBlue, Brushes.LightCoral, Brushes.LightCyan, Brushes.LightGoldenrodYellow, Brushes.LightGray,
            Brushes.LightGreen, Brushes.LightPink, Brushes.LightSalmon, Brushes.LightSeaGreen, Brushes.LightSkyBlue, Brushes.LightSlateGray, Brushes.LightSteelBlue, Brushes.LightYellow, Brushes.Lime,
            Brushes.LimeGreen, Brushes.Linen, Brushes.Magenta, Brushes.Maroon, Brushes.MediumAquamarine, Brushes.MediumBlue, Brushes.MediumOrchid, Brushes.MediumPurple, Brushes.MediumSeaGreen,
            Brushes.MediumSlateBlue, Brushes.MediumSpringGreen, Brushes.MediumTurquoise, Brushes.MediumVioletRed, Brushes.MidnightBlue, Brushes.MintCream, Brushes.MistyRose, Brushes.Moccasin,
            Brushes.NavajoWhite, Brushes.Navy, Brushes.OldLace, Brushes.Olive, Brushes.OliveDrab, Brushes.Orange, Brushes.OrangeRed, Brushes.Orchid, Brushes.PaleGoldenrod, Brushes.PaleGreen,
            Brushes.PaleTurquoise, Brushes.PaleVioletRed, Brushes.PapayaWhip, Brushes.PeachPuff, Brushes.Peru, Brushes.Pink, Brushes.Plum, Brushes.PowderBlue, Brushes.Purple, Brushes.Red,
            Brushes.RosyBrown, Brushes.RoyalBlue, Brushes.SaddleBrown, Brushes.Salmon, Brushes.SandyBrown, Brushes.SeaGreen, Brushes.SeaShell, Brushes.Sienna, Brushes.Silver, Brushes.SkyBlue,
            Brushes.SlateBlue, Brushes.SlateGray, Brushes.Snow, Brushes.SpringGreen, Brushes.SteelBlue, Brushes.Tan, Brushes.Teal, Brushes.Thistle, Brushes.Tomato, Brushes.Transparent,
            Brushes.Turquoise, Brushes.Violet, Brushes.Wheat, Brushes.White, Brushes.WhiteSmoke, Brushes.Yellow, Brushes.YellowGreen}

        For indexPop = LBound(ArraySrc) To UBound(ArraySrc)
            If ArraySrc(indexPop) = lookup_Input Then
                Return ArrayDest(indexPop)
            End If
        Next indexPop
        Return Brushes.White
    End Function


    Private Sub Package_MouseClick(sender As Object, e As MouseEventArgs) Handles MyBase.MouseClick
        If e.Button = MouseButtons.Right Then
            Me.Close()
        End If
    End Sub


    Private Sub Package_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub ListBox_PACKAGE_KeyDown(sender As Object, e As KeyEventArgs) Handles ListBox_PACKAGE.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class