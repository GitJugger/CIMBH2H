#Region "NameSpaces "

Imports System.IO
Imports MaxGeneric
Imports System.Text
Imports MaxMiddleware
Imports System.Reflection
Imports System.Data.SqlClient
Imports System.Threading
Imports System.Globalization

#End Region

Public Class Common

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper
    Private _Generic As New Generic
    Private _DataBase As New MaxModule.DataBase
    'Create Instances - Stop

#End Region

#Region "Data Type Validator "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Data Type Validator
    'Created        : 19/03/2008
    Public Sub DataTypeValidator(ByVal OrganizationId As Integer, ByVal FileName As String,
        ByVal ContentType As String, ByVal DataType As Short, ByVal FielDesc As String,
        ByVal FileLine As Integer, ByVal DataValue As String, ByRef FileErrors As DataTable)

        Select Case DataType

            Case PPS.DataType.Numeric

                'if Field Value not numeric - Start
                If Not IsNumeric(clsGeneric.NullToString(DataValue)) Then

                    'Update Error Log - Start
                    Call UpdateErrorTable(FileErrors, OrganizationId, FileName, ContentType,
                        DataType, FielDesc, Helper._ErrorType.Invalid_Data.ToString(), FileLine)
                    'Update Error Log - Stop

                End If
                'if Field Value not numeric - Stop

        End Select

    End Sub

#End Region

#Region "Check Mandatory Field "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Mandatory Check
    'Created        : 19/03/2008
    Public Sub CheckMandatory(ByVal OrganizationId As Integer, ByVal FileName As String,
        ByVal ContentType As String, ByVal DataType As Short, ByVal FielDesc As String,
        ByVal FileLine As Integer, ByVal DataValue As String, ByVal FieldMandatory As Boolean,
        ByRef FileErrors As DataTable)

        'if field Value Mandatory And Blank - Start
        If FieldMandatory And FormHelp.IsBlank(DataValue) Then

            'Update Error Log - Start
            Call UpdateErrorTable(FileErrors, OrganizationId, FileName, ContentType,
                DataType, FielDesc, Helper._ErrorType.Mandatory_Field.ToString(), FileLine)
            'Update Error Log - Stop

        End If
        'if field Value Mandatory And Blank - Stop

    End Sub

#End Region

#Region "Option Type Validator "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Option Type Validator
    'Created        : 28/09/2012
    Public Sub OptionTypeValidator(ByVal OrganizationId As Integer, ByVal FileName As String,
        ByVal ContentType As String, ByVal DataType As Short, ByVal FieldDesc As String,
        ByVal FileLine As Integer, ByVal OptionType As Short, ByVal OptionValue As String,
        ByRef FileErrors As DataTable)

        Select Case OptionType

            Case PPS.PredefinedOptions.Pay_Amount_AM,
                PPS.PredefinedOptions.Debit_Amount

                'if not numeric - Start
                If Not IsNumeric(OptionValue) Then

                    'Update Error Log - Start
                    Call UpdateErrorTable(FileErrors, OrganizationId, FileName, ContentType, DataType,
                        FieldDesc, Helper._ErrorType.Invalid_Amount.ToString(), FileLine)
                    'Update Error Log - Stop

                End If
                'if not numeric - Stop

        End Select

    End Sub
 
#End Region

#Region "Get Match Field "

    'Author         : Vasantha Ramakrishna - T-Melmax Sdn Bhd
    'Purpose        : Get Match Field 
    'Created        : 29/11/2013
    Public Function GetMatchField(ByVal OrganizationId As Integer,
        ByVal FieldMatch As Short, ByVal DefaultValue As String,
        ByVal FieldValue As String, ByVal FieldUseIfBlank As Short) As String

        'Build Sql Statement - Start
        Dim SqlStatement As String = Helper.SqlGetMatchField & FieldMatch
        SqlStatement &= clsGeneric.AddComma() & OrganizationId
        SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(DefaultValue)
        SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(FieldValue)
        SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(FieldUseIfBlank)
        'Build Sql Statement - Stop

        'Return Match Field
        Return clsGeneric.NullToString(_DataBase.GetValue(SqlStatement))

    End Function

#End Region

#Region "Error Table "

    'Author         : Sujith & EU - T-Melmax Sdn Bhd
    'Purpose        : Write to Error Table
    'Created        : 18/03/2008
    Public Sub UpdateErrorTable(ByRef FileErrors As DataTable, _
        ByVal ParamArray ErrorDesc As String())

        Dim _DataRow As DataRow = Nothing

        _DataRow = FileErrors.NewRow
        _DataRow(_Helper.ErrorOrgId) = ErrorDesc(0)
        _DataRow(_Helper.ErrorFileName) = ErrorDesc(1)
        _DataRow(_Helper.ErrorContentType) = ErrorDesc(2)
        _DataRow(_Helper.ErrorDataType) = ErrorDesc(3)
        _DataRow(_Helper.ErrorFieldDesc) = ErrorDesc(4)
        _DataRow(_Helper.ErrorDesc) = ErrorDesc(5)
        _DataRow(_Helper.ErrorLine) = ErrorDesc(6)
        FileErrors.Rows.Add(_DataRow)

    End Sub

#End Region

