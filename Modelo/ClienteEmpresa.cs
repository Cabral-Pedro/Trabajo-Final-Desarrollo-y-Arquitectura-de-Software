using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public class ClienteEmpresa : Cliente
    {
        private string cuit;
        private string razonSocial;

        public string Cuit
        {
            get => cuit;
            set => cuit = value;
        }

        public string RazonSocial
        {
            get => razonSocial;
            set => razonSocial = value;
        }
    }
}
