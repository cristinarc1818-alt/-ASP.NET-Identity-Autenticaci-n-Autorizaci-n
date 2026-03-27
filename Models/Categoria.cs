using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TiendaWeb.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public List<Producto> Productos { get; set; } = new List<Producto>();
    }
}