#Region "Error Table to Log "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Error Table to Log File
    'Created        : 18/03/2008

    Public Sub LogFileErrors(ByVal OrganizationId As String, _
        ByVal FileName As String, ByVal FileErrors As DataTable, _
            ByVal FileTypeErrFolder As String, ByVal InputFileType_Id As Short, _
            ByVal Orgcode As String)

        'Create Instance of Data Row/column
        Dim _DataRow As DataRow = Nothing
        Dim _DataColumn As DataColumn = Nothing

        'Create Instance of String Builder
        Dim _StringBuilder As New StringBuilder

        'Variables
        Dim ErrorDesc As String = Nothing

        Try

            If File.Exists(FileName) Then
                'Move File to Error Folder
                Call File.Move(FileName, FileTypeErrFolder & _Helper.RemoveFileExtn(FileName, True) & _
                    _Helper.AddUnderscore & _Helper.DateTimeBuilder(PPS.PredefinedOptions.Creation_Date_DDMMYYYY) & _
                    _Helper.DateTimeBuilder(PPS.PredefinedOptions.Creation_Time_HHMMSS) & _
                     Path.GetExtension(FileName))
            End If

            'Get File Name Without extension and path
            FileName = OrganizationId & _Helper.AddUnderscore & _Helper.RemoveFileExtn(FileName, True)

            'loop thro the error table rows - start
            For Each _DataRow In FileErrors.Rows

                ErrorDesc = "Error: " & clsGeneric.NullToString(_DataRow(_Helper.ErrorDesc))
                ErrorDesc &= " Field: " & clsGeneric.NullToString(_DataRow(_Helper.ErrorFieldDesc))
                ErrorDesc &= " Content: " & clsGeneric.NullToString(_DataRow(_Helper.ErrorContentType))
                ErrorDesc &= " Data Type: " & clsGeneric.NullToString(_DataRow(_Helper.ErrorDataType))
                ErrorDesc &= " Line: " & clsGeneric.NullToString(_DataRow(_Helper.ErrorLine))

                'add error desc to string builder
                _StringBuilder.AppendLine(ErrorDesc)

            Next
            'loop thro the error table rows - stop

            'Create Log File
            Call _Helper.CreateLog(FileName, True, _StringBuilder.ToString(), _
                Helper._ErrorType.Validation, InputFileType_Id, OrganizationId, Orgcode)


        Finally

            'force garbage collection 
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Shell Program "

    'Author         : Sujith & EU - T-Melmax Sdn Bhd
    'Purpose        : Shell Program
    'Created        : 19/03/2008
    Public Function ShellExecute(ByVal UseShellExecute As Boolean, _
        ByVal ProgramName As String, ByVal CommandArgs As String) As Boolean

        'Create Instance of Process Object
        Dim _Process As Process = Nothing

        'Create Instance if Process info Object
        Dim _ProcessStartInfo As ProcessStartInfo = Nothing

        Try
            _ProcessStartInfo = New ProcessStartInfo()
            _ProcessStartInfo.UseShellExecute = UseShellExecute
            _ProcessStartInfo.FileName = ProgramName
            _ProcessStartInfo.Arguments = CommandArgs

            _Process = Process.Start(_ProcessStartInfo)
            _Process.WaitForExit()

            If Not _Process.HasExited Then
                _Process.Kill()
            End If

            Return True

        Finally

            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Get File Settings "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get File Settings
    'Created        : 19/03/2008
    Public Function GetFileSettings(ByVal FileType As String, _
        ByVal FileTypeId As Short, ByVal ContentType As Short) As DataTable

        Try

            'build SQL Statement - Start
            Dim SQLStatement As String = _Helper.SqlGetFileSettings & clsGeneric.AddQuotes(FileType)
            SQLStatement &= clsGeneric.AddComma() & FileTypeId
            SQLStatement &= clsGeneric.AddComma() & Helper.Zero
            'build SQL Statement - Stop

            'Get File Settings
            Dim FileSettings As DataTable = GetData(SQLStatement)

            'If content Type Available - Start
            If ContentType > 0 Then

                'Get Requested Content Type Rows - Start
                FileSettings = DataHelp.GetMatchingRows(FileSettings, _
                    _Helper.ContentType, ContentType, Nothing)
                'Get Requested Content Type Rows - Stop

            End If
            'If content Type Available - Stop

            Return FileSettings

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Get File Settings As DataSet"

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get File Settings
    'Created        : 19/03/2008
    Public Function GetFileSettingsDataSet(ByVal FileType As String, _
        ByVal FileTypeId As Short) As DataSet

        'Declare Instances - Start
        Dim FileSettings As New DataTable
        Dim BodySettings As New DataTable
        Dim FooterSettings As New DataTable
        Dim HeaderSettings As New DataTable
        Dim TotalFileSettings As New DataSet
        Dim BodyTrailerSettings As New DataTable
        'Declare Instances - Stop

        Try

            'build SQL Statement - Start
            Dim SQLStatement As String = _Helper.SqlGetFileSettings & " '" _
                & FileType & "'," & FileTypeId & ",0"
            'build SQL Statement - Stop

            'Get the File Settings
            FileSettings = GetData(SQLStatement)

            'Get Header Content Type Rows - Start
            HeaderSettings = DataHelp.GetMatchingRows(FileSettings, _
                _Helper.ContentType, PPS.ContentType.Header, Nothing)
            'Get Header Content Type Rows - Stop

            'Get Body Content Type Rows - Start
            BodySettings = DataHelp.GetMatchingRows(FileSettings, _
                _Helper.ContentType, PPS.ContentType.Body, Nothing)
            'Get Body Content Type Rows - Stop

            'Get BodyTrailer Content Type Rows - Start
            BodyTrailerSettings = DataHelp.GetMatchingRows(FileSettings, _
                _Helper.ContentType, PPS.ContentType.Body_Trailer, Nothing)
            'Get BodyTrailer Content Type Rows - Stop

            'Get Footer Content Type Rows - Start
            FooterSettings = DataHelp.GetMatchingRows(FileSettings, _
                _Helper.ContentType, PPS.ContentType.Footer, Nothing)
            'Get Footer Content Type Rows - Stop

            'Add tables to DataSet - Start
            TotalFileSettings.Tables.Add(HeaderSettings)
            TotalFileSettings.Tables.Add(BodySettings)
            TotalFileSettings.Tables.Add(FooterSettings)
            TotalFileSettings.Tables.Add(BodyTrailerSettings)
            'Add tables to DataSet - Stop

            'Assign Table Name - Start
            TotalFileSettings.Tables(1).TableName = PPS.ContentType.Body.ToString()
            TotalFileSettings.Tables(0).TableName = PPS.ContentType.Header.ToString()
            TotalFileSettings.Tables(2).TableName = PPS.ContentType.Footer.ToString()
            TotalFileSettings.Tables(3).TableName = PPS.ContentType.Body_Trailer.ToString()
            'Assign Table Name - Stop

            Return TotalFileSettings

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Filler "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Filler Function
    'Created        : 19/03/2008
    Public Function StringFiller(ByVal TexttoFill As String, _
        ByVal FillerType As Short, ByVal FillerChar As Short, _
        ByVal StartPosition As Short, ByVal EndPosition As Short) As String

        TexttoFill = MaxMiddleware.Helper.StringFiller(clsGeneric.NullToString(TexttoFill), _
            _Helper.GetTextLength(StartPosition, EndPosition), FillerType, _
                Convert.ToChar(FillerChar).ToString())

        Return TexttoFill

    End Function

#End Region

#Region "Filler "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Filler Function
    'Created        : 19/03/2008
    Public Function TextFiller(ByVal TexttoFill As String, _
        ByVal FillerType As Short, ByVal FillerChar As String, _
        ByVal StartPosition As Short, ByVal EndPosition As Short) As String

        TexttoFill = MaxMiddleware.Helper.StringFiller(TexttoFill, _
            _Helper.GetTextLength(StartPosition, EndPosition), FillerType, _
                FillerChar)

        Return TexttoFill

    End Function

#End Region

#Region "Create File "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Create File Function
    'Created        : 19/03/2008
    Public Function CreateFile(ByVal FileName As String, _
        ByVal FileContents As String) As Boolean

        'Create Instance of Stream Writer
        Dim _StreamWriter As StreamWriter = Nothing

        Try

            _StreamWriter = New StreamWriter(FileName)
            _StreamWriter.Write(FileContents)

            If File.Exists(FileName) Then
                Return True
            End If

            Return False

        Finally

            If Not _StreamWriter Is Nothing Then
                _StreamWriter.Close()
                _StreamWriter = Nothing
            End If

        End Try

    End Function

#End Region

#Region "Add Values to Required Data Table "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Add Required Data
    'Created        : 29/03/2008
    Public Function AddRequiredData(ByVal RequiredData As DataTable, ByVal ContentType As Short,
        ByVal PredefinedOption As Short, ByVal FieldValue As String, ByVal FieldDesc As String,
        ByVal DataType As Short) As DataRow

        'Create Instance of Data Row
        Dim _DataRow As DataRow = Nothing

        Try

            _DataRow = RequiredData.NewRow
            _DataRow(_Helper.ReqDataType) = DataType
            _DataRow(_Helper.ReqFieldDesc) = FieldDesc
            _DataRow(_Helper.ReqFileValue) = FieldValue
            _DataRow(_Helper.ReqPredefined) = PredefinedOption
            _DataRow(_Helper.ReqContentType) = ContentType

            Return _DataRow

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Get Input Field Description "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Input Field Description for Input Field Id
    'Created        : 18/10/2008
    Public Sub GetFieldDescription(ByVal InputFileSettings As DataTable, _
        ByVal InputField As Short, ByVal PredefinedOption As Short, _
            ByRef FieldDescription As String)

        'Create Instance of Data Row
        Dim _DataRow As DataRow = Nothing

        Try

            'Loop thro the Input File Settings - Start
            For Each _DataRow In InputFileSettings.Rows
                If InputField = _DataRow(_Helper.FieldId) And InputField > 0 Then
                    FieldDescription = _DataRow(_Helper.FieldDesc)
                    Exit For
                ElseIf PredefinedOption = _DataRow(_Helper.PreDefined) And PredefinedOption > 0 Then
                    FieldDescription = _DataRow(_Helper.FieldDesc)
                    Exit For
                End If
            Next
            'Loop thro the Input File Settings - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub


#End Region

#Region "Get Input Field Row "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Input Field Row for Input Field Id
    'Created        : 18/10/2008
    Public Function GetFieldRow(ByVal InputFileSettings As DataTable, _
        ByVal InputField As Short, ByVal PredefinedOption As Short) As DataRow

        'Create Instance of Data Row
        Dim _DataRow As DataRow = Nothing

        Try

            'Loop thro the Input File Settings - Start
            For Each _DataRow In InputFileSettings.Rows
                If InputField = _DataRow(_Helper.FieldId) And InputField > 0 Then
                    Return _DataRow
                ElseIf PredefinedOption = _DataRow(_Helper.PreDefined) And PredefinedOption > 0 Then
                    Return _DataRow
                End If
            Next
            'Loop thro the Input File Settings - Stop

            Return Nothing

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function


