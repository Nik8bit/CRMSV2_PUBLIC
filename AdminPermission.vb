Imports System.Security.Cryptography
Imports System.Text
Imports System.IO
Imports Microsoft.Win32


Public Class LoginWindow
    Dim SuperHash As String
    Dim AdminHash As String
    Dim UserHash As String
    Dim Cpuid As String = MainForm.CpuId()
    Private Sub AdminPermission_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        MainForm.MenuStrip.Enabled = False
        ChannelDetails.Enabled = False
        StockDetails.Enabled = False
        SettingsForm.Enabled = False

        TextBox_Username.Text = ""
        TextBox_Password.Text = ""
        TextBox_Username.Focus()


        Dim DBReg As RegistryKey
        Dim App_Settings_Reg As RegistryKey
        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")
        AdminHash = App_Settings_Reg.GetValue("H1", "21232f297a57a5a743894a0e4a801fc3")
        UserHash = App_Settings_Reg.GetValue("H2", "21232f297a57a5a743894a0e4a801fc3")



        Dim SuperFilePath As String = "SAlmt.dll"
        If My.Computer.FileSystem.FileExists(SuperFilePath) Then
            Try
                Using reader As StreamReader = New StreamReader(SuperFilePath)
                    SuperHash = reader.ReadLine
                End Using
            Catch Ex As Exception
                SuperHash = passwordEncrypt("superIOIsuper", Cpuid)
            End Try
            'MsgBox(SuperHash)
        Else
            Try
                Using writer As New StreamWriter(SuperFilePath, False)
                    Dim SuperHash_Plaintext_Write = "superIOIsuper"
                    Dim SuperHash_Gen = passwordEncrypt(SuperHash_Plaintext_Write, Cpuid)
                    writer.WriteLine(SuperHash_Gen)
                End Using
            Catch Ex As Exception
                MsgBox("Try Running CRMS as Administrator")
                ' IOIsuper
            End Try
        End If

    End Sub

    Private Sub AdminPermission_KeyUp(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp

        Dim Read_Username = TextBox_Username.Text
        Dim Read_Password = TextBox_Password.Text
        If e.KeyCode = Keys.Enter Then
            If TextBox_Username.Focused = True Then
                If String.IsNullOrEmpty(Read_Username) Then
                    TextBox_Username.Focus()
                Else
                    TextBox_Password.Focus()
                End If
            ElseIf TextBox_Password.Focused = True Then
                If String.IsNullOrEmpty(Read_Password) Then

                Else
                    _CheckCreds()
                End If

            End If
        End If
    End Sub


    Private Function _CheckCreds()
        





        Dim PasswordReadTxtBox As String = TextBox_Password.Text
        Dim UserReadTxtBox As String = TextBox_Username.Text
        Dim PasswordRead As String
        Dim DecryptPass As String
        PasswordRead = UserReadTxtBox & PasswordReadTxtBox


        'Me.Close()
        If UserReadTxtBox = "user" Or UserReadTxtBox = "USER" Then
            DecryptPass = LoginWindow.passwordDecrypt(UserHash, Cpuid)

            If PasswordRead = DecryptPass Then
                MainForm.UserPermission = 1
                MainForm.AdminPermission = 0
                MainForm.SuperPermission = 0
                MainForm.Label_User.Text = "User : User"
                TextBox_Username.Focus()
                Me.Close()
            Else
                TextBox_Password.Text = ""
                MsgBox("Invalid Credentials")
            End If
        End If



        If UserReadTxtBox = "admin" Or UserReadTxtBox = "ADMIN" Then
            DecryptPass = LoginWindow.passwordDecrypt(AdminHash, Cpuid)
    
            If PasswordRead = DecryptPass Then
                MainForm.AdminPermission = 1
                MainForm.UserPermission = 1
                MainForm.SuperPermission = 0
                MainForm.Label_User.Text = "User : Admin"
                'MsgBox("Admin Access", MsgBoxStyle.Information, "Access Granted")
                TextBox_Username.Focus()
                Me.Close()
            Else
                TextBox_Password.Text = ""
                MsgBox("Invalid Credentials")
            End If
        End If


        If UserReadTxtBox = "super" Or UserReadTxtBox = "SUPER" Then
            Dim SuperDecrypt = LoginWindow.passwordDecrypt(SuperHash, Cpuid)
            If PasswordRead = SuperDecrypt Then
                MainForm.SuperPermission = 1
                MainForm.AdminPermission = 1
                MainForm.UserPermission = 1
                MainForm.Label_User.Text = "User : Super"
                MsgBox("SUPER Admin Access", MsgBoxStyle.Information, "Access Granted")
                TextBox_Username.Focus()
                Me.Close()
            Else
                TextBox_Password.Text = ""
                MsgBox("Invalid Credentials")
            End If
        End If
        TextBox_Username.Text = ""
        TextBox_Password.Text = ""
        TextBox_Username.Focus()
        Return 0

    End Function




    Private Function GetHash(strToHash As String) As String

        Dim md5Obj As New System.Security.Cryptography.MD5CryptoServiceProvider
        Dim bytesToHash() As Byte = System.Text.Encoding.ASCII.GetBytes(strToHash)

        bytesToHash = md5Obj.ComputeHash(bytesToHash)
        Dim strResult As New StringBuilder
        For Each b As Byte In bytesToHash
            strResult.Append(b.ToString("x2"))
        Next
        Return strResult.ToString

    End Function

    Private Sub Button_Login_Click(sender As Object, e As EventArgs) Handles Button_Login.Click
        Dim Read_Username = TextBox_Username.Text
        Dim Read_Password = TextBox_Password.Text
        If String.IsNullOrEmpty(Read_Username) Then
            TextBox_Username.Focus()
            Return
        End If
        If String.IsNullOrEmpty(Read_Password) Then
            TextBox_Password.Focus()
            Return
        End If
        _CheckCreds()



    End Sub

    Private Sub LoginWindow_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        MainForm.MenuStrip.Enabled = True
        ChannelDetails.Enabled = True
        StockDetails.Enabled = True
        SettingsForm.Enabled = True

    End Sub









    Public Shared Function passwordEncrypt(ByVal inText As String, ByVal key As String) As String
        Dim bytesBuff As Byte() = Encoding.Unicode.GetBytes(inText)
        Using aes__1 As Aes = Aes.Create()
            Dim crypto As New Rfc2898DeriveBytes(key, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D, _
             &H65, &H64, &H76, &H65, &H64, &H65, _
             &H76})
            aes__1.Key = crypto.GetBytes(32)
            aes__1.IV = crypto.GetBytes(16)
            Using mStream As New MemoryStream()
                Using cStream As New CryptoStream(mStream, aes__1.CreateEncryptor(), CryptoStreamMode.Write)
                    cStream.Write(bytesBuff, 0, bytesBuff.Length)
                    cStream.Close()
                End Using
                inText = Convert.ToBase64String(mStream.ToArray())
            End Using
        End Using
        Return inText
    End Function
    'Decrypting a string
    Public Shared Function passwordDecrypt(ByVal cryptTxt As String, ByVal key As String) As String
        cryptTxt = cryptTxt.Replace(" ", "+")
        Dim bytesBuff As Byte() = Convert.FromBase64String(cryptTxt)
        Using aes__1 As Aes = Aes.Create()
            Dim crypto As New Rfc2898DeriveBytes(key, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D, _
             &H65, &H64, &H76, &H65, &H64, &H65, _
             &H76})
            aes__1.Key = crypto.GetBytes(32)
            aes__1.IV = crypto.GetBytes(16)
            Using mStream As New MemoryStream()
                Using cStream As New CryptoStream(mStream, aes__1.CreateDecryptor(), CryptoStreamMode.Write)
                    cStream.Write(bytesBuff, 0, bytesBuff.Length)
                    cStream.Close()
                End Using
                cryptTxt = Encoding.Unicode.GetString(mStream.ToArray())
            End Using
        End Using
        Return cryptTxt
    End Function
End Class