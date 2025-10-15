# Arquitectura inicial del sistema de gestión de ventas

Este documento resume la estructura inicial propuesta para el sistema, alineada con los lineamientos aportados.

## Capas del proyecto

- **Domain** (`SalesManagement.Domain`): modelos de negocio, entidades y reglas básicas compartidas.
- **Application** (`SalesManagement.Application`): casos de uso y servicios que orquestan las operaciones de negocio. Define contratos para persistencia.
- **Infrastructure** (`SalesManagement.Infrastructure`): implementaciones concretas de persistencia y servicios externos. Actualmente incluye un repositorio en memoria y está preparada para incorporar SQLite y futuras migraciones a SQL Server o servicios en la nube.
- **Presentation** (`SalesManagement.Presentation`): cliente WPF con .NET 8 y VB.NET, pensado para evolucionar con MVVM y consumo de APIs REST a futuro.

## Módulos funcionales

Los módulos mencionados (Clientes, Proveedores, Ventas, Compras, Caja/Finanzas, Reportes) se implementarán sobre esta base, permitiendo agregar vistas, servicios y repositorios específicos sin mezclar responsabilidades.

## Dependencias

- `Microsoft.Extensions.DependencyInjection`: se utiliza para el contenedor de dependencias en la capa de presentación y facilitar la inversión de control entre capas.

## Próximos pasos sugeridos

1. Reemplazar el repositorio en memoria por una implementación SQLite utilizando `System.Data.SQLite.Core` cuando se disponga del esquema.
2. Incorporar pruebas unitarias para los servicios de aplicación.
3. Modelar el resto de entidades y vistas de acuerdo con los módulos priorizados.
4. Preparar migraciones hacia APIs REST cuando se planifique la expansión a la nube.