#End Region

#Region "Generate Unique Reference "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Generate Unique Reference No
    'Created        : 18/10/2008
    Public Function GetUniqueReferenceNo(ByVal StartPosition As Short, _
        ByVal EndPosition As Short, ByVal RowIndex As Integer) As String

        'Variable Declarations
        Dim GenUnqRefNoLen As Short = 0

        Try

            If RowIndex = 0 Then
                RowIndex = RowIndex + 1
            End If

            'get generate reference no Length
            GenUnqRefNoLen = _Helper.GetTextLength(StartPosition, EndPosition)

            Return MaxMiddleware.Helper.StringFiller(RowIndex, _
                GenUnqRefNoLen, MaxMiddleware.Helper._FillerType.Prefix, "0")

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Create File Name "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Generate File Name
    'Created        : 19/10/2008
    Public Function CreateFileName(ByVal OrganizationId As Integer, _
        ByVal FileNameFormat As String, ByVal FileType As Short, _
        ByVal InputFileSettings As DataTable, _
        ByVal InputFileContents As DataSet, ByVal InputFileId As Integer) As String

        'Variable Declarations
        Dim SerialNoLen As Short = 0, FileCounter As String = Nothing
        Dim FormatValue As String = Nothing, PaymentDate As String = Nothing
        Dim FileNameArray As String() = Nothing, CreatedFileName As String = Nothing
        Dim Index As Short = 0, FormatText As String = Nothing, CreationDate As String = Nothing

        Try

            'Split File Name Format
            FileNameArray = clsGeneric.SplitString( _
                FileNameFormat, _Helper.DelimiterChar)

            'Get Payment Date
            Call GetInputFileDetails(MaxMiddleware.PPS. _
                PredefinedOptions.Payment_Date_DDMMYYYY_ND, InputFileSettings, _
                    InputFileContents, 0, 0, String.Empty, PaymentDate)

            If MaxMiddleware.Helper.IsBlank(PaymentDate) Then
                'Get Payment Date
                Call GetInputFileDetails(MaxMiddleware.PPS. _
                    PredefinedOptions.Debit_Date_DDMMYYYY, InputFileSettings, _
                        InputFileContents, 0, 0, String.Empty, PaymentDate)

                If MaxMiddleware.Helper.IsBlank(PaymentDate) Then

                    'Get Payment Date
                    Call GetInputFileDetails(MaxMiddleware.PPS. _
                        PredefinedOptions.Validate_PaymentDate_DDMMYYYY_VP, InputFileSettings, _
                            InputFileContents, 0, 0, String.Empty, PaymentDate)
                End If

            End If

            'Get Creation Date
            CreationDate = Replace(DateTime.Today.ToString( _
                "dd/MM/yyyy"), "/", "")

            'loop thro the Array - Start
            For Index = 0 To FileNameArray.GetUpperBound(0)

                'get Format String
                FormatText = clsGeneric.NullToString(FileNameArray(Index))

                'get the serial number length
                SerialNoLen = clsGeneric.GetRepeatCount(FormatText, "*")

                If SerialNoLen = 0 Then
                    'Build File Name - Starts
                    Select Case FormatText
                        Case "CDD"
                            FormatValue = Left(CreationDate, 2)
                        Case "CMM"
                            FormatValue = Mid(CreationDate, 3, 2)
                        Case "CYY"
                            FormatValue = Right(CreationDate, 2)
                        Case "CYYYY"
                            FormatValue = Right(CreationDate, 4)
                        Case "PDD"
                            FormatValue = Left(PaymentDate, 2)
                        Case "PMM"
                            FormatValue = Mid(PaymentDate, 3, 2)
                        Case "PYY"
                            FormatValue = Right(PaymentDate, 2)
                        Case "PYYYY"
                            FormatValue = Right(PaymentDate, 4)
                        Case "HH"
                            FormatValue = clsGeneric.StringFiller(DateTime.Now.Hour.ToString(), _
                                2, EnumHelp.FillerType.Prefix, "0")
                        Case "MM"
                            FormatValue = clsGeneric.StringFiller(DateTime.Now.Minute.ToString(), _
                                2, EnumHelp.FillerType.Prefix, "0")
                        Case "SS"
                            FormatValue = clsGeneric.StringFiller(DateTime.Now.Second.ToString(), _
                                2, EnumHelp.FillerType.Prefix, "0")
                        Case "MS"
                            FormatValue = clsGeneric.StringFiller(DateTime.Now.Millisecond.ToString(), _
                                3, EnumHelp.FillerType.Prefix, "0")
                        Case "ORGID"
                            FormatValue = OrganizationId
                        Case "ORGCODE"
                            'Get Bank Org Code
                            Call GetInputFileDetails(MaxMiddleware.PPS. _
                                PredefinedOptions.Bank_Org_Code, InputFileSettings, _
                                    InputFileContents, 0, 0, String.Empty, FormatValue)
                        Case "INWARD"

                            'Get File Name
                            FormatValue = GetINwardFileName(InputFileId, FileType)

                        Case Else
                            FormatValue = FormatText
                    End Select
                    'Build File Name - Stop
                Else

                    'get File Counter - Start
                    FileCounter = GetCommonScalarValue(Helper._GetCommon. _
                        File_Counter.ToString(), FileType, CreationDate, InputFileId)
                    'get File Counter - Stop

                    'Prefix Zeros to meet required length - Start
                    FormatValue = StringFiller(FileCounter, EnumHelp.FillerType.Prefix, _
                            48, 1, SerialNoLen)
                    'Prefix Zeros to meet required length - Stop

                End If

                'Append File Name
                CreatedFileName &= FormatValue

            Next
            'loop thro the Array - Stop

            Return CreatedFileName

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Special Fields "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Add Special Fields
    'Created        : 21/10/2008
    Public Function AddSpecialFields(ByVal FieldDesc As String, ByVal ContentType As String,
        ByVal PredefinedOption As Short, ByVal RowIndex As Integer, ByVal DataType As Short,
        ByVal StartPosition As Short, ByVal EndPosition As Short, ByVal FieldValue As String) As String

        Try
            Select Case PredefinedOption

                Case PPS.PredefinedOptions.Unique_Reference
                    Return GetUniqueReferenceNo(StartPosition, EndPosition, RowIndex - 1)

                Case PPS.PredefinedOptions.Status_Code
                    Return Helper._TranStatus.DefaultStatus

                Case PPS.PredefinedOptions.Hash_Total_CDD
                    Return Hash_Total_CDD(FieldValue, StartPosition, EndPosition)

                Case PPS.PredefinedOptions.IC_Indicator
                    Return SetICIndicator(FieldValue)

                Case PPS.PredefinedOptions.Contribution_Month_MMYYYY
                    Return _Helper.DateTimeBuilder(PredefinedOption, FieldValue)

                Case PPS.PredefinedOptions.Contribution_Month_YYYYMM
                    Return _Helper.DateTimeBuilder(PredefinedOption, FieldValue)

            End Select

            Return FieldValue

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        End Try

    End Function

#End Region

