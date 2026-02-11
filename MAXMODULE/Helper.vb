Public Class Helper

#Region "Constants "

    Public Const InputParam As String = "@in_Param_"

#End Region

#Region "SQL Properties "

    Public ReadOnly Property SQLErrorLog() As String
        Get
            Return Configuration.ConfigurationManager.AppSettings("ERROR_LOG")
        End Get
    End Property

#End Region

End Class
