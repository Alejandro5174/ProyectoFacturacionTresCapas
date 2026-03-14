using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocios;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmAdministracionUsuarios : Form
    {
        BLLSeguridad seguridad = new BLLSeguridad();
        BLLEmpleados empleados = new BLLEmpleados();

        int IdSeguridad = 0;

        public FrmAdministracionUsuarios()
        {
            InitializeComponent();
        }
        private void FrmAdministracionUsuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            CargarEmpleados();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (cmbEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un empleado");
                return;
            }

            if (txtUsuario.Text == "")
            {
                MessageBox.Show("Ingrese el usuario");
                return;
            }

            if (IdSeguridad == 0)
            {

                seguridad.Insertar(
                    Convert.ToInt32(cmbEmpleado.SelectedValue),
                    txtUsuario.Text,
                    txtClave.Text
                );

                MessageBox.Show("Usuario registrado correctamente");

            }
            else
            {

                seguridad.Editar(
                    IdSeguridad,
                    Convert.ToInt32(cmbEmpleado.SelectedValue),
                    txtUsuario.Text,
                    txtClave.Text
                );

                MessageBox.Show("Usuario actualizado correctamente");

            }

            Limpiar();
            CargarUsuarios();

        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {

            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdSeguridad"].Value);

            DialogResult r = MessageBox.Show(
                "¿Desea eliminar este usuario?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (r == DialogResult.Yes)
            {
                seguridad.Eliminar(id);
                CargarUsuarios();
            }
        }
        void CargarUsuarios()
        {
            dgvUsuarios.DataSource = seguridad.ListarUsuarios();

            if (dgvUsuarios.Columns["IdSeguridad"] != null)
                dgvUsuarios.Columns["IdSeguridad"].Visible = false;

            if (dgvUsuarios.Columns["Empleado"] != null)
                dgvUsuarios.Columns["Empleado"].HeaderText = "Empleado";

            if (dgvUsuarios.Columns["StrUsuario"] != null)
                dgvUsuarios.Columns["StrUsuario"].HeaderText = "Usuario";

            if (dgvUsuarios.Columns["StrClave"] != null)
                dgvUsuarios.Columns["StrClave"].HeaderText = "Clave";
        }
        void CargarEmpleados()
        {
            cmbEmpleado.DataSource = empleados.ListarEmpleados();
            cmbEmpleado.DisplayMember = "StrNombre";
            cmbEmpleado.ValueMember = "IdEmpleado";
        }
        void Limpiar()
        {
            IdSeguridad = 0;

            txtUsuario.Text = "";
            txtClave.Text = "";

            cmbEmpleado.SelectedIndex = -1;
        }
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            DataTable dt = seguridad.ListarUsuarios();

            if (cmbEmpleado.Text != "")
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = "Empleado LIKE '%" + cmbEmpleado.Text + "%'";
                dgvUsuarios.DataSource = dv;
            }
            else
            {
                dgvUsuarios.DataSource = dt;
            }
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            CargarUsuarios();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
