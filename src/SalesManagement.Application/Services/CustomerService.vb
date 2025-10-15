Imports SalesManagement.Application.Contracts.Repositories
Imports SalesManagement.Domain.Entities

Namespace SalesManagement.Application.Services
    Public Class CustomerService
        Private ReadOnly _repository As ICustomerRepository

        Public Sub New(repository As ICustomerRepository)
            _repository = repository
        End Sub

        Public Function RegisterCustomer(name As String, taxId As String, email As String) As Customer
            Dim customer As Customer = New Customer With {
                .Name = name,
                .TaxId = taxId,
                .Email = email
            }

            _repository.Add(customer)
            Return customer
        End Function
    End Class
End Namespace
