Imports System
Imports System.Windows
Imports Microsoft.Extensions.DependencyInjection
Imports SalesManagement.Application.Contracts.Repositories
Imports SalesManagement.Application.Services
Imports SalesManagement.Infrastructure.Data
Imports SalesManagement.Presentation.Views

Namespace SalesManagement.Presentation
    Partial Public Class App
        Inherits Application

        Private _serviceProvider As IServiceProvider

        Protected Overrides Sub OnStartup(e As StartupEventArgs)
            MyBase.OnStartup(e)
            Dim services As IServiceCollection = New ServiceCollection()
            ConfigureServices(services)
            _serviceProvider = services.BuildServiceProvider()

            Dim mainWindow As MainWindow = _serviceProvider.GetRequiredService(Of MainWindow)()
            mainWindow.Show()
        End Sub

        Private Shared Sub ConfigureServices(services As IServiceCollection)
            services.AddSingleton(Of ICustomerRepository, InMemoryCustomerRepository)()
            services.AddSingleton(Of CustomerService)()
            services.AddTransient(Of MainWindow)()
        End Sub
    End Class
End Namespace
