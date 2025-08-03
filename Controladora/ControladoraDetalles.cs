using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraDetalles
    {
        private readonly Context db = Context.Instancia;

        // Agregar detalle a una factura
        public string AgregarDetalle(int facturaId, DetalleFactura nuevoDetalle)
        {
            var factura = db.Facturas
                            .Include(f => f.Detalles.Select(d => d.Producto))
                            .FirstOrDefault(f => f.Id == facturaId);

            if (factura == null)
                return "Factura no encontrada.";

            var producto = db.Productos.FirstOrDefault(p => p.Id == nuevoDetalle.ProductoId);
            if (producto == null)
                return "Producto no encontrado.";

            if (nuevoDetalle.Cantidad <= 0)
                return "La cantidad debe ser mayor a cero.";

            if (nuevoDetalle.PrecioUnitario <= 0)
                return "El precio unitario debe ser mayor a cero.";

            if (producto.Stock < nuevoDetalle.Cantidad)
                return $"No hay suficiente stock disponible. Stock actual: {producto.Stock}.";

            // Evitar duplicados
            if (factura.Detalles.Any(d => d.ProductoId == nuevoDetalle.ProductoId))
                return "Este producto ya está en la factura.";

            // Descontar stock
            producto.AjustarStock(-nuevoDetalle.Cantidad);

            // Asociar detalle a factura
            nuevoDetalle.FacturaId = facturaId;
            db.DetallesFactura.Add(nuevoDetalle);
            db.SaveChanges();

            return "Detalle agregado correctamente.";
        }

        // Eliminar un detalle de una factura
        public string EliminarDetalle(int detalleId)
        {
            var detalle = db.DetallesFactura.Include(d => d.Producto).FirstOrDefault(d => d.Id == detalleId);
            if (detalle == null)
                return "Detalle no encontrado.";

            // Devolver stock
            detalle.Producto.AjustarStock(detalle.Cantidad);

            db.DetallesFactura.Remove(detalle);
            db.SaveChanges();

            return "Detalle eliminado correctamente.";
        }

        // Modificar un detalle
        public string ModificarDetalle(DetalleFactura modificado)
        {
            var existente = db.DetallesFactura.Include(d => d.Producto).FirstOrDefault(d => d.Id == modificado.Id);
            if (existente == null)
                return "Detalle no encontrado.";

            if (modificado.Cantidad <= 0)
                return "La cantidad debe ser mayor a cero.";

            if (modificado.PrecioUnitario <= 0)
                return "El precio unitario debe ser mayor a cero.";

            var producto = existente.Producto;

            int diferencia = modificado.Cantidad - existente.Cantidad;

            if (producto.Stock < diferencia)
                return $"Stock insuficiente para actualizar. Stock disponible: {producto.Stock}.";

            // Ajustar stock según diferencia
            producto.AjustarStock(-diferencia);

            // Actualizar datos
            existente.Cantidad = modificado.Cantidad;
            existente.PrecioUnitario = modificado.PrecioUnitario;

            db.SaveChanges();
            return "Detalle modificado correctamente.";
        }

        // Obtener detalles por factura
        public List<DetalleFactura> ObtenerPorFactura(int facturaId)
        {
            return db.DetallesFactura
                     .Include(d => d.Producto)
                     .Where(d => d.FacturaId == facturaId)
                     .ToList();
        }
    }

}
