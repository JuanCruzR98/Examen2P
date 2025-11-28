using MySql.Data.MySqlClient;
namespace Examen2P
{
    public partial class Dashboard : Form
    {
        ConexionDB con = new ConexionDB();
        MySqlCommand cmd;
        List<Producto> list = new List<Producto>();
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmAddProducto frmAdd = new FrmAddProducto();
            if (frmAdd.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }


        void CargarDatos()
        {
          
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                
            }
        }
    }

}
