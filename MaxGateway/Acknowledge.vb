#Region "NameSpaces "

Imports System
Imports System.IO
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection

#End Region

Public Class Acknowledge

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()
    Private _DataBase As New MaxModule.DataBase()
    'Create Instances - Stop

#End Region

#Region "Acknowledge Notification "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : To Update and Send File Acknowledge/Acknowledge Messages
    'Created        : 04/11/2008
    Public Sub Notification(ByVal InputFileType As Short, ByVal AcknowledgeFileName As String,
        ByVal FileContents As DataTable, ByVal OrganizationId As Integer)

        'Create Instances - Start
        Dim _DataRow As DataRow = Nothing
        Dim FileSettings As DataTable = Nothing
        Dim AcknowledgeDetails As DataTable = Nothing
        'Create Instances - Stop

        'Variable Declarations - Start
        Dim IsAcknowledgeSuccess As Boolean = False
        Dim AcknowledgeId As Short = 0, SQLStatement As String = Nothing
        Dim MailSubject As String = Nothing, MailBody As String = Nothing
        Dim AcknowledgeDesc As String = Nothing, MailTo As String = Nothing
        Dim InputFileId As Integer = 0, AcknowledgeCode As String = Nothing
        Dim AcknowledgeCodeCol As String = Nothing, IsAcknowledgeSend As Boolean = False
        'Variable Declarations - Stop

        Try

            'Build Sql Statement - Start
            SQLStatement = _Helper.SqlGetCommon & Helper._GetCommon.FileName_FileId.ToString()
            SQLStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(Path.GetFileNameWithoutExtension(AcknowledgeFileName))
            SQLStatement &= clsGeneric.AddComma() & PPS.FileType.Outward
            'Build Sql Statement - Stop

            'Get Input File Id
            InputFileId = _DataBase.GetValue(SQLStatement)

            'Build Sql Statement - Start
            SQLStatement = _Helper.GetAcknowledgeDetailsSQL & InputFileType
            SQLStatement &= clsGeneric.AddComma() & Helper.Zero
            'Build Sql Statement - Stop

            'Get Acknowledge Details
            AcknowledgeDetails = _DataBase.GetData(SQLStatement)

            'Get Acknowledge File Settings
            FileSettings = _Common.GetFileSettings(Helper.Inward, InputFileType, 0)

            'Get Acknowledge code column name - Start
            Call _Common.GetFieldDescription(FileSettings, 0, PPS. _
                PredefinedOptions.Acknowledge_Code, AcknowledgeCodeCol)
            'Get Acknowledge code column name - Stop

            'get Acknowledge Code - Start
            If FileContents.Rows.Count > 0 Then
                'Get Acknowledgement Code
                AcknowledgeCode = clsGeneric.NullToString(FileContents.Rows(0)(AcknowledgeCodeCol))
            End If
            'get Acknowledge Code - Stop

            'loop thro Acknowledge Details - Start
            For Each _DataRow In AcknowledgeDetails.Rows

                'if Acknowledge code matches - Start
                If AcknowledgeCode = clsGeneric.NullToString(_DataRow(_Helper.AcknowledgeCode)) Then

                    'Get Values - Start
                    AcknowledgeId = clsGeneric.NullToShort(_DataRow(_Helper.AcknowledgeId))
                    IsAcknowledgeSend = Convert.ToBoolean(_DataRow(_Helper.AcknowledgeSend))
                    AcknowledgeDesc = clsGeneric.NullToString(_DataRow(_Helper.AcknowledgeDesc))
                    IsAcknowledgeSuccess = Convert.ToBoolean(_DataRow(_Helper.AcknowledgeSuccess))
                    'Get Values - Stop

                    'Build Sql Statement - Start
                    SQLStatement = _Helper.SqlAcknowledgeDetails & AcknowledgeId
                    SQLStatement &= clsGeneric.AddComma() & InputFileId
                    'Build Sql Statement - Stop

                    'Save Acknowledge Details
                    Call _DataBase.ExecuteSQL(SQLStatement)

                    Exit For

                End If
                'if Acknowledge code matches - Stop

            Next
            'loop thro Acknowledge Details - Stop

            'if need to send notification to customer - Start
            If IsAcknowledgeSend Then

                'Build Sql Statement - Start
                SQLStatement = _Helper.SqlGetCommon & Helper._GetCommon.OrgId_Email.ToString()
                SQLStatement &= clsGeneric.AddComma() & OrganizationId
                'Build Sql Statement - Stop

                'Get Mail to Email Ids
                MailTo = clsGeneric.NullToString(_DataBase.GetValue(SQLStatement))

                'Build Mail Subject - Start
                If IsAcknowledgeSuccess Then
                    MailSubject = Path.GetFileName(AcknowledgeFileName) & " " & _Helper.GetMailSuccess
                ElseIf Not IsAcknowledgeSuccess Then
                    MailSubject = Path.GetFileName(AcknowledgeFileName) & " " & _Helper.GetMailFailed
                End If
                'Build Mail Subject - Stop

                'Build Mail Body - Start
                MailBody = _Helper.GetMailSalutation & vbCrLf & vbCrLf & AcknowledgeDesc
                MailBody &= vbCrLf & _Helper.GetMailSignature & vbCrLf & _Helper.GetMailSignatureFrom
                'Build Mail Body - Stop

                'Send Notification - Start
                If Not FormHelp.IsBlank(MailTo) And Not FormHelp.IsBlank(MailSubject) And Not FormHelp.IsBlank(MailBody) Then

                    'Send Email Acknowledege
                    Call _Common.SendMail(MailTo, MailSubject, MailBody, Nothing)

                End If
                'Send Notification - Stop

            End If
            'if need to send notification to customer - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Sub

#End Region

End Class