#Region "Get Common Scalar "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Common Scalar Value
    'Created        : 21/10/2008
    Public Function GetCommonScalarValue(ByVal CommonOption As String, _
        ByVal ParamArray SQLParams As String()) As String

        'Variable Declarations
        Dim SQLStatement As String = Nothing, Index As Short = 0
        Dim OptionValue As String = Nothing, SQLParam As String = Nothing
        Dim CatchMessage As String = Nothing, CommonScalarValue As String = Nothing

        Try

            'Build SQL Statement
            SQLStatement = _Helper.SqlGetCommon & " " & _Helper.AddQuotes( _
                CommonOption) & _Helper.AddComma

            'loop thro the sql params - Start
            For Index = 0 To SQLParams.GetUpperBound(0)

                'get option Value
                OptionValue = _Helper.AddQuotes(clsGeneric.NullToString(SQLParams(Index)))

                'Build SQl Params - Start
                If MaxMiddleware.Helper.IsBlank(SQLParam) Then
                    SQLParam = OptionValue
                Else
                    SQLParam &= _Helper.AddComma & OptionValue
                End If
                'Build SQl Params - Stop

            Next
            'loop thro the sql params - Stop

            'Get Common Scalar Value
            CommonScalarValue = PPS.SQLScalarValue(_Generic.SQLConnection, _
                _Generic.SQLTransaction, CatchMessage, SQLStatement & SQLParam)

            Return CommonScalarValue

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Get Prededined Option/Value "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Predefined Option/value
    'Created        : 21/10/2008
    Public Sub GetPredefinedOptionValue(ByVal InputFileId As Integer, _
        ByVal RequiredData As DataTable)

        'Create Instances
        Dim _DataRow As DataRow = Nothing

        'Variable Declarations
        Dim PredefinedOption As Short = 0, PredefinedValue As String = Nothing

        Try

            'Loop the Rows in the data table - Start
            For Each _DataRow In RequiredData.Rows

                'get Predefined Value - Start
                PredefinedValue = clsGeneric.NullToString( _
                    _DataRow(_Helper.ReqFileValue))
                'get Predefined Value - Stop

                'Get Predefined Option - Start
                PredefinedOption = clsGeneric.NullToShort( _
                    _DataRow(_Helper.ReqPredefined))
                'Get Predefined Option - Stop

                'if Content Type Not Body - Start
                If Not clsGeneric.NullToShort(_DataRow(_Helper.ReqContentType)) = _
                    PPS.ContentType.Body Then

                    'Save Data - Start
                    Call UpdatePredefinedOptionValue(InputFileId, _
                        PredefinedOption, PredefinedValue)
                    'Save Data - Stop

                End If
                'if Content Type Not Body - Stop

            Next
            'Loop the Rows in the data table - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Update Predefined Option/Value "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Common Scalar Value
    'Created        : 21/10/2008
    Public Sub UpdatePredefinedOptionValue(ByVal InputFileId As Integer, _
        ByVal PredefinedOption As Short, ByVal PredefinedValue As String)

        'Variable Declarations
        Dim SQLStatement As String = Nothing, CatchMessage As String = Nothing

        Try

            'Build SQl Statement - Start
            SQLStatement = _Helper.SqlPredefinedDetails & InputFileId
            SQLStatement &= clsGeneric.AddComma() & PredefinedOption
            SQLStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(PredefinedValue)
            'Build SQl Statement - Stop

            'Execute SQL Statement
            Call _DataBase.ExecuteSQL(SQLStatement)

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Update File Name "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Update the file name
    'Created        : 21/10/2008
    Public Sub UpdateFileName(ByVal InputFileId As Integer, _
        ByVal FileType As Short, ByVal FileTypeId As Short, _
            ByVal FileName As String)

        'Variable Declarations
        Dim SQLStatement As String = Nothing, CatchMessage As String = Nothing

        Try

            'Build SQL Statement - Start
            SQLStatement = _Helper.FileNamesSql & " " & InputFileId
            SQLStatement &= "," & FileType & "," & FileTypeId & ",'"
            SQLStatement &= _Helper.RemoveFileExtn(FileName, True) & "'"
            SQLStatement &= ",'" & Path.GetExtension(FileName) & "'"
            'Build SQL Statement - Stop

            'Save Record
            Call MaxMiddleware.PPS.ExecuteSQL(_Generic.SQLConnection, _
                _Generic.SQLTransaction, CatchMessage, SQLStatement)

            If Not MaxMiddleware.Helper.IsBlank(CatchMessage) Then
                'log error
                _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), CatchMessage)
            End If

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Update File Status "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Update the file Status
    'Created        : 21/10/2008
    Public Sub UpdateFileStatus(ByVal InputFileId As Integer, _
        ByVal FileStatus As Short)

        'Variable Declarations
        Dim SQLStatement As String = Nothing

        Try

            'Build SQL Statement - Start
            SQLStatement = _Helper.FileStatusSql & " " & InputFileId
            SQLStatement &= "," & FileStatus
            'Build SQL Statement - Stop

            'Save Record
            Call MaxMiddleware.PPS.ExecuteSQL(_Generic.SQLConnection, _
                _Generic.SQLTransaction, String.Empty, SQLStatement)

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Get File Contents "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Get the file contents for given file type
    'Created        : 22/10/2008
    Public Function GetFileContents(ByVal InputFileType As Short, _
        ByVal InputFileId As Integer) As DataSet

        'Create Instane of data set
        Dim FileContents As DataSet = Nothing

        'variable declarations
        Dim SQLStatement As String = Nothing

        Try

            SQLStatement = _Helper.GetFileContentsSql & " " & InputFileType & _
                _Helper.AddComma & InputFileId
            FileContents = MaxMiddleware.PPS.GetDataSet(SQLStatement, _
                _Generic.SQLConnection, _Generic.SQLTransaction)

            'Add Table Names - Start
            If FileContents.Tables.Count = 4 Then
                FileContents.Tables(0).TableName = PPS.ContentType.Header.ToString()
                FileContents.Tables(1).TableName = PPS.ContentType.Body.ToString()
                FileContents.Tables(2).TableName = PPS.ContentType.Body_Trailer.ToString()
                FileContents.Tables(3).TableName = PPS.ContentType.Footer.ToString()
            Else
                FileContents.Tables(0).TableName = PPS.ContentType.Header.ToString()
                FileContents.Tables(1).TableName = PPS.ContentType.Body.ToString()
                FileContents.Tables(2).TableName = PPS.ContentType.Footer.ToString()
            End If
            'Add Table Names - Stop

            Return FileContents

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Get Field Id/Value/Description "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To get Input File Settings Field Id/Description/Value
    'Created        : 19/03/2008
    Public Sub GetInputFileDetails(ByVal PredefinedOption As Short, _
        ByVal InputFileSettings As DataTable, ByVal InputFileContents As DataSet, _
            ByVal RowIndex As Integer, ByRef InputFieldId As Short, _
                ByRef InputFieldDesc As String, ByRef InputFieldValue As String)

        'Create Instance of Data Row
        Dim _DataRow As DataRow = Nothing

        'Variable Declarations
        Dim TableName As String = Nothing
        Dim ContentType As Short = 0, Predefined As Short = 0

        Try

            'loop thro the File Settings Data Set - Start
            For Each _DataRow In InputFileSettings.Rows

                'Get Values - Start
                Predefined = _DataRow(_Helper.PreDefined)
                ContentType = _DataRow(_Helper.ContentType)
                InputFieldDesc = _DataRow(_Helper.FieldDesc)
                TableName = _Helper.GetContentType(ContentType)
                'Get Values - Stop

                If InputFieldId > 0 Then

                    If InputFieldId = clsGeneric.NullToShort(_DataRow(_Helper.FieldId)) Then

                        'Get Field Value - Start
                        If Not InputFileContents Is Nothing Then
                            InputFieldValue = InputFileContents.Tables(TableName). _
                                Rows(RowIndex)(InputFieldDesc)
                        End If
                        'Get Field Value - Stop

                        Exit Try

                    End If

                ElseIf PredefinedOption > 0 Then

                    If PredefinedOption = _DataRow(_Helper.PreDefined) Then

                        'Get Field Value - Start
                        If Not InputFileContents Is Nothing Then
                            InputFieldValue = InputFileContents.Tables(TableName). _
                                Rows(RowIndex)(InputFieldDesc)
                        End If
                        'Get Field Value - Stop

                        Exit Try

                    End If

                End If

            Next
            'loop thro the File Settings Data Set - Stop

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Get Data "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To get Data as Data Table
    'Created        : 25/10/2008
    Public Function GetData(ByVal SQLStatement As String) As DataTable

        Return _DataBase.GetData(SQLStatement)

    End Function

#End Region

