Public Class OperationsSigned1
    Public Shared Function CompleteAddition(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        If SameSign(firstNumber, secondNumber) Then
            result = Addition(firstNumber, secondNumber)
        Else
            result = Substract(firstNumber, secondNumber)
            Dim sign As String = result(0).ToString()
            If sign = "-" Then
                sign = "+"
            Else
                sign = "-"
            End If
            result = sign + result.Substring(1, result.Length - 1)
        End If
        Return result
    End Function
    Public Shared Function CompleteSubstract(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        If SameSign(firstNumber, secondNumber) Then
            result = Substract(firstNumber, secondNumber)
            Dim sign As String = result(0).ToString()
            If sign = "+" Then
                sign = "-"
            End If
            If firstNumber.StartsWith("-") And secondNumber.StartsWith("-") Then
                sign = "+"
            End If
            result = sign + result.Substring(1, result.Length - 1)
        Else
            If secondNumber.StartsWith("+") Then
                result = Addition(firstNumber, secondNumber)
            Else
                result = Addition(firstNumber, secondNumber)
            End If
        End If
        Return result
    End Function
    Public Shared Function Addition(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        If firstNumber = "0" Then
            Return secondNumber
        ElseIf secondNumber = "0" Then
            Return firstNumber
        End If
        Dim sign As String = ""
        If secondNumber.Length < firstNumber.Length Then
            If GreaterTo(firstNumber.Substring(1, secondNumber.Length - 1), secondNumber.Substring(1, secondNumber.Length - 1)) Then
                sign = firstNumber(0).ToString()
            Else
                sign = secondNumber(0).ToString()
            End If
        Else
            If GreaterTo(firstNumber.Substring(1, firstNumber.Length - 1), secondNumber.Substring(1, firstNumber.Length - 1)) Then
                sign = firstNumber(0).ToString()
            Else
                sign = secondNumber(0).ToString()
            End If
        End If
        firstNumber = firstNumber.Substring(1, firstNumber.Length - 1)
        secondNumber = secondNumber.Substring(1, secondNumber.Length - 1)
        If firstNumber.Length > secondNumber.Length Then
            secondNumber = AdaptLength(secondNumber, firstNumber.Length)
        ElseIf secondNumber.Length > firstNumber.Length Then
            firstNumber = AdaptLength(firstNumber, secondNumber.Length)
        End If
        Dim carry As Boolean = False
        For i = firstNumber.Length - 1 To 0 Step -1
            Dim firstOp As Byte = Byte.Parse(firstNumber(i).ToString())
            If carry Then
                firstOp += 1
            End If
            Dim ris As Byte = firstOp + Byte.Parse(secondNumber(i).ToString())
            If ris >= 10 Then
                carry = True
                result = ris.ToString()(1) + result
            Else
                carry = False
                result = ris.ToString() + result
            End If
        Next
        If carry Then
            result = "1" + result
        End If
        Return sign + result
    End Function
    Public Shared Function SameSign(ByVal firstNumber As String, ByVal secondNumber As String) As Boolean
        Return (firstNumber.StartsWith("+") And secondNumber.StartsWith("+")) Or (firstNumber.StartsWith("-") And secondNumber.StartsWith("-"))
    End Function
    Public Shared Function Substract(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        If firstNumber = "0" Then
            Return secondNumber
        ElseIf secondNumber = "0" Then
            Return firstNumber
        ElseIf firstNumber = secondNumber Then
            Return "0"
        End If
        Dim sign As String = ""
        If secondNumber.Length < firstNumber.Length Then
            If GreaterTo(firstNumber.Substring(1, secondNumber.Length - 1), secondNumber.Substring(1, secondNumber.Length - 1)) Then
                sign = firstNumber(0).ToString()
            Else
                sign = secondNumber(0).ToString()
            End If
        Else
            If GreaterTo(firstNumber.Substring(1, firstNumber.Length - 1), secondNumber.Substring(1, firstNumber.Length - 1)) Then
                sign = firstNumber(0).ToString()
            Else
                sign = secondNumber(0).ToString()
            End If
        End If
        firstNumber = firstNumber.Substring(1, firstNumber.Length - 1)
        secondNumber = secondNumber.Substring(1, secondNumber.Length - 1)
        If firstNumber.Length > secondNumber.Length Then
            secondNumber = AdaptLength(secondNumber, firstNumber.Length)
        ElseIf secondNumber.Length > firstNumber.Length Then
            firstNumber = AdaptLength(firstNumber, secondNumber.Length)
        End If
        Dim temp As String = Maximum(firstNumber, secondNumber).Replace("+", "")
        If Not temp = firstNumber Then
            temp = firstNumber
            firstNumber = secondNumber
            secondNumber = temp
        End If
        Dim carry As Boolean = False
        For i = firstNumber.Length - 1 To 0 Step -1
            Dim firstOp As SByte = SByte.Parse(firstNumber(i).ToString())
            If carry Then
                firstOp -= 1
            End If
            Dim ris As SByte = firstOp - SByte.Parse(secondNumber(i).ToString())
            If ris < 0 Then
                carry = True
                ris = 10 - (-ris)
                result = ris.ToString() + result
            Else
                carry = False
                result = ris.ToString() + result
            End If
        Next
        If sign = "+" Then
            sign = "-"
        Else
            sign = "+"
        End If
        Return sign + CorrectNumber(result).Replace("+", "")
    End Function
    Public Shared Function Multiplicate(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = "+0"
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        Dim sign1 As String = firstNumber(0).ToString()
        Dim sign2 As String = secondNumber(0).ToString()
        firstNumber = firstNumber.Substring(1, firstNumber.Length - 1)
        secondNumber = secondNumber.Substring(1, secondNumber.Length - 1)
        While Not secondNumber = "0"
            secondNumber = Decrement(secondNumber)
            result = Addition(result, firstNumber)
        End While
        result = result.Substring(1, result.Length - 1)
        If Not sign1 = sign2 Then
            Return "-" + result
        Else
            Return "+" + result
        End If
    End Function
    Public Shared Function Divide(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = "+0"
        Dim count As String = "+0"
        Dim realResult As String = "+0"
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        Dim sign1 As String = firstNumber(0).ToString()
        Dim sign2 As String = secondNumber(0).ToString()
        firstNumber = firstNumber.Substring(1, firstNumber.Length - 1)
        secondNumber = secondNumber.Substring(1, secondNumber.Length - 1)
        While Not count = "+" + firstNumber
            count = Increment(count)
            result = Increment(result)
            If result = "+" + secondNumber Then
                result = "+0"
                realResult = Increment(realResult)
            End If
        End While
        realResult = realResult.Substring(1, realResult.Length - 1)
        If Not sign1 = sign2 Then
            Return "-" + realResult
        Else
            Return "+" + realResult
        End If
        Return realResult
    End Function
    Public Shared Function NumberModule(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = "+0"
        Dim count As String = "+0"
        firstNumber = NoSign(firstNumber)
        secondNumber = NoSign(secondNumber)
        While Not count = firstNumber
            count = Increment(count)
            result = Increment(result)
            If result = secondNumber Then
                result = "0"
            End If
        End While
        Return result
    End Function
    Public Shared Function Increment(ByVal number As String) As String
        Return Addition(number, "+1")
    End Function
    Public Shared Function Decrement(ByVal number As String) As String
        Return Substract(number, "+1")
    End Function
    Public Shared Function Power(ByVal number As String, ByVal exponent As String) As String
        Dim result As String = "1"
        number = CorrectNumber(number)
        exponent = CorrectNumber(exponent)
        While Not exponent = "0"
            exponent = Decrement(exponent)
            result = Multiplicate(number, result)
        End While
        Return result
    End Function
    Public Shared Function Maximum(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        Dim sign1 As String = firstNumber(0).ToString()
        Dim sign2 As String = secondNumber(0).ToString()
        firstNumber = firstNumber.Substring(1, firstNumber.Length - 1)
        secondNumber = secondNumber.Substring(1, secondNumber.Length - 1)
        If firstNumber = secondNumber Then
            If Not sign1 = sign2 Then
                If sign1 = "+" Then
                    Return sign1 + firstNumber
                ElseIf sign2 = "+" Then
                    Return sign2 + secondNumber
                End If
            Else
                Return sign1 + firstNumber
            End If
        ElseIf firstNumber.Length = 1 And secondNumber.Length = 1 Then
            If Byte.Parse(firstNumber) > Byte.Parse(secondNumber) Then
                result = firstNumber
            Else
                result = secondNumber
            End If
        ElseIf Not sign1 = sign2 Then
            If sign1 = "+" Then
                Return sign1 + firstNumber
            ElseIf sign2 = "+" Then
                Return sign2 + secondNumber
            End If
        Else
            If firstNumber.Length > secondNumber.Length Then
                secondNumber = AdaptLength(secondNumber, firstNumber.Length)
            ElseIf secondNumber.Length > firstNumber.Length Then
                firstNumber = AdaptLength(firstNumber, secondNumber.Length)
            End If
            For i = 0 To firstNumber.Length - 1
                If Not Equal(firstNumber(i).ToString(), secondNumber(i).ToString()) Then
                    If sign1 = "-" And sign2 = "-" Then
                        If Byte.Parse(firstNumber(i)) < Byte.Parse(secondNumber(i)) Then
                            Return sign1 + firstNumber
                        Else
                            Return sign2 + secondNumber
                        End If
                    Else
                        If Byte.Parse(firstNumber(i)) > Byte.Parse(secondNumber(i)) Then
                            Return sign1 + firstNumber
                        Else
                            Return sign2 + secondNumber
                        End If
                    End If
                End If
            Next
        End If
        Return result
    End Function
    Public Shared Function Minimum(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        Dim sign1 As String = firstNumber(0).ToString()
        Dim sign2 As String = secondNumber(0).ToString()
        firstNumber = firstNumber.Substring(1, firstNumber.Length - 1)
        secondNumber = secondNumber.Substring(1, secondNumber.Length - 1)
        If firstNumber = secondNumber Then
            If Not sign1 = sign2 Then
                If sign1 = "-" Then
                    Return sign1 + firstNumber
                ElseIf sign2 = "-" Then
                    Return sign2 + secondNumber
                End If
            Else
                Return sign1 + firstNumber
            End If
        ElseIf firstNumber.Length = 1 And secondNumber.Length = 1 Then
            If Byte.Parse(firstNumber) < Byte.Parse(secondNumber) Then
                result = firstNumber
            Else
                result = secondNumber
            End If
        ElseIf Not sign1 = sign2 Then
            If sign1 = "-" Then
                Return sign1 + firstNumber
            ElseIf sign2 = "-" Then
                Return sign2 + secondNumber
            End If
        Else
            If firstNumber.Length > secondNumber.Length Then
                secondNumber = AdaptLength(secondNumber, firstNumber.Length)
            ElseIf secondNumber.Length > firstNumber.Length Then
                firstNumber = AdaptLength(firstNumber, secondNumber.Length)
            End If
            For i = 0 To firstNumber.Length - 1
                If Not Equal(firstNumber(i).ToString(), secondNumber(i).ToString()) Then
                    If Byte.Parse(firstNumber(i)) < Byte.Parse(secondNumber(i)) Then
                        Return sign1 + firstNumber
                    Else
                        Return sign2 + secondNumber
                    End If
                End If
            Next
        End If
        Return result
    End Function
    Public Shared Function Equal(ByVal firstNumber As String, ByVal secondNumber As String) As Boolean
        Dim result As Boolean = False
        firstNumber = CorrectNumber(firstNumber)
        secondNumber = CorrectNumber(secondNumber)
        If firstNumber = secondNumber Then
            result = True
        End If
        Return result
    End Function
    Public Shared Function LowerTo(ByVal firstNumber As String, ByVal secondNumber As String) As Boolean
        Return Equal(Minimum(firstNumber, secondNumber), firstNumber)
    End Function
    Public Shared Function LowerEqualTo(ByVal firstNumber As String, ByVal secondNumber As String) As Boolean
        Return Equal(Minimum(firstNumber, secondNumber), firstNumber) Or Equal(firstNumber, secondNumber)
    End Function
    Public Shared Function GreaterTo(ByVal firstNumber As String, ByVal secondNumber As String) As Boolean
        Return Equal(Maximum(firstNumber, secondNumber), firstNumber)
    End Function
    Public Shared Function GreaterEqualTo(ByVal firstNumber As String, ByVal secondNumber As String) As Boolean
        Return Equal(Maximum(firstNumber, secondNumber), firstNumber) Or Equal(firstNumber, secondNumber)
    End Function
    Public Shared Function NumberAnd(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = DecimalToBinary(CorrectNumber(firstNumber))
        secondNumber = DecimalToBinary(CorrectNumber(secondNumber))
        If firstNumber.Length > secondNumber.Length Then
            secondNumber = AdaptLength(secondNumber, firstNumber.Length)
        ElseIf secondNumber.Length > firstNumber.Length Then
            firstNumber = AdaptLength(firstNumber, secondNumber.Length)
        End If
        For i = firstNumber.Length - 1 To 0 Step -1
            Dim firstOperand As String = firstNumber(i).ToString()
            Dim secondOperand As String = secondNumber(i).ToString()
            If firstOperand = "1" And secondOperand = "1" Then
                result = "1" + result
            Else
                result = "0" + result
            End If
        Next
        result = BinaryToDecimal(result)
        Return result
    End Function
    Public Shared Function NumberOr(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = DecimalToBinary(CorrectNumber(firstNumber))
        secondNumber = DecimalToBinary(CorrectNumber(secondNumber))
        If firstNumber.Length > secondNumber.Length Then
            secondNumber = AdaptLength(secondNumber, firstNumber.Length)
        ElseIf secondNumber.Length > firstNumber.Length Then
            firstNumber = AdaptLength(firstNumber, secondNumber.Length)
        End If
        For i = firstNumber.Length - 1 To 0 Step -1
            Dim firstOperand As String = firstNumber(i).ToString()
            Dim secondOperand As String = secondNumber(i).ToString()
            If firstOperand = "1" Or secondOperand = "1" Then
                result = "1" + result
            Else
                result = "0" + result
            End If
        Next
        result = BinaryToDecimal(result)
        Return result
    End Function
    Public Shared Function NumberLeftShift(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = CorrectNumber(DecimalToBinary(firstNumber))
        secondNumber = CorrectNumber(secondNumber)
        result = "0" + firstNumber
        While Not secondNumber = "0"
            result = "0" + result.Substring(1, result.Length - 1)
            secondNumber = Decrement(secondNumber)
        End While
        result = BinaryToDecimal(result)
        result = CorrectNumber(result)
        Return result
    End Function
    Public Shared Function NumberRightShift(ByVal firstNumber As String, ByVal secondNumber As String) As String
        Dim result As String = ""
        firstNumber = DecimalToBinary(CorrectNumber(firstNumber))
        secondNumber = CorrectNumber(secondNumber)
        result = firstNumber
        While Not secondNumber = "0"
            result = "0" + result.Substring(0, result.Length - 1)
            secondNumber = Decrement(secondNumber)
        End While
        result = BinaryToDecimal(result)
        Return result
    End Function
    Public Shared Function NumberNot(ByVal numberToNot As String) As String
        Dim result As String = ""
        numberToNot = DecimalToBinary(CorrectNumber(numberToNot))
        For i = numberToNot.Length - 1 To 0 Step -1
            If numberToNot(i) = "1" Then
                result = "0" + result
            Else
                result = "1" + result
            End If
        Next
        result = BinaryToDecimal(result)
        Return result
    End Function
    Public Shared Function NumberReverse(ByVal numberToReverse As String) As String
        Dim result As String = ""
        numberToReverse = CorrectNumber(numberToReverse)
        Dim sign As String = numberToReverse(0).ToString()
        numberToReverse = numberToReverse.Substring(1, numberToReverse.Length - 1)
        For i = numberToReverse.Length - 1 To 0 Step -1
            result += numberToReverse(i).ToString()
        Next
        Return sign + result
    End Function
    Public Shared Function DecimalToBinary(ByVal numberToConvert As String) As String
        Dim result As String = ""
        While Not Equal(numberToConvert, "+0")
            result = NumberModule(numberToConvert, "2").Replace("+", "") + result
            numberToConvert = Divide(numberToConvert, "2").Replace("+", "")
        End While
        Return result
    End Function
    Public Shared Function BinaryToDecimal(ByVal numberToConvert As String) As String
        Dim result As String = "+0"
        Dim k As String = "+0"
        For i = numberToConvert.Length - 1 To 0 Step -1
            If numberToConvert(i) = "1" Then
                result = Addition(result, Power("2", k))
            End If
            k = Increment(k)
        Next
        Return CorrectNumber(result)
    End Function
    Public Shared Function BinaryToHexadecimal(ByVal numberToConvert As String) As String
        Dim result As String = ""
        For i = 0 To numberToConvert.Length Step 4
            Try
                Dim binaryPart As String = ""
                Try
                    binaryPart = numberToConvert(i) + numberToConvert(i + 1) + numberToConvert(i + 2) + numberToConvert(i + 3)
                Catch ex As Exception
                    Try
                        binaryPart = numberToConvert(i) + numberToConvert(i + 1) + numberToConvert(i + 2)
                    Catch ex1 As Exception
                        Try
                            binaryPart = numberToConvert(i) + numberToConvert(i + 1)
                        Catch ex2 As Exception
                            binaryPart = numberToConvert(i)
                        End Try
                    End Try
                End Try
                Dim converted As String = BinaryToDecimal(binaryPart)
                If Minimum(converted, "10") = converted And Not Equal(converted, "10") Then
                    result += converted
                Else
                    If converted = "10" Then
                        result += "A"
                    ElseIf converted = "11" Then
                        result += "B"
                    ElseIf converted = "12" Then
                        result += "C"
                    ElseIf converted = "13" Then
                        result += "D"
                    ElseIf converted = "14" Then
                        result += "E"
                    ElseIf converted = "15" Then
                        result += "F"
                    End If
                End If
            Catch ex As Exception
                Exit For
            End Try
        Next
        result = Reverse(result)
        Return result
    End Function
    Public Shared Function HexadecimalToBinary(ByVal numberToConvert As String) As String
        Dim result As String = ""
        For i = 0 To numberToConvert.Length - 1
            Dim toConvert As String = numberToConvert(i).ToString()
            If Not IsNumeric(toConvert) Then
                If toConvert = "A" Then
                    toConvert = "10"
                ElseIf toConvert = "B" Then
                    toConvert = "11"
                ElseIf toConvert = "C" Then
                    toConvert = "12"
                ElseIf toConvert = "D" Then
                    toConvert = "13"
                ElseIf toConvert = "E" Then
                    toConvert = "14"
                ElseIf toConvert = "F" Then
                    toConvert = "15"
                End If
            End If
            result = result + DecimalToBinary(toConvert)
        Next
        Return result
    End Function
    Public Shared Function DecimalToHexadecimal(ByVal numberToConvert As String) As String
        Return BinaryToHexadecimal(DecimalToBinary(numberToConvert))
    End Function
    Public Shared Function HexadecimalToDecimal(ByVal numberToConvert As String) As String
        Return BinaryToDecimal(HexadecimalToBinary(numberToConvert))
    End Function
    Public Shared Function CorrectNumber(ByVal numberToCorrect As String) As String
        numberToCorrect = numberToCorrect.Replace(" ", "")
        numberToCorrect = numberToCorrect.Replace(",", ".")
        Dim result As String = ""
        Dim result1 As String = ""
        If numberToCorrect.StartsWith("0") Or numberToCorrect.StartsWith("+0") Or numberToCorrect.StartsWith("-0") Then
            Dim startedZeros As Boolean = True
            For i = 0 To numberToCorrect.Length - 1
                Dim coso As Char = numberToCorrect(i)
                If coso.ToString() = "0" Then
                    If Not startedZeros Then
                        result1 += "0"
                    End If
                Else
                    If Not coso.ToString() = "0" And Not coso.ToString() = "+" And Not coso.ToString() = "-" Then
                        startedZeros = False
                        result1 += coso.ToString()
                    End If
                End If
            Next
        Else
            result1 = numberToCorrect
        End If
        Dim numbers() As String = {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9"}
        For i = 0 To result1.Length - 1
            Dim exist As Boolean = False
            Dim coso As Char = result1(i)
            Dim alreadyPoint As Boolean
            For j = 0 To numbers.Length - 1
                Dim altroCoso As Char = numbers(j)
                If coso = altroCoso Then
                    exist = True
                    Exit For
                ElseIf coso = "." And Not alreadyPoint Then
                    exist = True
                    alreadyPoint = True
                    Exit For
                End If
            Next
            If exist Or (i = 0 And result1(i).ToString() = "-") Or (i = 0 And result1(i).ToString() = "+") Then
                result += coso.ToString()
            End If
        Next
        If result = "" Then
            result = "0"
        End If
        If Not result.StartsWith("+") And Not result.StartsWith("-") Then
            result = "+" + result
        End If
        If Not result.Contains(".") Then
            result += ".0"
        End If
        Return result
    End Function
    Public Shared Function AdaptLength(ByVal numberToCorrect As String, ByVal length As Integer) As String
        If length > numberToCorrect.Length Then
            For i = 1 To length - numberToCorrect.Length
                numberToCorrect = "0" + numberToCorrect
            Next
        End If
        Return numberToCorrect
    End Function
    Public Shared Function Reverse(ByVal value As String) As String
        Dim arr() As Char = value.ToCharArray()
        Array.Reverse(arr)
        Return New String(arr)
    End Function
    Public Shared Function NoSign(ByVal number As String) As String
        number = CorrectNumber(number)
        number = number.Substring(1, number.Length - 1)
        Return "+" + number
    End Function
End Class