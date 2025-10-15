Imports System

Namespace SalesManagement.Domain.Entities
    Public Class Customer
        Public Property Id As Guid
        Public Property Name As String
        Public Property TaxId As String
        Public Property Email As String
        Public Property IsActive As Boolean

        Public Sub New()
            Id = Guid.NewGuid()
            IsActive = True
        End Sub
    End Class
End Namespace