#Region "Get Data Set "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To get Data as Data Table
    'Created        : 25/10/2008
    Public Function GetDataSet(ByVal SQLStatement As String) As DataSet

        Try

            Return PPS.GetDataSet(SQLStatement, _Generic.SQLConnection, _
                _Generic.SQLTransaction)

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "CIMB Direct Debit Hash Total "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Calculate the CIMB Hash total for direct debit
    'Created        : 28/10/2008
    Public Function Hash_Total_CDD(ByVal HashTotalText As String, _
        ByVal StartPosition As Short, ByVal EndPosition As Short) As String

        'Variable Declarations
        Dim PrefixLength As Short = 0
        Dim IsTimes_1 As Boolean = True, IsTimes_2 As Boolean = False
        Dim Index As Short = 0, Times_1 As Short = 5, Times_2 As Short = 1
        Dim HashTotalValue As String = Nothing, HashValue As String = Nothing

        Try

            PrefixLength = 15 - ((EndPosition - StartPosition) + 1)

            If PrefixLength = 0 Then
                HashTotalText = StringFiller(HashTotalText, EnumHelp.FillerType.Prefix, _
                            32, StartPosition, EndPosition)
            Else
                EndPosition = EndPosition + PrefixLength
                HashTotalText = StringFiller(HashTotalText, EnumHelp.FillerType.Prefix, _
                            48, StartPosition, EndPosition)
            End If


            If IsNumeric(HashTotalText) Then

                'loop thro the chars in hash total - Start
                For Index = 1 To HashTotalText.Length

                    If IsTimes_1 Then
                        HashValue = Times_1 * Mid(HashTotalText, Index, 1)
                        IsTimes_1 = False
                        IsTimes_2 = True
                    ElseIf IsTimes_2 Then
                        HashValue = Times_2 * Mid(HashTotalText, Index, 1)
                        IsTimes_1 = True
                        IsTimes_2 = False
                    End If

                    'Append Hash Value
                    HashTotalValue &= HashValue

                Next
                'loop thro the chars in hash total - Stop

            Else

                Return String.Empty

            End If

            Return Right(HashTotalValue, 15)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try



    End Function

#End Region

#Region "Send Email "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Send Mail to Customer
    'Created        : 04/11/2008
    Public Function SendMail(ByVal MailTo As String, _
        ByVal MailSubject As String, ByVal MailBody As String, _
            ByVal ParamArray MailAttachments As String()) As Boolean

        'create instance of MaxMail Class
        Dim _Mailer As New MaxMail.Mailer()

        Try

            'If Mail Body content/MailTo is Not Blank - Start
            If MailValidation(MailTo, MailBody) Then

                'Set Values - Start
                _Mailer.MailTo = MailTo
                _Mailer.MailBody = MailBody
                _Mailer.MailSubject = MailSubject
                _Mailer.MailFrom = _Helper.GetMailFrom
                _Mailer.MailServerName = _Helper.GetMailServer
                _Mailer.MailPassword = _Helper.GetMailPassword

                If Not MailAttachments Is Nothing Then
                    _Mailer.MailAttachments = MailAttachments
                End If

                'Set Values - Stop

                'Get Mail Cc/Bcc - Start
                If Not MaxMiddleware.Helper.IsBlank(_Helper.GetMailCc) Then
                    _Mailer.MailCc = _Helper.GetMailCc
                End If

                If Not MaxMiddleware.Helper.IsBlank(_Helper.GetMailBcc) Then
                    _Mailer.MailBcc = _Helper.GetMailBcc
                End If
                'Get Mail Cc/Bcc - Stop

                'get Mail Format - Start
                If _Helper.GetMailFormat = EnumHelp.MailFormat.HTML Then
                    _Mailer.Format = MaxMail.Mailer.MessageFormat.Html
                End If

                If _Helper.GetMailFormat = EnumHelp.MailFormat.TEXT Then
                    _Mailer.Format = MaxMail.Mailer.MessageFormat.Text
                End If
                'get Mail Format - Stop

                'get Mail Prioirity - Start
                If _Helper.GetMailPriority = EnumHelp.MailPriority.Low Then
                    _Mailer.Priority = MaxMail.Mailer.MessagePriority.Low
                End If

                If _Helper.GetMailPriority = EnumHelp.MailPriority.Normal Then
                    _Mailer.Priority = MaxMail.Mailer.MessagePriority.Normal
                End If

                If _Helper.GetMailPriority = EnumHelp.MailPriority.High Then
                    _Mailer.Priority = MaxMail.Mailer.MessagePriority.High
                End If
                'get Mail Prioirity - Stop

                'Send Mail
                Call _Mailer.SendMail()

                'Clear Values - Start
                _Mailer.MailTo = ""
                _Mailer.MailCc = ""
                _Mailer.MailBcc = ""
                _Mailer.MailBody = ""
                _Mailer.MailFrom = ""
                _Mailer.MailSubject = ""
                _Mailer.MailPassword = ""
                _Mailer.MailServerName = ""
                _Mailer.MailAttachments = Nothing
                'Clear Values - Stop

                Return True

            Else
                Return False

            End If
            'If Mail Body content/MailTo is Not Blank - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)
            Return False

        Finally

            'Destroy the Instances
            _Mailer = Nothing

        End Try

    End Function

#End Region

#Region "Get Mapping Transaction Code/Desc/Id "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Mapping Transaction Code/Desc
    'Created        : 20/11/2008
    Public Sub GetMappingTransCodeDesc(ByVal TransactionCodes As DataTable, _
        ByRef StatusCode As String, ByRef StatusDesc As String, _
        ByRef StatusId As Short, ByRef StatusFlag As Short)

        'Create Instance of Data Set/table/Row
        Dim _DataRow As DataRow = Nothing

        'Variable Declarations
        Dim _StatusCode As String = Nothing, _StatusId As Short = 0
        Dim _StatusFlag As Short = 0, _StatusDesc As String = Nothing

        Try

            'loop thro the transaction codes - Start
            For Each _DataRow In TransactionCodes.Rows

                'Get Values - Start
                _StatusId = clsGeneric.NullToShort(_DataRow(_Helper.TransId))
                _StatusDesc = clsGeneric.NullToString(_DataRow(_Helper.TransStatusDesc))
                _StatusCode = clsGeneric.NullToString(_DataRow(_Helper.TransStatusCode))
                _StatusFlag = clsGeneric.NullToShort(_DataRow(_Helper.TransStatusSuccess))
                'Get Values - Stop

                'if has transaction id - Start
                If StatusId > 0 Then
                    If StatusId = _StatusId Then
                        StatusFlag = _StatusFlag
                        StatusCode = _StatusCode
                        StatusDesc = _StatusDesc
                        Exit For
                    End If
                Else
                    'if the status code matches - Start
                    If StatusCode.Trim().ToUpper() = _StatusCode.Trim().ToUpper() Then
                        'Get Values - Start
                        StatusId = clsGeneric.NullToShort(_DataRow(_Helper.TransId))
                        StatusDesc = clsGeneric.NullToString(_DataRow(_Helper.TransStatusDesc))
                        'Get Values - Stop
                        Exit For
                    End If
                    'if the status code matches - Stop
                End If
                'if has transaction id - Stop

            Next
            'loop thro the transaction codes - Stop

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Get IC Indicator "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get IC Indicator for given IC Data
    'Created        : 07/01/2009
    Public Function SetICIndicator(ByVal CustomerIdentity As String) As String

        'variable declarations
        Dim ICIndicator As String = Nothing

        Try

            'replace spaces/dash - Start
            CustomerIdentity = CustomerIdentity.Replace("_", "").Trim()
            CustomerIdentity = CustomerIdentity.Replace(" ", "").Trim()
            'replace spaces/dash - Stop

            'check if 12 digits, then new ic
            If IsNumeric(CustomerIdentity) AndAlso CustomerIdentity.Length = 12 Then
                ICIndicator = _Helper.GetICIndicator(Helper.NewIc)
                'check if 7 digits, then old ic
            ElseIf IsNumeric(CustomerIdentity) AndAlso CustomerIdentity.Length = 7 Then
                ICIndicator = _Helper.GetICIndicator(Helper.OldIc)
                'check if length 8 and starts with A,H then old ic
            ElseIf (CustomerIdentity.ToUpper.StartsWith("A") Or CustomerIdentity.ToUpper.StartsWith("H")) _
                And CustomerIdentity.Length = 8 Then
                ICIndicator = _Helper.GetICIndicator(Helper.OldIc)
                'check if length 7 or 8 and starts with K then old ic
            ElseIf (CustomerIdentity.Length = 7 Or CustomerIdentity.Length = 8) _
                And CustomerIdentity.ToUpper.StartsWith("K") Then
                ICIndicator = _Helper.GetICIndicator(Helper.OldIc)
                'check if length is 6 and suffix with character, then Business registration number
            ElseIf Not IsNumeric(Right(CustomerIdentity, 1)) AndAlso CustomerIdentity.Length = 6 Then
                ICIndicator = _Helper.GetICIndicator(Helper.Business)
                'check if length is 7 and suffix with character, then Business registration number
            ElseIf Not IsNumeric(Right(CustomerIdentity, 1)) AndAlso CustomerIdentity.Length = 7 Then
                ICIndicator = _Helper.GetICIndicator(Helper.Business)
                'check if length is 8 and suffix with character, then Business registration number
            ElseIf Not IsNumeric(Right(CustomerIdentity, 1)) AndAlso CustomerIdentity.Length = 8 Then
                ICIndicator = _Helper.GetICIndicator(Helper.Business)
            ElseIf Not IsNumeric(Right(CustomerIdentity, 1)) AndAlso CustomerIdentity.Length = 9 Then
                ICIndicator = _Helper.GetICIndicator(Helper.Business)
            ElseIf Not IsNumeric(Right(CustomerIdentity, 1)) AndAlso CustomerIdentity.Length = 10 Then
                ICIndicator = _Helper.GetICIndicator(Helper.Business)
            ElseIf Not IsNumeric(Right(CustomerIdentity, 1)) AndAlso CustomerIdentity.Length = 11 Then
                ICIndicator = _Helper.GetICIndicator(Helper.Business)
            ElseIf Not IsNumeric(Right(CustomerIdentity, 1)) AndAlso CustomerIdentity.Length = 12 Then
                ICIndicator = _Helper.GetICIndicator(Helper.Business)
                'Others - Police/Army/Passport
            Else
                ICIndicator = _Helper.GetICIndicator(Helper.PoliceArmy)
            End If

            Return ICIndicator

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        End Try

    End Function

