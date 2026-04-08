Imports System.Data.SQLite
Imports Microsoft.Win32
Imports System.IO
Imports Un4seen.BassMOD.BassMOD
Imports System.Reflection
Imports System.Threading

Public Class MainForm
    Public DebugMode = 1
    Public AppGlobalVersion = "2.8.6"
    Public AppGlobalBuild = "2861"
    Public ReleaseYear = 2022
    Public UserPermission = 0
    Public AdminPermission = 0
    Public SuperPermission = 0
    Private Property OpenFormList As Form
    Dim App_Settings_Reg As RegistryKey
    Private Property cidd As String
    Dim AdminHash As String
    Dim UserHash As String
    Dim CpuidStr As String

    Private Sub ChannelDetailsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChannelDetailsToolStripMenuItem.Click

        ChannelDetails.MdiParent = Me
        OpenFormList = My.Application.OpenForms("ChannelDetails")
        If OpenFormList Is Nothing Then

            Dim DBReg As RegistryKey
            DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
            DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
            Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")

            If System.IO.File.Exists(DBReg_DBPath) Then
                ChannelDetails.Show()
            Else
                MsgBox("CRMS database not found" & vbCrLf & "Please Select a Valid DB from Settings", MsgBoxStyle.Critical, "Error")
            End If
        Else
            ChannelDetails.BringToFront()
        End If

    End Sub



    Private Sub MainWinOnLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim appPath As String = My.Application.Info.DirectoryPath
        Directory.SetCurrentDirectory(appPath)
        Dim DBReg As RegistryKey
        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")
        Dim Reg_KeyRead As String = App_Settings_Reg.GetValue("Key", "llllllllllllllll")
        Dim Reg_SupplierRead As String = App_Settings_Reg.GetValue("Supplier", "Unknown")
        IPTVToolStripMenuItem.Visible = False
        StockDetailsToolStripMenuItem.Visible = False
        VClistToolStripMenuItem.Visible = False


        Registration_Check()



        Dim App_Settings_ReqLog As String = App_Settings_Reg.GetValue("ReqL")
        If App_Settings_ReqLog = 1 Then
            LoginWindow.ShowDialog()
            If UserPermission = 1 Or AdminPermission = 1 Or SuperPermission = 1 Then
                Dim App_Settings_LoadChDe As String = App_Settings_Reg.GetValue("ChannelDetailStartup", "0")
                If App_Settings_LoadChDe = 1 Then
                    ChannelDetailsToolStripMenuItem_Click(sender, e)
                End If
            Else
                Me.Close()
            End If
        Else
            Dim App_Settings_LoadChDe As String = App_Settings_Reg.GetValue("ChannelDetailStartup", "0")
            If App_Settings_LoadChDe = 1 Then
                ChannelDetailsToolStripMenuItem_Click(sender, e)
            End If
        End If

        CpuidStr = CpuId()
        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")

        AdminHash = App_Settings_Reg.GetValue("H1", "21232f297a57a5a743894a0e4a801fc3")
        UserHash = App_Settings_Reg.GetValue("H2", "21232f297a57a5a743894a0e4a801fc3")

        If AdminHash = "21232f297a57a5a743894a0e4a801fc3" Then
            Dim NewAdminHash = LoginWindow.passwordEncrypt("adminadmin", CpuidStr)
            App_Settings_Reg.SetValue("H1", NewAdminHash)
        End If
        If UserHash = "21232f297a57a5a743894a0e4a801fc3" Then
            Dim NewuserHash = LoginWindow.passwordEncrypt("useruser", CpuidStr)
            App_Settings_Reg.SetValue("H2", NewuserHash)
        End If





        Dim MSOLogoLoc = App_Settings_Reg.GetValue("MSOLogo", "MSOLogo.png")
        If My.Computer.FileSystem.FileExists(MSOLogoLoc) Then
            Me.BackgroundImage = Image.FromFile(MSOLogoLoc)
        Else
            Me.BackgroundImage = My.Resources.OemLogo
        End If
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.Refresh()
        '=========================================Added to Remove BG Flickering====================
        Dim ctl As Control
        For Each ctl In Me.Controls
            If TypeOf ctl Is MdiClient Then
                Dim mi As MethodInfo = GetType(MdiClient).GetMethod("SetStyle", BindingFlags.Instance Or BindingFlags.NonPublic)
                mi.Invoke(ctl, New Object() {ControlStyles.AllPaintingInWmPaint Or ControlStyles.DoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.UserPaint, True})
                Exit For
            End If
        Next
        '=========================================Added to Remove BG Flickering====================


        If DebugMode = 1 Then
            Me.Text = "$Debug Mode$ CRMS $Debug Mode$"
            AdminPermission = 1
            SettingsForm.MdiParent = Me
            OpenFormList = My.Application.OpenForms("SettingsForm")
            SettingsForm.Show()

        End If




    End Sub

    Private Sub SettingsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click

        If Not AdminPermission = 1 Then
            Me.Enabled = False
            LoginWindow.ShowDialog()
            Me.Enabled = True
        End If

        If AdminPermission = 1 Then
            SettingsForm.MdiParent = Me
            OpenFormList = My.Application.OpenForms("SettingsForm")
            If OpenFormList Is Nothing Then
                SettingsForm.Show()
            Else
                SettingsForm.BringToFront()
            End If


        End If
    End Sub



    Private Sub ExitToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem1.Click
        Me.Close()
    End Sub

    Private Sub StockDetailsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StockDetailsToolStripMenuItem.Click
        StockDetails.MdiParent = Me
        OpenFormList = My.Application.OpenForms("StockDetails")
        If OpenFormList Is Nothing Then
            StockDetails.Show()
        Else
            StockDetails.BringToFront()
        End If
    End Sub

    Private Sub LicenceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LicenceToolStripMenuItem.Click
        Dim oReg As RegistryKey
        oReg = Registry.CurrentUser.OpenSubKey("Software", True)
        oReg = oReg.CreateSubKey("NiksLab\CRMS")
        Dim Reg_KeyRead As String = oReg.GetValue("Key", "llllllllllllllll")
        Dim Reg_KeyReadArray() As Char
        Reg_KeyReadArray = Reg_KeyRead
        cidd = CpuId()

        Dim Reg_Day As Integer = Val(Register._ValidateLookupTable(Reg_KeyReadArray(2)) & Register._ValidateLookupTable(Reg_KeyReadArray(3)))
        Dim Reg_Month As Integer = Val(Register._ValidateLookupTable(Reg_KeyReadArray(4)) & Register._ValidateLookupTable(Reg_KeyReadArray(5)))
        Dim Reg_Year As Integer = Val(Register._ValidateLookupTable(Reg_KeyReadArray(6)) & Register._ValidateLookupTable(Reg_KeyReadArray(7)))
        Reg_Year += 2000

        Dim KRDEdition = "Unknown"
        If Reg_KeyReadArray(12) = "Q" Then
            KRDEdition = "BASIC"
        ElseIf Reg_KeyReadArray(12) = "C" Then
            KRDEdition = "STANDARD"
        ElseIf Reg_KeyReadArray(12) = "N" Then
            KRDEdition = "ENTERPRISE"
        End If
        MsgBox(KRDEdition & " License" & vbCrLf & "Valid upto: " & Reg_Day & "-" & Reg_Month & "-" & Reg_Year & vbCrLf &
               "Serial: " & Reg_KeyRead & vbCrLf & "ID: " & cidd)
    End Sub


    Private Sub SUMMToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SUMMToolStripMenuItem.Click
        Summary.MdiParent = Me
        OpenFormList = My.Application.OpenForms("Summary")
        If OpenFormList Is Nothing Then
            Summary.Show()
        Else
            Summary.BringToFront()
        End If



    End Sub

    Private Sub IPTVToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IPTVToolStripMenuItem.Click
        IPTVDetails.MdiParent = Me
        OpenFormList = My.Application.OpenForms("IPTVDetails")
        If OpenFormList Is Nothing Then

            Dim DBReg As RegistryKey
            DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
            DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
            Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")

            If System.IO.File.Exists(DBReg_DBPath) Then
                IPTVDetails.Show()
            Else
                MsgBox("CRMS database not found" & vbCrLf & "Please Select a Valid DB from Settings", MsgBoxStyle.Critical, "Error")
            End If
        Else
            IPTVDetails.BringToFront()
        End If

    End Sub

    Public Function CpuId() As String
        Dim computer As String = "."
        Dim wmi As Object = GetObject("winmgmts:" &
            "{impersonationLevel=impersonate}!\\" &
            computer & "\root\cimv2")
        Dim processors As Object = wmi.ExecQuery("Select * from " &
            "Win32_Processor")

        Dim cpu_ids As String = ""
        For Each cpu As Object In processors
            cpu_ids = cpu_ids & ", " & cpu.ProcessorId
        Next cpu
        If cpu_ids.Length > 0 Then cpu_ids =
            cpu_ids.Substring(2)
        Return cpu_ids
    End Function
    Private Sub Registration_Check()
        Dim oReg As RegistryKey
        oReg = Registry.CurrentUser.OpenSubKey("Software", True)
        oReg = oReg.CreateSubKey("NiksLab\CRMS")
        Dim Reg_KeyRead As String = oReg.GetValue("Key", "llllllllllllllll")
        Dim Reg_KeyReadArray() As Char
        Reg_KeyReadArray = Reg_KeyRead.ToCharArray
        cidd = CpuId()
        Dim Valid As Boolean
        Valid = False

        Dim Cur_Year As Integer = Date.Today.Year
        Dim Cur_Month As Integer = Date.Today.Month
        Dim Cur_Day As Integer = Date.Today.Day


        If (Cur_Year < ReleaseYear) Then
            MsgBox("GMT ERR")
            Application.Exit()
        End If

        Dim Reg_Day As Integer = Val(Register._ValidateLookupTable(Reg_KeyReadArray(2)) & Register._ValidateLookupTable(Reg_KeyReadArray(3)))
        Dim Reg_Month As Integer = Val(Register._ValidateLookupTable(Reg_KeyReadArray(4)) & Register._ValidateLookupTable(Reg_KeyReadArray(5)))
        Dim Reg_Year As Integer = Val(Register._ValidateLookupTable(Reg_KeyReadArray(6)) & Register._ValidateLookupTable(Reg_KeyReadArray(7)))
        Reg_Year += 2000

        Valid = Register._Val(Reg_KeyRead)



        'MsgBox(Reg_Day & "-" & Reg_Month & "-" & Reg_Year & "-" & vbCrLf & _
        '       "-" & Cur_Day & "-" & Cur_Month & "-" & Cur_Year)
        'MsgBox(Valid)
        'MsgBox(Cur_Year <= Reg_Year Or ((Cur_Year <= Reg_Year) And (Cur_Month <= Reg_Month)) Or (((Cur_Year <= Reg_Year) And (Cur_Month <= Reg_Month)) And (Cur_Day <= Reg_Day)))



        If (Valid = True) Then

            Dim KRDEdition = ""
            If Reg_KeyReadArray(12) = "Q" Then
                KRDEdition = "BASIC"
            ElseIf Reg_KeyReadArray(12) = "C" Then
                KRDEdition = "STANDARD"
            ElseIf Reg_KeyReadArray(12) = "N" Then
                KRDEdition = "ENTERPRISE"
                IPTVToolStripMenuItem.Visible = True
                StockDetailsToolStripMenuItem.Visible = True
                VClistToolStripMenuItem.Visible = True
            End If
            Me.Text = "CRMS - " & KRDEdition


            If (Reg_Year > Cur_Year) Then
                Return
            ElseIf (Reg_Year = Cur_Year) Then
                If (Reg_Month > Cur_Month) Then

                    Return
                ElseIf (Reg_Month = Cur_Month) Then
                    If (Reg_Day >= Cur_Day) Then
                        Return
                    Else
                        Dim Register_Win As New Register
                        Register_Win.ShowDialog()
                        Close()
                        Application.Exit()
                        End
                    End If
                Else
                    Dim Register_Win As New Register
                    Register_Win.ShowDialog()
                    Close()
                    Application.Exit()
                    End
                End If
            Else
                Dim Register_Win As New Register
                Register_Win.ShowDialog()
                Close()
                Application.Exit()
                End
            End If
        Else
            Dim Register_Win As New Register
            Register_Win.ShowDialog()
            Close()
            Application.Exit()
            End
        End If



        oReg.Close()




        'If Valid = True And (Cur_Year <= Reg_Year And ((Cur_Year <= Reg_Year) And (Cur_Month <= Reg_Month)) And (((Cur_Year <= Reg_Year) And (Cur_Month <= Reg_Month)) And (Cur_Day <= Reg_Day))) Then
        'If Valid = True And (Cur_Year <= Reg_Year Or ((Cur_Year = Reg_Year) And (Cur_Month <= Reg_Month)) Or ((Cur_Year = Reg_Year) And (Cur_Month = Reg_Month) And (Cur_Day <= Reg_Day))) Then

        'Dim KRDEdition = ""
        'If Reg_KeyReadArray(12) = "Q" Then
        '    KRDEdition = "BASIC"
        'ElseIf Reg_KeyReadArray(12) = "C" Then
        '    KRDEdition = "STANDARD"
        'ElseIf Reg_KeyReadArray(12) = "N" Then
        '    KRDEdition = "ENTERPRISE"
        'End If
        'Me.Text = "CRMS - " & KRDEdition
        '    Return
        'Else
        '    Dim Register_Win As New Register
        '    Register_Win.ShowDialog()
        '    Close()
        '    Application.Exit()
        '    End
        'End If

    End Sub
    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        Dim aboutWin As New AboutWin
        aboutWin.ShowDialog()
    End Sub



