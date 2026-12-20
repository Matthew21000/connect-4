Imports System.Diagnostics.Metrics
Imports System.Net.Security
Imports System.Reflection.Metadata.Ecma335
Imports System.Threading

Public Class player_vs_ai
    Dim grid(13, 14) As Integer
    Dim y1 As Integer = 620
    Dim y2 As Integer = 620
    Dim y3 As Integer = 620
    Dim y4 As Integer = 620
    Dim y5 As Integer = 620
    Dim y6 As Integer = 620
    Dim y7 As Integer = 620
    Dim go As String = "y"
    Dim aix As Integer = 0
    Dim ended As Boolean = False

    Private Sub player_vs_ai_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        go = "y"

        If go = "y" Then
            Picture1.BackColor = Color.Yellow
            PictureBox18.BackColor = Color.Yellow
            TextBox1.BackColor = Color.Yellow
            TextBox1.Text = "player's turn"
        Else
            Picture1.BackColor = Color.Red
            PictureBox18.BackColor = Color.Red
            TextBox1.BackColor = Color.Red
            TextBox1.Text = "ai's turn"
        End If

        For x = 0 To 14
            For y = 0 To 3
                grid(y, x) = 3
            Next y
        Next x

        For x = 0 To 14
            For y = 10 To 13
                grid(y, x) = 3
            Next y
        Next x

        For x = 0 To 3
            For y = 0 To 13
                grid(y, x) = 3
            Next y
        Next x

        For x = 11 To 14
            For y = 0 To 13
                grid(y, x) = 3
            Next y
        Next x
    End Sub

    Sub Form1_MouseClick(sender As Object, e As MouseEventArgs) Handles Me.MouseClick

        If go = "y" Then
            Dim x As Integer = e.X  'allows user to select a column to place in
            If x >= 200 And x < 330 Then
                column1()
            ElseIf x >= 330 And x < 450 Then
                column2()
            ElseIf x >= 450 And x < 570 Then
                column3()
            ElseIf x >= 570 And x < 690 Then
                column4()
            ElseIf x >= 690 And x < 810 Then
                column5()
            ElseIf x >= 810 And x < 930 Then
                column6()
            ElseIf x >= 930 And x <= 1060 Then
                column7()
            Else
                Exit Sub
            End If
        End If

        EndGame()



        If go = "y" Then
            Picture1.BackColor = Color.Yellow
            PictureBox18.BackColor = Color.Yellow
            TextBox1.BackColor = Color.Yellow
            TextBox1.Text = "player's turn"
        Else
            Picture1.BackColor = Color.Red
            PictureBox18.BackColor = Color.Red
            TextBox1.BackColor = Color.Red
            TextBox1.Text = "ai's turn"
        End If

        wait(1000)


        aiturn()


        If go = "r" And ended = False Then
            If aix = 1 Then
                column1()
            ElseIf aix = 2 Then
                column2()
            ElseIf aix = 3 Then
                column3()
            ElseIf aix = 4 Then
                column4()
            ElseIf aix = 5 Then
                column5()
            ElseIf aix = 6 Then
                column6()
            ElseIf aix = 7 Then
                column7()
            End If
        End If

        If go = "y" Then
            Picture1.BackColor = Color.Yellow
            PictureBox18.BackColor = Color.Yellow
            TextBox1.BackColor = Color.Yellow
            TextBox1.Text = "player's turn"
        Else
            Picture1.BackColor = Color.Red
            PictureBox18.BackColor = Color.Red
            TextBox1.BackColor = Color.Red
            TextBox1.Text = "ai's turn"
        End If

        EndGame()

    End Sub
    Sub aiturn()
        aix = 0
        For x = 4 To 10
            For y = 4 To 9
                If Not (aix = 0) Then Exit Sub
                If grid(y, x) = 2 Then
                    If grid(y - 1, x + 1) = 2 And grid(y - 2, x + 2) = 2 And grid(y - 3, x + 3) = 0 And Not (grid(y - 2, x + 3) = 0) Then
                        aix = x + 3 - 3
                    ElseIf grid(y - 1, x + 1) = 2 And grid(y - 2, x + 2) = 0 And grid(y - 3, x + 3) = 2 And Not (grid(y - 1, x + 2) = 0) Then
                        aix = x + 2 - 3
                    ElseIf grid(y - 1, x + 1) = 0 And grid(y - 2, x + 2) = 2 And grid(y - 3, x + 3) = 2 And Not (grid(y, x + 1) = 0) Then
                        aix = x + 1 - 3
                    ElseIf grid(y - 1, x - 1) = 2 And grid(y - 2, x - 2) = 2 And grid(y - 3, x - 3) = 0 And Not (grid(y - 2, x - 3) = 0) Then
                        aix = x - 3 - 3
                    ElseIf grid(y - 1, x - 1) = 2 And grid(y - 2, x - 2) = 0 And grid(y - 3, x - 3) = 2 And Not (grid(y - 1, x - 2) = 0) Then
                        aix = x - 2 - 3
                    ElseIf grid(y - 1, x - 1) = 0 And grid(y - 2, x - 2) = 2 And grid(y - 3, x - 3) = 2 And Not (grid(y, x - 1) = 0) Then
                        aix = x - 1 - 3
                    ElseIf grid(y + 1, x + 1) = 2 And grid(y + 2, x + 2) = 2 And grid(y + 3, x + 3) = 0 And Not (grid(y + 4, x + 3) = 0) Then
                        aix = x + 3 - 3
                    ElseIf grid(y + 1, x + 1) = 2 And grid(y + 2, x + 2) = 0 And grid(y + 3, x + 3) = 2 And Not (grid(y + 3, x + 2) = 0) Then
                        aix = x + 2 - 3
                    ElseIf grid(y + 1, x + 1) = 0 And grid(y + 2, x + 2) = 2 And grid(y + 3, x + 3) = 2 And Not (grid(y + 2, x + 1) = 0) Then
                        aix = x + 1 - 3
                    ElseIf grid(y + 1, x - 1) = 2 And grid(y + 2, x - 2) = 2 And grid(y + 3, x - 3) = 0 And Not (grid(y + 4, x - 3) = 0) Then
                        aix = x - 3 - 3
                    ElseIf grid(y + 1, x - 1) = 2 And grid(y + 2, x - 2) = 0 And grid(y + 3, x - 3) = 2 And Not (grid(y + 3, x - 2) = 0) Then
                        aix = x - 2 - 3
                    ElseIf grid(y + 1, x - 1) = 0 And grid(y + 2, x - 2) = 2 And grid(y + 3, x - 3) = 2 And Not (grid(y + 2, x - 1) = 0) Then
                        aix = x - 1 - 3
                    ElseIf grid(y, x + 1) = 2 And grid(y, x + 2) = 2 And grid(y, x + 3) = 0 And Not (grid(y + 1, x + 3) = 0) Then
                        aix = x + 3 - 3
                    ElseIf grid(y, x + 1) = 2 And grid(y, x + 2) = 0 And grid(y, x + 3) = 2 And Not (grid(y + 1, x + 2) = 0) Then
                        aix = x + 2 - 3
                    ElseIf grid(y, x + 1) = 0 And grid(y, x + 2) = 2 And grid(y, x + 3) = 2 And Not (grid(y + 1, x + 1) = 0) Then
                        aix = x + 1 - 3
                    ElseIf grid(y, x - 1) = 2 And grid(y, x - 2) = 2 And grid(y, x - 3) = 0 And Not (grid(y + 1, x - 3) = 0) Then
                        aix = x - 3 - 3
                    ElseIf grid(y, x - 1) = 2 And grid(y, x - 2) = 0 And grid(y, x - 3) = 2 And Not (grid(y + 1, x - 2) = 0) Then
                        aix = x - 2 - 3
                    ElseIf grid(y, x - 1) = 0 And grid(y, x - 2) = 2 And grid(y, x - 3) = 2 And Not (grid(y + 1, x - 1) = 0) Then
                        aix = x - 1 - 3
                    ElseIf grid(y - 1, x) = 2 And grid(y - 2, x) = 2 And grid(y - 3, x) = 0 Then
                        aix = x - 3
                    End If
                End If
            Next y
        Next x

        If aix = 0 Then
            For x = 4 To 10
                For y = 4 To 9
                    If Not (aix = 0) Then Exit Sub
                    If grid(y, x) = 1 Then
                        If grid(y - 1, x + 1) = 1 And grid(y - 2, x + 2) = 1 And grid(y - 3, x + 3) = 0 And Not (grid(y - 2, x + 3) = 0) Then
                            aix = x + 3 - 3
                        ElseIf grid(y - 1, x + 1) = 1 And grid(y - 2, x + 2) = 0 And grid(y - 3, x + 3) = 1 And Not (grid(y - 1, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y - 1, x + 1) = 0 And grid(y - 2, x + 2) = 1 And grid(y - 3, x + 3) = 1 And Not (grid(y, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y - 1, x - 1) = 1 And grid(y - 2, x - 2) = 1 And grid(y - 3, x - 3) = 0 And Not (grid(y - 2, x - 3) = 0) Then
                            aix = x - 3 - 3
                        ElseIf grid(y - 1, x - 1) = 1 And grid(y - 2, x - 2) = 0 And grid(y - 3, x - 3) = 1 And Not (grid(y - 1, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y - 1, x - 1) = 0 And grid(y - 2, x - 2) = 1 And grid(y - 3, x - 3) = 1 And Not (grid(y, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x + 1) = 1 And grid(y + 2, x + 2) = 1 And grid(y + 3, x + 3) = 0 And Not (grid(y + 4, x + 3) = 0) Then
                            aix = x + 3 - 3
                        ElseIf grid(y + 1, x + 1) = 1 And grid(y + 2, x + 2) = 0 And grid(y + 3, x + 3) = 1 And Not (grid(y + 3, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y + 1, x + 1) = 0 And grid(y + 2, x + 2) = 1 And grid(y + 3, x + 3) = 1 And Not (grid(y + 2, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y + 1, x - 1) = 1 And grid(y + 2, x - 2) = 1 And grid(y + 3, x - 3) = 0 And Not (grid(y + 4, x - 3) = 0) Then
                            aix = x - 3 - 3
                        ElseIf grid(y + 1, x - 1) = 1 And grid(y + 2, x - 2) = 0 And grid(y + 3, x - 3) = 1 And Not (grid(y + 3, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y + 1, x - 1) = 0 And grid(y + 2, x - 2) = 1 And grid(y + 3, x - 3) = 1 And Not (grid(y + 2, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y, x + 1) = 1 And grid(y, x + 2) = 1 And grid(y, x + 3) = 0 And Not (grid(y + 1, x + 3) = 0) Then
                            aix = x + 3 - 3
                        ElseIf grid(y, x + 1) = 1 And grid(y, x + 2) = 0 And grid(y, x + 3) = 1 And Not (grid(y + 1, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y, x + 1) = 0 And grid(y, x + 2) = 1 And grid(y, x + 3) = 1 And Not (grid(y + 1, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x - 1) = 1 And grid(y, x - 2) = 1 And grid(y, x - 3) = 0 And Not (grid(y + 1, x - 3) = 0) Then
                            aix = x - 3 - 3
                        ElseIf grid(y, x - 1) = 1 And grid(y, x - 2) = 0 And grid(y, x - 3) = 1 And Not (grid(y + 1, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y, x - 1) = 0 And grid(y, x - 2) = 1 And grid(y, x - 3) = 1 And Not (grid(y + 1, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y - 1, x) = 1 And grid(y - 2, x) = 1 And grid(y - 3, x) = 0 Then
                            aix = x - 3
                        End If
                    End If
                Next y
            Next x
        End If

        If aix = 0 Then
            For x = 4 To 10
                For y = 4 To 9
                    If Not (aix = 0) Then Exit Sub
                    If grid(y, x) = 2 Then
                        If grid(y + 1, x - 1) = 0 And Not (grid(y + 2, x - 1) = 0) And grid(y - 1, x + 1) = 2 And grid(y - 2, x + 2) = 0 And Not (grid(y - 1, x + 2) = 0) And grid(y - 3, x + 3) = 0 And Not (grid(y - 2, x + 3) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y + 1, x + 1) = 0 And Not (grid(y + 2, x + 1) = 0) And grid(y - 1, x - 1) = 2 And grid(y - 2, x - 2) = 0 And Not (grid(y - 1, x - 2) = 0) And grid(y - 3, x - 3) = 0 And Not (grid(y - 2, x - 3) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y - 1, x + 1) = 0 And Not (grid(y, x + 1) = 0) And grid(y + 1, x - 1) = 2 And grid(y + 2, x - 2) = 0 And Not (grid(y + 3, x - 2) = 0) And grid(y + 3, x - 3) = 0 And Not (grid(y + 4, x - 3) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y - 1, x - 1) = 0 And Not (grid(y, x - 1) = 0) And grid(y + 1, x + 1) = 2 And grid(y + 2, x + 2) = 0 And Not (grid(y + 3, x + 2) = 0) And grid(y + 3, x + 3) = 0 And Not (grid(y + 4, x + 3) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y, x - 1) = 0 And Not (grid(y + 1, x - 1) = 0) And grid(y, x + 1) = 2 And grid(y, x + 2) = 0 And Not (grid(y + 1, x + 2) = 0) And grid(y, x + 3) = 0 And Not (grid(y + 1, x + 3) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y, x + 1) = 0 And Not (grid(y + 1, x + 1) = 0) And grid(y, x - 1) = 2 And grid(y, x - 2) = 0 And Not (grid(y + 1, x - 2) = 0) And grid(y, x - 3) = 0 And Not (grid(y + 1, x - 3) = 0) Then
                            aix = x - 2 - 3

                        ElseIf grid(y - 1, x + 1) = 2 And grid(y - 2, x + 2) = 0 And Not (grid(y - 1, x + 2) = 0) And grid(y - 3, x + 3) = 0 And Not (grid(y - 2, x + 3) = 0) And Not (grid(y + 1, x - 1) = 0) Then
                            aix = x + 3 - 3
                        ElseIf grid(y - 1, x - 1) = 2 And grid(y - 2, x - 2) = 0 And Not (grid(y - 1, x - 2) = 0) And grid(y - 3, x - 3) = 0 And Not (grid(y - 2, x - 3) = 0) And Not (grid(y + 1, x + 1) = 0) Then
                            aix = x - 3 - 3
                        ElseIf grid(y + 1, x - 1) = 2 And grid(y + 2, x - 2) = 0 And Not (grid(y + 3, x - 2) = 0) And grid(y + 3, x - 3) = 0 And Not (grid(y + 4, x - 3) = 0) And Not (grid(y - 1, x + 1) = 0) Then
                            aix = x - 3 - 3
                        ElseIf grid(y + 1, x + 1) = 2 And grid(y + 2, x + 2) = 0 And Not (grid(y + 3, x + 2) = 0) And grid(y + 3, x + 3) = 0 And Not (grid(y + 4, x + 3) = 0) And Not (grid(y - 1, x - 1) = 0) Then
                            aix = x + 3 - 3
                        ElseIf grid(y, x + 1) = 2 And grid(y, x + 2) = 0 And Not (grid(y + 1, x + 2) = 0) And grid(y, x + 3) = 0 And Not (grid(y + 1, x + 3) = 0) And Not (grid(y, x - 1) = 0) Then
                            aix = x + 3 - 3
                        ElseIf grid(y, x - 1) = 2 And grid(y, x - 2) = 0 And Not (grid(y + 1, x - 2) = 0) And grid(y, x - 3) = 0 And Not (grid(y + 1, x - 3) = 0) And Not (grid(y, x + 1) = 0) Then
                            aix = x - 3 - 3

                        ElseIf grid(y - 1, x + 1) = 2 And grid(y - 2, x + 2) = 0 And Not (grid(y - 1, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y - 1, x - 1) = 2 And grid(y - 2, x - 2) = 0 And Not (grid(y - 1, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y + 1, x - 1) = 2 And grid(y + 2, x - 2) = 0 And Not (grid(y + 3, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y + 1, x + 1) = 2 And grid(y + 2, x + 2) = 0 And Not (grid(y + 3, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y, x + 1) = 2 And grid(y, x + 2) = 0 And Not (grid(y + 1, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y, x - 1) = 2 And grid(y, x - 2) = 0 And Not (grid(y + 1, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y - 1, x) = 2 And grid(y - 2, x) = 0 Then
                            aix = x - 3

                        ElseIf grid(y - 1, x + 1) = 0 And grid(y - 2, x + 2) = 2 And Not (grid(y, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y - 1, x - 1) = 0 And grid(y - 2, x - 2) = 2 And Not (grid(y, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x - 1) = 0 And grid(y + 2, x - 2) = 2 And Not (grid(y + 2, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x + 1) = 0 And grid(y + 2, x + 2) = 2 And Not (grid(y + 2, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x + 1) = 0 And grid(y, x + 2) = 2 And Not (grid(y + 1, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x - 1) = 0 And grid(y, x - 2) = 2 And Not (grid(y + 1, x - 1) = 0) Then
                            aix = x - 1 - 3
                        End If
                    End If
                Next y
            Next x
        End If

        If aix = 0 Then
            For x = 4 To 10
                For y = 4 To 9
                    If Not (aix = 0) Then Exit Sub
                    If grid(y, x) = 1 Then

                        If grid(y - 1, x + 1) = 1 And grid(y - 2, x + 2) = 0 And Not (grid(y - 1, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y - 1, x - 1) = 1 And grid(y - 2, x - 2) = 0 And Not (grid(y - 1, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y + 1, x - 1) = 1 And grid(y + 2, x - 2) = 0 And Not (grid(y + 3, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y + 1, x + 1) = 1 And grid(y + 2, x + 2) = 0 And Not (grid(y + 3, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y, x + 1) = 1 And grid(y, x + 2) = 0 And Not (grid(y + 1, x + 2) = 0) Then
                            aix = x + 2 - 3
                        ElseIf grid(y, x - 1) = 1 And grid(y, x - 2) = 0 And Not (grid(y + 1, x - 2) = 0) Then
                            aix = x - 2 - 3
                        ElseIf grid(y - 1, x) = 1 And grid(y - 2, x) = 0 Then
                            aix = x - 3

                        ElseIf grid(y - 1, x + 1) = 0 And grid(y - 2, x + 2) = 1 And Not (grid(y, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y - 1, x - 1) = 0 And grid(y - 2, x - 2) = 1 And Not (grid(y, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x - 1) = 0 And grid(y + 2, x - 2) = 1 And Not (grid(y + 2, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x + 1) = 0 And grid(y + 2, x + 2) = 1 And Not (grid(y + 2, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x + 1) = 0 And grid(y, x + 2) = 1 And Not (grid(y + 1, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x - 1) = 0 And grid(y, x - 2) = 1 And Not (grid(y + 1, x - 1) = 0) Then
                            aix = x - 1 - 3
                        End If
                    End If
                Next y
            Next x
        End If

        If aix = 0 Then
            For x = 4 To 10
                For y = 4 To 9
                    If Not (aix = 0) Then Exit Sub
                    If grid(y, x) = 2 Then
                        If grid(y - 1, x + 1) = 0 And Not (grid(y, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y - 1, x - 1) = 0 And Not (grid(y, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x - 1) = 0 And Not (grid(y + 2, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x + 1) = 0 And Not (grid(y + 2, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x + 1) = 0 And Not (grid(y + 1, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x - 1) = 0 And Not (grid(y + 1, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y - 1, x) = 0 Then
                            aix = x - 3
                        End If
                    End If
                Next y
            Next x
        End If

        If aix = 0 Then
            For x = 4 To 10
                For y = 4 To 9
                    If Not (aix = 0) Then Exit Sub
                    If grid(y, x) = 1 Then
                        If grid(y - 1, x + 1) = 0 And Not (grid(y, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y - 1, x - 1) = 0 And Not (grid(y, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x - 1) = 0 And Not (grid(y + 2, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y + 1, x + 1) = 0 And Not (grid(y + 2, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x + 1) = 0 And Not (grid(y + 1, x + 1) = 0) Then
                            aix = x + 1 - 3
                        ElseIf grid(y, x - 1) = 0 And Not (grid(y + 1, x - 1) = 0) Then
                            aix = x - 1 - 3
                        ElseIf grid(y - 1, x) = 0 Then
                            aix = x - 3
                        End If
                    End If
                Next y
            Next x
        End If

    End Sub

    Sub EndGame()
        ended = False
        Dim y As Integer = 0
        Dim x As Integer = 0
        Dim ycount As Integer = 0
        Dim rcount As Integer = 0

        For i = 4 To 9 'checks for 4 in a row in rows
            ycount = 0
            rcount = 0
            For z = 4 To 10
                If grid(i, z) = 1 Then
                    ycount += 1
                    rcount = 0
                ElseIf grid(i, z) = 2 Then
                    rcount += 1
                    ycount = 0
                Else
                    ycount = 0
                    rcount = 0
                End If
                If ycount = 4 Then
                    ended = True
                    wait(1000)
                    Form3.Show()
                ElseIf rcount = 4 Then
                    ended = True
                    wait(1000)
                    Form4.Show()
                End If
            Next z
        Next i

        For i = 4 To 9 ' checks for 4 in a row in columns
            ycount = 0
            rcount = 0
            For z = 4 To 9
                If grid(z, i) = 1 Then
                    ycount += 1
                    rcount = 0
                ElseIf grid(z, i) = 2 Then
                    rcount += 1
                    ycount = 0
                Else
                    rcount = 0
                    ycount = 0
                End If
                If ycount = 4 Then
                    ended = True
                    wait(1000)
                    Form3.Show()
                ElseIf rcount = 4 Then
                    ended = True
                    wait(1000)
                    Form4.Show()
                End If
            Next z
        Next i

        For x = 4 To 7   'checks for 4 in a row diagonally from top left to bottom right
            For y = 4 To 6
                If grid(y, x) = 1 And grid(y + 1, x + 1) = 1 And grid(y + 2, x + 2) = 1 And grid(y + 3, x + 3) = 1 Then
                    ended = True
                    wait(1000)
                    Form3.Show()
                ElseIf grid(y, x) = 2 And grid(y + 1, x + 1) = 2 And grid(y + 2, x + 2) = 2 And grid(y + 3, x + 3) = 2 Then
                    ended = True
                    wait(1000)
                    Form4.Show()
                End If
            Next y
        Next x

        For x = 4 To 7   'checks for 4 in a row diagonally from bottom left to top right
            For y = 7 To 9
                If grid(y, x) = 1 And grid(y - 1, x + 1) = 1 And grid(y - 2, x + 2) = 1 And grid(y - 3, x + 3) = 1 Then
                    ended = True
                    wait(1000)
                    Form3.Show()
                ElseIf grid(y, x) = 2 And grid(y - 1, x + 1) = 2 And grid(y - 2, x + 2) = 2 And grid(y - 3, x + 3) = 2 Then
                    ended = True
                    wait(1000)
                    Form4.Show()
                End If
            Next y
        Next x

    End Sub
    Sub column1()
        If y1 < 20 Then Exit Sub 'checks if column is full

        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(220, y1)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(((y1 - 20) / 120) + 4, 4) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(((y1 - 20) / 120) + 4, 4) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y1 -= 120

    End Sub
    Sub column2()
        If y2 < 20 Then Exit Sub 'checks if column is full

        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(340, y2)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(((y2 - 20) / 120) + 4, 5) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(((y2 - 20) / 120) + 4, 5) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y2 -= 120

    End Sub
    Sub column3()
        If y3 < 20 Then Exit Sub 'checks if column is full

        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(460, y3)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(((y3 - 20) / 120) + 4, 6) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(((y3 - 20) / 120) + 4, 6) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y3 -= 120

    End Sub
    Sub column4()
        If y4 < 20 Then Exit Sub 'checks if column is full

        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(580, y4)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(((y4 - 20) / 120) + 4, 7) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(((y4 - 20) / 120) + 4, 7) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y4 -= 120
    End Sub

    Sub column5()
        If y5 < 20 Then Exit Sub 'checks if column is full

        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(700, y5)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(((y5 - 20) / 120) + 4, 8) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(((y5 - 20) / 120) + 4, 8) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y5 -= 120
    End Sub
    Sub column6()
        If y6 < 20 Then Exit Sub 'checks if column is full

        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(820, y6)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(((y6 - 20) / 120) + 4, 9) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(((y6 - 20) / 120) + 4, 9) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y6 -= 120
    End Sub
    Sub column7()
        If y7 < 20 Then Exit Sub 'checks if column is full

        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(940, y7)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(((y7 - 20) / 120) + 4, 10) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(((y7 - 20) / 120) + 4, 10) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y7 -= 120
    End Sub

    Sub wait(ByVal time As Integer)
        Me.Refresh()
        Thread.Sleep(time)
    End Sub
End Class