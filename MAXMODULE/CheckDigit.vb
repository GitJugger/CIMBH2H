Imports MaxGeneric
Imports System.Configuration

Public Class CheckDigit

#Region "Assigned Weight Properties "

    Private ReadOnly Property AssignedWeight_RHB() As String
        Get
            Return "6543298765432"
        End Get
    End Property

    Private ReadOnly Property AssignedWeight_EPF() As String
        Get
            Return "32765432"
        End Get
    End Property

    Private ReadOnly Property AssignedWeight_IRB() As String
        Get
            Return "98765432"
        End Get
    End Property

#End Region

#Region "SOCSO Properties "

    Private ReadOnly Property SOCSO_ZoneValue(ByVal SOCSO_Zone As String) As String()
        Get
            Select Case SOCSO_Zone
                Case "A"
                    Return clsGeneric.SplitString("31,36,37,38", ",")
                Case "B"
                    Return clsGeneric.SplitString("32,33,34,35,39", ",")
                Case "C"
                    Return clsGeneric.SplitString("51,52", ",")
                Case "D"
                    Return clsGeneric.SplitString("41,42,43,44,45,61,62,63,64,65", ",")
                Case "E"
                    Return clsGeneric.SplitString("11,12,13,14,15,21,22,23", ",")
                Case "F"
                    Return clsGeneric.SplitString("71,72,73,74,75,76,77,80,81,82,83,84,85,86,87,88,89,91,92,93,94,95,96,97,98,99", ",")
                Case Else
                    Return Nothing
            End Select
        End Get
    End Property

    Private ReadOnly Property SOCSO_ZoneNoValid(ByVal ZoneNum As Short, _
        ByVal SocsoZoneValue As String()) As Boolean
        Get
            Dim Index As Integer = 0
            For Index = 0 To SocsoZoneValue.GetUpperBound(0)
                If ZoneNum = clsGeneric.NullToShort(SocsoZoneValue(Index)) Then
                    Return True
                End If
            Next
            Return False
        End Get
    End Property

    Private ReadOnly Property SOCSO_CheckDigitTable() As String
        Get
            Return "BFKMPVWXYZA"
        End Get
    End Property

#End Region

#Region "IRB Employee Check Digit "

    'Purpose        : IRB Employee Check Digit 
    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Created        : 11/04/2009
    Public Function CheckDigit_IRB(ByVal EmployeeIrbNumber As String) As Boolean

        'Variable Declarations - Start
        Dim IRBModulus As Short = 0, IRBCheckDigit As Short = 0
        Dim IRB8Digit As String = Nothing, Index As Integer = 0, IRBDigit As Short = 0
        Dim IRBDigitTotal As Short = 0, IRBQuotient As Short = 0, IRBReminder As Integer = 0
        'Variable Declarations - Stop

        Try

            'Get IRB 8 Digits from employee IRB no
            IRB8Digit = Left(EmployeeIrbNumber, 8)

            'Loop thro the IRB 8 Digits - Start
            For Index = 1 To Len(AssignedWeight_IRB)

                'get the repective index value of IRB 8 digits
                IRBDigit = clsGeneric.NullToShort(Mid(IRB8Digit, Index, 1))

                'multiply by IRB Assigned Weight Index
                IRBDigit *= clsGeneric.NullToShort(Mid(AssignedWeight_IRB, Index, 1))

                'Build IRB Digit Total
                IRBDigitTotal += IRBDigit

            Next
            'Loop thro the IRB 8 Digits - Stop

            'Get IRB Quotient
            IRBQuotient = clsGeneric.NullToShort(Math.DivRem(IRBDigitTotal, 11, IRBReminder))

            'Get Modulus Value
            IRBModulus = clsGeneric.NullToShort(IRBDigitTotal - (IRBQuotient * 11))

            'Get IRB Check Digit - Start
            IRBCheckDigit = clsGeneric.NullToShort(11 - IRBModulus)
            IRBCheckDigit = clsGeneric.NullToShort(IIf(IRBCheckDigit = 11, 0, IRBCheckDigit))
            'Get IRB Check Digit - Stop

            'if check digit matches - Start
            If IRBCheckDigit = Right(EmployeeIrbNumber, 2) Then
                Return True
            End If
            'if check digit matches - Stop

            Return False

        Catch ex As Exception

            Return False

        End Try

    End Function

#End Region

