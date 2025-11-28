using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen2P
{
    public class Producto
    {
        public int idproducto { get; set; }
        public string codproducto { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public decimal precio { get; set; }
        public decimal cantidad { get; set; }
        public decimal cantidadminima { get; set; } 
    }
}
