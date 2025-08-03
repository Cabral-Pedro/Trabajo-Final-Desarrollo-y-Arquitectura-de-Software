using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class ProductoAccesorio : Producto
    {
        private string tipoAccesorio;

        public string TipoAccesorio
        {
            get => tipoAccesorio;
            set => tipoAccesorio = value;
        }
    }

}
