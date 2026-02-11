#Region "NameSpaces "

Imports System.IO
Imports System.Data
Imports System.Text
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection

#End Region

Public Class Outward

#Region "Global Declarations "

    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()
    Private _Mail As New Mail()

    'Variables
    Private TrailerDisplay As Short = 0
    Private PCBTotalAmount As Decimal = 0
    Private CP38TotalAmount As Decimal = 0
    Private NewLineType As Short = 0

#End Region

#Region "Create File "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Create File
    'Created        : 17/10/2008
    Public Sub CreateFiles()

        'Create Instances - Start
        Dim FileErrors As New DataTable
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim OutputFiles As DataTable = Nothing
        Dim FileSettings As DataSet = Nothing
        Dim FilesToCreate As DataTable = Nothing
        Dim DistinctFieldRow As DataRow = Nothing
        Dim InputFileContents As DataSet = Nothing
        Dim InputFileSettings As DataTable = Nothing
        Dim _StringBuilder As StringBuilder = Nothing
        Dim BodyTrailerSettings As DataTable = Nothing
        'Create Instances - Stop

        'Variables Declarations - Start
        Dim FileTypeStatus As Short = 0, CreateFileName As String = Nothing, FileTypeFormat As Short = 0
        Dim CatchMessage As String = Nothing, OutputFileType As Short = 0, PaymentDate As String = Nothing
        Dim BodyContent As String = Nothing, FooterContent As String = Nothing, FileTypeDelimiter As Short = 0
        Dim OrganizationId As Integer = 0, InputFileType As Short = 0, InputFileId As Integer = 0, CreateOnPaymentDate As Short = 0
        Dim HeaderContent As String = Nothing, SQLStatement As String = Nothing, DistinctFilter As String = Nothing, DistinctCount As Short = 0
        Dim FileTypeName As String = Nothing, FileTypeFolder As String = Nothing, Index As Short = 0, DistinctFilterValues As String() = Nothing
        Dim FileExtension As String = Nothing, FileNameFormat As String = Nothing, DistinctFilterValue As String = Nothing, InstructionFileType As Short = 0
        'Variables Declarations - Stop

        Try

            'Add Columns to File Errors
            Call _Helper.AddColumns(Helper._TableType.FileError, FileErrors)

            'Get files to be created - Startii
            FilesToCreate = _Common.GetData(_Helper.GetFileDetailsSql & _
                " 0," & Convert.ToInt16(PPS.FileType.Inward))
            'Get files to be created - Stop

            'Loop thro the files to be created - Start
            For Each _DataRow_1 In FilesToCreate.Rows

                'Get Values - Start
                InputFileId = _DataRow_1(_Helper.ColFileId)
                InputFileType = _DataRow_1(_Helper.InFileType)
                OrganizationId = _DataRow_1(_Helper.OrganizationId)
                PaymentDate = String.Format("{0:dd/MM/yyyy}", _DataRow_1(_Helper.PaymentDate))
                'Get Values - Stop

                'if Date Checking - Start
                If Convert.ToDateTime(PaymentDate) < DateTime.Today Then

                    'Block File since past payment/debit date
                    Call _Common.UpdateFileStatus(InputFileId, PPS.FileType.Blocked)

                    Continue For

                ElseIf _Helper.CheckPaymentDate = EnumHelp.YesNo.Yes Then

                    If Convert.ToDateTime(PaymentDate) <> DateTime.Today Then
                        'Skip, if not current date
                        Continue For
                    End If

                End If
                'if Date Checking - Stop

                'get Input File Contents
                InputFileContents = _Common.GetFileContents(InputFileType, InputFileId)

                'Get Output File Details
                OutputFiles = _Common.GetData(_Helper.OutputFileTypeSql & " 0," & InputFileType)

                'Loop thro the output files - Start
                For Each _DataRow In OutputFiles.Rows

                    'Get Values - Start
                    NewLineType = clsGeneric.NullToShort(_DataRow(_Helper.NewLineType))
                    OutputFileType = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeId))
                    FileTypeName = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeName))
                    TrailerDisplay = clsGeneric.NullToShort(_DataRow(_Helper.TrailerDisplay))
                    FileNameFormat = clsGeneric.NullToString(_DataRow(_Helper.FileNameFormat))
                    FileExtension = clsGeneric.NullToString(_DataRow(_Helper.ColFileExtension))
                    FileTypeStatus = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeStatus))
                    FileTypeFormat = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeFormat))
                    FileTypeFolder = clsGeneric.NullToString(_DataRow(_Helper.ColFileTypeFolder))
                    FileTypeDelimiter = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeDelimiter))
                    CreateOnPaymentDate = clsGeneric.NullToShort(_DataRow(_Helper.CreateOnPaymentDate))
                    'Get Values - Stop

                    'Check the file Creation date-start
                    If CreateOnPaymentDate = EnumHelp.YesNo.Yes Then

                        If Convert.ToDateTime(PaymentDate) <> DateTime.Today Then
                            'Skip, if not current date
                            Continue For
                        End If

                    End If
                    'Check the file Creation date-stop

                    'if folder exists  and file type status active - Start
                    If (Directory.Exists(FileTypeFolder)) And _
                        FileTypeStatus = Convert.ToInt16(EnumHelp.Status.Active) Then

                        'Reset Values - Start
                        PCBTotalAmount = 0
                        CP38TotalAmount = 0
                        'Reset Values - Stop

                        'Get MaxLink File  Settings - Start
                        FileSettings = _Common.GetFileSettingsDataSet(PPS.FileType.Outward.ToString(), _
                            OutputFileType)
                        'Get MaxLink File  Settings - Stop

                        'Get Input File Settings - Start
                        InputFileSettings = _Common.GetFileSettings( _
                            PPS.FileType.Inward.ToString(), InputFileType, 0)
                        'Get Input File Settings - Stop

                        'Get the Instruction FileType - Start
                        InstructionFileType = _Common.GetCommonScalarValue(Helper._GetCommon. _
                            InstructionFileType.ToString(), InputFileType)
                        'Get the Instruction FileType - Stop

                        'Get the Specified(distinct Filter) Row - Start
                        DistinctFieldRow = _Common.GetFieldRow( _
                        FileSettings.Tables(PPS.ContentType.Body.ToString()), 0, _
                        PPS.PredefinedOptions.Distinct_Filter)
                        'Get the Specified(distinct Filter) Row - Stop

                        If Not DistinctFieldRow Is Nothing Then

                            'Assign the Values from DistinctRow - Start
                            DistinctFilter = clsGeneric.NullToString(DistinctFieldRow(_Helper.ColDefaultValue))
                            DistinctFilterValues = clsGeneric.SplitString(DistinctFilter, clsGeneric.AddComma())
                            'Assign the Values from DistinctRow - Stop

                            'Checking of Distinct Values - Start
                            If DistinctFilterValues.Length > 0 Then

                                'Create Instances - Start                            
                                Dim MatchingRows As DataTable = Nothing
                                Dim UnMatchedRows As DataTable = Nothing
                                Dim HeaderDetails As DataTable = Nothing
                                Dim FooterDetails As DataTable = Nothing
                                Dim TrailerDetails As DataTable = Nothing
                                'Create Instances - Stop

                                'Get Details - Start
                                HeaderDetails = InputFileContents.Tables(Helper.Header)
                                FooterDetails = InputFileContents.Tables(Helper.Footer)
                                TrailerDetails = InputFileContents.Tables(Helper.BodyTrailer)
                                'Get Details - Stop

                                'Get the Body Transactions
                                UnMatchedRows = InputFileContents.Tables(Helper.Body)

                                'loop thro the Array - Start
                                For Index = 0 To DistinctFilterValues.GetUpperBound(0)

                                    'get The Value from String Array
                                    DistinctFilterValue = clsGeneric.NullToString(DistinctFilterValues(Index))

                                    'Get the Matching Rows Only - Start
                                    MatchingRows = Nothing
                                    MatchingRows = DataHelp.GetMatchingRows(UnMatchedRows, _
                                        clsGeneric.NullToString(DistinctFieldRow(_Helper.FieldDesc)), _
                                            DistinctFilterValue, UnMatchedRows)
                                    'Get the Matching Rows Only - Stop

                                    'Remove the tables From DataSet - Start
                                    InputFileContents.Tables.Remove(Helper.Header)
                                    InputFileContents.Tables.Remove(Helper.Body)
                                    InputFileContents.Tables.Remove(Helper.Footer)
                                    InputFileContents.Tables.Remove(Helper.BodyTrailer)
                                    'Remove the tables From DataSet - Stop

                                    'Add the tables To DataSet - Start
                                    InputFileContents.Tables.Add(HeaderDetails)
                                    InputFileContents.Tables.Add(MatchingRows)
                                    InputFileContents.Tables.Add(FooterDetails)
                                    InputFileContents.Tables.Add(TrailerDetails)
                                    'Add the tables To DataSet - Stop

                                    'Get the Contents write to File - Start
                                    Call GetContents(OrganizationId, InstructionFileType, InputFileType, InputFileId, PaymentDate,
                                        OutputFileType, FileTypeName, FileExtension, TrailerDisplay, FileTypeStatus, FileTypeFormat,
                                        FileTypeFolder, FileNameFormat, FileTypeDelimiter, FileSettings, InputFileSettings, InputFileContents)
                                    'Get the Contents write to File - Stop

                                Next
                                'loop thro the Array - Stop

                            Else

                                'Get the Contents write to File - Start
                                Call GetContents(OrganizationId, InstructionFileType, InputFileType, InputFileId, PaymentDate,
                                      OutputFileType, FileTypeName, FileExtension, TrailerDisplay, FileTypeStatus, FileTypeFormat,
                                      FileTypeFolder, FileNameFormat, FileTypeDelimiter, FileSettings, InputFileSettings, InputFileContents)
                                'Get the Contents write to File - Stop


                            End If
                            'Checking of Distinct Values - Stop
                        Else

                            'Get the Contents write to File - Start
                            Call GetContents(OrganizationId, InstructionFileType, InputFileType, InputFileId, PaymentDate,
                                  OutputFileType, FileTypeName, FileExtension, TrailerDisplay, FileTypeStatus, FileTypeFormat,
                                  FileTypeFolder, FileNameFormat, FileTypeDelimiter, FileSettings, InputFileSettings, InputFileContents)
                            'Get the Contents write to File - Stop

                        End If

                    End If
                Next
                'Loop thro the output files - Stop

            Next
            'Loop thro the files to be created - Stop

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        Finally

            GC.Collect(0)

        End Try

    End Sub

