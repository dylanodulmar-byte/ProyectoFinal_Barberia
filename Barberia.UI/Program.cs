
using Barberia.BLL.Servicios;
using Barberia.BLL.Modelos;
using Barberia.DAL.Contexto;
using Barberia.DAL.Repositorios;
using Barberia.UI.Menu;
using Microsoft.EntityFrameworkCore;

var opciones = new DbContextOptionsBuilder<BarberiaContexto>()
    .UseSqlite("Data Source=Barberia.UI/Barberia_Migrada.db")
    .Options;

using var contexto = new BarberiaContexto(opciones);

contexto.Database.Migrate();

// SERVICIOS
var servicioRepositorio = new ServicioRepositorio(contexto);
var servicioBLL = new ServicioBLL(servicioRepositorio);
var menuServicios = new MenuServicios(servicioBLL);

// CLIENTES
var clienteRepositorio = new ClienteRepositorio(contexto);
var clienteBLL = new ClienteBLL(clienteRepositorio);
var menuClientes = new MenuClientes(clienteBLL);

// EMPLEADOS
var empleadoRepositorio = new EmpleadoRepositorio(contexto);
var empleadoBLL = new EmpleadoBLL(empleadoRepositorio);
var menuEmpleados = new MenuEmpleados(empleadoBLL);

// CITAS
var citaRepositorio = new CitaRepositorio(contexto);
var citaBLL = new CitaBLL(
    citaRepositorio,
    clienteRepositorio,
    empleadoRepositorio,
    servicioRepositorio);
var menuCitas = new MenuCitas(citaBLL);

// PAGOS
var pagoRepositorio = new PagoRepositorio(contexto);
var pagoBLL = new PagoBLL(pagoRepositorio, citaRepositorio);
var menuPagos = new MenuPagos(pagoBLL);

// CONSUMOS
var consumoRepositorio = new ConsumoProductoRepositorio(contexto);
var consumoBLL = new ConsumoProductoBLL(
    consumoRepositorio,
    new ProductoRepositorio(contexto),
    citaRepositorio);
var menuConsumos = new MenuConsumos(consumoBLL);

// CATEGORÍAS
var categoriaRepositorio = new CategoriaRepositorio(contexto);
var categoriaBLL = new CategoriaBLL(categoriaRepositorio);
var menuCategorias = new MenuCategorias(categoriaBLL);

// COMISIONES
var comisionRepositorio = new ComisionRepositorio(contexto);
var comisionBLL = new ComisionBLL(
    comisionRepositorio,
    empleadoRepositorio,
    citaRepositorio);
var menuComisiones = new MenuComisiones(comisionBLL);

// PRODUCTOS
var productoRepositorio = new ProductoRepositorio(contexto);
var productoBLL = new ProductoBLL(
    productoRepositorio,
    categoriaRepositorio);
var menuProductos = new MenuProductos(productoBLL, categoriaBLL);

// REPORTE GENERAL
var reporteBLL = new ReporteBLL(
    clienteRepositorio,
    empleadoRepositorio,
    citaRepositorio,
    pagoRepositorio);
var menuReporte = new MenuReporte(reporteBLL);

// MENÚ PRINCIPAL
int opcion;

do
{
    Console.WriteLine("\n================================");
    Console.WriteLine(" SISTEMA DE GESTIÓN DE BARBERÍA");
    Console.WriteLine("================================");
    Console.WriteLine("1. Gestión de servicios");
    Console.WriteLine("2. Gestión de clientes");
    Console.WriteLine("3. Gestión de empleados");
    Console.WriteLine("4. Gestión de citas");
    Console.WriteLine("5. Gestión de pagos");
    Console.WriteLine("6. Gestión de consumos");
    Console.WriteLine("7. Gestión de productos");
    Console.WriteLine("8. Gestión de categorías");
    Console.WriteLine("9. Gestión de comisiones");
    Console.WriteLine("10. Demostración de polimorfismo");
    Console.WriteLine("11. Reporte general");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");

    int.TryParse(Console.ReadLine(), out opcion);

    switch (opcion)
    {
        case 1:
            menuServicios.Mostrar();
            break;

        case 2:
            menuClientes.Mostrar();
            break;

        case 3:
            menuEmpleados.Mostrar();
            break;

        case 4:
            menuCitas.Mostrar();
            break;

        case 5:
            menuPagos.Mostrar();
            break;

        case 6:
            menuConsumos.Mostrar();
            break;

        case 7:
            menuProductos.Mostrar();
            break;

        case 8:
            menuCategorias.Mostrar();
            break;

        case 9:
            menuComisiones.Mostrar();
            break;

        case 10:
            Notificacion correo = new NotificacionCorreo();
            Notificacion sms = new NotificacionSMS();

            Console.WriteLine("\n--- DEMOSTRACIÓN DE POLIMORFISMO ---");

            Console.WriteLine(correo.Enviar(
                "cliente@gmail.com",
                "Su cita en la barbería está confirmada."));

            Console.WriteLine(sms.Enviar(
                "8095551234",
                "Su cita en la barbería está confirmada."));
            break;

        case 11:
            menuReporte.Mostrar();
            break;

        case 0:
            Console.WriteLine("Gracias por utilizar el sistema.");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

} while (opcion != 0);
