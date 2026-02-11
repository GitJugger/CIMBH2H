
#Region "NameSpaces "

Imports System.IO
Imports MaxGeneric
Imports System.Text
Imports MaxMiddleware
Imports System.Reflection
Imports System.Data.SqlClient

#End Region

Public Class Mandate

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()
    Private _DataBase As New MaxModule.DataBase()
    'Create Instances - Stop

    'Global Variable Declarations - Start
    Private _InputFileType As Short = 0
    Private _OrganizationId As Integer = 0
    Private _PaymentDate As String = Nothing
    Private _AccountNoCol As String = Nothing
    Private _InputFileName As String = Nothing
    Private _DebitAmountCol As String = Nothing
    Private _ReferenceNoCol As String = Nothing
    Private _BankOrgCodeCol As String = Nothing
    Private _FileBankOrgCode As String = Nothing
    Private _FileSettings As DataTable = Nothing
    'Global Variable Declarations - Stop

#End Region

#Region "Properties "

    Private ReadOnly Property GetFrequencyType(ByVal _PredefinedOption As [Enum]) As String
        Get
            Return Right(_PredefinedOption.ToString(), 2)
        End Get
    End Property


#End Region

#Region "Check Mandate Reference "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Check the mandate reference valid/available
    'Created        : 30/10/2008
    Public Function CheckMandateDetails(ByVal InputFileType As Short, ByVal OrganizationId As Integer,
        ByVal InputFileName As String, ByVal PaymentDate As String, ByVal FileDetails As DataSet, _
        ByVal InputFileId As Integer, ByRef FileErrors As DataTable) As Boolean

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim FileSettings As DataTable = Nothing
        Dim MandateDetails As DataRow = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim BankOrgCode As String = Nothing, SerialNo As Integer = 0
        Dim FrequencyType As String = Nothing, AccountNo As String = Nothing, MandateReference As String = Nothing
        Dim IsValidated As Boolean = False, RowIndex As Integer = 1, DebitAmount As Decimal = 0, FrequencyLimit As Decimal = 0
        'Variable Declarations - Stop

        Try

            'Get File Settings
            FileSettings = _Common.GetFileSettings(Helper.Inward, InputFileType, 0)

            'Get Column Names - Start
            Call _Common.GetFieldDescription(FileSettings, 0, PPS.PredefinedOptions. _
               Debit_Amount, _DebitAmountCol)
            Call _Common.GetFieldDescription(FileSettings, 0, PPS.PredefinedOptions. _
                Mandate_Reference, _ReferenceNoCol)
            Call _Common.GetFieldDescription(FileSettings, 0, PPS.PredefinedOptions. _
                Debit_Account_Number_DA, _AccountNoCol)
            Call _Common.GetFieldDescription(FileSettings, 0, PPS.PredefinedOptions. _
                Bank_Org_Code, _BankOrgCodeCol)
            'Get Column Names - Stop

            'Get Bank Org Code From File - Start
            BankOrgCode = clsGeneric.NullToString(FileDetails.Tables(
                Helper.Header).Rows(0)(_BankOrgCodeCol))
            'Get Bank Org Code From File - Stop

            'loop thro the File Contents - Start
            For Each _DataRow In FileDetails.Tables(Helper.Body).Rows

                'Get Values - Start
                AccountNo = clsGeneric.NullToString(_DataRow(_AccountNoCol))
                SerialNo = clsGeneric.NullToInteger(_DataRow(_Helper.ColSerialNo))
                MandateReference = clsGeneric.NullToString(_DataRow(_ReferenceNoCol))
                DebitAmount = clsGeneric.NullToInteger(_DataRow(_DebitAmountCol)) / 100
                'Get Values - Stop

                'Get Mandate Details - Start
                MandateDetails = GetMandateDetails(InputFileType, OrganizationId, AccountNo,
                    MandateReference, BankOrgCode)
                'Get Mandate Details - Stop

                'if mandate details available - Start
                If Not MandateDetails Is Nothing Then

                    'Get Values - Start
                    FrequencyType = MandateDetails(_Helper.ColMandateFrequency)
                    FrequencyLimit = MandateDetails(_Helper.ColMandateLimitAmount)
                    'Get Values - Stop

                    'if debit amount greater than frequency limit - Start
                    If DebitAmount > FrequencyLimit Then

                        'Update Error Log - Start
                        Call _Common.UpdateErrorTable(FileErrors, OrganizationId, InputFileName, Helper.Body, Helper.Numeric,
                            _DebitAmountCol, Helper._ErrorType.Mandate_Limt_Exceeded.ToString(), RowIndex)
                        'Update Error Log - Stop

                    Else

                        'If frequency Type Unlimited - Start
                        If Not FrequencyType = Helper.Unlimited Then

                            'Check Frequecny Limit - Start
                            If InvalidFrequencyLimit(InputFileType, InputFileId, SerialNo, AccountNo, MandateReference,
                                BankOrgCode, FrequencyType, FrequencyLimit) Then

                                'Update Error Log - Start
                                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, InputFileName, Helper.Body, Helper.Numeric,
                                    _DebitAmountCol, Helper._ErrorType.Mandate_Limt_Exceeded.ToString(), RowIndex)
                                'Update Error Log - Stop

                            End If
                            'Check Frequecny Limit - Stop

                        End If
                        'If frequency Type Unlimited - Stop

                    End If
                    'if debit amount greater than frequency limit - Stop

                Else

                    'Update Error Log - Start
                    Call _Common.UpdateErrorTable(FileErrors, _OrganizationId, _InputFileName, Helper.Body,
                        String.Empty, String.Empty, Helper._ErrorType.Invalid_Mandate.ToString(), RowIndex)
                    'Update Error Log - Stop

                End If
                'if mandate details available - Stop

                'increment row index
                RowIndex = RowIndex + 1

            Next
            'loop thro the File Contents - Stop

            Return True

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return False

        End Try

    End Function

