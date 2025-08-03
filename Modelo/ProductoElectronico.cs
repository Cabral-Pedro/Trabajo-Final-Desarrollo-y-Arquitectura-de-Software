using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class ProductoElectronico : Producto
    {
        private int voltaje;

        public int Voltaje
        {
            get => voltaje;
            set => voltaje = value;
        }
    }

}
