using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    [Table("Proveedores")]
    public class Proveedor : Persona
    {
        public virtual ICollection<Producto> Productos { get; private set; } = new List<Producto>();
    }

}
