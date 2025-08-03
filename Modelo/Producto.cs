    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Modelo
    {
        [Table("Productos")]
        public abstract class Producto
        {
            public int Id { get; private set; }

            private string codigo;
            private string nombre;
            private string descripcion;
            private string marca;
            private decimal precio;
            private int stock;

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

            public string Descripcion
            {
                get => descripcion;
                set => descripcion = value;
            }

            public string Marca
            {
                get => marca;
                set => marca = value;
            }

            public decimal Precio
            {
                get => precio;
                set => precio = value;
            }

            public int Stock
            {
                get => stock;
                set => stock = value;
            }

            public int CategoriaId { get; set; }
            public virtual Categoria Categoria { get; set; }

            public int ProveedorId { get; set; }
            public virtual Proveedor Proveedor { get; set; }

            public virtual ICollection<DetalleFactura> DetallesFactura { get; private set; } = new List<DetalleFactura>();

            public void AjustarStock(int cantidad)
            {
                Stock += cantidad;
            }

            public void AplicarDescuento(decimal porcentaje)
            {
                if (porcentaje > 0 && porcentaje < 100)
                {
                    var nuevoPrecio = Precio - Precio * porcentaje / 100;
                    if (nuevoPrecio > 0)
                        Precio = nuevoPrecio;
                }
            }
        }
    }
