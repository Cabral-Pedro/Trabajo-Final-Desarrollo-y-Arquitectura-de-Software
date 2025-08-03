using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("Clientes")]
    public abstract class Cliente : Persona
    {
        public virtual ICollection<Factura> Facturas { get; private set; } = new List<Factura>();
    }
}
