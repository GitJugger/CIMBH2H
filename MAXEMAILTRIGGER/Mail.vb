#Region "NameSpaces "

Imports System.IO
Imports System.Data
Imports System.Text
Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection.MethodBase

#End Region

Public Class Mail

#Region "Global Declarations "

    Private _Helper As New Helper()
    Dim _clsGeneric As New clsGeneric

#End Region

#Region "Send Email "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Send Email
    'Created        : 09/06/2009
    Public Function SendEmail(ByVal OrganizationId As Integer, ByVal MailTo As String, _
        ByVal MailSubject As String, ByVal MailMessage As String, _
            ByVal ParamArray MailAttachments As String()) As Boolean

        Dim _Mailer As New MaxMail.Mailer

        Try

            'If Has Mail to and Body - Start
            If MailValidation(MailTo, MailMessage) Then

                _Mailer.MailTo = MailTo

                'Get Mail Cc/Bcc - Start
                If Not MaxMiddleware.Helper.IsBlank(_Helper.MailCC) Then
                    _Mailer.MailCc = _Helper.MailCC
                End If

                If Not MaxMiddleware.Helper.IsBlank(_Helper.MailBCC) Then
                    _Mailer.MailBcc = _Helper.MailBCC
                End If
                'Get Mail Cc/Bcc - Stop

                _Mailer.MailBody = MailMessage
                _Mailer.MailSubject = MailSubject
                _Mailer.MailFrom = _Helper.MailFrom
                _Mailer.MailServerName = _Helper.MailServer
                _Mailer.MailPassword = _Helper.MailPassword
                _Mailer.MailAttachments = MailAttachments

                'Set Mail Format - Start
                If _Helper.MailFormat = EnumHelp.MailFormat.HTML Then
                    _Mailer.Format = MaxMail.Mailer.MessageFormat.Html
                ElseIf _Helper.MailFormat = EnumHelp.MailFormat.TEXT Then
                    _Mailer.Format = MaxMail.Mailer.MessageFormat.Text
                End If
                'Set Mail Format - Stop

                'Set Mail Priority - Start
                If _Helper.MailPriority = EnumHelp.MailPriority.Low Then
                    _Mailer.Priority = MaxMail.Mailer.MessagePriority.Low
                ElseIf _Helper.MailPriority = EnumHelp.MailPriority.Normal Then
                    _Mailer.Priority = MaxMail.Mailer.MessagePriority.Normal
                ElseIf _Helper.MailPriority = EnumHelp.MailPriority.High Then
                    _Mailer.Priority = MaxMail.Mailer.MessagePriority.High
                End If
                'Set Mail Priority - Stop

                Call _Mailer.SendMail()

                Return True
            Else
                Return False
            End If
            'If Has Mail to and Body - Stop

        Catch ex As Exception

            'log error - Start
            Call _Helper.ErrorLog(OrganizationId, GetCurrentMethod().ToString(), ex.Message, Helper._ErrorType.EmailSending)
            'log error - Stop

            Return False

        Finally

            'force garbage collection
            Call GC.Collect(0)

        End Try

    End Function

#End Region

#Region "Mail Validations "

    Public Function MailValidation(ByVal MailTo As String, ByVal MailBody As String) As Boolean

        If Not FormHelp.IsBlank(MailTo) And Not FormHelp.IsBlank(MailBody) Then
            Return True
        End If

        Return False

    End Function

#End Region

End Class
