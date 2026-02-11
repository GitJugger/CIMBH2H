#Region "NameSpaces "

Imports System.IO
Imports System.Data
Imports System.Text
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection

#End Region

Public Class Consolidate

#Region "Global Declarations "

    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()
    Private _OutWard As New Outward()

    'Variables
    Private TrailerDisplay As Short = 0
#End Region

#Region "File Consolodation "

    Public Sub FileConsolidation()

        'Declare Instances - Start
        Dim FileErrors As New DataTable
        Dim _DataRow As DataRow = Nothing
        Dim _DataRow_1 As DataRow = Nothing
        Dim _DataRow_2 As DataRow = Nothing
        Dim _DataRow_3 As DataRow = Nothing
        Dim FileSettings As DataSet = Nothing
        Dim OutputFiles As DataTable = Nothing
        Dim InputFileContents As DataSet = Nothing
        Dim InputFileSettings As DataTable = Nothing
        Dim ConsolidateDetails As DataTable = Nothing
        Dim ConsolidateFileTypes As DataTable = Nothing
        'Declare Instances - Stop

        'Declare Variables - Start
        Dim InputFileIdsArray As String() = Nothing
        Dim InputFileId As Integer = 0, InputFileType As Short = 0
        Dim FileTypeStatus As Short = 0, FileTypeFormat As Short = 0
        Dim OrganizationId As Integer = 0, OrgCode As String = Nothing
        Dim CatchMessage As String = Nothing, OutputFileType As Short = 0
        Dim FileTypeDelimiter As Short = 0, InstructionFileType As Short = 0
        Dim FileTypeName As String = Nothing, FileTypeFolder As String = Nothing
        Dim FileExtension As String = Nothing, FileNameFormat As String = Nothing
        Dim HeaderContent As String = Nothing, CreateFileName As String = Nothing
        Dim ContentsToWrite As String = Nothing, LhdnHeader As String = Nothing, LhdnFooter As String = Nothing
        Dim BodyContent As String = Nothing, FooterContent As String = Nothing, SQLStatement As String = Nothing
        'Declare Variables - Stop

        Try
            'Get Consolidate file Types and Details  - Start
            ConsolidateFileTypes = PPS.GetData(_Helper.SQLGetConsolidateFileTypes, _
                _Generic.SQLConnection, _Generic.SQLTransaction)
            'Get Consolidate file Types and Details  - Stop

            'If the File Types exist - Start
            If ConsolidateFileTypes.Rows.Count > 0 Then

                'Loop thro the files in Consolidated Details - Start
                For Each _DataRow In ConsolidateFileTypes.Rows
                    'Get the Input FileType
                    InputFileType = clsGeneric.NullToShort(_DataRow(_Helper.ColFileTypeId))

                    'Get Output File Details - Start
                    OutputFiles = _Common.GetData(_Helper.OutputFileTypeSql & _
                        " 0," & InputFileType)
                    'Get Output File Details - Stop

                    'Get Consolidate file Ids  - Start
                    ConsolidateDetails = PPS.GetData(_Helper.SQLGetConsolidate & " " & InputFileType, _
                        _Generic.SQLConnection, _Generic.SQLTransaction)
                    'Get Consolidate file Ids - Stop

                    'Get the Instruction FileType - Start
                    InstructionFileType = _Common.GetCommonScalarValue(Helper._GetCommon. _
                        InstructionFileType.ToString(), InputFileType)
                    'Get the Instruction FileType - Stop

                    'If OutPut Files has to Generate - Start
                    If OutputFiles.Rows.Count > 0 Then

                        'Loop thro the output files - Start
                        For Each _DataRow_2 In OutputFiles.Rows

                            'Get Values - Start
                            OutputFileType = clsGeneric.NullToShort(_DataRow_2(_Helper.ColFileTypeId))
                            FileTypeName = clsGeneric.NullToString(_DataRow_2(_Helper.ColFileTypeName))
                            FileExtension = clsGeneric.NullToString(_DataRow_2(_Helper.ColFileExtension))
                            TrailerDisplay = clsGeneric.NullToShort(_DataRow_2(_Helper.TrailerDisplay))
                            FileTypeStatus = clsGeneric.NullToShort(_DataRow_2(_Helper.ColFileTypeStatus))
                            FileTypeFormat = clsGeneric.NullToShort(_DataRow_2(_Helper.ColFileTypeFormat))
                            FileTypeFolder = clsGeneric.NullToString(_DataRow_2(_Helper.ColFileTypeFolder))
                            FileNameFormat = clsGeneric.NullToString(_DataRow_2(_Helper.FileNameFormat))
                            FileTypeDelimiter = clsGeneric.NullToShort(_DataRow_2(_Helper.ColFileTypeDelimiter))
                            'Get Values - Stop

                            'if folder exists  and file type status active - Start
                            If (Directory.Exists(FileTypeFolder)) And _
                                FileTypeStatus = Convert.ToInt16(EnumHelp.Status.Active) Then

                                'Get MaxLink File  Settings - Start
                                FileSettings = _Common.GetFileSettingsDataSet(PPS.FileType.Outward.ToString(), _
                                    OutputFileType)
                                'Get MaxLink File  Settings - Stop

                                'Get Input File Settings - Start
                                InputFileSettings = _Common.GetFileSettings( _
                                    PPS.FileType.Inward.ToString(), InputFileType, 0)
                                'Get Input File Settings - Stop

                                'If the Files exist - Start
                                If ConsolidateDetails.Rows.Count > 0 Then

                                    'Loop thro the files in Consolidated Details - Start
                                    For Each _DataRow_1 In ConsolidateDetails.Rows

                                        'Assign the File Details - Start
                                        InputFileId = clsGeneric.NullToInteger(_DataRow_1(_Helper.ColFileId))
                                        OrganizationId = clsGeneric.NullToInteger(_DataRow_1(_Helper.OrganizationId))
                                        'Assign the File Details - Stop

                                        'get Input File Contents - Start
                                        InputFileContents = _Common.GetFileContents(InputFileType, InputFileId)
                                        'get Input File Contents - Stop

                                        'Get the Instruction FileType - Start
                                        InstructionFileType = _Common.GetCommonScalarValue(Helper._GetCommon. _
                                            InstructionFileType.ToString(), InputFileType)
                                        'Get the Instruction FileType - Stop

                                        'Get Header Contents - Start
                                        HeaderContent = _OutWard.GetFileContents(OrganizationId, _
                                            InputFileType, OutputFileType, InputFileId, _
                                            FileSettings.Tables(PPS.ContentType.Header.ToString()), _
                                            InputFileContents, PPS.ContentType.Header, Nothing, FileTypeName, _
                                            FileTypeFormat, FileTypeDelimiter, FileErrors).ToString()
                                        'Get Header Contents - Stop

                                        'Get Body Contents - Start
                                        BodyContent = _OutWard.GetFileContents(OrganizationId, _
                                            InputFileType, OutputFileType, InputFileId, _
                                            FileSettings.Tables(PPS.ContentType.Body.ToString()), _
                                            InputFileContents, PPS.ContentType.Body, _
                                            FileSettings.Tables(PPS.ContentType.Body_Trailer.ToString()), _
                                            FileTypeName, FileTypeFormat, FileTypeDelimiter, FileErrors).ToString()
                                        'Get body Contents - Stop

                                        'Get Footer Contents - Start
                                        FooterContent = _OutWard.GetFileContents(OrganizationId, _
                                            InputFileType, OutputFileType, InputFileId, _
                                            FileSettings.Tables(PPS.ContentType.Footer.ToString()), _
                                            InputFileContents, PPS.ContentType.Footer, Nothing, FileTypeName, _
                                            FileTypeFormat, FileTypeDelimiter, FileErrors).ToString()
                                        'Get Footer Contents - Stop

                                        'Assign the Header,Body and Footer values to WriteContent - Start
                                        'If LHDN - Start
                                        If InstructionFileType = PPS.InstructionFileType.LHDN Then
                                            If ContentsToWrite Is Nothing Then
                                                LhdnHeader = _Helper.LhdnHeaderType & DateAndTime.Today
                                                ContentsToWrite = LhdnHeader & Environment.NewLine & _
                                                    HeaderContent & BodyContent & FooterContent
                                            Else
                                                ContentsToWrite &= Environment.NewLine & _
                                                    HeaderContent & BodyContent & FooterContent
                                            End If
                                            'If LHDN - Stop
                                            'If Zakat Or SOCSO - Start
                                        ElseIf InstructionFileType = PPS.InstructionFileType.Zakat _
                                            Or InstructionFileType = PPS.InstructionFileType.SOCSO Then

                                            If ContentsToWrite Is Nothing Then
                                                ContentsToWrite = HeaderContent & BodyContent & FooterContent
                                            Else
                                                ContentsToWrite &= Environment.NewLine & _
                                                    HeaderContent & BodyContent & FooterContent
                                            End If
                                            'If Zakat Or SOCSO - Stop
                                        End If
                                        'Assign the Header,Body and Footer values to WriteContent - Stop

                                    Next
                                    'Loop thro the files in Consolidated Details - Stop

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

                                    'if No Errors in retriveing files data- Start
                                    If FileErrors.Rows.Count = 0 Then
                                        'if file successfully created - Start

                                        'If It is LHDN Consolidated thn Add Footer - Start
                                        If InstructionFileType = PPS.InstructionFileType.LHDN Then
                                            LhdnFooter = _Helper.LhdnFooterType & _Common.StringFiller _
                                                (Helper.LHDNHashTotal, 0, 48, 2, 16)

                                            ContentsToWrite &= Environment.NewLine & LhdnFooter

                                        End If
                                        'If It is LHDN Consolidated thn Add Footer - Stop

                                        'Write Contents to file - Start
                                        If _Common.CreateFile(FileTypeFolder & CreateFileName, ContentsToWrite) Then
                                            'Write Contents to file - Stop

                                            'Loop thro the files in Consolidated Details to UpdateName and Status - Start
                                            For Each _DataRow_3 In ConsolidateDetails.Rows

                                                'Assign the File Details
                                                InputFileId = clsGeneric.NullToInteger(_DataRow_3(_Helper.ColFileId))

                                                'Update File Name - Start
                                                Call _Common.UpdateFileName(InputFileId, PPS.FileType.Outward, _
                                                    OutputFileType, CreateFileName)
                                                'Update File Name - Stop

                                                'Update File Status - Start
                                                Call _Common.UpdateFileStatus(InputFileId, PPS.FileType.Outward)
                                                'Update File Status - Stop
                                            Next
                                            'Loop thro the files in Consolidated Details to UpdateName and Status - Stop
                                        End If
                                        'if file successfully created - Stop
                                    Else
                                        'Log File Errors
                                        _Common.LogFileErrors(OrganizationId, String.Empty, _
                                            FileErrors, String.Empty, InputFileType, OrgCode)
                                    End If
                                    'if No Errors in retriveing files data- Stop
                                End If
                                'If the Files exist - Stop
                            End If
                            'if folder exists  and file type status active - Stop

                            'Clear Values - Start
                            ContentsToWrite = Nothing
                            'Clear Values - Stop
                        Next
                        'Loop thro the output files - Stop

                    End If
                    'If OutPut Files has to Generate - Stop



                Next
            End If
            'If the File Types exist - Stop
        Catch ex As Exception

            'log error
            _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

End Class