#End Region

#Region "Validate Mandate Reference "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Check the mandate reference valid/available
    'Created        : 31/10/2008
    Private Function ValidateDetails(ByVal MandateFileDetails As DataRow, _
        ByVal MandateDetails As DataSet, ByRef FileErrors As DataTable, _
        ByVal LineIndex As Integer) As Boolean

        'Create Instance of Data Table/Row
        Dim _DataRow As DataRow = Nothing
        Dim _DataTable As DataTable = Nothing

        'Variable Declarations
        Dim BankOrgCode As String = Nothing
        Dim ReferenceNo As String = Nothing, AccountNo As String = Nothing
        Dim FrequencyLimit As Short = 0, FrequencyType As String = Nothing
        Dim FileReferenceNo As String = Nothing, FileAccountNo As String = Nothing
        Dim LimitAmount As Decimal = 0, DebitAmount As Decimal = 0, RowIndex As Integer = 1
        Dim ParamCondition As String() = Nothing, ParamConditionValue As String() = Nothing

        Try

            'Get Values - Start
            FileAccountNo = MandateFileDetails(_AccountNoCol)
            FileReferenceNo = MandateFileDetails(_ReferenceNoCol)
            'Get Values - Stop

            'Build Where Condition - Start
            ParamCondition = PPS.GetStringArray(_BankOrgCodeCol, _ReferenceNoCol, _AccountNoCol)
            ParamConditionValue = PPS.GetStringArray(_FileBankOrgCode, FileReferenceNo, FileAccountNo)
            'Build Where Condition - Stop

            'loop thro thro data set (Mandate & Mandate File Details) - Start
            For Each _DataTable In MandateDetails.Tables

                'loop thro the Mandate Details - Start
                For Each _DataRow In _DataTable.Rows

                    AccountNo = clsGeneric.NullToString(_DataRow(_Helper.MandateAccountNo))
                    ReferenceNo = clsGeneric.NullToString(_DataRow(_Helper.MandateReferenceNo))
                    BankOrgCode = clsGeneric.NullToString(_DataRow(_Helper.MandateBankOrgCode))

                    'if reference no/account no in mandate file and mandate table matches - start
                    If ReferenceNo = FileReferenceNo.Trim() And AccountNo = FileAccountNo.Trim() _
                        And BankOrgCode = _FileBankOrgCode.Trim() Then

                        'Get Mandate Details - Start
                        FrequencyType = clsGeneric.NullToString(_DataRow(_Helper.ColMandateFrequency))
                        LimitAmount = clsGeneric.NullToDecimal(_DataRow(_Helper.ColMandateLimitAmount))
                        FrequencyLimit = clsGeneric.NullToShort(_DataRow(_Helper.MandateFrequencyLimit))
                        'Get Mandate Details - Stop

                        'get Billing Debit Amount
                        DebitAmount = _Helper.StringToDecimal(MandateFileDetails(_DebitAmountCol))

                        'Check Limit Frequency - Start
                        Call CheckLimitFrequency(FrequencyType, FrequencyLimit, LimitAmount, _
                            DebitAmount, LineIndex, ParamCondition, ParamConditionValue, FileErrors)
                        'Check Limit Frequency - Stop

                        Return True

                    End If
                    'if reference no/account no in mandate file and mandate table matches - stop

                    'increment row index
                    RowIndex = RowIndex + 1

                Next
                'loop thro the Mandate Details - Stop

            Next
            'loop thro thro data set (Mandate & Mandate File Details) - Stop

            Return False

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return False

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Mandate Frequency Limit Checking "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Check the frequency limit
    'Created        : 31/10/2008
    Private Sub CheckLimitFrequency(ByVal FrequencyType As String, _
        ByVal FrequencyLimit As Short, ByVal LimitAmount As Decimal, _
        ByVal FileDebitAmount As Decimal, ByVal LineIndex As Integer, _
        ByVal ParamCondition As String(), ByVal ParamConditionValue As String(), _
        ByRef FileErrors As DataTable)

        'Variable Declarations
        Dim SQLStatement As String = Nothing, DebitAmount As Decimal = 0

        Try

            'if frequency type unlimited and Debit Amount greater than Limit Amount
            If FrequencyType = GetFrequencyType(PPS.FrequencyType.Unlimited_UN) _
                And FileDebitAmount > LimitAmount Then

                'Update Error Log - Start
                Call _Common.UpdateErrorTable(FileErrors, _OrganizationId, _InputFileName, _
                    Helper.Body, PPS.DataType.Numeric.ToString(), _
                    _DebitAmountCol, Helper._ErrorType.Mandate_Limt_Exceeded.ToString(), _
                        LineIndex)
                'Update Error Log - Stop

                'if frequency type monthly and Debit Amount > than check Limit Amount for given payment month
            ElseIf FrequencyType = GetFrequencyType(PPS.FrequencyType.Monthly_MY) Then

                'build sql statement - Start
                SQLStatement = MandateCheckSQLBuilder(FrequencyType, _
                    ParamCondition, ParamConditionValue)
                'build sql statement - Stop

                'Get Total Debit Amount for given Payment Month & Year - Start
                DebitAmount = clsGeneric.NullToDecimal(_DataBase.GetValue(SQLStatement))
                'Get Total Debit Amount for given Payment Month & Year - Stop

                'if debit amount already reached limit Amount
                If DebitAmount = LimitAmount Then

                    'Update Error Log - Start
                    Call _Common.UpdateErrorTable(FileErrors, _OrganizationId, _InputFileName, _
                        Helper.Body, PPS.DataType.Numeric.ToString(), _
                        _DebitAmountCol, Helper._ErrorType.Mandate_Limt_Exceeded.ToString(), _
                            LineIndex)
                    'Update Error Log - Stop

                    'if the total debit amount plus file debit amount exceeds Limit Amount
                ElseIf (DebitAmount + FileDebitAmount) > LimitAmount Then

                    'Update Error Log - Start
                    Call _Common.UpdateErrorTable(FileErrors, _OrganizationId, _InputFileName, _
                        Helper.Body, PPS.DataType.Numeric.ToString(), _
                        _DebitAmountCol, Helper._ErrorType.Mandate_Limt_Exceeded.ToString(), _
                            LineIndex)
                    'Update Error Log - Stop

                End If

            End If

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub


