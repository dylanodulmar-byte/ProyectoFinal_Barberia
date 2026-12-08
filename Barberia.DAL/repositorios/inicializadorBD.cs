using System.Data;
using Barberia.DAL.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Barberia.DAL.Repositorios;

public class InicializadorBD
{
    public static void CrearBaseDatos(BarberiaContexto contexto)
    {
        contexto.Database.EnsureCreated();

        contexto.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS "ConsumosProductos" (
                "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                "CitaId" INTEGER NOT NULL,
                "ProductoId" INTEGER NOT NULL,
                "Cantidad" INTEGER NOT NULL,
                "Fecha" TEXT NOT NULL
            );
            """);

        var conexion = contexto.Database.GetDbConnection();
        bool abrir = conexion.State != ConnectionState.Open;

        if (abrir)
            conexion.Open();

        try
        {
            bool existe = false;

            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = "PRAGMA table_info('Productos');";

                using var lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    if (lector.GetString(1) == "CategoriaId")
                    {
                        existe = true;
                        break;
                    }
                }
            }

            if (!existe)
            {
                using var comando = conexion.CreateCommand();
                comando.CommandText =
                    "ALTER TABLE \"Productos\" ADD COLUMN \"CategoriaId\" INTEGER NOT NULL DEFAULT 0;";
                comando.ExecuteNonQuery();
            }
        }
        finally
        {
            if (abrir)
                conexion.Close();
        }
    }
}

