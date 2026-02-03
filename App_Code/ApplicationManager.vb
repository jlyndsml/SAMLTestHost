Imports System.ServiceModel.Dispatcher

Friend NotInheritable Class ApplicationManager
    Public Shared ReadOnly Property DbConnectionString As String
        Get
            Dim retVal As String = "server=localhost;database=MLWorkOrders_import;uid=MLWorkOrders_import_user;pwd=MLWorkOrders_import_pw;"

            Return retVal
        End Get
    End Property
End Class
