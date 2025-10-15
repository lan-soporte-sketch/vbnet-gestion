Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports SalesManagement.Application.Contracts.Repositories
Imports SalesManagement.Domain.Entities

Namespace SalesManagement.Infrastructure.Data
    Public Class InMemoryCustomerRepository
        Implements ICustomerRepository

        Private ReadOnly _storage As Dictionary(Of Guid, Customer)

        Public Sub New()
            _storage = New Dictionary(Of Guid, Customer)()
        End Sub

        Public Sub Add(customer As Customer) Implements ICustomerRepository.Add
            _storage(customer.Id) = customer
        End Sub

        Public Function GetById(id As Guid) As Customer Implements ICustomerRepository.GetById
            Dim customer As Customer = Nothing
            _storage.TryGetValue(id, customer)
            Return customer
        End Function

        Public Function SearchByName(name As String) As IEnumerable(Of Customer) Implements ICustomerRepository.SearchByName
            Return _storage.Values.Where(Function(c) c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList()
        End Function

        Public Sub Update(customer As Customer) Implements ICustomerRepository.Update
            If _storage.ContainsKey(customer.Id) Then
                _storage(customer.Id) = customer
            End If
        End Sub
    End Class
End Namespace
