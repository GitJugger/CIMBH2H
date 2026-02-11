#Region "NameSpaces "

Imports System.IO
Imports System.Data
Imports System.Text
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection

#End Region

Public Class Mail

#Region "Global Declarations "

    'Create Instances - Start
    Private _Helper As New Helper()
    Private _Common As New Common()
    Private _Generic As New Generic()
    Private _DataBase As New MaxModule.DataBase()
    'Create Instances - Stop

#End Region

#Region "Send Mail "

    'Author         : Bhanu Teja - T-Melmax Sdn Bhd
    'Purpose        : Send mail
    'Created        : 02/06/2009
    Public Function SendMail(ByVal OrganizationId As Integer, _
        ByVal InstructionFileType As Short, ByVal InputFileId As Integer, _
        ByVal FileContents As DataSet, ByVal InputFileTypeId As Short, _
        ByVal MailStatus As String, ByVal OrgCode As String, Optional _
        ByVal LogFile As String = Nothing) As Boolean

        'Create Instances
        Dim FileSettings As DataTable = Nothing

        'Variable Declaration - Start
        Dim MailBodyContent As String = Nothing, MailCounter As Short = 1, SqlStatement As String = Nothing
        Dim CatchMessage As String = Nothing, OrgName As String = Nothing, BankUserMailIds As String = Nothing
        Dim OrgMailIds As String = Nothing, OrganizationCode As String = Nothing, MailSubject As String = Nothing
        'Variable Declaration Stop

        Try

            'Get Input File Settings
            FileSettings = _Common.GetFileSettings(Helper.Inward, InputFileTypeId, 0)

            'Get the Content of the Field - Start
            Call _Common.GetFieldContent(FileSettings, InputFileTypeId,
                PPS.PredefinedOptions.Bank_Org_Code, FileContents, OrganizationCode)
            'Get the Content of the Field - Stop

            'if organization Code does not exist - Start
            If FormHelp.IsBlank(OrganizationCode) Then

                'Get the Content of the Field - Start
                Call _Common.GetFieldContent(FileSettings, InputFileTypeId,
                    PPS.PredefinedOptions.Validate_BankOrgCode_VB, FileContents, OrganizationCode)
                'Get the Content of the Field - Stop

            End If
            'if organization Code does not exist - Stop

            'Get the Email Ids 
            Call _Common.GetOrgEmailIds(OrganizationId, OrgMailIds, BankUserMailIds, OrgName)

            'Build Sql Statement - Start
            SqlStatement = _Helper.SQLGetMailSubjects & OrganizationId
            SqlStatement &= clsGeneric.AddComma() & clsGeneric.AddQuotes(OrgCode)
            SqlStatement &= clsGeneric.AddComma() & EnumHelp.YesNo.Yes
            SqlStatement &= clsGeneric.AddComma() & InputFileTypeId
            'Build Sql Statement - Stop

            'Get mail Subjetcs Based On OrgCode and MailType
            MailSubject = _DataBase.GetValue(SqlStatement)

            Select Case InstructionFileType

                Case PPS.InstructionFileType.Payment, PPS.InstructionFileType.Collection

                    'Get the Mail Body Content - Start
                    MailBodyContent = _Common.BuildBody(InputFileId, MailStatus, FileSettings, _
                        InputFileTypeId, FileContents, InstructionFileType, OrgName, OrganizationCode)
                    'Get the Mail Body Content - Stop

                    'Default MailSubject - start
                    If FormHelp.IsBlank(MailSubject) Or Not FormHelp.IsBlank(CatchMessage) Then
                        MailSubject = _Helper.GetMailSubject
                    End If
                    'Default MailSubject - stop

                Case PPS.InstructionFileType.LHDN

                    'Default MailSubject - start
                    If FormHelp.IsBlank(MailSubject) Or Not FormHelp.IsBlank(CatchMessage) Then
                        MailSubject = _Helper.GetLHDNMailSubject
                    End If
                    'Default MailSubject - stop

                    'Get the Mail Body Content - Start
                    MailBodyContent = _Common.BuildBody(InputFileId, MailStatus, FileSettings, _
                        InputFileTypeId, FileContents, InstructionFileType, OrgName, OrganizationCode)
                    'Get the Mail Body Content - Stop

                Case PPS.InstructionFileType.Mandate

                    'Default MailSubject - start
                    If FormHelp.IsBlank(MailSubject) Or Not FormHelp.IsBlank(CatchMessage) Then
                        MailSubject = _Helper.GetMailSubject
                    End If
                    'Default MailSubject - stop

                    'Get the Mail Body Content - Start
                    MailBodyContent = _Common.BuildBody(InputFileId, MailStatus, FileSettings, _
                        InputFileTypeId, FileContents, InstructionFileType, OrgName, OrganizationCode)
                    'Get the Mail Body Content - Stop

            End Select

            'Get the Complete Mail Subject Heading - Start
            MailSubject &= " " & Date.Today().ToString("dd/MM/yyyy")
            MailSubject &= " " & DateTime.Now.ToString("hh:mm tt")
            'Get the Complete Mail Subject Heading - Stop

            'Send the mail to Organization Level And BankUser
            Call _Common.SendMail(OrgMailIds, MailSubject, MailBodyContent, Nothing)

            'Send the mail To Bank User - Start
            If Not FormHelp.IsBlank(BankUserMailIds) Then
                Call _Common.SendMail(BankUserMailIds, MailSubject, MailBodyContent, Nothing)
            End If
            'Send the mail To Bank User - Stop

        Catch ex As Exception

            'log error
            Call _Generic.ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

        End Try

    End Function
#End Region

End Class
