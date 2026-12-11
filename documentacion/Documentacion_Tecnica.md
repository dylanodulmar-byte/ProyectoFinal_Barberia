# Documentación Técnica

## Sistema de Gestión de Barbería

## Integrantes del equipo
- **Dylan Odulmar Gomez Mercedes** - Matrícula: 100643790
- **Gregorix Torres** - Matrícula: 100738734



### 1. Descripción del sistema



El Sistema de Gestión de Barbería es una aplicación de consola desarrollada en C# que permite administrar las operaciones principales de una barbería.



Su propósito es facilitar el control de clientes, empleados, servicios, citas, pagos, productos, categorías, consumos y comisiones.



### 2. Tecnologías utilizadas



- Lenguaje: C#.

- Plataforma: .NET.

- Acceso a datos: Entity Framework Core.

- Base de datos: SQLite.

- Entorno de desarrollo: Visual Studio.

- Control de versiones: Git y GitHub.



### 3. Arquitectura del sistema



El proyecto utiliza una arquitectura de tres capas:



**Capa de presentación (UI)**



Contiene el menú principal y los menús de cada módulo. Permite al usuario introducir datos, seleccionar operaciones y visualizar resultados.



**Capa de lógica de negocio (BLL)**



Contiene los servicios, modelos e interfaces relacionados con las operaciones del sistema. Se encarga de validar los datos y aplicar las reglas de negocio.



**Capa de acceso a datos (DAL)**



Contiene el contexto de Entity Framework Core, los repositorios y las migraciones. Se encarga de comunicarse con la base de datos SQLite.



El flujo general es:



Usuario → UI → BLL → DAL → SQLite.



### 4. Clases principales del dominio



- Cliente: almacena los datos de los clientes.

- Empleado: representa a los empleados de la barbería.

- Servicio: contiene los servicios ofrecidos y sus precios.

- Cita: registra las citas y sus estados.

- Pago: almacena los pagos asociados a las citas.

- Producto: administra los productos y sus existencias.

- Categoria: organiza los productos por categorías.

- Comision: registra las comisiones correspondientes a los empleados.

- ConsumoProducto: registra los productos utilizados durante las citas.



### 5. Reglas de negocio



1. Las citas deben tener una fecha futura.

2. Un empleado no puede tener dos citas en el mismo horario.

3. No se permite consumir una cantidad superior a las existencias disponibles.

4. Los pagos deben respetar el precio correspondiente a la cita.

5. Al completar una cita se puede generar la comisión correspondiente.

6. Las relaciones entre registros protegen la integridad referencial mediante restricciones de eliminación.



### 6. Polimorfismo



El sistema incluye una demostración de polimorfismo mediante la clase abstracta Notificacion y sus implementaciones NotificacionCorreo y NotificacionSMS.



Ambas implementan el comportamiento de envío de notificaciones de manera diferente, utilizando una referencia del tipo abstracto.



### 7. Persistencia de datos



La aplicación utiliza SQLite para conservar la información.



Entity Framework Core permite trabajar con las entidades y sus relaciones. El proyecto incluye migraciones para gestionar la estructura de la base de datos.



Al iniciar la aplicación se ejecuta el mecanismo de migración configurado en el programa.



Archivo de base de datos:



`Barberia.UI/Barberia_Migrada.db`



### 8. Módulos del sistema



El menú principal permite acceder a:



- Gestión de servicios.

- Gestión de clientes.

- Gestión de empleados.

- Gestión de citas.

- Gestión de pagos.

- Gestión de consumos.

- Gestión de productos.

- Gestión de categorías.

- Gestión de comisiones.

- Demostración de polimorfismo.

- Reporte general.



### 9. Instalación y ejecución



Requisitos: tener instalado el SDK de .NET compatible con los proyectos.



Desde la carpeta donde se encuentra Barberia.slnx, ejecutar:



```powershell

dotnet restore Barberia.slnx

dotnet build Barberia.slnx

dotnet run --project Barberia.UI/Barberia.UI.csproj

```



### 10. Pruebas y verificación



Las pruebas funcionales realizadas y sus resultados se encuentran documentados en:



`documentacion/Matriz_Pruebas.md`


### 11. Repositorio del proyecto

El código fuente y la documentación del proyecto están disponibles en GitHub:

https://github.com/dylanodulmar-byte/ProyectoFinal_Barberia



