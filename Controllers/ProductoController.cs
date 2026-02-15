using Distribuidora.Models;
using Distribuidora.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Distribuidora.Controllers
{
    [ApiController]
    [Route("api/Producto")]
    public class ProductoController : ControllerBase
    {
        private ProductoRepository productoRepository;
        
        public ProductoController()
        {
            productoRepository = new ProductoRepository();
        }

        //POST: crea un producto
        [HttpPost]
        public ActionResult CrearProducto([FromBody] Producto producto)
        {
            productoRepository.CreateProducto(producto);
            return Ok("Producto creado correctamente.");
        }

        //PUT: modificarProducto
        [HttpPut("{id}")]
        public ActionResult ModificarProducto(int id, [FromBody] Producto producto)
        {
            productoRepository.UpdateProducto(id, producto);
            return Ok("Producto modificado Correctamente");
        }

        //GET: listar productos
        [HttpGet]
        public ActionResult<List<Producto>> GetProductos()
        {
            return Ok(productoRepository.GetProductos());
        }

        //GET: mostrar un producto por id
        [HttpGet("{id}")]
        public ActionResult<Producto> GetProducto(int id)
        {
            var prod = productoRepository.GetProductoPorId(id);
            if (prod == null) return NotFound("Producto no encotrado.");
            return Ok(prod);
        }

        //DELETE: eliminar un producto
        [HttpDelete("{id}")]
        public ActionResult EliminarProducto(int id)
        {
            productoRepository.DeleteProducto(id);
            return NoContent();
        }
    }
}