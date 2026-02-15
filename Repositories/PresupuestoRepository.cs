using System.Data;
using System.Data.SqlTypes;
using Distribuidora.Models;
using Microsoft.Data.Sqlite;
using SQLitePCL;

namespace Distribuidora.Repositories
{
    public class PresupuestoRepository
    {
        private readonly string cadenaConexion = "Data Source=Tienda.db;Cache=Shared";

        //crear presupuesto y devolver idgenerado
        public int CreatePresupuesto(Presupuesto presupuesto)
        {
            int idPresupuestoGenerado = 0;

            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();

                var query = @"INSERT INTO Presupuestos (nombreDestinatario, FechaCreacion)
                                    VALUES (@nombre, @fecha);
                                    SELECT last_insert_rowid();";
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", presupuesto.NombreDestinatario);
                    command.Parameters.AddWithValue("@fecha", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));
                    idPresupuestoGenerado = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            return idPresupuestoGenerado;
        }

        //agregar un producto a un presupuesto existente
        public void AgregarProducto(int idPresupuesto, int idProducto, int cantidad)
        {
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                string query = @"INSERT INTO PresupuestoDetalle (idPresupuesto, idProducto, Cantidad)
                                VALUES (@idPresupuesto, @idProducto, @cantidad)";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idPresupuesto", idPresupuesto);
                    command.Parameters.AddWithValue("@idProducto", idProducto);
                    command.Parameters.AddWithValue("@cantidad", cantidad);
                    command.ExecuteNonQuery();
                }
            }
        }

        //listar todos los presupuestos
        public List<Presupuesto> GetPresupuestos()
        {
            var lista = new List<Presupuesto>();

            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                string query = "SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos";

                using (var command = new SqliteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var p = new Presupuesto();
                            p.IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]);
                            p.NombreDestinatario = reader["NombreDestinatario"].ToString();

                            //convertimos el texto de vuelta a DateTime
                            p.FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]);

                            lista.Add(p);
                        }
                    }
                }
                return lista;
            }
        }

        //obtener presupuesto por id
        public Presupuesto GetPresupuestoPorId(int id)
        {
            Presupuesto presupuesto = null;
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                string queryCabecera = "SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos WHERE idPresupuesto = @id";

                using (var command = new SqliteCommand(queryCabecera, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            presupuesto = new Presupuesto
                            {
                                IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                                NombreDestinatario = reader["NombreDestinatario"].ToString(),
                                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                                Detalle = new List<PresupuestoDetalle>()

                            };
                        }
                    }
                }
                if (presupuesto == null) return null;

                string queryDetalle = "SELECT idProducto, Cantidad FROM PresupuestosDetalle WHERE idPresupuesto = @id";

                using (var command = new SqliteCommand(queryDetalle, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var detalle = new PresupuestoDetalle
                            {
                                Cantidad = Convert.ToInt32(reader["Cantidad"]),
                                Producto = new Producto
                                {
                                    IdProducto = Convert.ToInt32(reader["idProducto"])
                                }
                            };
                            presupuesto.Detalle.Add(detalle);
                        }
                    }
                }
                //completar los datos de los productos
                foreach (var item in presupuesto.Detalle)
                {
                    string queryProducto = "SELECT Descripcion, Precio FROM Productos WHERE idProducto = @idProd";
                    using (var commandProd = new SqliteCommand(queryProducto, connection))
                    {
                        commandProd.Parameters.AddWithValue("@idProd", item.Producto.IdProducto);

                        using (var readerProd = commandProd.ExecuteReader())
                        {
                            if(readerProd.Read())
                            {
                                item.Producto.Descripcion = readerProd["Descripcion"].ToString();
                                item.Producto.Precio = Convert.ToInt32(readerProd["Precio"]);
                            }
                        }
                    }
                }
            }
            return presupuesto;
        }

        //eliminar presupuesto
        public void EliminarPresupuesto(int id)
        {
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();

                string query = "DELETE FROM PresupuestosDetalle WHERE idPresupuesto = @id";
                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }

                //borramos la cabecera
                string querycabecera = "DELETE FROM Presupuestos WHERE idPresupuesto = @id";
                using (var command = new SqliteCommand(querycabecera, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}