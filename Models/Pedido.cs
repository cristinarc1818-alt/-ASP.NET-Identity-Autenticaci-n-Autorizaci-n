using System;
using System.Collections.Generic;

namespace TiendaWeb.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public decimal Total { get; set; }

        public List<PedidoProducto> PedidoProductos { get; set; } = new List<PedidoProducto>();
    }
}