using Microsoft.EntityFrameworkCore;
using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controladora
{
    public class ControladoraFacturas
    {
        private readonly Context db = Context.Instancia;

        public List<Factura> Listar()
        {
            return db.Facturas
                     .Include(f => f.Cliente)
                     .Include(f => f.Detalles)
                         .ThenInclude(d => d.Producto)
                     .ToList();
        }

        public Factura BuscarPorId(int id)
        {
            return db.Facturas
                     .Include(f => f.Cliente)
                     .Include(f => f.Detalles)
                         .ThenInclude(d => d.Producto)
                     .FirstOrDefault(f => f.Id == id);
        }

        public bool ExisteNumeroFactura(string nroFactura)
        {
            return db.Facturas.Any(f => f.NroFactura.ToLower() == nroFactura.ToLower());
        }

        public string Agregar(Factura nueva)
        {
            if (string.IsNullOrWhiteSpace(nueva.NroFactura))
                return "El número de factura no puede estar vacío.";

            if (ExisteNumeroFactura(nueva.NroFactura))
                return "Ya existe una factura con ese número.";

            if (nueva.Fecha > DateTime.Now)
                return "La fecha de la factura no puede ser futura.";

            if (nueva.ClienteId <= 0)
                return "Debe seleccionar un cliente válido.";

            if (nueva.Detalles == null || !nueva.Detalles.Any())
                return "La factura debe tener al menos un detalle.";

            db.Facturas.Add(nueva);
            db.SaveChanges();
            return "Factura registrada correctamente.";
        }

        public string Modificar(Factura facturaEditada)
        {
            var existente = db.Facturas
                              .Include(f => f.Detalles)
                              .FirstOrDefault(f => f.Id == facturaEditada.Id);

            if (existente == null)
                return "No se encontró la factura.";

            if (string.IsNullOrWhiteSpace(facturaEditada.NroFactura))
                return "El número de factura no puede estar vacío.";

            if (ExisteNumeroFactura(facturaEditada.NroFactura) && existente.NroFactura != facturaEditada.NroFactura)
                return "Ya existe otra factura con ese número.";

            if (facturaEditada.Fecha > DateTime.Now)
                return "La fecha no puede ser futura.";

            existente.NroFactura = facturaEditada.NroFactura;
            existente.Fecha = facturaEditada.Fecha;
            existente.ClienteId = facturaEditada.ClienteId;

            existente.Detalles.Clear();
            foreach (var det in facturaEditada.Detalles)
            {
                existente.Detalles.Add(det);
            }

            db.SaveChanges();
            return "Factura modificada correctamente.";
        }

        public string Eliminar(int id)
        {
            var factura = db.Facturas
                            .Include(f => f.Detalles)
                            .FirstOrDefault(f => f.Id == id);

            if (factura == null)
                return "Factura no encontrada.";

            db.Facturas.Remove(factura);
            db.SaveChanges();
            return "Factura eliminada correctamente.";
        }

        public List<Factura> BuscarPorNumero(string nro)
        {
            return db.Facturas
                     .Include(f => f.Cliente)
                     .Include(f => f.Detalles)
                         .ThenInclude(d => d.Producto)
                     .Where(f => f.NroFactura.ToLower().Contains(nro.ToLower()))
                     .ToList();
        }

        public List<Factura> BuscarPorCliente(string nombreCliente)
        {
            return db.Facturas
                     .Include(f => f.Cliente)
                     .Include(f => f.Detalles)
                         .ThenInclude(d => d.Producto)
                     .Where(f => f.Cliente.Nombre.ToLower().Contains(nombreCliente.ToLower()))
                     .ToList();
        }

        public List<Factura> BuscarPorFecha(DateTime desde, DateTime hasta)
        {
            return db.Facturas
                     .Include(f => f.Cliente)
                     .Include(f => f.Detalles)
                         .ThenInclude(d => d.Producto)
                     .Where(f => f.Fecha >= desde.Date && f.Fecha <= hasta.Date)
                     .ToList();
        }
    }
}