#End Region

#Region "Build Predefined Options "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Build Predefined Options
    'Created        : 22/04/2009
    Public Function BuildPredefinedOption(ByVal FieldValue As String, _
        ByVal PredefinedOption As Short, ByVal StartPosition As Short, _
        ByVal EndPosition As Short, ByVal RowIndex As Integer) As String

        Try

            Select Case PredefinedOption

                Case PPS.PredefinedOptions.Unique_Reference

                    FieldValue = GetUniqueReferenceNo(StartPosition, _
                        EndPosition, RowIndex)

                Case PPS.PredefinedOptions.Hash_Total_CDD

                    FieldValue = Hash_Total_CDD(FieldValue, StartPosition, _
                        EndPosition)

                Case PPS.PredefinedOptions.Creation_Date_DDMMYYYY, _
                    PPS.PredefinedOptions.Creation_Time_HHMMSS, _
                    PPS.PredefinedOptions.Creation_Date_DDMMYY, _
                    PPS.PredefinedOptions.Creation_Date_DDMMYYYY_CD

                    FieldValue = _Helper.DateTimeBuilder(PredefinedOption)

                Case PPS.PredefinedOptions.Payment_Date_DDMMYY

                    FieldValue = _Helper.DateTimeBuilder(PredefinedOption, FieldValue)

                Case PPS.PredefinedOptions.Insert_NewLine

                    FieldValue = Environment.NewLine

                Case PPS.PredefinedOptions.Add_DoubleQuotes

                    FieldValue = _Helper.AddDoubleQuotes(FieldValue)

                Case PPS.PredefinedOptions.Payment_Date_DDMMYY

                    FieldValue = clsGeneric.NullToString(_Helper.GetDateYY(FieldValue))

                Case PPS.PredefinedOptions.Contribution_Month_MMYYYY, _
                     PPS.PredefinedOptions.Contribution_Month_YYYYMM

                    FieldValue = _Helper.DateTimeBuilder(PredefinedOption, FieldValue)

            End Select

            Return FieldValue

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Get Field Sub String "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Sub String Value
    'Created        : 06/05/2009
    Public Function GetFieldSubString(ByVal FieldFormat As String, _
        ByVal FieldValue As String) As String

        'Variable Declarations - Start
        Dim TrunkPosition As Short = 0, TrunkLength As Short = 0
        'Variable Declarations - Stop

        Try

            'Get Trunk Position
            TrunkPosition = FieldFormat.IndexOf(_Helper.SubStringChar)

            If TrunkPosition > -1 Then

                FieldValue = clsGeneric.NullToString(FieldValue)

                'Get Trunk Length
                TrunkLength = clsGeneric.GetRepeatCount(FieldFormat, _Helper.SubStringChar)

                'if trunk position and length greater than field position - start
                If (TrunkPosition + TrunkLength) > clsGeneric.NullToString(FieldValue).Length Then
                    'change trunk position by reducing trunk position - start
                    TrunkPosition = TrunkPosition - (FieldFormat.Length - FieldValue.Length)
                    'change trunk position by reducing trunk position - stop
                End If
                'if trunk position and length greater than field position - stop

                'Get truncated value - Start
                If FieldValue.Length >= TrunkLength Then
                    FieldValue = FieldValue.Substring(TrunkPosition, TrunkLength)
                End If
                'Get truncated value - Stop

            End If

            Return FieldValue

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Get Emails for Organization "

    ''Created By: Bhanu teja
    ''Purpose   : To get the Emails for Organization
    ''Added On  : 28/05/2009 

    Public Sub GetOrgEmailIds(ByVal Organization As Integer, _
        ByRef OrgMailIds As String, ByRef BackUserMailIds As String, _
        ByRef OrgName As String)

        'Declrae Instances
        Dim OrgMails As New DataSet
        Dim _DataRow As Data.DataRow = Nothing

        Try

            'Get the Mails in to Dataset
            OrgMails = PPS.GetDataSet(_Helper.GetOrgMails & Organization, _
                    _Generic.SQLConnection, _Generic.SQLTransaction)

            'Check If any Organization mailIds are there
            If OrgMails.Tables(0).Rows.Count > 0 Then

                'get organization Name
                OrgName = clsGeneric.NullToString(OrgMails.Tables(0).Rows(0)(_Helper.OrgNameCol))

                'Loop throu the Organization Emails table -Start
                For Each _DataRow In OrgMails.Tables(0).Rows
                    If OrgMailIds = Nothing Then
                        OrgMailIds = _DataRow(_Helper.EMailCol)
                    Else
                        OrgMailIds &= "," & _DataRow(_Helper.EMailCol)
                    End If
                Next
                'Loop throu the Organization Emails table -Stop

                'Check If any BackUser mailIds are there
                If OrgMails.Tables(1).Rows.Count > 0 Then

                    'Loop throu the BackUser Emails table -Start
                    For Each _DataRow In OrgMails.Tables(1).Rows
                        If BackUserMailIds = Nothing Then
                            BackUserMailIds = _DataRow(_Helper.BackUserEmailCol)
                        Else
                            BackUserMailIds &= "," & _DataRow(_Helper.BackUserEmailCol)
                        End If
                    Next
                    'Loop throu the BackUser Emails table -Stop
                End If


            End If

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Build Body Content "

    ''Created By: Bhanu teja
    ''Purpose   : To Build the Body Content to send Mails
    ''Added On  : 29/05/2009 

    Public Function BuildBody(ByVal FileId As Integer, ByVal FileStatus As String, _
        ByVal FileSettings As DataTable, ByVal InputFileTypeId As Short, _
        ByVal FileContents As DataSet, ByVal InstructionFileType As Short, _
        ByVal OrgName As String, Optional ByVal OrganizationCode As String = Nothing) As String

        'Declare Instances
        Dim _DataColumn As New DataColumn
        Dim SummaryDetails As New DataTable
        Dim PredefinedTable As New DataTable

        'Declare Variables - Start
        Dim Count As Integer = 0, NoOfMailFields As Integer = 0
        Dim NewFont As Font, Index As Integer = 0
        Dim ColName As String = Nothing, RowIndex As Integer = 0
        Dim FieldCount As Short = 1, SummaryLabel As String = Nothing
        Dim OptionValue As Integer = 0, PredefinedValue As String = Nothing
        Dim FieldName As String = Nothing, SummaryValue As String = Nothing
        Dim MailContent As String = Nothing, SummaryContent As String = Nothing
        'Declare Variables - Stop

        Try

            'Get the File details Summary
            SummaryDetails = GetData(_Helper.GetSummaryDetails & FileId & "," & InstructionFileType)

            'Loop thro Each row in Summary table - Start
            For RowIndex = 0 To SummaryDetails.Rows.Count - 1

                'Loop thro Each Column in Summary table rows - Start
                For Each _DataColumn In SummaryDetails.Columns

                    'Get Column Name
                    ColName = _DataColumn.ColumnName
                    'Get Option Value for the column
                    OptionValue = _Helper.GetPredefinedField(ColName)

                    'Get the values of specific Options - Start
                    If OptionValue > 0 Then
                        Call GetFieldContent(FileSettings, InputFileTypeId, OptionValue, _
                                FileContents, PredefinedValue)

                        'Modify the Values according to Option value - Start
                        Select Case OptionValue

                            Case PPS.PredefinedOptions.PCB_Total_Amount_PT, PPS.PredefinedOptions.CP38_Total_Amount_CT
                                PredefinedValue = clsGeneric.SetCurrencyFormat(clsGeneric.NullToDecimal(PredefinedValue) / 100)

                            Case PPS.PredefinedOptions.PCB_Total_Count_PR, PPS.PredefinedOptions.CP38_Total_Count_CO
                                PredefinedValue = clsGeneric.NullToInteger(PredefinedValue)

                            Case PPS.PredefinedOptions.Organization_Name
                                PredefinedValue = clsGeneric.NullToString(OrgName)

                            Case PPS.PredefinedOptions.Bank_Org_Code
                                PredefinedValue = clsGeneric.NullToString(OrganizationCode)

                        End Select
                        'Modify the Values according to Option value - Stop

                        'Assign Value to the Specific column
                        SummaryDetails.Rows(RowIndex)(ColName) = PredefinedValue


                    End If
                    'Get the values of specific Options - Stop

                Next
                'Loop thro Each Column in Summary table rows - Stop
            Next
            'Loop thro Each row in Summary table - Stop


            Select Case InstructionFileType

                Case PPS.InstructionFileType.Payment, PPS.InstructionFileType.Collection
                    'Set the Count
                    Count = 1
                    'Set the No of Fields
                    NoOfMailFields = _Helper.NoOfMailFields

                Case PPS.InstructionFileType.LHDN

                    'Set the Count
                    Count = 8
                    'Set the No of Fields
                    NoOfMailFields = _Helper.NoOfLHDNMailFields

                Case PPS.InstructionFileType.Mandate

                    'Set the Count
                    Count = 18
                    'Set the No of Fields
                    NoOfMailFields = _Helper.NoOfMandateMailFields


            End Select

            'Set File details Summary Values - Start
            For FieldCount = Count To NoOfMailFields
                SummaryLabel = _Helper.GetBodyField(FieldCount, FieldName)
                If SummaryDetails.Rows.Count > 0 Then
                    SummaryValue = clsGeneric.NullToString(SummaryDetails.Rows(0)(FieldName))
                End If
                SummaryContent &= String.Format(SummaryLabel, SummaryValue, " ") & Environment.NewLine
            Next
            'Set File details Summary Values - Stop
            'Get the Other Mail Body Content - Start
            MailContent &= _Helper.GetBodySalutation & Environment.NewLine & Environment.NewLine
            MailContent &= _Helper.GetMailHeaderLine & Environment.NewLine
            MailContent &= Environment.NewLine & SummaryContent & Environment.NewLine
            MailContent &= _Helper.GetMailFooterLine & " " & FileStatus & Environment.NewLine
            MailContent &= Environment.NewLine & _Helper.GetMailSignature & Environment.NewLine & Environment.NewLine
            MailContent &= _Helper.GetMailSignatureFrom & Environment.NewLine
            'MailContent &= _Helper.GetMailFromCompany & Environment.NewLine
            MailContent &= _Helper.GetMailReference & Environment.NewLine
            'Get the Other Mail Body Content - Stop
            'Change of Font - Start
            NewFont = New Font("Arial", 10, FontStyle.Regular)
            'Change of Font - Stop
            Return MailContent

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region " Get the Field Content "

    'Author         : Bhanu Teja - T-Melmax Sdn Bhd
    'Purpose        : Get the Predefined data content
    'Created        : 02/06/2009
    Public Sub GetFieldContent(ByVal FileSettings As DataTable, _
        ByVal InputFileTypeId As Short, ByVal Predefined As Short, _
        ByVal FileContents As DataSet, ByRef FieldValue As String)

        'Declare Instances
        Dim FileContent As New DataTable
        Dim InputField As DataRow = Nothing

        'Declare Variables
        Dim ContentType As Short = 0, FieldDesc As String = Nothing

        Try

            'Get Field Row for predefined Options - Start

            InputField = GetFieldRow(FileSettings, InputFileTypeId, Predefined)

            'Get Field Row for predefined Options - Stop

            'Get values from datarow -start
            If Not InputField Is Nothing Then
                ContentType = InputField(_Helper.ContentType)
                FieldDesc = InputField(_Helper.FieldDesc)
            End If
            'Get values from datarow -stop

            Select Case ContentType

                Case PPS.ContentType.Header
                    FileContent = FileContents.Tables(PPS.ContentType.Header.ToString)
                    FieldValue = FileContent.Rows(0)(FieldDesc)

                Case PPS.ContentType.Body
                    FileContent = FileContents.Tables(PPS.ContentType.Body.ToString)
                    FieldValue = FileContent.Rows(0)(FieldDesc)

                Case PPS.ContentType.Body_Trailer
                    FileContent = FileContents.Tables(PPS.ContentType.Body_Trailer.ToString)
                    FieldValue = FileContent.Rows(0)(FieldDesc)

                Case PPS.ContentType.Footer
                    FileContent = FileContents.Tables(PPS.ContentType.Footer.ToString)
                    FieldValue = FileContent.Rows(0)(FieldDesc)

            End Select

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Set Culture "

    Public Sub SetCulture()

        Dim UICulture As String = clsGeneric.NullToString _
                (Configuration.ConfigurationManager.AppSettings("Culture"))

        Try

            CultureInfo.CreateSpecificCulture(UICulture)
            CultureInfo.GetCultureInfo("en-GB")
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo(UICulture)


        Finally

            'Force Gorbage Collector
            GC.Collect(0)

        End Try
    End Sub
