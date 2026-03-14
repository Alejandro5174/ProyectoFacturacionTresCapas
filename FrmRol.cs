using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos1;
using CapaNegocios;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmRol : MaterialForm
    {
        BLLRoles roles = new BLLRoles();
        int IdRol = 0;
        public FrmRol()
        {
            InitializeComponent();
        }
        void CargarRoles()
        {
            dgvRoles.DataSource = roles.ListarRoles();
        }

        private void FrmRol_Load(object sender, EventArgs e)
        {
            CargarRoles();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (txtNombreRol.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del rol");
                return;
            }

            if (IdRol == 0)
            {
                roles.Insertar(txtNombreRol.Text);

                MessageBox.Show("Rol registrado correctamente");
            }
            else
            {
                roles.Editar(IdRol, txtNombreRol.Text);

                MessageBox.Show("Rol actualizado correctamente");
            }

            txtNombreRol.Clear();
            IdRol = 0;

            CargarRoles();
        }

        private void dgvRoles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                IdRol = Convert.ToInt32(dgvRoles.CurrentRow.Cells["IdRolEmpleado"].Value);

                txtNombreRol.Text =
                dgvRoles.CurrentRow.Cells["StrDescripcion"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un rol");
                return;
            }

            int id = Convert.ToInt32(dgvRoles.CurrentRow.Cells["IdRolEmpleado"].Value);

            DialogResult r = MessageBox.Show(
                "¿Desea eliminar este rol?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                roles.Eliminar(id);
                CargarRoles();
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
    }

}
