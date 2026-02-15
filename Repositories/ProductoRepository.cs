using Distribuidora.Models;
using Microsoft.Data.Sqlite;

namespace Distribuidora.Repositories
{
    public class ProductoRepository
    {
        private readonly string cadenaConexion = "Data Source=Tienda.db;Cache=Shared";

        //crear producto
        public void CreateProducto(Producto producto)
        {
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                var query = "INSERT INTO Productos (Descripcionm, Precio) VALUES (@desc, @precio)";

                using(var command = new SqliteCommand(query, connection))
                {
                  command.Parameters.AddWithValue("@desc", producto.Descripcion);
                  command.Parameters.AddWithValue("@precio", producto.Precio);
                  command.ExecuteNonQuery();  
                }
            }
        }

        //modificar un producto
        public void UpdateProducto(int id, Producto producto)
        {
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                var query = "UPDATE Productos SET Descripcion = @desc, Precio = @precio WHERE idProducto = @id";

                using(var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@desc", producto.Descripcion);
                    command.Parameters.AddWithValue("@precio", producto.Precio);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        //listar los productos
        public List<Producto> GetProductos()
        {
            var productos = new List<Producto>();
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                var query = "SELECT idProducto, Descripcion, Precio FROM Producto";

                using (var command = new SqliteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())   
                        {
                            productos.Add(new Producto
                            {
                               IdProducto = Convert.ToInt32(reader["idProducto"]),
                               Descripcion = reader["Descripcion"].ToString(),
                               Precio = Convert.ToInt32(reader["Precio"]) 
                            });
                        }
                    }
                }
            }
            return productos;
        }

        //obtener detalle de un producto por id
        public Producto GetProductoPorId(int id)
        {
            Producto producto = null;
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                var query = "SELECT idProducto, Descripcion, Precio FROM Productos WHERE idProducto = @id";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            producto = new Producto
                            {
                              IdProducto = Convert.ToInt32(reader["idProducto"]),
                              Descripcion = reader["Descripcion"].ToString(),
                              Precio = Convert.ToInt32(reader["Precio"])
                            };
                        }
                    }
                }
            }
            return producto;
        }

        //eliminar producto por id
        public void DeleteProducto(int id)
        {
            using (var connection = new SqliteConnection(cadenaConexion))
            {
                connection.Open();
                var query = "DELETE FROM Productos WHERE idProducto = @id";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}