#End Region

#Region "Get Tran Code "

    Public Function GetTranCode(ByVal OutputFileType As Integer) As DataTable

        Dim TransactionCodes As DataTable
        Try


            'Get Transaction Codes - Start
            TransactionCodes = PPS.GetData(_Helper.GetTransCodesSQL & "0" & "," & OutputFileType, _
                    _Generic.SQLConnection, Nothing)
            'Get Transaction Codes - Stop

            Return TransactionCodes

        Catch ex As Exception

            Return Nothing

        End Try

    End Function

#End Region

#Region "Get RecordLength "

    'Author     : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose    : Get the Record Length
    'Created    : 02/06/2009
    Public Function GetRecordLength(ByVal FileSettings As DataTable, _
        ByVal CheckRecordLength As Boolean) As Integer

        Return FileSettings.Rows(FileSettings.Rows.Count - 1)(_Helper.ColEndPosition)

    End Function

#End Region

#Region "Check RecordLength "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Read File Header
    'Created        : 17/03/2008
    Public Sub CheckRecordLength(ByVal OrganizationId As Integer, ByRef FileErrors As DataTable,
        ByVal CustomerFileName As String, ByVal ContentType As String, ByVal LineContent As String,
        ByVal RecLengthCheck As Boolean, ByVal RecordLength As Integer,
        Optional ByVal RowIndex As Integer = 0)

        Try

            'If the RecordLength Check is True - Start
            If RecLengthCheck Then

                'If Record Length does not match - Start
                If Not RecordLength = Len(LineContent) Then

                    'Update Error Log - Start
                    Call UpdateErrorTable(FileErrors, OrganizationId, CustomerFileName, _
                        ContentType, String.Empty, String.Empty, Helper._ErrorType.
                        Invalid_Record_Length.ToString(), RowIndex)
                    'Update Error Log - Stop

                End If
                'If Record Length does not match - Stop

            End If
            'If the RecordLength Check is True - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Get File Details/Content "

    'Author         : Bhanu Teja V - T-Melmax Sdn Bhd
    'Purpose        : To Get the file Details for given file Id
    'Created        : 02/12/2009
    Public Function GetFileDetails(ByVal InputFileId As Integer) As DataTable

        'Create Instane of data set
        Dim FileDetails As DataTable = Nothing

        'variable declarations
        Dim SQLStatement As String = Nothing

        Try

            SQLStatement = _Helper.GetFileOptionsSql & " " & InputFileId

            FileDetails = MaxMiddleware.PPS.GetData(SQLStatement, _
                _Generic.SQLConnection, _Generic.SQLTransaction)


            Return FileDetails

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        Finally

            'force garbage collection
            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Get Inward File Name "
    'Author         : Nareshwar- T-Melmax Sdn Bhd
    'Purpose        : Get File Name
    'Created        : 09/04/2010

    Public Function GetINwardFileName(ByVal InputFileId As Integer, ByVal InputFileType As Short) As String

        'Variable Declaration
        Dim FileName As String = Nothing, SQLStatement As String = Nothing

        Try
            'Build SQL Statement - Start
            SQLStatement = _Helper.SqlGetCommon & " " & Helper._GetCommon.Inward_FileName.ToString()
            SQLStatement &= _Helper.AddComma & InputFileId
            SQLStatement &= _Helper.AddComma & InputFileType
            'Build SQL Statement - Stop

            'Get File Name - start
            FileName = clsGeneric.NullToString(PPS.SQLScalarValue( _
                            _Generic.SQLConnection, _Generic.SQLTransaction, _
                            String.Empty, SQLStatement))
            'Get File Name- stop
            Return FileName

        Catch ex As Exception
            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Mail Validations"

    Public Function MailValidation(ByVal MailTo As String, ByVal MailBody As String) As Boolean

        If Not FormHelp.IsBlank(MailTo) And Not FormHelp.IsBlank(MailBody) Then
            Return True
        End If

        Return False

    End Function

