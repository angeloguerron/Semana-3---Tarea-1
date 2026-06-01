using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaPubs2
{
    public partial class FrmLogin : Form
    {
        private int intentos = 0;
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "admin" &&
                txtPassword.Text == "123")
            {
                FrmMenu frm = new FrmMenu();
                frm.Show();

                this.Hide();
            }
            else
            {
                intentos++;

                MessageBox.Show(
                    "Usuario o contraseña incorrectos");

                if (intentos >= 3)
                {
                    MessageBox.Show(
                        "Ha superado los 3 intentos permitidos");

                    Application.Exit();
                }
            }
        }
    }
}