#Region "RHB Account Check Digit "

    '****************************************************************************************************
    'Purpose        : To Validate RHB Account Number Check Digit
    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Created        : 22/11/2007
    '*****************************************************************************************************
    Public Function CheckDigit_RHB(ByVal AccountNumber_RHB As String) As Boolean

        'Variable Declarations
        Dim Counter As Int16, AccountNumber As Int16, AccountWeight As Int16
        Dim CheckDigit As Int16, AccountReminder As Int16, AccountMultiple As Int16
        Dim AccountBalance As Int16, AccountTotal As Int16, AccountCheckDigit As Int16

        Try

            If IsNumeric(AccountNumber_RHB) Then

                For Counter = 1 To 13

                    'Get Each Digit of the Account No
                    AccountNumber = Mid(AccountNumber_RHB, Counter, 1)
                    'Get Each Digit of the Weight Assigned
                    AccountWeight = Mid(AssignedWeight_RHB, Counter, 1)
                    'Get the value By Multiplying Account No and Weight Assigned
                    AccountMultiple = AccountNumber * AccountWeight
                    'Sum the Result from Above
                    AccountTotal = AccountTotal + AccountMultiple

                Next

                'Get the Mod of the Total With 11 
                AccountReminder = AccountTotal Mod 11

                'Deduct The Remaining Balance From 10
                AccountBalance = 10 - AccountReminder

                'Get the Last Digit From Above Result, Which Shall be the Check Digit
                CheckDigit = Right(AccountBalance, 1)

                'Get Account Check Digit
                AccountCheckDigit = Right(AccountNumber_RHB, 1)

                'If Check Digit Matches
                If CheckDigit = AccountCheckDigit Then
                    Return True
                    'If Check Digit does not match
                Else
                    Return False
                End If

            Else

                Return False

            End If

        Catch ex As Exception

            Return False

        Finally

            'Force Garbage Collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "EPF Employer Check Digit "

    'Purpose        : EPF Check Digit 
    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Created        : 26/05/2008
    Public Function CheckDigit_EPF(ByVal EmployerEpfNumber As String) As Boolean

        'Variable Declarations
        Dim EpfBalance As Short = 0, EpfCheckDigit As Short = 0
        Dim Counter As Short = 0, EpfDigit As Short = 0, EpfWeight As Short = 0
        Dim EpfMultiple As Short = 0, EpfCalTotal As Short = 0, EpfReminder As Short = 0

        Try

            If FormHelp.IsBlank(AssignedWeight_EPF) Then
                Return False
            End If

            'loop thro the first 8 digits Employer Epf Number - Start
            For Counter = 1 To 8
                'Get Each Epf Number Digit from left
                EpfDigit = Mid(EmployerEpfNumber, Counter, 1)
                'Get Each Epf Assigned Weight Digit from left
                EpfWeight = Mid(AssignedWeight_EPF, Counter, 1)
                'Get the value By Multiplying Account No and Weight Assigned
                EpfMultiple = EpfDigit * EpfWeight
                'Sum the Result from Above
                EpfCalTotal = EpfCalTotal + EpfMultiple
            Next
            'loop thro the first 8 digits Employer Epf Number - Stop

            'Get the Reminder of Total by 11
            EpfReminder = EpfCalTotal Mod 11

            'Deduct 11 from the reminder
            EpfBalance = 11 - EpfReminder

            'Prepare Check Digit
            EpfCheckDigit = IIf(EpfBalance > 9, 0, EpfBalance)

            'if check digit matches
            If EpfCheckDigit = Right(EmployerEpfNumber, 1) Then
                Return True
            End If

            Return False

        Catch ex As Exception

            Return False

        End Try

    End Function

#End Region

#Region "Socso Employer Check Digit "

    'Purpose        : SOCSO Check Digit 
    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Created        : 26/05/2008
    Public Function CheckDigit_SOCSO(ByVal EmployerSocsoNumber As String) As Boolean

        'Variable Declarations - Start
        Dim SocsoZoneAlph As String = Nothing, SocsoZoneNum As Short = 0, SocsoCheckDigit As String = Nothing
        Dim IsSocsoZoneValid As Boolean = False, ComputCheckTotal As Integer = 0, SocsoThirdDigit As Short = 0
        Dim SocsoZoneValue As String() = Nothing, CheckTotalReminder As Short = 0, CheckDigitPointer As Short = 0
        'Variable Declarations - Stop

        Try

            'Get Socso Zone Alphabet
            SocsoZoneAlph = clsGeneric.NullToString(Mid(EmployerSocsoNumber, 1, 1))

            'Get Socso Zone Number  
            SocsoZoneNum = clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 2, 2))

            'Get Socso 3rd Digit
            SocsoThirdDigit = clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 4, 1))

            'Get Zone Value as array
            SocsoZoneValue = SOCSO_ZoneValue(SocsoZoneAlph)

            'Get Zone Valid Status
            IsSocsoZoneValid = SOCSO_ZoneNoValid(SocsoZoneNum, SocsoZoneValue)

            'If Valid Zone and Third Digit Zero
            If IsSocsoZoneValid Then

                'Calculate Compute Check Total - Start
                If SocsoThirdDigit = 0 Then
                    ComputCheckTotal = clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 2, 1)) * 64
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 3, 1)) * 32
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 5, 1)) * 16
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 6, 1)) * 8
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 7, 1)) * 4
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 8, 1)) * 2
                Else
                    ComputCheckTotal = clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 2, 1)) * 128
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 3, 1)) * 64
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 4, 1)) * 32
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 5, 1)) * 16
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 6, 1)) * 8
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 7, 1)) * 4
                    ComputCheckTotal += clsGeneric.NullToShort(Mid(EmployerSocsoNumber, 8, 1)) * 2
                End If
                'Calculate Compute Check Total - Sop

                'Divide Check Total by 11
                CheckTotalReminder = clsGeneric.NullToShort(ComputCheckTotal Mod 11)

                'Get Check Digit Pointer
                CheckDigitPointer = clsGeneric.NullToShort(11 - CheckTotalReminder)

                'Get Check Digit from SOCSO Check Digit Table
                SocsoCheckDigit = Mid(SOCSO_CheckDigitTable, CheckDigitPointer, 1)

                'if employer socso number Check Digit matches - Start
                If SocsoCheckDigit = Right(EmployerSocsoNumber, 1) Then
                    Return True
                End If
                'if employer socso number Check Digit matches - Stop

            End If
            'Check if Valid Zone - Stop

            Return False

        Catch ex As Exception

            Return False

        End Try

    End Function

#End Region

End Class

