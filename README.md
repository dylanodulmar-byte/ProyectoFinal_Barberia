# Sistema de Gestión de Barbería

## Integrantes del equipo

- **Dylan Odulmar Gomez Mercedes** - Matrícula: 100643790
- **Gregorix Torres** - Matrícula: 100738734


## Videos de presentación y defensa

- **Dylan Odulmar Gomez Mercedes:** [Ver video de la defensa](https://drive.google.com/file/d/1G8P1pS2EuGbxXpU5yz2OPwUGWVaSSCh3/view?usp=sharing)
- **Gregorix Torres:** [Ver video de la defensa](https://youtu.be/tjtF6-kBfn4)

## Descripción

Este proyecto consiste en una aplicación de consola desarrollada en C# para administrar las operaciones principales de una barbería.

El sistema permite gestionar clientes, empleados, servicios, citas, pagos, productos, categorías, consumo de productos y comisiones.

## Tecnologías utilizadas

- C#
- .NET 10
- Entity Framework Core
- SQLite
- Visual Studio Code
- Git y GitHub

## Arquitectura del sistema

El proyecto está organizado en tres capas:

- **Barberia.UI:** contiene la interfaz de usuario y los menús.
- **Barberia.BLL:** contiene la lógica de negocio, modelos, interfaces y validaciones.
- **Barberia.DAL:** contiene el acceso a datos y la conexión con la base de datos SQLite.

## Funcionalidades principales

- Registro, consulta, modificación y desactivación de clientes.
- Gestión de empleados y servicios.
- Registro y administración de citas.
- Control de pagos.
- Gestión de productos y categorías.
- Registro del consumo de productos.
- Cálculo y registro de comisiones.

## Requisitos

- Tener instalado .NET SDK 10.
- Tener Visual Studio Code.
- Tener conexión a internet para restaurar los paquetes necesarios la primera vez.

## Cómo ejecutar el proyecto

1. Abrir una terminal en la carpeta principal del proyecto.
2. Restaurar los paquetes con:

   `dotnet restore Barberia.slnx`

3. Compilar la solución:

   `dotnet build Barberia.slnx`

4. Ejecutar la aplicación:

   `dotnet run --project Barberia.UI/Barberia.UI.csproj`

## Base de datos

El sistema utiliza SQLite mediante Entity Framework Core. La base de datos Barberia_Migrada.db se incluye con el proyecto y las migraciones se aplican automáticamente al iniciar la aplicación.

## Estado del proyecto

Proyecto académico desarrollado como parte de la asignatura de programación.
