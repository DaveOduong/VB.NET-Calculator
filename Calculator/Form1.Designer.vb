
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    ' Release resources when the form is closed
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)

        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If

        Finally
            MyBase.Dispose(disposing)
        End Try

    End Sub

    ' Component container
    Private components As System.ComponentModel.IContainer

    ' Initialize all calculator controls
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()

        ' Create the calculation history label
        Me.lblExpression = New System.Windows.Forms.Label()

        ' Create the calculator display
        Me.txtDisplay = New System.Windows.Forms.TextBox()

        ' Create the first row buttons
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnBackspace = New System.Windows.Forms.Button()
        Me.btnPercent = New System.Windows.Forms.Button()
        Me.btnDivide = New System.Windows.Forms.Button()

        ' Create the second row buttons
        Me.btn7 = New System.Windows.Forms.Button()
        Me.btn8 = New System.Windows.Forms.Button()
        Me.btn9 = New System.Windows.Forms.Button()
        Me.btnMultiply = New System.Windows.Forms.Button()

        ' Create the third row buttons
        Me.btn4 = New System.Windows.Forms.Button()
        Me.btn5 = New System.Windows.Forms.Button()
        Me.btn6 = New System.Windows.Forms.Button()
        Me.btnSubtract = New System.Windows.Forms.Button()

        ' Create the fourth row buttons
        Me.btn1 = New System.Windows.Forms.Button()
        Me.btn2 = New System.Windows.Forms.Button()
        Me.btn3 = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()

        ' Create the fifth row buttons
        Me.btnSign = New System.Windows.Forms.Button()
        Me.btn0 = New System.Windows.Forms.Button()
        Me.btnDecimal = New System.Windows.Forms.Button()
        Me.btnEquals = New System.Windows.Forms.Button()

        Me.SuspendLayout()


        ' ==========================================
        ' FORM SETTINGS
        ' ==========================================

        Me.Text = "VB Calculator"
        Me.ClientSize = New Size(364, 480)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(30, 30, 30)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.KeyPreview = True


        ' ==========================================
        ' EXPRESSION HISTORY LABEL
        ' ==========================================

        ' Display the calculation above the main result
        Me.lblExpression.Location = New Point(20, 12)
        Me.lblExpression.Size = New Size(325, 30)
        Me.lblExpression.Font = New Font("Segoe UI", 11)
        Me.lblExpression.ForeColor = Color.LightGray
        Me.lblExpression.TextAlign = ContentAlignment.MiddleRight
        Me.lblExpression.Text = ""

        Me.Controls.Add(Me.lblExpression)


        ' ==========================================
        ' MAIN DISPLAY
        ' ==========================================

        Me.txtDisplay.Location = New Point(20, 45)
        Me.txtDisplay.Size = New Size(325, 65)
        Me.txtDisplay.Font = New Font("Segoe UI", 25, FontStyle.Bold)
        Me.txtDisplay.Text = "0"
        Me.txtDisplay.TextAlign = HorizontalAlignment.Right
        Me.txtDisplay.ReadOnly = True
        Me.txtDisplay.BackColor = Color.FromArgb(45, 45, 45)
        Me.txtDisplay.ForeColor = Color.White
        Me.txtDisplay.BorderStyle = BorderStyle.FixedSingle

        Me.Controls.Add(Me.txtDisplay)


        ' ==========================================
        ' FIRST ROW: SPECIAL OPERATIONS
        ' ==========================================

        AddCalculatorButton(btnClear, "C", 20, 115)
        AddCalculatorButton(btnBackspace, "⌫", 103, 115)
        AddCalculatorButton(btnPercent, "%", 186, 115)
        AddCalculatorButton(btnDivide, "÷", 269, 115)


        ' ==========================================
        ' SECOND ROW: 7, 8, 9, MULTIPLY
        ' ==========================================

        AddCalculatorButton(btn7, "7", 20, 187)
        AddCalculatorButton(btn8, "8", 103, 187)
        AddCalculatorButton(btn9, "9", 186, 187)
        AddCalculatorButton(btnMultiply, "×", 269, 187)


        ' ==========================================
        ' THIRD ROW: 4, 5, 6, SUBTRACT
        ' ==========================================

        AddCalculatorButton(btn4, "4", 20, 259)
        AddCalculatorButton(btn5, "5", 103, 259)
        AddCalculatorButton(btn6, "6", 186, 259)
        AddCalculatorButton(btnSubtract, "−", 269, 259)


        ' ==========================================
        ' FOURTH ROW: 1, 2, 3, ADD
        ' ==========================================

        AddCalculatorButton(btn1, "1", 20, 331)
        AddCalculatorButton(btn2, "2", 103, 331)
        AddCalculatorButton(btn3, "3", 186, 331)
        AddCalculatorButton(btnAdd, "+", 269, 331)


        ' ==========================================
        ' FIFTH ROW: SIGN, ZERO, DECIMAL, EQUALS
        ' ==========================================

        AddCalculatorButton(btnSign, "+/-", 20, 403)
        AddCalculatorButton(btn0, "0", 103, 403)
        AddCalculatorButton(btnDecimal, ".", 186, 403)
        AddCalculatorButton(btnEquals, "=", 269, 403)


        ' Finish initializing the form
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub


    ' ==========================================
    ' BUTTON CREATION AND STYLING
    ' ==========================================

    ' Creates, positions, styles and connects a button
    Private Sub AddCalculatorButton(
        btn As Button,
        buttonText As String,
        x As Integer,
        y As Integer
    )

        ' Set the button text
        btn.Text = buttonText

        ' Set the button position
        btn.Location = New Point(x, y)

        ' Set button dimensions
        btn.Size = New Size(78, 65)

        ' Set font and text colour
        btn.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        btn.ForeColor = Color.White

        ' Set default background colour
        btn.BackColor = Color.FromArgb(50, 50, 50)

        ' Remove the default button border
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0

        ' Highlight the equals button
        If buttonText = "=" Then

            btn.BackColor = Color.DodgerBlue

            ' Style operators and special buttons
        ElseIf "+−×÷%".Contains(buttonText) OrElse
               buttonText = "C" OrElse
               buttonText = "⌫" OrElse
               buttonText = "+/-" Then

            btn.BackColor = Color.FromArgb(70, 70, 70)

        End If

        ' Connect the button to the calculator click event
        AddHandler btn.Click, AddressOf CalculatorButton_Click

        ' Add the button to the form
        Me.Controls.Add(btn)

    End Sub


    ' ==========================================
    ' CONTROL DECLARATIONS
    ' ==========================================

    ' Expression history
    Friend WithEvents lblExpression As Label

    ' Main calculator display
    Friend WithEvents txtDisplay As TextBox

    ' First row
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBackspace As Button
    Friend WithEvents btnPercent As Button
    Friend WithEvents btnDivide As Button

    ' Second row
    Friend WithEvents btn7 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btnMultiply As Button

    ' Third row
    Friend WithEvents btn4 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btnSubtract As Button

    ' Fourth row
    Friend WithEvents btn1 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btnAdd As Button

    ' Fifth row
    Friend WithEvents btnSign As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btnDecimal As Button
    Friend WithEvents btnEquals As Button

End Class
