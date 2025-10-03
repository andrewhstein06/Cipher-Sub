'Andrew Stein
'3/23/2022
'The purpose of this program is to shift the message the user enters
Option Strict On
Public Class Form1
    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim strInput As String
        Dim strOutput As String = ""
        Dim strShiftAmount As String
        Dim intShiftAmount As Integer
        Dim chrShifingVariable As Char
        Dim bolloopcondition As Boolean = True

        strShiftAmount = txtShiftAmount.Text
        strInput = txtInput.Text

        Try
            intShiftAmount = Convert.ToInt32(strShiftAmount)
            If intShiftAmount > 0 Then
                Do Until strInput = ""
                    chrShifingVariable = CChar(strInput.ToString)
                    Select Case chrShifingVariable
                        Case Convert.ToChar("a") To Convert.ToChar("z")
                            strInput = strInput.Remove(0, 1)
                            For LoopCounter = 1 To intShiftAmount


                                'Change the char variable by one place taking into acount that z goes to a



                            Next
                            strOutput += chrShifingVariable.ToString
                        Case Else
                            bolloopcondition = False
                            strInput = ""
                    End Select
                Loop
                If bolloopcondition = True Then
                    txtOutput.Text = strOutput
                Else
                    MsgBox("Please enter valid data")
                End If
            Else
                MsgBox("Please enter valid data")
            End If
        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a nonnumeric value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        txtInput.Clear()
        txtShiftAmount.Clear()
        txtOutput.Clear()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
End Class
