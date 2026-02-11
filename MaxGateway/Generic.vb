#Region "NameSpaces "

Imports MaxGeneric
Imports MaxMiddleware
Imports System.Reflection
Imports System.Data.SqlClient
Imports System.Configuration.ConfigurationManager

#End Region

Public Class Generic

#Region "SQL Encrypt "


    Public Function fncSharedCryptography(ByVal strCryptText As String) As String

        Dim strTempChar As String = "", intCounter As Integer

        Try

            For intCounter = 1 To Len(strCryptText)

                If Asc(Mid$(strCryptText, intCounter, 1)) < 128 Then
                    strTempChar = CType(Asc(Mid$(strCryptText, intCounter, 1)) + 128, String)
                ElseIf Asc(Mid$(strCryptText, intCounter, 1)) > 128 Then
                    strTempChar = CType(Asc(Mid$(strCryptText, intCounter, 1)) - 128, String)
                End If
                Mid$(strCryptText, intCounter, 1) = Chr(CType(strTempChar, Integer))

            Next intCounter

            Return strCryptText

        Catch ex As Exception

            'log error
            ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "SQL Connection String "

    Private ReadOnly Property ConnectionString()
        Get
            Return "SERVER=" & fncSharedCryptography(AppSettings("SERVER")) & ";DATABASE=" & _
                    fncSharedCryptography(AppSettings("DATABASE")) & ";UID=" & _
                        fncSharedCryptography(AppSettings("USERNAME")) & ";PWD=" & _
                            fncSharedCryptography(AppSettings("PASSWORD"))
        End Get
    End Property

#End Region

#Region "SQL Connection "

    'Author         : Sujith & EU - T-Melmax Sdn Bhd
    'Purpose        : SQL Connection
    'Created        : 18/03/2008
    Public Function SQLConnection() As SqlConnection

        Try

            Dim _SqlConnection = New SqlConnection(ConnectionString)
            Return _SqlConnection

        Catch ex As Exception

            'log error
            ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "SQL Disconnection "

    'Author         : Sujith & EU - T-Melmax Sdn Bhd
    'Purpose        : SQL Disconnection
    'Created        : 18/03/2008
    Public Sub SQLDisconnection(ByVal _SqlConnection As SqlConnection)

        If Not _SqlConnection Is Nothing Then
            _SqlConnection = Nothing
        End If

    End Sub

#End Region

#Region "SQL Transaction "

    'Author         : Sujith & EU - T-Melmax Sdn Bhd
    'Purpose        : SQL Transaction
    'Created        : 18/03/2008
    Public Function SQLTransaction() As SqlTransaction

        Try

            Dim _SqlTransaction As SqlTransaction = Nothing
            Return _SqlTransaction

        Catch ex As Exception

            'log error
            ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return Nothing

        End Try

    End Function

#End Region

#Region "Error Log "

    Public Sub ErrorLog(ByVal CatchSource As String, _
                ByVal CatchMessage As String)

        Dim _helper As New Helper

        Try

            Dim ErrorMessage As String = "Source: " & CatchSource
            ErrorMessage &= " Desc: " & CatchMessage & " Logged: "
            ErrorMessage &= DateTime.Now()

            Call _helper.CreateLog(String.Empty, True, ErrorMessage, _
                Helper._ErrorType.Application, 0)

        Catch ex As Exception

        End Try

    End Sub

#End Region

#Region "Decrypt Line Content "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Decrypt Line Content
    'Created        : 28/09/2012
    Public Function DecryptText(ByVal EncryptedText As String,
        ByVal DecryptionType As Helper._DecryptionType) As String

        'Create Instances - Start
        Dim _Decryption As New TMXEncryptDecrypt.Decryption
        Dim _EncryptDecrypt As New TMXEncryptDecrypt.EncryptDecrypt
        'Create Instances - Stop

        'Variable Declarations
        Dim CatchMessage As String = Nothing, DecryptedText As String = Nothing

        Try

            Select Case DecryptionType

                Case Helper._DecryptionType.PTPTNEncryption
                    Return _EncryptDecrypt.Decrypt(EncryptedText)

                Case Helper._DecryptionType.CashManagementToolKit

                    'Decrypt Text
                    DecryptedText = _Decryption.CashManagementToolKit(EncryptedText, CatchMessage)

                    'If Decryption Successful - Start
                    If Not FormHelp.IsBlank(CatchMessage) Then

                        'Log Error
                        Call ErrorLog(MethodBase.GetCurrentMethod.ToString(), CatchMessage)

                    Else

                        Return DecryptedText

                    End If
                    'If Decryption Successful - Stop

            End Select

            Return EncryptedText

        Catch ex As Exception

            'Log Error
            Call ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            Return String.Empty

        End Try

    End Function

#End Region

#Region "Get Insert Records Per String Array "

    'Author         : Sujith Sharatchandran - T-Melmax Sdn Bhd
    'Purpose        : Get Insert Records Per String Array
    'Created        : 28/09/2012
    Public Function GetInsertRecordsArrayLength(ByVal FileContents As DataSet,
        ByRef CatchMessage As String) As Short

        'Variable Declarations - Start
        Dim ArraysCount As String = Nothing, StartDigits As Integer = 0, LastDigits As Integer = 0
        Dim TableCount As Short = 0, TableCounter As Short = 0, LinesCount As Integer = 0, StringCounter As Short = 0
        'Variable Declarations - Stop

        Try

            'Get the Number of tables in Dataset
            TableCount = FileContents.Tables.Count

            'Get the sum of Total Number of Lines in each table of Dataset - Start
            For TableCounter = 0 To TableCount - 1
                LinesCount += FileContents.Tables(TableCounter).Rows.Count
            Next
            'Get the sum of Total Number of Lines in each table of Dataset - Stop

            'Get the Array Count - Start
            ArraysCount = clsGeneric.NullToDecimal(LinesCount) /
                clsGeneric.NullToInteger(Helper.InsertLimit)
            'Get the Array Count - Stop

            'Check the division contain any decimal or Not - Start
            If ArraysCount.IndexOf(clsGeneric.AddDot()) > 0 Then

                'Get the Value up to decimal - Start
                StartDigits = clsGeneric.NullToInteger(Mid(ArraysCount, 1,
                    ArraysCount.IndexOf(clsGeneric.AddDot())))
                'Get the Value up to decimal - Stop

                'get the value after decimal - Start
                LastDigits = clsGeneric.NullToInteger(Mid(ArraysCount,
                    ArraysCount.IndexOf(clsGeneric.AddDot()) + 2, 2))
                'get the value after decimal - Stop

                'check if division does't have reminder and value > 1 - Start
                If LastDigits = 0 And StartDigits > 1 Then
                    StringCounter = StartDigits - 1
                Else
                    StringCounter = StartDigits
                End If
                'check if division does't have reminder and value > 1 - Stop

            Else

                StringCounter = clsGeneric.NullToInteger(ArraysCount) - 1

            End If
            'Check the division contain any decimal or Not - Stop

            Return StringCounter

        Catch ex As Exception

            'Log Error
            Call ErrorLog(MethodBase.GetCurrentMethod.ToString(), ex.Message)

            CatchMessage = ex.Message

        End Try

    End Function

#End Region

End Class
