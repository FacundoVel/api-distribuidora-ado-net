namespace Distribuidora.Models
{
    public class Presupuesto
    {
        public int IdPresupuesto {get; set;}
        public string NombreDestinatario {get; set;}
        public DateTime FechaCreacion {get; set;}

        //inicializo la lsita para que no de error si esta vacia
        public List<PresupuestoDetalle> Detalle {get; set;} = new List<PresupuestoDetalle>();

        public int MontoPresupuesto()
        {
            int total = 0;
            foreach (var item in Detalle)
            {
                total += item.Producto.Precio * item.Cantidad;
            }
            return total;
        }
        
        public double MontoPresupuestoConIva()
        {
            double totalSinIva = MontoPresupuesto();
            return totalSinIva * 1.21;
        }

        public int CantidadProductos()
        {
            int cantidadTotal = 0;
            foreach (var item in Detalle)
            {
                cantidadTotal += item.Cantidad;
            }
            return cantidadTotal;
        }
    }
}