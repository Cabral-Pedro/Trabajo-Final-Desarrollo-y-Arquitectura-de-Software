using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraClientes
    {
        private readonly Context db = Context.Instancia;

        public bool AgregarCliente(Cliente nuevo, out string mensaje)
        {
            mensaje = "";

            if (nuevo == null)
            {
                mensaje = "El cliente no puede ser nulo.";
                return false;
            }

            // Verificar código único
            if (db.Clientes.Any(c => c.Codigo == nuevo.Codigo))
            {
                mensaje = $"Ya existe un cliente con el código '{nuevo.Codigo}'.";
                return false;
            }

            // Validaciones específicas
            if (nuevo is ClienteEmpresa empresa)
            {
                if (string.IsNullOrWhiteSpace(empresa.Cuit) || string.IsNullOrWhiteSpace(empresa.RazonSocial))
                {
                    mensaje = "CUIT y razón social son obligatorios para clientes empresa.";
                    return false;
                }
            }
            else if (nuevo is ClienteParticular particular)
            {
                if (string.IsNullOrWhiteSpace(particular.Dni))
                {
                    mensaje = "DNI es obligatorio para clientes particulares.";
                    return false;
                }
            }

            db.Clientes.Add(nuevo);
            db.SaveChanges();
            return true;
        }

        public bool EliminarClientePorCodigo(string codigo, out string mensaje)
        {
            mensaje = "";

            var cliente = db.Clientes.FirstOrDefault(c => c.Codigo == codigo);
            if (cliente == null)
            {
                mensaje = $"No se encontró cliente con código '{codigo}'.";
                return false;
            }

            db.Clientes.Remove(cliente);
            db.SaveChanges();
            return true;
        }

        public bool ModificarCliente(Cliente modificado, out string mensaje)
        {
            mensaje = "";

            var existente = db.Clientes.FirstOrDefault(c => c.Codigo == modificado.Codigo);
            if (existente == null)
            {
                mensaje = $"No se encontró cliente con código '{modificado.Codigo}'.";
                return false;
            }

            existente.Nombre = modificado.Nombre;
            existente.Direccion = modificado.Direccion;
            existente.Contacto = modificado.Contacto;

            if (existente is ClienteEmpresa existenteEmp && modificado is ClienteEmpresa modificadoEmp)
            {
                existenteEmp.Cuit = modificadoEmp.Cuit;
                existenteEmp.RazonSocial = modificadoEmp.RazonSocial;
            }
            else if (existente is ClienteParticular existentePart && modificado is ClienteParticular modificadoPart)
            {
                existentePart.Dni = modificadoPart.Dni;
            }

            db.SaveChanges();
            return true;
        }
        public Cliente BuscarPorCodigo(string codigo)
        {
            return db.Clientes.FirstOrDefault(c => c.Codigo == codigo);
        }

        public ClienteEmpresa BuscarEmpresaPorCuit(string cuit)
        {
            return db.Clientes.OfType<ClienteEmpresa>().FirstOrDefault(e => e.Cuit == cuit);
        }

        public ClienteParticular BuscarParticularPorDni(string dni)
        {
            return db.Clientes.OfType<ClienteParticular>().FirstOrDefault(p => p.Dni == dni);
        }

        public Cliente ObtenerPorCodigo(string codigo)
        {
            return db.Clientes.FirstOrDefault(c => c.Codigo == codigo);
        }

        public List<Cliente> ObtenerTodos()
        {
            return db.Clientes.ToList();
        }
    }

}
