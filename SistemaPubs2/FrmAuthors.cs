using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemaPubs2
{
    public partial class FrmAuthors : Form
    {
        public FrmAuthors()
        {
            InitializeComponent();
        }

        private void CargarDatos()
        {
            Conexion con = new Conexion();

            SqlDataAdapter da =
                new SqlDataAdapter(
                    "SELECT * FROM authors",
                    con.Abrir());

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvAuthors.DataSource = dt;

            con.Cerrar();
        }

        private void FrmAuthors_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
