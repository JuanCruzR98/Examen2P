
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen2P
{
    public partial class FrmEditCantidad : Form
    {
       
        ConexionDB con = new ConexionDB();
        public FrmEditCantidad(int idproducto, decimal catidad)
        {
            InitializeComponent();
            
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            
        }

        private void FrmEditCantidad_Load(object sender, EventArgs e)
        {
            
        }
    }
}