#End Region

#Region "Get Contents From DataBase and Create File "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get File Contents
    'Created        : 17/10/2008
    Private Sub GetContents(ByVal OrganizationId As Integer, _
        ByVal InstructionFileType As Short, ByVal InputFileType As Short, _
        ByVal InputFileId As Integer, ByVal PaymentDate As String, _
        ByVal OutputFileType As Short, ByVal FileTypeName As String, _
        ByVal FileExtension As String, ByVal TrailerDisplay As Short, _
        ByVal FileTypeStatus As Short, ByVal FileTypeFormat As Short, _
        ByVal FileTypeFolder As String, ByVal FileNameFormat As String, _
        ByVal FileTypeDelimiter As Short, ByVal FileSettings As DataSet, _
        ByVal InputFileSettings As DataTable, ByVal InputFileContents As DataSet)

        'Create Instances - Start
        Dim FileErrors As New DataTable
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim OutputFiles As DataTable = Nothing
        Dim FilesToCreate As DataTable = Nothing
        Dim DistinctFieldRow As DataRow = Nothing
        Dim _StringBuilder As StringBuilder = Nothing
        'Create Instances - Stop

        'Variables Declarations - Start
        Dim OrgMailIds As String = Nothing, BackUserMailIds As String = Nothing
        Dim BodyContent As String = Nothing, FooterContent As String = Nothing, MailCounter As Short = 1
        Dim CatchMessage As String = Nothing, CreateFileName As String = Nothing, OrgCode As String = Nothing
        Dim HeaderContent As String = Nothing, SQLStatement As String = Nothing, MailBodyContent As String = Nothing
        'Variables Declarations - Stop

        Try

            'Add Columns to File Errors
            Call _Helper.AddColumns(Helper._TableType.FileError, FileErrors)

            'Get Header Contents - Start
            HeaderContent = GetFileContents(OrganizationId, InputFileType, OutputFileType, InputFileId, _
                FileSettings.Tables(Helper.Header), InputFileContents, PPS.ContentType.Header, Nothing, FileTypeName, _
                FileTypeFormat, FileTypeDelimiter, FileErrors).ToString()
            'Get Header Contents - Stop

            'Get Body Contents - Start
            BodyContent = GetFileContents(OrganizationId, InputFileType, OutputFileType, InputFileId, _
                FileSettings.Tables(Helper.Body), InputFileContents, PPS.ContentType.Body, _
                FileSettings.Tables(Helper.BodyTrailer), FileTypeName, FileTypeFormat, _
                FileTypeDelimiter, FileErrors).ToString()
            'Get body Contents - Stop

            'Get Footer Contents - Start
            FooterContent = GetFileContents(OrganizationId, InputFileType, OutputFileType, InputFileId, _
                FileSettings.Tables(Helper.Footer), InputFileContents, PPS.ContentType.Footer, Nothing, FileTypeName, _
                FileTypeFormat, FileTypeDelimiter, FileErrors).ToString()
            'Get Footer Contents - Stop

            'Get Create File Name - Start
            CreateFileName = _Common.CreateFileName(OrganizationId, FileNameFormat, _
                OutputFileType, InputFileSettings, InputFileContents, InputFileId)
            'Get Create File Name - Stop

            'Append Extension
            CreateFileName &= FileExtension

            'Get Bank Org Code - Start
            Call _Common.GetInputFileDetails(MaxMiddleware.PPS. _
                PredefinedOptions.Bank_Org_Code, InputFileSettings, _
                    InputFileContents, 0, 0, String.Empty, OrgCode)
            'Get Bank Org Code - Stop

            'if header/body/footer contents not blank - Start
            If FileErrors.Rows.Count = 0 Then

                'if file successfully created - Start
                If _Common.CreateFile(FileTypeFolder & CreateFileName, HeaderContent _
                    & BodyContent & FooterContent) Then

                    'Update File Name - Start
                    Call _Common.UpdateFileName(InputFileId, PPS.FileType.Outward, _
                        OutputFileType, CreateFileName)
                    'Update File Name - Stop

                    'Update File Status - Start
                    Call _Common.UpdateFileStatus(InputFileId, PPS.FileType.Outward)
                    'Update File Status - Stop

                    'Sending Mail - Start
                    Call _Mail.SendMail(OrganizationId, InstructionFileType, InputFileId, InputFileContents, _
                       InputFileType, _Helper.GetMailProcessed, OrgCode)
                    'Sending Mail - Stop

                End If
                'if file successfully created - Stop

            Else

                'Log File Errors - Start
                Call _Common.LogFileErrors(OrganizationId, String.Empty, _
                    FileErrors, String.Empty, InputFileType, OrgCode)
                'Log File Errors - Stop

                'Sending Mail - Start
                Call _Mail.SendMail(OrganizationId, InstructionFileType, InputFileId, InputFileContents, _
                    InputFileType, _Helper.GetMailRejected, OrgCode)
                'Sending Mail - Stop

            End If
            'if header/body/footer contents not blank - Stop

            'Clear the Ref Values - Start
            OrgMailIds = String.Empty
            BackUserMailIds = String.Empty
            'Clear the Ref Values - Stop

            'Increment Counter
            MailCounter += 1

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

