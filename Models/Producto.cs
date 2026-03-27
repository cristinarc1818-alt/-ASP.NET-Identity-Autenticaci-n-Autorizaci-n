using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TiendaWeb.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public decimal Precio { get; set; }

        public int Stock { get; set; }

        [Required]
        public string CodigoSku { get; set; }

        public bool Activo { get; set; } = true;

      
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        public Categoria Categoria { get; set; }

        
        public List<PedidoProducto> PedidoProductos { get; set; } = new List<PedidoProducto>();
    }
}