using Distribuidora.Models;
using Distribuidora.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Distribuidora.Controllers
{
    [ApiController]
    [Route("api/Presupuesto")]

    public class PresupuestosController : ControllerBase
    {
        private PresupuestoRepository repo;

        public PresupuestosController()
        {
            repo = new PresupuestoRepository();
        }

        //POST: crea el presupuesto y sus detalles 
        [HttpPost]
        public ActionResult CrearPresupuesto([FromBody] Presupuesto presupuesto)
        {
            //guardar cabecera y obtener el id nuevo
            int nuevoId = repo.CreatePresupuesto(presupuesto);

            //recorrer los detalles y guardarlos con ese id
            foreach (var item in presupuesto.Detalle)
            {
                repo.AgregarProducto(nuevoId, item.Producto.IdProducto, item.Cantidad);
            }
            return Ok($"Presupuesto creado con exito. ID asigando: {nuevoId}");
        }

        //POST: agregar un producto a un presupuesto ya creado
        [HttpPost("{id}/Producto")]
        public ActionResult AgregarProducto(int id, [FromQuery] int idProducto, [FromQuery] int cantidad)
        {
            repo.AgregarProducto(id, idProducto, cantidad);
            return Ok("Producto agregado correctamente");
        }

        //GET: obtiene el presupuesto completo
        [HttpGet("{id}")]
        public ActionResult<Presupuesto> GetPresupuesto(int id)
        {
            var presupuesto = repo.GetPresupuestoPorId(id);

            if(presupuesto == null)
            {
                return NotFound($"No se encontro el presupuesto con ID {id}");
            }

            return Ok(new
            {
                Datos = presupuesto,
                TotalSinIVA = presupuesto.MontoPresupuesto(),
                TotalConIVA = presupuesto.MontoPresupuestoConIva(),
                CantidadProductos = presupuesto.CantidadProductos()
            });
        }

        //GET: listar presupuestos
        [HttpGet]
        public ActionResult<List<Presupuesto>> GetAll()
        {
            return Ok(repo.GetPresupuestos());
        }

        //DELETE: borrar un presupuest por id
        [HttpDelete("{id}")]
        public ActionResult DeletePresupuesto(int id)
        {
            repo.EliminarPresupuesto(id);
            return NoContent();
        }
    }
}