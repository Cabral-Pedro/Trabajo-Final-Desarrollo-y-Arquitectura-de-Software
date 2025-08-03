using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraProveedores
    {
        private readonly Context db = Context.Instancia;

        public bool AgregarProveedor(Proveedor nuevo, out string mensaje)
        {
            mensaje = "";

            if (nuevo == null)
            {
                mensaje = "El proveedor no puede ser nulo.";
                return false;
            }

            if (db.Proveedores.Any(p => p.Codigo == nuevo.Codigo))
            {
                mensaje = $"Ya existe un proveedor con código '{nuevo.Codigo}'.";
                return false;
            }

            db.Proveedores.Add(nuevo);
            db.SaveChanges();
            return true;
        }

        public bool EliminarProveedorPorCodigo(string codigo, out string mensaje)
        {
            mensaje = "";

            var proveedor = db.Proveedores.FirstOrDefault(p => p.Codigo == codigo);
            if (proveedor == null)
            {
                mensaje = $"No se encontró proveedor con código '{codigo}'.";
                return false;
            }

            db.Proveedores.Remove(proveedor);
            db.SaveChanges();
            return true;
        }

        public bool ModificarProveedor(Proveedor modificado, out string mensaje)
        {
            mensaje = "";

            var existente = db.Proveedores.FirstOrDefault(p => p.Codigo == modificado.Codigo);
            if (existente == null)
            {
                mensaje = $"No se encontró proveedor con código '{modificado.Codigo}'.";
                return false;
            }

            existente.Nombre = modificado.Nombre;
            existente.Direccion = modificado.Direccion;
            existente.Contacto = modificado.Contacto;

            db.SaveChanges();
            return true;
        }
        public Proveedor BuscarPorCodigo(string codigo)
        {
            return db.Proveedores.FirstOrDefault(p => p.Codigo == codigo);
        }
        public Proveedor ObtenerPorCodigo(string codigo)
        {
            return db.Proveedores.FirstOrDefault(p => p.Codigo == codigo);
        }

        public List<Proveedor> ObtenerTodos()
        {
            return db.Proveedores.ToList();
        }
    }

}
