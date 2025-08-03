using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo
{
    public abstract class Persona
    {
        public int Id { get; private set; }

        private string codigo;
        private string nombre;
        private string direccion;
        private string contacto;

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

        public string Direccion
        {
            get => direccion;
            set => direccion = value;
        }

        public string Contacto
        {
            get => contacto;
            set => contacto = value;
        }
    }
}
