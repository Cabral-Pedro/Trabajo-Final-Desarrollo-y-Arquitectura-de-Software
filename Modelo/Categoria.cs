using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
namespace Modelo
{
    [Table("Categorias")]
    public class Categoria
    {
        public int Id { get; private set; }

        private string codigo;
        private string nombre;
        private string descripcion;

        public string Codigo
        {
            get => codigo;
            set => codigo = value;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }

        public string Descripcion
        {
            get => descripcion;
            set => descripcion = value;
        }

        public virtual ICollection<Producto> Productos { get; private set; } = new List<Producto>();
    }

}