#Region " BassMod Constanst Structure "

    Friend Structure BASSMOD_CONSTANTS
        Public Const BASS_MUSIC_LOOP As Integer = 4
        Public Const BASS_MUSIC_RAMPS As Integer = 2
        Public Const BASS_MUSIC_SURROUND As Integer = 512
        Public Const BASS_MUSIC_CALCLEN As Integer = 8192
        Public Const BASS_SYNC_END As Integer = 2
    End Structure
#End Region




    Private Sub HelpToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles HelpToolStripMenuItem1.Click
        MsgBox(" " & vbCrLf & "Please Contact Developer")
    End Sub

    Private Sub Label_User_Click(sender As Object, e As EventArgs) Handles Label_User.Click
        Me.Enabled = False
        LoginWindow.ShowDialog()
        Me.Enabled = True
    End Sub

    Private Sub Button_Login_Click(sender As Object, e As EventArgs) Handles Button_Login.Click
        Me.Enabled = False
        LoginWindow.ShowDialog()
        Me.Enabled = True
    End Sub

    Private Sub Button_Logout_Click(sender As Object, e As EventArgs) Handles Button_Logout.Click
        UserPermission = 1
        AdminPermission = 0
        SuperPermission = 0
        Label_User.Text = "User : User"
    End Sub

    Private Sub WhitelistToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VClistToolStripMenuItem.Click
        VCList.MdiParent = Me
        OpenFormList = My.Application.OpenForms("VCList")
        If OpenFormList Is Nothing Then
            VCList.Show()
        Else
            VCList.BringToFront()
        End If
    End Sub
End Class
