Imports System.Configuration
Imports System.IO
Imports System.Reflection.Metadata.Ecma335

Public Class Form1
    Dim grid(5, 6) As Integer
    Dim y1 As Integer = 620
    Dim y2 As Integer = 620
    Dim y3 As Integer = 620
    Dim y4 As Integer = 620
    Dim y5 As Integer = 620
    Dim y6 As Integer = 620
    Dim y7 As Integer = 620
    Dim go As String = "Y"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If go = "y" Then
            Picture1.BackColor = Color.Yellow
            PictureBox18.BackColor = Color.Yellow
        Else
            Picture1.BackColor = Color.Red
            PictureBox18.BackColor = Color.Red
        End If
    End Sub
    Sub Form1_MouseClick(sender As Object, e As MouseEventArgs) Handles Me.MouseClick


        Dim x As Integer = e.X  'allows user to select a column to place in
        If x > 200 And x < 330 Then
            column1()
        ElseIf x > 330 And x < 450 Then
            column2()
        ElseIf x > 450 And x < 570 Then
            column3()
        ElseIf x > 570 And x < 690 Then
            column4()
        ElseIf x > 690 And x < 810 Then
            column5()
        ElseIf x > 810 And x < 930 Then
            column6()
        ElseIf x > 930 And x < 1060 Then
            column7()
        End If

        If go = "y" Then  'changes background colour after each go to indicate next players turn
            Picture1.BackColor = Color.Yellow
            PictureBox18.BackColor = Color.Yellow
        Else
            Picture1.BackColor = Color.Red
            PictureBox18.BackColor = Color.Red
        End If
        endgame()


    End Sub
    Sub EndGame()
        Dim y As Integer = 0
        Dim x As Integer = 0
        Dim ycount As Integer = 0
        Dim rcount As Integer = 0

        For i = 0 To 5 'checks for 4 in a row in rows
            ycount = 0
            rcount = 0
            For z = 0 To 6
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
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form3.Show()
                ElseIf rcount = 4 Then
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form4.Show()
                End If
            Next z
        Next i

        For i = 0 To 6 ' checks for 4 in a row in columns
            ycount = 0
            rcount = 0
            For z = 0 To 5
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
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form3.Show()
                ElseIf rcount = 4 Then
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form4.Show()
                End If
            Next z
        Next i

        For x = 0 To 3   'checks for 4 in a row diagonally from top left to bottom right
            For y = 0 To 2
                If grid(y, x) = 1 And grid(y + 1, x + 1) = 1 And grid(y + 2, x + 2) = 1 And grid(y + 3, x + 3) = 1 Then
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form3.Show()
                ElseIf grid(y, x) = 2 And grid(y + 1, x + 1) = 2 And grid(y + 2, x + 2) = 2 And grid(y + 3, x + 3) = 2 Then
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form4.Show()
                End If
            Next y
        Next x

        For x = 0 To 3   'checks for 4 in a row diagonally from bottom left to top right
            For y = 3 To 5
                If grid(y, x) = 1 And grid(y - 1, x + 1) = 1 And grid(y - 2, x + 2) = 1 And grid(y - 3, x + 3) = 1 Then
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form3.Show()
                ElseIf grid(y, x) = 2 And grid(y - 1, x + 1) = 2 And grid(y - 2, x + 2) = 2 And grid(y - 3, x + 3) = 2 Then
                    Me.Refresh()
                    Threading.Thread.Sleep(1000)
                    Form4.Show()
                End If
            Next y
        Next x

    End Sub
    Sub column1()
        If y1 < 20 Then Exit Sub 'checks if column is full

        Dim temp As Integer = (y1 - 20) / 120
        temp = 5 - temp
        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(220, y1)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(temp, 0) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(temp, 0) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y1 -= 120

    End Sub
    Sub column2()
        If y2 < 20 Then Exit Sub 'checks if column is full

        Dim temp As Integer = (y2 - 20) / 120
        temp = 5 - temp
        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(340, y2)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(temp, 1) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(temp, 1) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y2 -= 120

    End Sub
    Sub column3()
        If y3 < 20 Then Exit Sub 'checks if column is full

        Dim temp As Integer = (y3 - 20) / 120
        temp = 5 - temp
        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(460, y3)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(temp, 2) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(temp, 2) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y3 -= 120

    End Sub
    Sub column4()
        If y4 < 20 Then Exit Sub 'checks if column is full

        Dim temp As Integer = (y4 - 20) / 120
        temp = 5 - temp
        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(580, y4)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(temp, 3) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(temp, 3) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y4 -= 120
    End Sub

    Sub column5()
        If y5 < 20 Then Exit Sub 'checks if column is full

        Dim temp As Integer = (y5 - 20) / 120
        temp = 5 - temp
        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(700, y5)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(temp, 4) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(temp, 4) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y5 -= 120
    End Sub
    Sub column6()
        If y6 < 20 Then Exit Sub 'checks if column is full

        Dim temp As Integer = (y6 - 20) / 120
        temp = 5 - temp
        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(820, y6)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(temp, 5) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(temp, 5) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y6 -= 120
    End Sub
    Sub column7()
        If y7 < 20 Then Exit Sub 'checks if column is full

        Dim temp As Integer = (y7 - 20) / 120
        temp = 5 - temp
        Dim counter As New PictureBox
        counter.Size = counter1y.Size
        counter.Location = New Point(940, y7)
        counter.BackgroundImageLayout = counter1y.BackgroundImageLayout

        If go = "y" Then
            counter.BackgroundImage = counter1y.BackgroundImage 'sets immage to yellow counter
            grid(temp, 6) = 1
            go = "r"
        Else
            counter.BackgroundImage = counter1r.BackgroundImage 'sets immage to red counter
            grid(temp, 6) = 2
            go = "y"
        End If

        Me.Controls.Add(counter) 'allows new counter to be visible
        counter.BringToFront()
        y7 -= 120
    End Sub

End Class
