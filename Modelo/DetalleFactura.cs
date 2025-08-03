using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("DetallesFacturas")]
    public class DetalleFactura
    {
        public int Id { get; private set; }

        public int ProductoId { get; set; }
        public virtual Producto Producto { get; set; }

        private int cantidad;
        private decimal precioUnitario;

        public int Cantidad
        {
            get => cantidad;
            set => cantidad = value;
        }

        public decimal PrecioUnitario
        {
            get => precioUnitario;
            set => precioUnitario = value;
        }

        public decimal Subtotal => PrecioUnitario * Cantidad;

        public int FacturaId { get; set; }
        public virtual Factura Factura { get; set; }
    }
}
