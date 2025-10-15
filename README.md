# Sistema de gestión de ventas

Este repositorio contiene la solución inicial en VB.NET para un sistema de gestión de ventas con arquitectura por capas y cliente WPF.

## Requisitos

- Visual Studio 2022 Community (17.8 o superior).
- .NET 8 SDK con soporte para `net8.0-windows`.

> Nota: en este entorno no se ejecutó `dotnet restore` ni `dotnet build` porque no está disponible el SDK. Ejecuta ambos comandos localmente antes de comenzar el desarrollo.

## Estructura de la solución

- `SalesManagement.sln`: archivo de solución con todas las capas.
- `src/SalesManagement.Domain`: entidades y reglas del dominio.
- `src/SalesManagement.Application`: servicios y contratos de aplicación.
- `src/SalesManagement.Infrastructure`: implementaciones de infraestructura (por ahora un repositorio en memoria).
- `src/SalesManagement.Presentation`: aplicación WPF .NET 8.
- `docs/architecture.md`: resumen de la arquitectura y próximos pasos.

## Primeros pasos

1. Abre la solución en Visual Studio.
2. Restaura los paquetes NuGet.
3. Ejecuta el proyecto `SalesManagement.Presentation` para ver la ventana principal con el flujo de registro de un cliente demo.

## Próximas iteraciones sugeridas

- Implementar persistencia con SQLite y preparar migración a SQL Server Express.
- Crear vistas y servicios para los módulos de Proveedores, Ventas, Compras, Caja/Finanzas y Reportes.
- Incorporar autenticación multiusuario y perfiles de acceso.
- Planificar API REST para clientes web o móviles.
