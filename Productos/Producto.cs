using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Productos
{
    internal class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Precio { get; set; }
        public Boolean IVA {  get; set; }
    }
}