#End Region

#Region "Get Array Count "

    'Author         : Bhanu teja V - T-Melmax Sdn Bhd
    'Purpose        : To Get the Number of Arrays For Specific Number of Lines
    'Created        : 19/03/2010
    Public Function GetArrayCount(ByVal LinesCount As Long) As Short

        'Variable Declaration - Start
        Dim StartDigits As Integer = 0, LastDigits As Integer = 0
        Dim ArraysCount As String = Nothing, StringCounter As Short = 0
        'Variable Declaration - Stop

        'Get the String Counter to assign the array - start
        ArraysCount = clsGeneric.NullToDecimal(LinesCount) / clsGeneric.NullToInteger(_Helper.InsertLimit)

        'Check the division contain any decimal or Not
        If ArraysCount.IndexOf(".") > 0 Then
            'Get the Value up to decimal
            StartDigits = clsGeneric.NullToInteger(Mid(ArraysCount, 1, ArraysCount.IndexOf(".")))
            'get the value after decimal
            LastDigits = clsGeneric.NullToInteger(Mid(ArraysCount, ArraysCount.IndexOf(".") + 2, 2))

            'check if division does't have reminder and value >1
            If LastDigits = 0 And StartDigits > 1 Then
                StringCounter = StartDigits - 1
            Else
                StringCounter = StartDigits
            End If

        Else
            StringCounter = clsGeneric.NullToInteger(ArraysCount) - 1
        End If

        Return StringCounter

    End Function

#End Region

#Region "Check For Multiple Identifiers "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To check for multiple identifiers
    'Created        : 13/06/2011
    Public Function CheckMultipleIdentifiers(IdentifierFileValue As String, _
        MultipleIdentifiers As String()) As Boolean

        'Variable Declarations
        Dim Identifier As String = Nothing, Index As Short = 0, IsExist As Boolean = False

        Try

            'If Array has values - Start
            If Not MultipleIdentifiers Is Nothing Then

                'Loop through the multiple identifiers-start
                For Index = 0 To MultipleIdentifiers.GetUpperBound(0)

                    'Check if identifier matches-start
                    If IdentifierFileValue = MultipleIdentifiers(Index) Then
                        Return True
                        Exit Try
                    End If
                    'Check if identifier matches-stop

                Next
                'Loop through the multiple identifiers-stop

            End If
            'If Array has values - Stop

        Catch ex As Exception

        End Try

    End Function

#End Region

#Region "File Upload Check "

    'Author     : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose    : To File Uploaded Check
    'Created    : 28/09/2012
    Public Function FileUploadedCheck(ByVal FileTypeId As Short, ByVal InputFileName As String,
        ByRef FileErrors As DataTable, ByVal OrganizationId As Integer,
        ByVal FileTypeErrorFolder As String, ByVal OrgCode As String) As Boolean

        Try

            'if file Uploaded Previously - Start
            If clsGeneric.NullToShort(GetCommonScalarValue(Helper._GetCommon.Duplicate_File_Check.ToString(),
                Path.GetFileNameWithoutExtension(InputFileName), Path.GetExtension(InputFileName))) > 0 Then

                'Update Error Log - Start
                Call UpdateErrorTable(FileErrors, OrganizationId, InputFileName, String.Empty, String.Empty,
                    String.Empty, Helper._ErrorType.Duplicate_File.ToString(), 0)
                'Update Error Log - Stop

                'Log File Errors - Start
                Call LogFileErrors(OrganizationId, InputFileName, FileErrors,
                    FileTypeErrorFolder, FileTypeId, OrgCode)
                'Log File Errors - Stop

                Return True

            End If
            'if file Uploaded Previously - Stop

            Return False

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return True

        End Try

    End Function

#End Region

#Region "IC Checking "

    'Author     : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose    : IC Checking for given Instruction Type
    'Created    : 28/09/2012
    Public Sub IdentityCheck(ByRef FileErrors As DataTable, ByVal InstructionType As Short,
        ByVal OrganizationId As Integer, ByVal InputFileName As String, ByVal DataType As Short,
        ByVal LineCounter As Integer, ByVal NewIc As String, ByVal OldIc As String,
        ByVal PassportNo As String, ByVal CountryCode As String)

        Try

            'If LHDN File - Start
            If InstructionType = PPS.InstructionFileType.LHDN Then

                'Check for the NewIc and Related Fields - Start
                If FormHelp.IsBlank(NewIc) And FormHelp.IsBlank(OldIc) And (FormHelp.IsBlank(PassportNo) _
                    Or FormHelp.IsBlank(CountryCode)) Then

                    'Update Error Log - Start
                    Call UpdateErrorTable(FileErrors, OrganizationId, InputFileName, Helper.Body,
                        DataType, String.Empty, Helper._ErrorType.Invalid_IC_Fields.ToString(), LineCounter)
                    'Update Error Log - Stop

                End If
                'Check for the NewIc and Related Fields - Stop

            End If
            'If LHDN File - Stop

            'If ZAKAT File - Start
            If InstructionType = PPS.InstructionFileType.Zakat Then

                'Check for the NewIc/OldIc Fields - Start
                If FormHelp.IsBlank(NewIc) And FormHelp.IsBlank(OldIc) Then

                     'Update Error Log - Start
                    Call UpdateErrorTable(FileErrors, OrganizationId, InputFileName, Helper.Body,
                        DataType, String.Empty, Helper._ErrorType.Invalid_IC_Fields.ToString(), LineCounter)
                    'Update Error Log - Stop

                End If
                'Check for the NewIc/OldIc Fields - Stop

            End If
            'If ZAKAT File - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "To get the  Organization Name "

    'Created By: Vasantha Ramakrishna
    'Purpose   : To get the  Organization Name
    'Added On  : 29/11/2013 
    Public Function GetOrgName(ByVal OrganizationId As Integer) As String

        Try

            Return _DataBase.GetValue(_Helper.SqlGetOrgName & OrganizationId)

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Function

#End Region

End Class

