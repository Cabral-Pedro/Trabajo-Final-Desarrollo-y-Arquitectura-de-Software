using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class ClienteParticular : Cliente
    {
        private string dni;

        public string Dni
        {
            get => dni;
            set => dni = value;
        }
    }
}
