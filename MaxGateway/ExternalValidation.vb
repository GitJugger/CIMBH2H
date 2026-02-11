#Region "NameSpaces "

Imports System
Imports System.IO
Imports MaxGeneric
Imports System.Text
Imports MaxMiddleware
Imports System.Reflection

#End Region

Public Class ExternalValidation

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()
    Private _DataBase As New MaxModule.DataBase()
    'Create Instances - Stop

#End Region

#Region "Validate Predefined Options Aganist Web Database "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Validate Predefined Options Aganist Web Database
    'Created        : 02/06/2009
    Public Sub Predefined(ByVal OrganizationId As Integer, ByVal FileName As String,
        ByVal FileContents As DataSet, ByVal RequiredData As DataTable, ByRef FileErrors As DataTable,
        ByVal CustomerFileName As String, ByVal ExternalValidation As Short,
        Optional ByVal FileTypeId As Short = 0)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim CheckOrgTable As DataTable = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim Predefined As Short = 0, ContentType As Short = 0, DataType As Short = 0
        Dim ValidateOrgCode As String = Nothing, ValidatePayDate As String = Nothing
        Dim FileOrgCode As String = Nothing, OrgCode As String = Nothing, SqlStatement As String = Nothing
        Dim FieldDesc As String = Nothing, FieldValue As String = Nothing, BatchNumber As String = Nothing
        'Variable Declarations - Stop

        Try

            'Check weather External Validation is Yes or No
            If ExternalValidation = EnumHelp.YesNo.Yes Then

                'loop thro the required Data table - Start
                For Each _DataRow In RequiredData.Rows

                    'Get Values - Start
                    DataType = _DataRow(_Helper.ReqDataType)
                    FieldDesc = _DataRow(_Helper.ReqFieldDesc)
                    Predefined = _DataRow(_Helper.ReqPredefined)
                    ContentType = _DataRow(_Helper.ReqContentType)
                    FieldValue = clsGeneric.NullToString(_DataRow(_Helper.ReqFileValue))
                    'Get Values - Stop

                    'Check Predefined - Start
                    Select Case Predefined

                        Case PPS.PredefinedOptions.Bank_Org_Code

                            'Get File Org Code
                            FileOrgCode = clsGeneric.NullToString(FieldValue)

                            'Build Sql Statement - Start
                            SqlStatement = _Helper.SQLCheckOrgCode & FileOrgCode
                            SqlStatement &= clsGeneric.AddComma() & OrganizationId
                            'Build Sql Statement - Stop

                            'Check Org Table
                            CheckOrgTable = _Common.GetData(SqlStatement)

                            'Check If Org Code in file does not match Org Code in Database - Start
                            If Not CheckOrgTable.Rows.Count > 0 Then

                                'Update Error Log - Start
                                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, CustomerFileName, ContentType, DataType,
                                    FieldDesc, Helper._ErrorType.Invalid_Data & FieldDesc, 0)
                                'Update Error Log - Stop

                            End If
                            'Check If Org Code in file does not match Org Code in Database - Stop

                        Case PPS.PredefinedOptions.Validate_BankOrgCode_VB

                            'Build Sql Statement - Start
                            SqlStatement = _Helper.SQLCheckOrgCode & FileOrgCode
                            SqlStatement &= clsGeneric.AddComma() & OrganizationId
                            'Build Sql Statement - Stop

                            'Check Org Table
                            CheckOrgTable = _Common.GetData(SqlStatement)

                            'Check If Org Code in file does not match Org Code in Database - Start
                            If Not CheckOrgTable.Rows.Count > 0 Then

                                'Update Error Log - Start
                                Call _Common.UpdateErrorTable(FileErrors, OrganizationId, CustomerFileName, ContentType, DataType,
                                    FieldDesc, Helper._ErrorType.Invalid_Data & FieldDesc, 0)
                                'Update Error Log - Stop

                            Else
                                'Assign values for further validation
                                ValidateOrgCode = FileOrgCode
                            End If
                            'Check If Org Code in file does not match Org Code in Database - Stop

                        Case PPS.PredefinedOptions.Validate_BatchNumber_VN
                            BatchNumber = clsGeneric.NullToString(FieldValue)

                        Case PPS.PredefinedOptions.Validate_PaymentDate_DDMMYYYY_VP
                            ValidatePayDate = clsGeneric.NullToString(FieldValue)

                    End Select
                    'Check Predefined - Stop

                Next
                'loop thro the required Data table - Stop

                'if Organization Code and Payment Date Not blank - Start
                If Not FormHelp.IsBlank(ValidateOrgCode) And Not FormHelp.IsBlank(ValidatePayDate) Then

                    'Build Sql Statement - Start
                    SqlStatement = _Helper.SqlDuplicateFileCheck & OrganizationId
                    SqlStatement &= clsGeneric.AddComma & clsGeneric.AddQuotes(ValidateOrgCode)
                    SqlStatement &= clsGeneric.AddComma & clsGeneric.AddQuotes(BatchNumber)
                    SqlStatement &= clsGeneric.AddComma & FileTypeId
                    SqlStatement &= clsGeneric.AddComma & clsGeneric.AddQuotes(ValidatePayDate)
                    'Build Sql Statement - Stop

                    'if Duplicate Content available - Start
                    If clsGeneric.NullToShort(_DataBase.GetValue(SqlStatement)) > 0 Then

                        'Update Error Log - Start
                        Call _Common.UpdateErrorTable(FileErrors, OrganizationId, CustomerFileName, String.Empty,
                            String.Empty, String.Empty, Helper._ErrorType.Duplicate_Content.ToString(), 0)
                        'Update Error Log - Stop

                    End If
                    'if Duplicate Content available - Stop

                End If
                'if Organization Code and Payment Date Not blank - Stop

            End If
            'If external validation is true-stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

End Class
