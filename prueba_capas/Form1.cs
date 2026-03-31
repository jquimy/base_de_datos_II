using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prueba_capas
{
    public partial class frmLogin : Form
    {
        CapaNegocios.UsuarioBLL negocio = new CapaNegocios.UsuarioBLL();
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                CapaEntidad.Usuario usuario = negocio.Login(txt1.Text, txt2.Text);

                if (usuario != null)
                {
                    MessageBox.Show(
                        "¡Bienvenido, " + usuario.NombreUsuario + "!",
                        "Acceso correcto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Aquí abres el formulario principal
                    // frmPrincipal frm = new frmPrincipal();
                    // frm.Show();
                    // this.Hide();
                }
                else
                {
                    MessageBox.Show(
                        "Usuario o contraseña incorrectos.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txt1.Clear();
                    txt2.Clear();
                    txt1.Focus(); // regresa el cursor al campo usuario
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: "+ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Construye el objeto con lo que el usuario escribió
                CapaEntidad.Usuario obj = new CapaEntidad.Usuario()
                {
                    NombreUsuario = txt1.Text,
                    Pass = txt2.Text
                };

                int resultado = negocio.Insertar(obj);

                if (resultado > 0)
                {
                    MessageBox.Show(
                        "Usuario registrado correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txt1.Clear();
                    txt2.Clear();
                    txt1.Focus();
                }
                else
                {
                    MessageBox.Show(
                        "No se pudo registrar el usuario.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }
    }
}
