using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraProductos
    {
        private readonly Context db = Context.Instancia;

        // Agregar producto
        public bool AgregarProducto(Producto nuevo, out string mensaje)
        {
            mensaje = "";

            if (nuevo == null)
            {
                mensaje = "El producto no puede ser nulo.";
                return false;
            }

            if (nuevo.Precio <= 0)
            {
                mensaje = "El precio debe ser mayor a cero.";
                return false;
            }

            // Verificar que no exista un producto con el mismo código
            if (db.Productos.Any(p => p.Codigo == nuevo.Codigo))
            {
                mensaje = $"Ya existe un producto con código '{nuevo.Codigo}'.";
                return false;
            }

            db.Productos.Add(nuevo);
            db.SaveChanges();
            return true;
        }

        // Eliminar producto por código
        public bool EliminarProductoPorCodigo(string codigo, out string mensaje)
        {
            mensaje = "";

            var producto = db.Productos.FirstOrDefault(p => p.Codigo == codigo);
            if (producto == null)
            {
                mensaje = $"No se encontró producto con código '{codigo}'.";
                return false;
            }

            db.Productos.Remove(producto);
            db.SaveChanges();
            return true;
        }

        // Modificar producto por código
        public bool ModificarProductoPorCodigo(Producto modificado, out string mensaje)
        {
            mensaje = "";

            if (modificado == null)
            {
                mensaje = "El producto modificado no puede ser nulo.";
                return false;
            }

            var existente = db.Productos.FirstOrDefault(p => p.Codigo == modificado.Codigo);
            if (existente == null)
            {
                mensaje = $"No se encontró producto con código '{modificado.Codigo}'.";
                return false;
            }

            if (modificado.Precio <= 0)
            {
                mensaje = "El precio debe ser mayor a cero.";
                return false;
            }

            // Actualizar campos excepto Id y Stock directamente
            existente.Nombre = modificado.Nombre;
            existente.Descripcion = modificado.Descripcion;
            existente.Marca = modificado.Marca;
            existente.Precio = modificado.Precio;

            // Ajustar stock correctamente
            int diferenciaStock = modificado.Stock - existente.Stock;
            existente.AjustarStock(diferenciaStock);

            db.SaveChanges();
            return true;
        }
        public Producto BuscarPorCodigo(string codigo)
        {
            return db.Productos.FirstOrDefault(p => p.Codigo == codigo);
        }

        // Obtener producto por código
        public Producto ObtenerProductoPorCodigo(string codigo)
        {
            return db.Productos.FirstOrDefault(p => p.Codigo == codigo);
        }

        // Listar todos los productos
        public List<Producto> ObtenerTodos()
        {
            return db.Productos.ToList();
        }
    }

}
