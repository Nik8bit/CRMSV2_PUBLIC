Imports System.IO
Imports Un4seen.BassMOD.BassMOD

Public Class AboutWin
    Public GlobalVersion = MainForm.AppGlobalVersion
    Public myGraphics As Graphics
    Public myPen
    Public Bmp As New Drawing.Bitmap(1000, 300)
    Dim GFX As Graphics = Graphics.FromImage(Bmp)
    Dim Bar As Bitmap = My.Resources.Bar
    Public ScrollText As String
    Public ScrollTextX = 920
    Public ScrollTextY = 140
    Dim ScrollBar As New Rectangle(0, 127, 450, 30)
    Public Randomgen As New Random
    Public Structure tStar
        Dim x As Single
        Dim y As Single
        Dim z As Single
    End Structure

    Public ScreenW As Long
    Public ScreenH As Long
    Public OffsetX As Long = 1
    Public OffsetY As Long = 1

    Public MinSpeed As Single
    Public MaxSpeed As Single
    Public StarCount As Long
    Public Star() As tStar



    Dim randomXmNum As New Random
    Dim XmFileData As Byte() = Nothing
    Dim iTotalXm As Integer
    Dim xmFileNum As New Int16

    Private Property dragging As Boolean
    Private Property beginX As Integer
    Private Property beginY As Integer
    Dim brushy As Brush

    Private Sub About_frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Try
            Dim Inicializacion As Boolean = BASSMOD_Init(-1, 44100, 0)

            If Inicializacion = False Then
                MsgBox("Error; Failed to Start BassMod")
                End
            End If
        Catch ex As Exception

        End Try


        Dim DirXMfile As String = "datam.musd"

        iTotalXm = 11
        xmFileNum = randomXmNum.Next(1, iTotalXm + 1)
        If xmFileNum = (iTotalXm + 1) Then xmFileNum -= 1
        XmFileData = My.Resources.re.xm1

        Select Case xmFileNum
            Case 1
                XmFileData = My.Resources.re.xm1
            Case 2
                XmFileData = My.Resources.re.xm2
            Case 3
                XmFileData = My.Resources.re.xm3
            Case 4
                XmFileData = My.Resources.re.xm4
            Case 5
                XmFileData = My.Resources.re.xm5
            Case 6
                XmFileData = My.Resources.re.xm6
            Case 7
                XmFileData = My.Resources.re.xm7
            Case 8
                XmFileData = My.Resources.re.xm8
            Case 9
                XmFileData = My.Resources.re.xm9
            Case 10
                XmFileData = My.Resources.re.xm10
            Case 11
                XmFileData = My.Resources.re.xm11
            Case Else
                XmFileData = My.Resources.re.xm1


        End Select
        Try
            BASSMOD_MusicLoad(XmFileData, 0, CUInt(XmFileData.Length), BASSMOD_CONSTANTS.BASS_MUSIC_LOOP Or BASSMOD_CONSTANTS.BASS_MUSIC_RAMPS Or BASSMOD_CONSTANTS.BASS_MUSIC_SURROUND Or BASSMOD_CONSTANTS.BASS_MUSIC_CALCLEN)
            BASSMOD_MusicPlay()
        Catch ez As Exception

        End Try









        GFX.FillRectangle(Brushes.Black, 0, 0, PictureBox1.Width, PictureBox1.Height)
        'GFX.DrawString("Scroll Text", SystemFonts.DefaultFont, Brushes.White, 60, 60)
        GFX.DrawImage(Bmp, 0, 0, Bmp.Width, Bmp.Height)



        PictureBox1.Image = Bmp

        MinSpeed = 0.9
        MaxSpeed = 5
        ScreenW = PictureBox1.ClientRectangle.Width
        ScreenH = PictureBox1.ClientRectangle.Height
        OffsetX = 0
        OffsetY = 0
        SinXOffset = 50
        SinYOffset = 70
        SetupStars(400, ScreenW, ScreenH)



        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None

    End Sub



    Private Sub About_frm_MouseDown(sender As Object, e As MouseEventArgs) Handles MyBase.MouseDown, PictureBox1.MouseDown
        dragging = True
        beginX = e.X
        beginY = e.Y
    End Sub

    Private Sub About_frm_MouseUp(sender As Object, e As MouseEventArgs) Handles MyBase.MouseUp, PictureBox1.MouseUp
        dragging = False
        If e.Button = MouseButtons.Right Then
            Me.Close()
        End If
    End Sub

    Private Sub About_frm_MouseMove(sender As Object, e As MouseEventArgs) Handles MyBase.MouseMove, PictureBox1.MouseMove
        If dragging = True Then
            Me.Location = New Point(Me.Location.X + e.X - beginX, Me.Location.Y + e.Y - beginY)
            Me.Refresh()
        End If
    End Sub


    Private Sub About_frm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Scroller_Timer1.Tick

        GFX.FillRectangle(Brushes.Black, 0, 0, PictureBox1.Width, PictureBox1.Height)
        GFX.DrawImage(Bmp, 1, 1, Bmp.Width, Bmp.Height)

        SinScroller()
        DrawStars()
        MoveStars()

        GFX.DrawImage(Bar, ScrollBar)
        TextScroller()
        PictureBox1.Image = Bmp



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

    Private Sub About_frm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dispose()
        Try
            BASSMOD_MusicStop()
            BASSMOD_Free()
        Catch ez As Exception

        End Try
    End Sub


    Public Sub SetupStars(iCount As Long, iWidth As Int32, iHeight As Int32)
        Dim A As Long
        StarCount = iCount
        ReDim Star(StarCount)
        For A = 0 To StarCount - 1
            With Star(A)
                .x = Randomgen.Next(1, iWidth - 1)
                .y = Randomgen.Next(1, iHeight - 1)
                .z = Randomgen.Next(MinSpeed, MaxSpeed)
            End With
        Next
    End Sub

    Public Sub DrawStars()
        Dim A As Long
        Dim TempX As New Long
        Dim TempY As New Long

        For A = 0 To StarCount
            With Star(A)
                TempX = .x + OffsetX
                TempY = .y + OffsetY
                Bmp.SetPixel(TempX, TempY, Drawing.Color.White)
                If .z > ((MinSpeed + MaxSpeed) / 2) Then
                    Bmp.SetPixel(TempX + 1, TempY, Drawing.Color.White)
                    Bmp.SetPixel(TempX, TempY + 1, Drawing.Color.White)
                End If
            End With
        Next
    End Sub

    Public Sub MoveStars()
        Dim A As Long
        For A = 0 To StarCount
            With Star(A)
                .x = .x - .z * 0.5
                If .x <= 0 Then
                    .x = ScreenW
                    .z = Randomgen.Next(MinSpeed, MaxSpeed) 'New SpeeD
                End If
            End With
        Next
    End Sub

    Dim SinDeg = 0, SinInterval = 0
    Dim Sinval, Sinval2, Sinval3, Sinval4, Sinval5, Sinval6, SinXOffset, SinYOffset
    Dim chCol1 = 128, chCol2 = 128, chCol3 = 128, chTrans = 200, StTrans = 0, chRevFlag = 0
    Dim state = 5
    Dim a = 180
    Dim r = 50
    Dim g = 200
    Dim b = 255
    Public Sub SinScroller()
        Sinval = Math.Sin(SinDeg)
        Sinval2 = Math.Sin(SinDeg + 20)
        Sinval3 = Math.Sin(SinDeg + 40)
        Sinval4 = Math.Sin(SinDeg + 60) '
        Sinval5 = Math.Sin(SinDeg + 80)
        Sinval6 = Math.Sin(SinDeg + 100)

        SinDeg += 0.5
        chCol1 += 5




        If state = 0 Then
            g += 1
            If g = 255 Then
                state = 1
            End If
        End If
        If state = 1 Then
            r -= 1
            If r = 0 Then
                state = 2
            End If
        End If
        If state = 2 Then
            b += 1
            If b = 255 Then
                state = 3
            End If
        End If
        If state = 3 Then
            g -= 1
            If g = 0 Then
                state = 4
            End If
        End If
        If state = 4 Then
            r += 1
            If r = 255 Then
                state = 5
            End If
        End If
        If state = 5 Then
            b -= 1
            If b = 0 Then
                state = 0
            End If
        End If


        If SinDeg > 359 Then
            SinDeg = 0
        End If




        brushy = New Drawing.SolidBrush(Color.FromArgb(a, r, g, b))
        'brushy = New Drawing.SolidBrush(Color.FromArgb(chTrans, chCol1, chCol2, chCol3))  
        'brushy = New Drawing.SolidBrush(Color.FromArgb(a, r, g, b))

        Dim TextFont = New Font("Comic Sans MS", 10, FontStyle.Bold, GraphicsUnit.Point)
        GFX.DrawString("C", TextFont, brushy, SinXOffset + 9, SinYOffset + Sinval * 7.5)
        GFX.DrawString("R", TextFont, brushy, SinXOffset + 18, SinYOffset + Sinval2 * 7.5)
        GFX.DrawString("M", TextFont, brushy, SinXOffset + 27, SinYOffset + Sinval3 * 7.5)
        GFX.DrawString("S", TextFont, brushy, SinXOffset + 36, SinYOffset + Sinval4 * 7.5)
        GFX.DrawString("V", TextFont, brushy, SinXOffset + 50, SinYOffset + Sinval5 * 7.5)
        GFX.DrawString("2", TextFont, brushy, SinXOffset + 59, SinYOffset + Sinval6 * 7.5)
        'GFX.DrawString(chTrans, TextFont, Brushes.White, SinXOffset + 59, SinYOffset + Sinval6 * 8.5)

        SinXOffset += 0.9
        If SinXOffset > 420 Then
            SinXOffset = -60
        End If



        'GFX.DrawString(SinXOffset, TextFont, brushy, 300, 100)



    End Sub
    Public Sub TextScroller()
        Dim TextFont = New Font(SystemFonts.DefaultFont, FontStyle.Bold)
        Dim brushy, brushy2, brushWhite As Brush

        TextFont = New Font("Comic Sans MS", 10, FontStyle.Bold, GraphicsUnit.Point)


        ScrollText = "[CRMS - Control Room Management System]     " & _
             "[Version " & GlobalVersion & "]     [Developed by Nikhil // ZEDNA TECH]" & _
             "     [nikhil8bit@gmail.com]     [Press Esc to exit]"

        Dim StringFormat As StringFormat
        StringFormat = New StringFormat()
        StringFormat.Alignment = StringAlignment.Center
        StringFormat.LineAlignment = StringAlignment.Center
        brushy = New Drawing.SolidBrush(Color.FromArgb(StTrans, 255, 255, 255))
        brushy2 = New Drawing.SolidBrush(Color.FromArgb(StTrans, 128, 128, 128))

        Dim XmTextFont As Font = New Font("Times New Roman", 8, FontStyle.Regular, GraphicsUnit.Point)
        Dim XmStatus As String = "Xm " & xmFileNum & " of " & iTotalXm & ""
        brushWhite = New Drawing.SolidBrush(Color.FromArgb(255, 255, 255, 255))

        GFX.DrawString(XmStatus, XmTextFont, brushWhite, 40, 10, StringFormat)


        GFX.DrawString(ScrollText, TextFont, brushy2, ScrollTextX + 1, ScrollTextY + 1, StringFormat)
        GFX.DrawString(ScrollText, TextFont, brushy, ScrollTextX, ScrollTextY, StringFormat)

        ScrollTextX -= 1.8
        'ScrollTextX -= 8
        If ScrollTextX < -510 Then
            ScrollTextX = 920
            StTrans = 10
        End If

        If ScrollTextX > 300 And StTrans < 255 Then
            StTrans += 1
        End If

        If ScrollTextX < -280 And StTrans > 1 Then
            StTrans -= 1
        End If


    End Sub


End Class