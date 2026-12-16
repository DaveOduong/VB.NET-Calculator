
Imports System.Globalization
Imports System.Linq.Expressions

Public Class Form1

    ' Stores the first number in a calculation
    Private firstNumber As Double = 0

    ' Stores the currently selected operator
    Private currentOperator As String = ""

    ' Determines whether the next digit starts a new number
    Private newEntry As Boolean = True


    ' Initialize the form and calculator
    Public Sub New()
        InitializeComponent()
    End Sub


    ' Runs when the form loads
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Enable keyboard input for the entire form
        Me.KeyPreview = True

        ' Set the initial calculator display
        txtDisplay.Text = "0"

        ' Clear the expression history
        lblExpression.Text = ""

    End Sub


    ' Safely convert the display text into a number
    Private Function TryGetDisplayValue(ByRef number As Double) As Boolean

        Return Double.TryParse(
            txtDisplay.Text,
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            number
        ) AndAlso
        Not Double.IsInfinity(number) AndAlso
        Not Double.IsNaN(number)

    End Function


    ' Format numbers consistently
    Private Function FormatNumber(number As Double) As String

        Return number.ToString("G15", CultureInfo.CurrentCulture)

    End Function


    ' Reset the calculator after a mathematical error
    Private Sub ResetCalculator()

        firstNumber = 0
        currentOperator = ""
        newEntry = True

        txtDisplay.Text = "0"
        lblExpression.Text = ""

    End Sub


    ' Display a mathematical error
    Private Sub ShowMathError(message As String)

        MessageBox.Show(
            message,
            "Calculator Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )

        ResetCalculator()

    End Sub


    ' Perform the selected mathematical operation
    Private Function Calculate(
        number1 As Double,
        number2 As Double,
        operation As String,
        ByRef result As Double
    ) As Boolean

        Select Case operation

            Case "+"
                result = number1 + number2

            Case "−"
                result = number1 - number2

            Case "×"
                result = number1 * number2

            Case "÷"

                ' Prevent division by zero
                If number2 = 0 Then
                    ShowMathError("Cannot divide by zero.")
                    Return False
                End If

                result = number1 / number2

            Case Else
                Return False

        End Select

        ' Prevent invalid or overflowing results
        If Double.IsInfinity(result) OrElse Double.IsNaN(result) Then

            ShowMathError("The calculation result is outside the supported range.")
            Return False

        End If

        Return True

    End Function


    ' Handle clicks from all calculator buttons
    Private Sub CalculatorButton_Click(sender As Object, e As EventArgs)

        Dim btn As Button = DirectCast(sender, Button)
        Dim value As String = btn.Text

        Dim number As Double


        Select Case value


            ' ==================================
            ' NUMBER INPUT (0-9)
            ' ==================================

            Case "0" To "9"

                If newEntry OrElse txtDisplay.Text = "0" Then

                    txtDisplay.Text = value

                Else

                    txtDisplay.Text &= value

                End If

                newEntry = False

                ' Update the expression as the user types
                UpdateExpression()


            ' ==================================
            ' DECIMAL POINT
            ' ==================================

            Case "."

                If newEntry Then

                    txtDisplay.Text = "0."
                    newEntry = False

                ElseIf Not txtDisplay.Text.Contains(".") Then

                    txtDisplay.Text &= "."

                End If

                UpdateExpression()


            ' ==================================
            ' MATHEMATICAL OPERATORS
            ' ==================================

            Case "+", "−", "×", "÷"

                If Not TryGetDisplayValue(number) Then

                    ShowMathError("Please enter a valid number.")
                    Return

                End If

                ' Replace the operator if no second number has been entered
                If currentOperator <> "" AndAlso newEntry Then

                    currentOperator = value

                    lblExpression.Text =
                        FormatNumber(firstNumber) & " " & currentOperator

                    Return

                End If

                ' Calculate pending operation before accepting another operator
                If currentOperator <> "" Then

                    Dim result As Double

                    If Not Calculate(firstNumber, number, currentOperator, result) Then
                        Return
                    End If

                    firstNumber = result
                    txtDisplay.Text = FormatNumber(result)

                Else

                    firstNumber = number

                End If

                ' Store the new operator
                currentOperator = value

                ' Prepare for the next number
                newEntry = True

                ' Display the first number and operator
                lblExpression.Text =
                    FormatNumber(firstNumber) & " " & currentOperator


            ' ==================================
            ' EQUALS BUTTON
            ' ==================================

            Case "="

                If currentOperator = "" Then Return

                Dim secondNumber As Double

                If Not TryGetDisplayValue(secondNumber) Then

                    ShowMathError("Please enter a valid number.")
                    Return

                End If

                Dim operation As String = currentOperator
                Dim result As Double

                ' Perform the calculation
                If Not Calculate(firstNumber, secondNumber, operation, result) Then
                    Return
                End If

                ' Show the completed expression
                lblExpression.Text =
                    FormatNumber(firstNumber) & " " &
                    operation & " " &
                    FormatNumber(secondNumber) & " ="

                ' Display the result
                txtDisplay.Text = FormatNumber(result)

                ' Reset the operator
                currentOperator = ""

                ' Prepare for the next calculation
                firstNumber = result
                newEntry = True


            ' ==================================
            ' CLEAR BUTTON
            ' ==================================

            Case "C"

                ResetCalculator()


            ' ==================================
            ' BACKSPACE BUTTON
            ' ==================================

            Case "⌫"

                If Not newEntry AndAlso txtDisplay.Text.Length > 1 Then

                    txtDisplay.Text = txtDisplay.Text.Substring(
                        0,
                        txtDisplay.Text.Length - 1
                    )

                    If txtDisplay.Text = "-" OrElse txtDisplay.Text = "-0" Then
                        txtDisplay.Text = "0"
                    End If

                Else

                    txtDisplay.Text = "0"

                End If

                newEntry = False
                UpdateExpression()


            ' ==================================
            ' PERCENTAGE BUTTON
            ' ==================================

            Case "%"

                If Not TryGetDisplayValue(number) Then

                    ShowMathError("Please enter a valid number.")
                    Return

                End If

                txtDisplay.Text = FormatNumber(number / 100)

                newEntry = False
                UpdateExpression()


            ' ==================================
            ' POSITIVE / NEGATIVE BUTTON
            ' ==================================

            Case "+/-"

                If Not TryGetDisplayValue(number) Then

                    ShowMathError("Please enter a valid number.")
                    Return

                End If

                txtDisplay.Text = FormatNumber(-number)

                newEntry = False
                UpdateExpression()

        End Select

    End Sub


    ' Update the expression displayed above the result
    Private Sub UpdateExpression()

        If currentOperator <> "" Then

            lblExpression.Text =
                FormatNumber(firstNumber) & " " &
                currentOperator & " " &
                txtDisplay.Text

        Else

            lblExpression.Text = ""

        End If

    End Sub


    ' ==================================
    ' KEYBOARD SUPPORT
    ' ==================================

    Private Sub Form1_KeyDown(
        sender As Object,
        e As KeyEventArgs
    ) Handles MyBase.KeyDown

        Dim key As String = ""

        ' Read the number keys on the main keyboard
        If e.KeyCode >= Keys.D0 AndAlso e.KeyCode <= Keys.D9 Then

            key = (e.KeyCode - Keys.D0).ToString()

            ' Read the numeric keypad
        ElseIf e.KeyCode >= Keys.NumPad0 AndAlso
               e.KeyCode <= Keys.NumPad9 Then

            key = (e.KeyCode - Keys.NumPad0).ToString()

        Else

            ' Handle mathematical and control keys
            Select Case e.KeyCode

                Case Keys.Add
                    key = "+"

                Case Keys.Oemplus
                    If e.Shift Then
                        key = "+"
                    End If

                Case Keys.Subtract, Keys.OemMinus
                    key = "−"

                Case Keys.Multiply
                    key = "×"

                Case Keys.Divide, Keys.Oem2
                    key = "÷"

                Case Keys.Decimal, Keys.OemPeriod
                    key = "."

                Case Keys.Enter
                    key = "="

                Case Keys.Escape
                    key = "C"

                Case Keys.Back
                    key = "⌫"

                Case Keys.D5
                    If e.Shift Then
                        key = "%"
                    End If

                Case Keys.OemQuestion
                    key = "÷"

            End Select

        End If

        ' Send the keyboard input to the calculator
        If key <> "" Then

            PressCalculatorButton(key)
            e.SuppressKeyPress = True

        End If

    End Sub


    ' Find the matching button and trigger its click event
    Private Sub PressCalculatorButton(buttonText As String)

        For Each btn As Button In Me.Controls.OfType(Of Button)()

            If btn.Text = buttonText Then

                btn.PerformClick()
                Exit For

            End If

        Next

    End Sub

End Class
