Imports System.Collections.ObjectModel
Imports System.Windows
Imports SalesManagement.Application.Services
Imports SalesManagement.Domain.Entities

Namespace SalesManagement.Presentation.Views
    Public Partial Class MainWindow
        Inherits Window

        Private ReadOnly _customers As ObservableCollection(Of Customer)
        Private ReadOnly _customerService As CustomerService

        Public Sub New(customerService As CustomerService)
            InitializeComponent()
            _customerService = customerService
            _customers = New ObservableCollection(Of Customer)()
            DataContext = Me
        End Sub

        Public ReadOnly Property Customers As ObservableCollection(Of Customer)
            Get
                Return _customers
            End Get
        End Property

        Private Sub OnRegisterDemoCustomer(sender As Object, e As RoutedEventArgs)
            Dim demo As Customer = _customerService.RegisterCustomer("Cliente Demo", "20-00000000-0", "demo@empresa.com")
            _customers.Add(demo)
        End Sub
    End Class
End Namespace
