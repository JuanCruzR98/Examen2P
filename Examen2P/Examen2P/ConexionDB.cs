using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
namespace Examen2P
{
    public class ConexionDB
    {
        public MySqlConnection con;

        public ConexionDB()
        {
            string connectionString = "server=localhost;user=root;password=Myroot;database=sistemainventario;";
            con = new MySqlConnection(connectionString);
        }

        public void OpenConnection()
        {
            try
            {
                con.Open();
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al conectar a la base de datos: " + ex.Message);
            }

        }

        public void CloseConnection()
        {
            try
            {
                con.Close();
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al cerrar la conexión a la base de datos: " + ex.Message);
            }
        }
    }
}
