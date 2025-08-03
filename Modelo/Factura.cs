using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("Facturas")]
    public class Factura
    {
        public int Id { get; private set; }

        private string nroFactura;
        private DateTime fecha;

        public string NroFactura
        {
            get => nroFactura;
            set => nroFactura = value;
        }

        public DateTime Fecha
        {
            get => fecha;
            set => fecha = value;
        }

        public int ClienteId { get; set; }
        public virtual Cliente Cliente { get; set; }

        public virtual ICollection<DetalleFactura> Detalles { get;  set; } = new List<DetalleFactura>();

        // Total calculado automáticamente en base a los detalles
        public decimal Total => Detalles?.Sum(d => d.Subtotal) ?? 0;
    }
}
