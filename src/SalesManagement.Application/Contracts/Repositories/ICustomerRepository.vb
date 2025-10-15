Imports System
Imports System.Collections.Generic
Imports SalesManagement.Domain.Entities

Namespace SalesManagement.Application.Contracts.Repositories
    Public Interface ICustomerRepository
        Function GetById(id As Guid) As Customer
        Function SearchByName(name As String) As IEnumerable(Of Customer)
        Sub Add(customer As Customer)
        Sub Update(customer As Customer)
    End Interface
End Namespace