#End Region

#Region "Mandate Checker SQL Builder "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Mandate Checker SQL Builder 
    'Created        : 02/11/2008
    Private Function MandateCheckSQLBuilder(ByVal FrequencyType As String, _
        ByVal ParamCondition As String(), ByVal ParamConditionValue As String()) As String

        'Variable Declarations
        Dim TableName As String = Nothing, PaymentMonth As Short = 0, PaymentYear As Short = 0
        Dim SQLStatement As String = Nothing, Index As Short = 0, SQLWhereCondition As String = Nothing

        Try

            'Build Table Name - Start
            TableName = "dbo" & _Helper.AddDot & _Helper.AddSquareBracket(_InputFileType & "_" _
                & PPS.ContentType.Body.ToString())
            'Build Table Name - Stop

            'Build SQL Statement - Start
            SQLStatement = "SELECT ISNULL(SUM(CONVERT(DECIMAL(" & _Helper.CurrencyLength
            SQLStatement &= _Helper.AddComma & _Helper.CurrencyRound & ")" & _Helper.AddComma & " CAST(" & TableName
            SQLStatement &= _Helper.AddDot & _Helper.AddSquareBracket(_DebitAmountCol) & " AS INT) / 100.00)),0)"
            SQLStatement &= " FROM " & _Helper.FileDetailsTable & " WITH (NOLOCK) INNER JOIN " & TableName
            SQLStatement &= " ON " & _Helper.FileDetailsTable & _Helper.AddDot & _Helper.AddSquareBracket(_Helper.ColFileId)
            SQLStatement &= " = " & TableName & _Helper.AddDot & _Helper.AddSquareBracket(_Helper.ColFileId)
            SQLStatement &= " AND " & _Helper.FileDetailsTable & _Helper.AddDot & _Helper.OrganizationId & " = " & _OrganizationId
            'Build SQL Statement - Stop

            'if frequency type is monthly - Start
            If FrequencyType = Right(PPS.FrequencyType.Monthly_MY.ToString(), 2) Then
                PaymentYear = Convert.ToDateTime(_PaymentDate).Year
                PaymentMonth = Convert.ToDateTime(_PaymentDate).Month
                SQLStatement &= " AND DATEPART(MONTH" & _Helper.AddComma & _Helper.FileDetailsTable & _Helper.AddDot
                SQLStatement &= _Helper.FilePaymentDate & ") = " & PaymentMonth
                SQLStatement &= " AND DATEPART(YEAR" & _Helper.AddComma & _Helper.FileDetailsTable & _Helper.AddDot
                SQLStatement &= _Helper.FilePaymentDate & ") = " & PaymentYear
            End If
            'if frequency type is monthly - Stop

            'loop thro the Where Condition Array - Start
            For Index = 0 To ParamCondition.GetUpperBound(0)
                'Build SQL Where Condition - Start
                SQLWhereCondition &= " AND " & _Helper.AddSquareBracket( _
                       clsGeneric.NullToString(ParamCondition(Index)))
                SQLWhereCondition &= " = " & _Helper.AddQuotes( _
                    clsGeneric.NullToString(ParamConditionValue(Index)))
                'Build SQL Where Condition - Stop
            Next
            'loop thro the Where Condition Array - Stop

            Return SQLStatement & SQLWhereCondition

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        End Try

    End Function