#Region "Get File Contents "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Create File
    'Created        : 18/03/2008
    Public Function GetFileContents(ByVal OrganizationId As Integer, _
        ByVal InputFileType As Short, ByVal OutputFileType As Short, _
        ByVal InputFileId As Integer, ByVal FileSettings As DataTable, _
        ByVal InputFileContents As DataSet, ByVal ContentType As String, _
        ByVal BodyTrailerSettings As DataTable, ByVal FileTypeName As String, _
        ByVal FileTypeFormat As Short, ByVal FileTypeDelimiter As Short, _
        ByRef FileErrors As DataTable) As StringBuilder

        'Create instance of data row/table
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim _DataRow_2 As DataRow = Nothing
        Dim InputFileSettings As DataTable = Nothing
        Dim OrganizationDefault As DataTable = Nothing
        Dim _BodyTrailerContents As DataTable = Nothing
        Dim InputBodyTrailerSettings As DataTable = Nothing

        'Create Instance of String Builder
        Dim _StringBuilder As New StringBuilder

        'Variable Declarations - Start
        Dim FieldFormat As String = Nothing
        Dim BodyTrailerContent As String = Nothing, ColumnPosition As Short = 0
        Dim BodyTrailerRefCol As String = Nothing, BodyReference As String = Nothing
        Dim FillerChar As Short = 0, RowIndex As Integer = 0, TotalRows As Integer = 0
        Dim BodyTrailerContents As String = Nothing, BodyReferenceCol As String = Nothing
        Dim LineNumber As Integer = 1, FieldId As Short = 0, FieldDesc As String = Nothing
        Dim StartPosition As Short = 0, EndPosition As Short = 0, FieldValue As String = Nothing
        Dim DataType As String = Nothing, LineContent As String = Nothing, FillerType As Short = 0
        Dim Index As Short = 0, DefaultValue As String = Nothing, MatchFieldName As String = Nothing
        Dim PredefinedOptions As String = Nothing, MatchField As Short = 0, FieldOperator As Short = 0
        'Variable Declarations - Stop

        Try

            'Get Input File Settings - Start
            InputFileSettings = _Common.GetFileSettings( _
                PPS.FileType.Inward.ToString(), InputFileType, 0)
            'Get Input File Settings - Stop

            'Get Body Trailer Input File Settings - Start
            InputBodyTrailerSettings = _Common.GetFileSettings( _
                PPS.FileType.Inward.ToString(), InputFileType, PPS.ContentType.Body_Trailer)
            'Get Body Trailer Input File Settings - Stop

            'Get Organization Default Values - Start
            OrganizationDefault = PPS.GetData(_Helper.GetOrgDefaultValues & _
                OrganizationId & "," & OutputFileType, _Generic.SQLConnection, Nothing)
            'Get Organization Default Values - Stop

            'Get Total File Contents Row - Start
            TotalRows = clsGeneric.NullToInteger(InputFileContents.Tables( _
                _Helper.GetContentType(ContentType)).Rows.Count)
            'Get Total File Contents Row - Stop

            'get Body Reference/Body Trailer Reference Column Name/Contents - Start
            If Not TrailerDisplay = PPS.DisplayBodyTrailer.None And _
                ContentType = PPS.ContentType.Body Then
                _BodyTrailerContents = InputFileContents.Tables(PPS.ContentType.Body_Trailer.ToString())
                Call _Common.GetFieldDescription(FileSettings, 0, PPS.PredefinedOptions. _
                    Body_Reference, BodyReferenceCol)
                Call _Common.GetFieldDescription(BodyTrailerSettings, 0, PPS.PredefinedOptions. _
                    Body_Trailer_Reference, BodyTrailerRefCol)
            End If
            'get Body Reference/Body Trailer Reference Column Name/Contents - Stop

            'loop thro the number of file contents rows - start
            For RowIndex = 0 To TotalRows - 1

                'loop thro the file settings table - start
                For Each _DataRow In FileSettings.Rows

                    'Get Values - Start
                    FieldId = clsGeneric.NullToShort(_DataRow(_Helper.FieldId))
                    DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                    FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                    MatchField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                    FillerChar = clsGeneric.NullToShort(_DataRow(_Helper.FillerChar))
                    FillerType = clsGeneric.NullToShort(_DataRow(_Helper.FillerType))
                    EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                    FieldFormat = clsGeneric.NullToString(_DataRow(_Helper.FieldFormat))
                    DefaultValue = clsGeneric.NullToString(_DataRow(_Helper.ColDefaultValue))
                    FieldOperator = clsGeneric.NullToShort(_DataRow(_Helper.FieldOperator))
                    StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                    PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                    ColumnPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColColumnPosition))
                    'Get Values - Stop

                    'If Options is Distinct Filter - Start
                    If PredefinedOptions = PPS.PredefinedOptions.Distinct_Filter Then
                        Continue For
                    End If
                    'If Options is Distinct Filter - Stop

                    'if default value available - Start
                    If Not MaxMiddleware.Helper.IsBlank(DefaultValue) Then

                        'get Field Value
                        FieldValue = DefaultValue

                    ElseIf MatchField > 0 And FieldOperator = _
                        EnumHelp.FieldOperator.Default Then

                        'get Field Value - Start
                        Call _Common.GetInputFileDetails(0, InputFileSettings, _
                            InputFileContents, RowIndex, MatchField, MatchFieldName, _
                                FieldValue)
                        'get Field Value - Stop

                    End If
                    'if default value available - Stop

                    'Special field Validation/Adding based on the Predefined Options - Start
                    If PredefinedOptions = PPS.PredefinedOptions.CP38_Total_Amount_CT Then
                        CP38TotalAmount = FieldValue
                    ElseIf PredefinedOptions = PPS.PredefinedOptions.PCB_Total_Amount_PT Then
                        PCBTotalAmount = FieldValue
                    ElseIf PredefinedOptions = PPS.PredefinedOptions.Detail_HashTotal Then
                        'Store the Total of TaxRefNo from Body and Add the CP38 and PCB Totals at output
                        FieldValue = clsGeneric.NullToInteger(FieldValue) + _
                            clsGeneric.NullToInteger(PCBTotalAmount) + clsGeneric.NullToInteger(CP38TotalAmount)

                        'Assign the Detail Hash Total Sum to GlobalProperty
                        Helper.LHDNHashTotal = clsGeneric.NullToInteger(Helper.LHDNHashTotal) + clsGeneric.NullToInteger(FieldValue)
                    End If
                    'Special field Validation/Adding based on the Predefined Options - Stop

                    'Build Predefined Option Value - Start
                    If PredefinedOptions > 0 Then
                        FieldValue = _Common.BuildPredefinedOption(FieldValue, PredefinedOptions, _
                            StartPosition, EndPosition, RowIndex)
                    End If
                    'Build Predefined Option Value - Stop

                    'Check if Organization has default Value - Start
                    If OrganizationDefault.Rows.Count > 0 Then
                        'loop thro the organization default values - Start
                        For Each _DataRow_2 In OrganizationDefault.Rows
                            'if the output field has default value - Start
                            If FieldId = _DataRow_2(_Helper.FieldId) Then
                                FieldValue = _DataRow_2(_Helper.ColDefaultValue)
                                Exit For
                            End If
                            'if the output field has default value - Stop
                        Next
                        'loop thro the organization default values - Stop
                    End If
                    'Check if Organization has default Value - Stop

                    'Check Predefined Options Value - Start
                    Call _Common.OptionTypeValidator(OrganizationId, FileTypeName, _
                            PPS.ContentType.Body.ToString(), DataType, FieldDesc, RowIndex, _
                                PredefinedOptions, FieldValue, FileErrors)
                    'Check Predefined Options Value - Stop

                    'Check if the Field Value length greater than required length - Start
                    If FileTypeFormat = EnumHelp.FileFormat.Text Then
                        If Not _Helper.IsLengthValid(FieldValue, StartPosition, EndPosition) Then
                            'Update Error Log
                            _Common.UpdateErrorTable(FileErrors, OrganizationId, FileTypeName, ContentType, _
                                DataType, FieldDesc, Helper._ErrorType.Invalid_Length, RowIndex)
                        End If
                    End If
                    'Check if the Field Value length greater than required length - Stop

                    'Check for Field Format - Start
                    If Not FormHelp.IsBlank(FieldFormat) Then
                        FieldValue = _Common.GetFieldSubString(FieldFormat, FieldValue)
                    End If
                    'Check for Field Format - Stop

                    'Fill Remaining to meet required length - Start
                    If FileTypeFormat = EnumHelp.FileFormat.Text Then
                        FieldValue = _Common.StringFiller(FieldValue, FillerType, _
                            FillerChar, StartPosition, EndPosition)
                    End If
                    'Fill Remaining to meet required length - Stop

                    'If Delimited File, Add Delimiter - Start
                    If FileTypeFormat = EnumHelp.FileFormat.Delimited Then
                        If Not FormHelp.IsBlank(LineContent) Then
                            FieldValue = Chr(FileTypeDelimiter).ToString() & FieldValue
                        End If
                    End If
                    'If Delimited File, Add Delimiter - Stop


                    'Append Field Value
                    LineContent = LineContent & FieldValue

                    'Clear Values
                    FieldValue = String.Empty

                Next
                'loop thro the file settings table - stop

                'if line content not blank - Start
                If Not MaxMiddleware.Helper.IsBlank(LineContent) Then

                    'Build Body Trailer - Start
                    If Not TrailerDisplay = PPS.DisplayBodyTrailer.None And _
                        ContentType = PPS.ContentType.Body Then

                        'Get Body Reference Value - Start
                        Call _Common.GetInputFileDetails(PPS.PredefinedOptions.Body_Reference, _
                            InputFileSettings, InputFileContents, RowIndex, 0, Nothing, _
                                BodyReference)
                        'Get Body Reference Value - Start

                        'Get Body Trailer Contents - Start
                        BodyTrailerContent = GetBodyTrailer(InputBodyTrailerSettings, _
                            BodyTrailerSettings, _BodyTrailerContents, BodyTrailerRefCol, _
                            BodyReference)
                        'Get Body Trailer Contents - Stop

                        'Append Body Trailer contents based on display option - Start
                        If Not MaxMiddleware.Helper.IsBlank(BodyTrailerContent) Then
                            If TrailerDisplay = PPS.DisplayBodyTrailer.After_Each_Body Then
                                'Append Trailer Contents after Body Line
                                LineContent &= Environment.NewLine & BodyTrailerContent
                            ElseIf TrailerDisplay = PPS.DisplayBodyTrailer.End_Body Then
                                'keep Appending the Body Trailer Contents
                                BodyTrailerContents &= BodyTrailerContent & Environment.NewLine
                            End If
                        End If
                        'Append Body Trailer contents based on display option - Stop

                    End If
                    'Build Body Trailer - Stop

                    'Append String Builder Based on the lineEnd Type-start--Added by Naresh-08-06-11
                    Select Case NewLineType

                        Case Helper._LineEndType.LineFeed
                            _StringBuilder.Append(LineContent & vbLf)
                        Case Helper._LineEndType.CarriageReturn
                            _StringBuilder.Append(LineContent & vbCancel)
                        Case Helper._LineEndType.NewLine
                            _StringBuilder.Append(LineContent & Environment.NewLine)

                    End Select
                    'Append String Builder Based on the lineEnd Type-stop

                    'Clear Values
                    LineContent = String.Empty
                    BodyReference = String.Empty

                End If
                'if line content not blank - Stop

            Next
            'loop thro the number of file contents rows - stop

            'Append Body Trailer - Start
            If ContentType = PPS.ContentType.Body And _
                Not MaxMiddleware.Helper.IsBlank(BodyTrailerContents) And _
                TrailerDisplay = PPS.DisplayBodyTrailer.End_Body Then
                'Append String Builder
                _StringBuilder.Append(BodyTrailerContents)
                'Clear Body Trailer
                BodyTrailerContents = String.Empty
            End If
            'Append Body Trailer - Stop

            Return _StringBuilder

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        Finally

            GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Get Body Trailer Contents "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Build Body Trailer
    'Created        : 18/12/2008
    Private Function GetBodyTrailer(ByVal InputBodyTrailerSettings As DataTable, _
        ByVal BodyTrailerSettings As DataTable, ByVal BodyTrailerContents As DataTable, _
        ByVal BodyTrailerReferenceCol As String, ByVal BodyReference As String) As String

        'Create instance of data row/table
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim _BodyTrailerContents As DataTable = Nothing

        'Variable
        Dim TrailerContent As String = Nothing, TrailerContents As String = Nothing
        Dim FieldDesc As String = Nothing, MatchField As Short = 0, FillerChar As Short = 0
        Dim FillerType As Short = 0, EndPosition As Short = 0, DefaultValue As String = Nothing
        Dim BodyTrailerContent As String = Nothing, FieldId As Short = 0, DataType As Short = 0
        Dim FieldOperator As Short = 0, StartPosition As Short = 0, PredefinedOptions As Short = 0
        Dim FieldValue As String = Nothing, MatchFieldName As String = Nothing, Counter As Integer = 1

        Try

            'Get the Respective Body Trailer Records - Start
            _BodyTrailerContents = DataHelp.GetMatchingRows(BodyTrailerContents, _
                BodyTrailerReferenceCol, BodyReference, Nothing)
            'Get the Respective Body Trailer Records - Stop

            'loop thro the Body Trailer Contents - Start
            For Each _DataRow_1 In _BodyTrailerContents.Rows

                'loop thro the file settings Table - Start
                For Each _DataRow In BodyTrailerSettings.Rows

                    'Get Values - Start
                    FieldId = clsGeneric.NullToShort(_DataRow(_Helper.FieldId))
                    DataType = clsGeneric.NullToShort(_DataRow(_Helper.DataType))
                    FieldDesc = clsGeneric.NullToString(_DataRow(_Helper.FieldDesc))
                    MatchField = clsGeneric.NullToShort(_DataRow(_Helper.MatchField))
                    FillerChar = clsGeneric.NullToShort(_DataRow(_Helper.FillerChar))
                    FillerType = clsGeneric.NullToShort(_DataRow(_Helper.FillerType))
                    EndPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColEndPosition))
                    DefaultValue = clsGeneric.NullToString(_DataRow(_Helper.ColDefaultValue))
                    FieldOperator = clsGeneric.NullToShort(_DataRow(_Helper.FieldOperator))
                    StartPosition = clsGeneric.NullToShort(_DataRow(_Helper.ColStartPosition))
                    PredefinedOptions = clsGeneric.NullToShort(_DataRow(_Helper.PreDefined))
                    'Get Values - Stop

                    'if default value available - Start
                    If Not MaxMiddleware.Helper.IsBlank(DefaultValue) Then

                        'get Field Value
                        FieldValue = DefaultValue

                    ElseIf MatchField > 0 And FieldOperator = _
                        EnumHelp.FieldOperator.Default Then

                        'Get Match Field Name - Start
                        Call _Common.GetFieldDescription(InputBodyTrailerSettings, _
                            MatchField, 0, MatchFieldName)
                        'Get Match Field Name - Stop

                        'get Match Field Value - Start
                        If _DataRow_1.Table.Columns.Contains(MatchFieldName) Then
                            FieldValue = clsGeneric.NullToString(_DataRow_1(MatchFieldName))
                        End If
                        'get Match Field Value - Stop

                    End If
                    'if default value available - Stop

                    'Fill Remaining to meet required length - Start
                    TrailerContent &= _Common.StringFiller(FieldValue, FillerType, _
                        FillerChar, StartPosition, EndPosition)
                    'Fill Remaining to meet required length - Stop

                Next
                'loop thro the file settings Table - Stop

                'Append Body Trailer Contents - Start
                If Not Counter = _BodyTrailerContents.Rows.Count Then
                    'Append Contents and New Line
                    TrailerContents &= TrailerContent & Environment.NewLine
                Else
                    'Append Contents only
                    TrailerContents &= TrailerContent
                End If
                'Append Body Trailer Contents - Stop

                'Clear Values
                TrailerContent = String.Empty

                'Increment Counter
                Counter = Counter + 1

            Next
            'loop thro the Body Trailer Contents - Stop

            Return TrailerContents

        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        Finally

            GC.Collect(0)

        End Try

    End Function

#End Region

End Class
