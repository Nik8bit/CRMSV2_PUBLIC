Imports Microsoft.Win32

Public Class ChangePass
    Dim SuperHash As String
    Dim AdminHash As String
    Dim UserHash As String
    Dim Cpuid As String = MainForm.CpuId()
    Dim App_Settings_Reg As RegistryKey

    Private Sub Button_Change_Click(sender As Object, e As EventArgs) Handles Button_Change.Click
        _GoEncrypt()
    End Sub

    Private Sub ChangePass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MainForm.MenuStrip.Enabled = False
        SettingsForm.Enabled = False


        ComboBox_Username.Items.Add("user")
        ComboBox_Username.Items.Add("admin")
        ComboBox_Username.SelectedIndex = 0
        Label_Info.ForeColor = Color.Red

        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")

        AdminHash = App_Settings_Reg.GetValue("H1", "21232f297a57a5a743894a0e4a801fc3")
        UserHash = App_Settings_Reg.GetValue("H2", "21232f297a57a5a743894a0e4a801fc3")

        If AdminHash = "21232f297a57a5a743894a0e4a801fc3" Then
            Dim NewAdminHash = LoginWindow.passwordEncrypt("ADMINadmin", Cpuid)
            App_Settings_Reg.SetValue("H1", NewAdminHash)
        End If
        If UserHash = "21232f297a57a5a743894a0e4a801fc3" Then
            Dim NewuserHash = LoginWindow.passwordEncrypt("USERuser", Cpuid)
            App_Settings_Reg.SetValue("H2", NewuserHash)
        End If

    End Sub

    Private Sub ChangePass_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        MainForm.MenuStrip.Enabled = True
        SettingsForm.Enabled = True
    End Sub

    Private Sub ChangePass_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp
        Dim Read_OldPass = TextBox_OldPass.Text
        Dim Read_NewPass = TextBox_NewPass.Text
        Dim Read_ConfPass = TextBox_ConfirmPass.Text

        If e.KeyCode = Keys.Enter Then
            If TextBox_OldPass.Focused = True Then
                If String.IsNullOrEmpty(Read_OldPass) Then
                    TextBox_OldPass.Focus()
                Else
                    TextBox_NewPass.Focus()
                End If

            ElseIf TextBox_NewPass.Focused = True Then
                If String.IsNullOrEmpty(Read_NewPass) Then
                    TextBox_NewPass.Focus()
                Else
                    TextBox_ConfirmPass.Focus()
                End If
            ElseIf TextBox_ConfirmPass.Focused = True Then
                If String.IsNullOrEmpty(Read_NewPass) Then
                    TextBox_ConfirmPass.Focus()
                Else
                    _GoEncrypt()
                End If

            End If
        End If
    End Sub

    Private Function _GoEncrypt()
        Dim Read_OldPass = TextBox_OldPass.Text
        Dim Read_NewPass = TextBox_NewPass.Text
        Dim Read_ConfPass = TextBox_ConfirmPass.Text
        Dim Read_User = ComboBox_Username.Text
        Dim ReadPass As String = Read_User & Read_OldPass
        Dim NewPass As String = Read_User & Read_NewPass
        Dim DecryptedPass As String = ""
        Dim EncryptedPass As String = ""


        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")

        AdminHash = App_Settings_Reg.GetValue("H1", "21232f297a57a5a743894a0e4a801fc3")
        UserHash = App_Settings_Reg.GetValue("H2", "21232f297a57a5a743894a0e4a801fc3")





        If Read_User = "admin" Then
            DecryptedPass = LoginWindow.passwordDecrypt(AdminHash, Cpuid)
        ElseIf Read_User = "user" Then
            DecryptedPass = LoginWindow.passwordDecrypt(UserHash, Cpuid)
        End If

        If Not Read_NewPass = Read_ConfPass Then
            Label_Info.Text = "New Password and confirm password must be same"
            Return 0
        End If

        If Read_User = "user" Then
            EncryptedPass = LoginWindow.passwordEncrypt(NewPass, Cpuid)
            App_Settings_Reg.SetValue("H2", EncryptedPass)
            MsgBox("Password Changed")
            Me.Close()
        End If

        If ReadPass = DecryptedPass Or MainForm.SuperPermission = 1 Then

            If Read_User = "admin" Then
                EncryptedPass = LoginWindow.passwordEncrypt(NewPass, Cpuid)
                App_Settings_Reg.SetValue("H1", EncryptedPass)

            End If
            MsgBox("Password Changed")
            Me.Close()
        Else
            Label_Info.Text = "Incorrect Old Password"
        End If

        Return 0
    End Function

End Class