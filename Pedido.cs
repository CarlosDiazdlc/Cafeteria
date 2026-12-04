using System;
using System.Collections.Generic;
using System.Text;

namespace Cafeteria
{
    internal class Pedido
    {
        public  Producto Producto { get; set; }
        public int Cantidad { get; set; }
        public bool ParaLLevar { get; set; }
        public decimal Subtotal { get; set; }

    }
}
