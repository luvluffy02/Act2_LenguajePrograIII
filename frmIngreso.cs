using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class frmIngreso : Form
    {
        private const string CONTRASENA_CORRECTA = "1234";

        public frmIngreso()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == CONTRASENA_CORRECTA)
            {
                MessageBox.Show("Acceso concedido.", "INGRESO",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMenu menu = new frmMenu();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta. Intenta de nuevo.",
                    "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}