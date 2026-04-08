
Imports System.IO
Imports Microsoft.Win32
Imports System.Environment

Public Class SettingsForm
    Dim DBReg As RegistryKey
    Dim App_Settings_Reg As RegistryKey
    ReadOnly AppdataDir = GetFolderPath(SpecialFolder.ApplicationData) & "\\NiksLab\\CRMS2"
    ReadOnly ManageINI = AppdataDir & "\\Manage.ini"
    ReadOnly PlayerINI = AppdataDir & "\\Player.ini"

    Private Sub SettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Normal
        MainForm.MenuStrip.Enabled = False
        ChannelDetails.Enabled = False
        StockDetails.Enabled = False
        VCList.Enabled = False
        Package.Enabled = False

        MainForm.Refresh()
        DBReg = Registry.CurrentUser.OpenSubKey("Software", True)
        DBReg = DBReg.CreateSubKey("NiksLab\CRMS")
        Dim DBReg_DBPath As String = DBReg.GetValue("LocalDB")
        Label_DBLocation.Text = DBReg_DBPath

        Dim VCDBReg_DBPath As String = DBReg.GetValue("VCDB")
        Label_VCPath.Text = VCDBReg_DBPath


        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")
        Dim App_Settings_LoadChDe As String = App_Settings_Reg.GetValue("ChannelDetailStartup")
        If App_Settings_LoadChDe = 1 Then
            CheckBox_Set_launchCL.Checked = True
        End If


        Dim App_Settings_Remstate As String = App_Settings_Reg.GetValue("RememState")
        If App_Settings_Remstate = 1 Then
            CheckBox_Set_RemMax.Checked = True
        End If


        Dim App_Settings_ReqLog As String = App_Settings_Reg.GetValue("ReqL")
        If App_Settings_ReqLog = 1 Then
            CheckBox_Login.Checked = True
        End If

        Dim App_Settings_MSOLogo As String = App_Settings_Reg.GetValue("MSOLogo")
        Label_OemLogoLoc.Text = App_Settings_MSOLogo

        Dim App_Settings_TsPath As String = App_Settings_Reg.GetValue("TSPath")
        Label_TsreaderPath.Text = App_Settings_TsPath

        UpdateManage("Load")
        UpdatePlayer("Load")

    End Sub

    Private Sub Button_DB_Default_Click(sender As Object, e As EventArgs) Handles Button_DB_Default.Click
        Dim result As DialogResult = MessageBox.Show("Do you want to Restore the default Setings?", "Continue?", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            DBReg.SetValue("LocalDB", "CRmsDB.crdb")
            Label_DBLocation.Text = "CRmsDB.crdb"
            ChannelDetails.Close()

        End If


    End Sub

    Private Sub Button_DB_Browse_Click(sender As Object, e As EventArgs) Handles Button_DB_Browse.Click
        Dim openFileDialog1 As OpenFileDialog = New OpenFileDialog
        openFileDialog1.Title = "Please select a DB file"
        openFileDialog1.InitialDirectory = "C:\"
        openFileDialog1.Filter = "DB Files (*.crdb)|*.crdb"

        If openFileDialog1.ShowDialog() = DialogResult.OK Then
            DBReg.SetValue("LocalDB", openFileDialog1.FileName)
            Label_DBLocation.Text = openFileDialog1.FileName
            ChannelDetails.Close()
        End If
    End Sub

    Private Sub CheckBox_Set_launchCL_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_Set_launchCL.CheckedChanged
        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")

        If CheckBox_Set_launchCL.CheckState = 1 Then
            App_Settings_Reg.SetValue("ChannelDetailStartup", "1")
        ElseIf CheckBox_Set_launchCL.CheckState = 0 Then
            App_Settings_Reg.SetValue("ChannelDetailStartup", "0")
        End If


    End Sub

    Private Sub CheckBox_Set_RemMax_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_Set_RemMax.CheckedChanged
        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")
        Dim App_Settings_LoadChDe As String = App_Settings_Reg.GetValue("RememState")

        If CheckBox_Set_RemMax.CheckState = 1 Then
            App_Settings_Reg.SetValue("RememState", "1")
        ElseIf CheckBox_Set_RemMax.CheckState = 0 Then
            App_Settings_Reg.SetValue("RememState", "0")
        End If
    End Sub

    Private Sub CheckBox_Login_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox_Login.CheckedChanged
        App_Settings_Reg = Registry.CurrentUser.OpenSubKey("Software", True)
        App_Settings_Reg = App_Settings_Reg.CreateSubKey("NiksLab\CRMS")
        Dim App_Settings_LoginReq As String = App_Settings_Reg.GetValue("ReqL")

        If CheckBox_Login.CheckState = 1 Then
            App_Settings_Reg.SetValue("ReqL", "1")
        ElseIf CheckBox_Login.CheckState = 0 Then
            App_Settings_Reg.SetValue("ReqL", "0")
        End If
    End Sub

    Private Sub Button_changePwd_Click(sender As Object, e As EventArgs) Handles Button_changePwd.Click
        ChangePass.MdiParent = MainForm
        'Me.WindowState = FormWindowState.Normal
        Me.Enabled = False
        ChangePass.Show()
    End Sub

    Private Sub SettingsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        MainForm.MenuStrip.Enabled = True
        ChannelDetails.Enabled = True
        StockDetails.Enabled = True
        VCList.Enabled = True
        Package.Enabled = True
    End Sub


    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)

    End Sub

    Private Sub Button_MSOLogo_Click(sender As Object, e As EventArgs) Handles Button_MSOLogo.Click
        Dim openFileDialog1 As OpenFileDialog = New OpenFileDialog
        openFileDialog1.Title = "Please select an Image file"
        openFileDialog1.InitialDirectory = "C:\"
        openFileDialog1.Filter = "Image Files (*.jpg,*.jpeg,*.png,*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"

        If openFileDialog1.ShowDialog() = DialogResult.OK Then
            App_Settings_Reg.SetValue("MSOLogo", openFileDialog1.FileName)
            Label_OemLogoLoc.Text = openFileDialog1.FileName
            MsgBox("Restart CRMS to apply changes")
        End If
    End Sub

    Private Sub Button_MsoLogoDef_Click(sender As Object, e As EventArgs) Handles Button_MsoLogoDef.Click
        App_Settings_Reg.SetValue("MSOLogo", "")
    End Sub

    Private Sub Button_CreateDB_Click(sender As Object, e As EventArgs) Handles Button_CreateDB.Click
        Dim DBmsg As DialogResult = MsgBox("Do you want to create DB?" & vbCrLf & "Continue with Caution", MsgBoxStyle.YesNo)
        If DBmsg = Windows.Forms.DialogResult.Yes Then
            Try
                Process.Start("Importer.exe", "32j4hkjh3h")
            Catch
                MsgBox("Cannot Open Importer.exe" & Chr(10) & "Please (Re)Install CRMS", MsgBoxStyle.Exclamation, "Error")
            End Try
        End If
    End Sub

    Private Sub Button_TSreaderbrowse_Click(sender As Object, e As EventArgs) Handles Button_TSreaderbrowse.Click
        Dim openFileDialog2 As OpenFileDialog = New OpenFileDialog
        openFileDialog2.Title = "Please select TSReader Executable"
        openFileDialog2.InitialDirectory = "C:\"
        openFileDialog2.Filter = "Executable Files (*.exe)|*.exe"

        If openFileDialog2.ShowDialog() = DialogResult.OK Then
            App_Settings_Reg.SetValue("TSPath", openFileDialog2.FileName)
            Label_TsreaderPath.Text = openFileDialog2.FileName
            MsgBox("Restart CRMS to apply changes")
        End If
    End Sub

    Private Sub Button_TSDefault_Click(sender As Object, e As EventArgs) Handles Button_TSDefault.Click
        Dim result As DialogResult = MessageBox.Show("Do you want to Restore the default Setings?", "Continue?", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            DBReg.SetValue("TSPath", "C:\Program Files (x86)\COOL.STF\TSReader>TSReader.exe")
            Label_TsreaderPath.Text = "C:\Program Files (x86)\COOL.STF\TSReader>TSReader.exe"

        End If
    End Sub

    Private Sub Button_VCDB_BROWSE_Click(sender As Object, e As EventArgs) Handles Button_VCDB_BROWSE.Click
        'Dim myStream As Stream
        Dim saveFileDialog1 As New SaveFileDialog()

        VCList.Close()


        saveFileDialog1.Filter = "VCDB file (*.vcdb)|*.vcdb"
        saveFileDialog1.FilterIndex = 2
        saveFileDialog1.RestoreDirectory = True
        saveFileDialog1.CheckPathExists = True

        If saveFileDialog1.ShowDialog() = DialogResult.OK Then
            'myStream = saveFileDialog1.OpenFile()
            'If (myStream IsNot Nothing) Then
            DBReg.SetValue("VCDB", saveFileDialog1.FileName)
            Label_VCPath.Text = saveFileDialog1.FileName
            '    myStream.Close()
            'End If
        End If

    End Sub

    Private Sub Button_VCDB_DEFAULT_Click(sender As Object, e As EventArgs) Handles Button_VCDB_DEFAULT.Click
        Dim result As DialogResult = MessageBox.Show("Do you want to Restore the default Setings?", "Continue?", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            DBReg.SetValue("VCBD", "VCBD.crdb")
            Label_VCPath.Text = "VCBD.crdb"
            VCList.Close()

        End If
    End Sub

    Private Sub Manage_DataChanged(sender As Object, e As EventArgs) Handles TextBox_ManageName1.TextChanged,
            TextBox_ManageName2.TextChanged, TextBox_ManageName3.TextChanged, TextBox_ManageName4.TextChanged, TextBox_ManageName5.TextChanged,
            TextBox_ManageName6.TextChanged, TextBox_ManagePath1.TextChanged, TextBox_ManagePath2.TextChanged, TextBox_ManagePath3.TextChanged,
            TextBox_ManagePath4.TextChanged, TextBox_ManagePath5.TextChanged, TextBox_ManagePath6.TextChanged, TextBox_ManagePara1.TextChanged,
            TextBox_ManagePara2.TextChanged, TextBox_ManagePara3.TextChanged, TextBox_ManagePara4.TextChanged, TextBox_ManagePara5.TextChanged,
            TextBox_ManagePara6.TextChanged, CheckBox_Manage1.CheckedChanged, CheckBox_Manage2.CheckedChanged, CheckBox_Manage3.CheckedChanged,
             CheckBox_Manage4.CheckedChanged, CheckBox_Manage5.CheckedChanged, CheckBox_Manage6.CheckedChanged
        UpdateManage("Save")
    End Sub
    Private Sub UpdateManage(CBM_OP)

        Dim Array_IniValue = {"ManageName1", "ManageName2", "ManageName3", "ManageName4", "ManageName5", "ManageName6"}
        Dim Array_Checkbox = {CheckBox_Manage1, CheckBox_Manage2, CheckBox_Manage3, CheckBox_Manage4, CheckBox_Manage5, CheckBox_Manage6}
        Dim Array_TextboxName = {TextBox_ManageName1, TextBox_ManageName2, TextBox_ManageName3, TextBox_ManageName4, TextBox_ManageName5, TextBox_ManageName6}
        Dim Array_TextboxPath = {TextBox_ManagePath1, TextBox_ManagePath2, TextBox_ManagePath3, TextBox_ManagePath4, TextBox_ManagePath5, TextBox_ManagePath6}
        Dim Array_TextboxPara = {TextBox_ManagePara1, TextBox_ManagePara2, TextBox_ManagePara3, TextBox_ManagePara4, TextBox_ManagePara5, TextBox_ManagePara6}

        Dim cwid, InireadTemp
        Dim IniManage As New IniFile

        If CBM_OP = "Load" Then
            Try
                IniManage.Load(ManageINI)
                For i = 0 To Array_IniValue.Length - 1
                    Try
                        cwid = IniManage.GetKeyValue(Array_IniValue(i), "Enable")
                        If cwid = "1" Then
                            Array_Checkbox(i).CheckState = CheckState.Checked
                        ElseIf cwid = "0" Then
                            Array_Checkbox(i).CheckState = CheckState.Unchecked
                        End If
                        InireadTemp = IniManage.GetKeyValue(Array_IniValue(i), "Name")
                        Array_TextboxName(i).Text = InireadTemp
                        InireadTemp = IniManage.GetKeyValue(Array_IniValue(i), "Path")
                        Array_TextboxPath(i).Text = InireadTemp
                        InireadTemp = IniManage.GetKeyValue(Array_IniValue(i), "Param")
                        Array_TextboxPara(i).Text = InireadTemp

                    Catch ee As Exception
                    End Try
                Next

            Catch ex As Exception
                'CheckBoxManage("Init")
            End Try


        ElseIf CBM_OP = "Save" Then
            For i = 0 To Array_IniValue.Length - 1
                Try
                    If Array_Checkbox(i).CheckState = CheckState.Checked Then
                        IniManage.AddSection(Array_IniValue(i)).AddKey("Enable").Value = "1"
                    ElseIf Array_Checkbox(i).CheckState = CheckState.Unchecked Then
                        IniManage.AddSection(Array_IniValue(i)).AddKey("Enable").Value = "0"
                    End If
                    IniManage.AddSection(Array_IniValue(i)).AddKey("Name").Value = Array_TextboxName(i).Text
                    IniManage.AddSection(Array_IniValue(i)).AddKey("Path").Value = Array_TextboxPath(i).Text
                    IniManage.AddSection(Array_IniValue(i)).AddKey("Param").Value = Array_TextboxPara(i).Text

                Catch ex As Exception
                End Try
            Next
            Try
                If (Not System.IO.Directory.Exists(AppdataDir)) Then
                    System.IO.Directory.CreateDirectory(AppdataDir)
                End If
                IniManage.Save(ManageINI)
            Catch ex As Exception
            End Try

        ElseIf CBM_OP = "Init" Then
            'For i = 0 To ControlsArray.Length - 1
            '    If i = 2 Then Continue For
            '    ControlsArray(i).CheckState = CheckState.Checked


        End If
    End Sub

    Private Sub Button_ManageBr1_Click(sender As Object, e As EventArgs) Handles Button_ManageBr1.Click, Button_ManageBr2.Click,
            Button_ManageBr3.Click, Button_ManageBr4.Click, Button_ManageBr5.Click, Button_ManageBr6.Click

        Dim openFileDialog1 As OpenFileDialog = New OpenFileDialog
        openFileDialog1.Title = "Please select an Executable file"
        openFileDialog1.InitialDirectory = "C:\"
        openFileDialog1.Filter = "Executable Files (*.exe,*.bat,*.cmd)|*.exe;*.bat;*.cmd"

        If openFileDialog1.ShowDialog() = DialogResult.OK Then
            If sender.Equals(Button_ManageBr1) Then
                TextBox_ManagePath1.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_ManageBr2) Then
                TextBox_ManagePath2.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_ManageBr3) Then
                TextBox_ManagePath3.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_ManageBr4) Then
                TextBox_ManagePath4.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_ManageBr5) Then
                TextBox_ManagePath5.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_ManageBr6) Then
                TextBox_ManagePath6.Text = openFileDialog1.FileName
            End If

            MsgBox("Restart CRMS to apply changes")
        End If

    End Sub

    Private Sub Player_DataChanged(sender As Object, e As EventArgs) Handles TextBox_PlayerName1.TextChanged,
            TextBox_PlayerName2.TextChanged, TextBox_PlayerName3.TextChanged, TextBox_PlayerName4.TextChanged, TextBox_PlayerName5.TextChanged,
            TextBox_PlayerName6.TextChanged, TextBox_PlayerPath1.TextChanged, TextBox_PlayerPath2.TextChanged, TextBox_PlayerPath3.TextChanged,
            TextBox_PlayerPath4.TextChanged, TextBox_PlayerPath5.TextChanged, TextBox_PlayerPath6.TextChanged, TextBox_PlayerPara1.TextChanged,
            TextBox_PlayerPara2.TextChanged, TextBox_PlayerPara3.TextChanged, TextBox_PlayerPara4.TextChanged, TextBox_PlayerPara5.TextChanged,
            TextBox_PlayerPara6.TextChanged, CheckBox_Player1.CheckedChanged, CheckBox_Player2.CheckedChanged, CheckBox_Player3.CheckedChanged,
             CheckBox_Player4.CheckedChanged, CheckBox_Player5.CheckedChanged, CheckBox_Player6.CheckedChanged
        UpdatePlayer("Save")
    End Sub

    Private Sub UpdatePlayer(CBM_OP)

        Dim Array_IniValue = {"PlayerName1", "PlayerName2", "PlayerName3", "PlayerName4", "PlayerName5", "PlayerName6"}
        Dim Array_Checkbox = {CheckBox_Player1, CheckBox_Player2, CheckBox_Player3, CheckBox_Player4, CheckBox_Player5, CheckBox_Player6}
        Dim Array_TextboxName = {TextBox_PlayerName1, TextBox_PlayerName2, TextBox_PlayerName3, TextBox_PlayerName4, TextBox_PlayerName5, TextBox_PlayerName6}
        Dim Array_TextboxPath = {TextBox_PlayerPath1, TextBox_PlayerPath2, TextBox_PlayerPath3, TextBox_PlayerPath4, TextBox_PlayerPath5, TextBox_PlayerPath6}
        Dim Array_TextboxPara = {TextBox_PlayerPara1, TextBox_PlayerPara2, TextBox_PlayerPara3, TextBox_PlayerPara4, TextBox_PlayerPara5, TextBox_PlayerPara6}

        Dim cwid, InireadTemp
        Dim IniPlayer As New IniFile

        If CBM_OP = "Load" Then
            Try
                IniPlayer.Load(PlayerINI)
                For i = 0 To Array_IniValue.Length - 1
                    Try
                        cwid = IniPlayer.GetKeyValue(Array_IniValue(i), "Enable")
                        If cwid = "1" Then
                            Array_Checkbox(i).CheckState = CheckState.Checked
                        ElseIf cwid = "0" Then
                            Array_Checkbox(i).CheckState = CheckState.Unchecked
                        End If
                        InireadTemp = IniPlayer.GetKeyValue(Array_IniValue(i), "Name")
                        Array_TextboxName(i).Text = InireadTemp
                        InireadTemp = IniPlayer.GetKeyValue(Array_IniValue(i), "Path")
                        Array_TextboxPath(i).Text = InireadTemp
                        InireadTemp = IniPlayer.GetKeyValue(Array_IniValue(i), "Param")
                        Array_TextboxPara(i).Text = InireadTemp

                    Catch ee As Exception
                    End Try
                Next

            Catch ex As Exception
                'CheckBoxManage("Init")
            End Try


        ElseIf CBM_OP = "Save" Then
            For i = 0 To Array_IniValue.Length - 1
                Try
                    If Array_Checkbox(i).CheckState = CheckState.Checked Then
                        IniPlayer.AddSection(Array_IniValue(i)).AddKey("Enable").Value = "1"
                    ElseIf Array_Checkbox(i).CheckState = CheckState.Unchecked Then
                        IniPlayer.AddSection(Array_IniValue(i)).AddKey("Enable").Value = "0"
                    End If
                    IniPlayer.AddSection(Array_IniValue(i)).AddKey("Name").Value = Array_TextboxName(i).Text
                    IniPlayer.AddSection(Array_IniValue(i)).AddKey("Path").Value = Array_TextboxPath(i).Text
                    IniPlayer.AddSection(Array_IniValue(i)).AddKey("Param").Value = Array_TextboxPara(i).Text

                Catch ex As Exception
                End Try
            Next
            Try
                If (Not System.IO.Directory.Exists(AppdataDir)) Then
                    System.IO.Directory.CreateDirectory(AppdataDir)
                End If
                IniPlayer.Save(PlayerINI)
            Catch ex As Exception
            End Try

        ElseIf CBM_OP = "Init" Then
            'For i = 0 To ControlsArray.Length - 1
            '    If i = 2 Then Continue For
            '    ControlsArray(i).CheckState = CheckState.Checked


        End If
    End Sub
    Private Sub Button_PlayerBr1_Click(sender As Object, e As EventArgs) Handles Button_PlayerBr1.Click, Button_PlayerBr2.Click,
        Button_PlayerBr3.Click, Button_PlayerBr4.Click, Button_PlayerBr5.Click, Button_PlayerBr6.Click

        Dim openFileDialog1 As OpenFileDialog = New OpenFileDialog
        openFileDialog1.Title = "Please select an Executable file"
        openFileDialog1.InitialDirectory = "C:\"
        openFileDialog1.Filter = "Executable Files (*.exe,*.bat,*.cmd)|*.exe;*.bat;*.cmd"

        If openFileDialog1.ShowDialog() = DialogResult.OK Then
            If sender.Equals(Button_PlayerBr1) Then
                TextBox_PlayerPath1.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_PlayerBr2) Then
                TextBox_PlayerPath2.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_PlayerBr3) Then
                TextBox_PlayerPath3.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_PlayerBr4) Then
                TextBox_PlayerPath4.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_PlayerBr5) Then
                TextBox_PlayerPath5.Text = openFileDialog1.FileName
            ElseIf sender.Equals(Button_PlayerBr6) Then
                TextBox_PlayerPath6.Text = openFileDialog1.FileName
            End If

            MsgBox("Restart CRMS to apply changes")
        End If

    End Sub
End Class