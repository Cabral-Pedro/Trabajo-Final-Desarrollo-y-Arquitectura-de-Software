using Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controladora
{
    public class ControladoraCategoria
    {
        private readonly Context db = Context.Instancia;

        // Alta
        public void AgregarCategoria(Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentNullException("La categoría no puede ser nula.");

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");

            if (db.Categorias.Any(c => c.Nombre.ToLower() == categoria.Nombre.ToLower()))
                throw new InvalidOperationException("Ya existe una categoría con ese nombre.");

            db.Categorias.Add(categoria);
            db.SaveChanges();
        }

        // Baja
        public void EliminarCategoria(int idCategoria)
        {
            var categoria = db.Categorias.Find(idCategoria);

            if (categoria == null)
                throw new KeyNotFoundException("Categoría no encontrada.");

            if (categoria.Productos != null && categoria.Productos.Any())
                throw new InvalidOperationException("No se puede eliminar una categoría con productos asociados.");

            db.Categorias.Remove(categoria);
            db.SaveChanges();
        }

        // Modificación
        public void ModificarCategoria(Categoria categoriaModificada)
        {
            var original = db.Categorias.Find(categoriaModificada.Id);

            if (original == null)
                throw new KeyNotFoundException("Categoría no encontrada.");

            if (string.IsNullOrWhiteSpace(categoriaModificada.Nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            original.Nombre = categoriaModificada.Nombre;
            original.Descripcion = categoriaModificada.Descripcion;
            original.Codigo = categoriaModificada.Codigo;

            db.SaveChanges();
        }

        // Listar
        public List<Categoria> ObtenerTodas()
        {
            return db.Categorias.ToList();
        }

        // Búsqueda general
        public List<Categoria> Buscar(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return ObtenerTodas();

            string lower = termino.ToLower();

            return db.Categorias
                     .Where(c =>
                         c.Nombre.ToLower().Contains(lower) ||
                         c.Descripcion.ToLower().Contains(lower) ||
                         c.Codigo.ToString().ToLower().Contains(lower))
                     .ToList();
        }

        // Obtener por ID
        public Categoria ObtenerPorId(int id)
        {
            return db.Categorias.Find(id);
        }
    }

}
