Public Class form1
    Dim a As Integer
    Dim b As Integer
    Dim c As String
    Private Sub button1_click(sender As Object, e As EventArgs) Handles Button1.Click
        txt.text = txt.text + "1"
    End Sub
    Private Sub button2_click(sender As Object, e As EventArgs) Handles Button2.Click
        txt.text = txt.text + "2"
    End Sub
    Private Sub button3_click(sender As Object, e As EventArgs) Handles Button3.Click
        txt.text = txt.text + "3"
    End Sub
    Private Sub button4_click(sender As Object, e As EventArgs) Handles Button4.Click
        txt.text = txt.text + "4"
    End Sub
    Private Sub button5_click(sender As Object, e As EventArgs) Handles Button5.Click
        txt.text = txt.text + "5"
    End Sub
    Private Sub button6_click(sender As Object, e As EventArgs) Handles Button6.Click
        txt.text = txt.text + "6"
    End Sub
    Private Sub button7_click(sender As Object, e As EventArgs) Handles Button7.Click
        txt.text = txt.text + "7"
    End Sub
    Private Sub button8_click(sender As Object, e As EventArgs) Handles Button8.Click
        txt.text = txt.text + "8"
    End Sub
    Private Sub button9_click(sender As Object, e As EventArgs) Handles Button9.Click
        txt.text = txt.text + "9"
    End Sub
    Private Sub button10_click(sender As Object, e As EventArgs) Handles Button10.Click
        a = CInt(txt.text)
        txt.clear()
        c = "+"
        atxt.text = a
        ctxt.text = c
    End Sub
    Private Sub button11_click(sender As Object, e As EventArgs) Handles Button11.Click
        a = CInt(txt.text)
        txt.clear()
        c = "-"
        atxt.text = a
        ctxt.text = c
    End Sub
    Private Sub button12_click(sender As Object, e As EventArgs) Handles Button12.Click
        a = CInt(txt.text)
        txt.clear()
        c = "*"
        atxt.text = a
        ctxt.text = c
    End Sub
    Private Sub button15_click(sender As Object, e As EventArgs) Handles Button15.Click
        a = CInt(txt.text)
        txt.clear()
        c = "/"
        atxt.text = a
        ctxt.text = c
    End Sub
    Private Sub button14_click(sender As Object, e As EventArgs) Handles Button14.Click
        a = 0
        txt.clear()
        c = ""
        atxt.text = ""
        ctxt.text = ""
    End Sub
    Private Sub button13_click(sender As Object, e As EventArgs) Handles Button13.Click
        If a = 0 And txt.text = "" Then
            MessageBox.Show("please entre a number", "erreur")
        Else
            atxt.text = ""
            ctxt.text = ""
            If txt.text = "" Then
                txt.text = a
            Else
                b = CInt(txt.text)
            End If
            txt.clear()
            If c = "+" Then
                txt.text = a + b
            End If
            If c = "-" Then
                txt.text = a - b
            End If
            If c = "*" Then
                txt.text = a * b
            End If
            If c = "/" Then
                txt.text = a / b
            End If
            If a = 0 Then
                txt.text = b
            End If
        End If
    End Sub
End Class

