Public Class MainForm
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
        Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.RealTime
        ComboBox1.SelectedItem = "+"
        MemoryCleaner.Start()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedItem = "+" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.CompleteAddition(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsSigned.CompleteAddition(TextBox1.Text, TextBox2.Text)
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.Addition(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsUnsigned.Addition(TextBox1.Text, TextBox2.Text)
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "-" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.CompleteSubstract(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsSigned.CompleteSubstract(TextBox1.Text, TextBox2.Text)
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.Substract(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsUnsigned.Substract(TextBox1.Text, TextBox2.Text)
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "*" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.Multiplicate(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsSigned.Multiplicate(TextBox1.Text, TextBox2.Text)
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.Multiplicate(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsUnsigned.Multiplicate(TextBox1.Text, TextBox2.Text)
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "/" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.Divide(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsSigned.Divide(TextBox1.Text, TextBox2.Text)
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.Divide(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsUnsigned.Divide(TextBox1.Text, TextBox2.Text)
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "^" Then
            TextBox3.Text = OperationsUnsigned.Power(TextBox1.Text, TextBox2.Text)
        ElseIf ComboBox1.SelectedItem = ">" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.Maximum(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsSigned.Maximum(TextBox1.Text, TextBox2.Text)
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.Maximum(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsUnsigned.Minimum(TextBox1.Text, TextBox2.Text)
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "<" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.Minimum(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsSigned.Minimum(TextBox1.Text, TextBox2.Text)
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.Minimum(TextBox1.Text, TextBox2.Text)
                Else
                    result = OperationsUnsigned.Minimum(TextBox1.Text, TextBox2.Text)
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "=" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.Equal(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsSigned.Equal(TextBox1.Text, TextBox2.Text).ToString()
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.Equal(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsUnsigned.Equal(TextBox1.Text, TextBox2.Text).ToString()
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "%" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.NumberModule(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsSigned.NumberModule(TextBox1.Text, TextBox2.Text).ToString()
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.NumberModule(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsUnsigned.NumberModule(TextBox1.Text, TextBox2.Text).ToString()
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "&" Then
            TextBox3.Text = OperationsUnsigned.NumberAnd(TextBox1.Text, TextBox2.Text)
        ElseIf ComboBox1.SelectedItem = "|" Then
            TextBox3.Text = OperationsUnsigned.NumberOr(TextBox1.Text, TextBox2.Text)
        ElseIf ComboBox1.SelectedItem = ">>" Then
            TextBox3.Text = OperationsUnsigned.NumberRightShift(TextBox1.Text, TextBox2.Text)
        ElseIf ComboBox1.SelectedItem = "<<" Then
            TextBox3.Text = OperationsUnsigned.NumberLeftShift(TextBox1.Text, TextBox2.Text)
        ElseIf ComboBox1.SelectedItem = "~" Then
            TextBox3.Text = OperationsUnsigned.NumberNot(TextBox1.Text)
        ElseIf ComboBox1.SelectedItem = "🔄" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.NumberReverse(TextBox1.Text).ToString()
                Else
                    result = OperationsSigned.NumberReverse(TextBox1.Text).ToString()
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.NumberReverse(TextBox1.Text).ToString()
                Else
                    result = OperationsUnsigned.NumberReverse(TextBox1.Text).ToString()
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = ">=" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.GreaterEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsSigned.GreaterEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.GreaterEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsUnsigned.GreaterEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "<=" Then
            Dim result As String = ""
            If CheckBox1.Checked Then
                If CheckBox2.Checked Then
                    result = OperationsSigned1.LowerEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsSigned.LowerEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                End If
            Else
                If CheckBox2.Checked Then
                    result = OperationsUnsigned1.LowerEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                Else
                    result = OperationsUnsigned.LowerEqualTo(TextBox1.Text, TextBox2.Text).ToString()
                End If
            End If
            TextBox3.Text = result
        ElseIf ComboBox1.SelectedItem = "BIN" Then
            TextBox3.Text = OperationsUnsigned1.DecimalToBinary(TextBox1.Text)
        ElseIf ComboBox1.SelectedItem = "HEX" Then
            TextBox3.Text = OperationsUnsigned1.DecimalToHexadecimal(TextBox1.Text)
        End If
    End Sub
    Private Sub MemoryCleaner_Tick(sender As Object, e As EventArgs) Handles MemoryCleaner.Tick
        GC.Collect()
    End Sub
End Class