#End Region

#Region "Get Mandate Details "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Get Mandate Details
    'Created        : 02/11/2008
    Public Function GetMandateDetails(ByVal FileTypeId As Short, ByVal OrganizationId As Integer,
        ByVal AccountNo As String, ByVal MandateRef As String, ByVal BankOrgCode As String) As DataRow

        'Create Instances
        Dim MandateDetails As DataSet = Nothing

        'Variable Declarations
        Dim SqlStatement As String = Nothing

        Try

            'Build Sql Statement - Start
            SqlStatement = _Helper.SqlGetMandateDetails & FileTypeId
            SqlStatement &= clsGeneric.AddComma() & OrganizationId
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(MandateRef)
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(AccountNo)
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(BankOrgCode)
            'Build Sql Statement - Stop

            'Get mandate Details
            MandateDetails = _DataBase.GetDataSet(SqlStatement)

            'Get Mandate Details as Data Row - Start
            If MandateDetails.Tables(0).Rows.Count > 0 Then
                Return MandateDetails.Tables(0).Rows(0)
            ElseIf MandateDetails.Tables(1).Rows.Count > 0 Then
                Return MandateDetails.Tables(1).Rows(0)
            End If
            'Get Mandate Details as Data Row - Stop

            Return Nothing

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Check Frequency Limit "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Get Mandate Details
    'Created        : 02/11/2008
    Private Function InvalidFrequencyLimit(ByVal FileTypeId As Short, ByVal InputFileId As Integer,
        ByVal SerialNo As Integer, ByVal AccountNo As String, ByVal MandateRef As String,
        ByVal BankOrgCode As String, ByVal FrequencyType As String, ByVal FrequencyLimit As Decimal) As Boolean

        'Variable Declarations
        Dim SqlStatement As String = Nothing

        Try

            'Build Sql Statement - Start
            SqlStatement = _Helper.SqlCheckMandateFrequency & FileTypeId
            SqlStatement &= clsGeneric.AddComma() & InputFileId
            SqlStatement &= clsGeneric.AddComma() & SerialNo
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(AccountNo)
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(MandateRef)
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(BankOrgCode)
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(FrequencyType)
            SqlStatement &= clsGeneric.AddComma() & FrequencyLimit
            'Build Sql Statement - Stop

            Return Convert.ToBoolean(clsGeneric.NullToShort(_DataBase.GetValue(SqlStatement)))

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return True

        End Try

    End Function

#End Region

End Class
