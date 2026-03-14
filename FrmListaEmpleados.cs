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
    public partial class FrmListaEmpleados : Form
    {
        BLLEmpleados empleados = new BLLEmpleados();

        public FrmListaEmpleados()
        {
            InitializeComponent();
        }
        void CargarEmpleados()
        {
            dgvEmpleados.DataSource = empleados.ListarEmpleados();

            // Cambiar nombres de columnas
            dgvEmpleados.Columns["strNombre"].HeaderText = "Nombre";
            dgvEmpleados.Columns["NumDocumento"].HeaderText = "Documento";
            dgvEmpleados.Columns["IdRolEmpleado"].HeaderText = "Rol";

            // Ocultar columnas innecesarias
            dgvEmpleados.Columns["StrDireccion"].Visible = false;
            dgvEmpleados.Columns["StrTelefono"].Visible = false;
            dgvEmpleados.Columns["StrEmail"].Visible = false;
            dgvEmpleados.Columns["DtmIngreso"].Visible = false;
            dgvEmpleados.Columns["DtmRetiro"].Visible = false;
            dgvEmpleados.Columns["StrUsuarioModifico"].Visible = false;
            dgvEmpleados.Columns["DtmFechaModifica"].Visible = false;

            // Ajustar tamaño automático
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void FrmListaEmpleados_Load(object sender, EventArgs e)
        {
            CargarEmpleados();

            DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
            btnEditar.Name = "Editar";
            btnEditar.HeaderText = "Editar";
            btnEditar.Text = "Editar";
            btnEditar.UseColumnTextForButtonValue = true;
            dgvEmpleados.Columns.Add(btnEditar);

            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
            btnEliminar.Name = "Eliminar";
            btnEliminar.HeaderText = "Eliminar";
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseColumnTextForButtonValue = true;
            dgvEmpleados.Columns.Add(btnEliminar);
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmEditorEmpleados frm = new FrmEditorEmpleados();
            frm.ShowDialog();

            CargarEmpleados();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            dgvEmpleados.DataSource = empleados.ListarEmpleados();

            DataTable dt = empleados.ListarEmpleados();

            if (txtBuscarEmplados.Text != "")
            {
                DataView dv = dt.DefaultView;

                dv.RowFilter = "strNombre LIKE '%" + txtBuscarEmplados.Text + "%'";

                dgvEmpleados.DataSource = dv;
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvEmpleados.Columns[e.ColumnIndex].Name == "Editar")
            {
                FrmEditorEmpleados frm = new FrmEditorEmpleados();

                frm.IdEmpleado = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdEmpleado"].Value);

                frm.NombreEmpleado = dgvEmpleados.CurrentRow.Cells["strNombre"].Value.ToString();
                frm.DocumentoEmpleado = dgvEmpleados.CurrentRow.Cells["NumDocumento"].Value.ToString();
                frm.DireccionEmpleado = dgvEmpleados.CurrentRow.Cells["StrDireccion"].Value.ToString();
                frm.TelefonoEmpleado = dgvEmpleados.CurrentRow.Cells["StrTelefono"].Value.ToString();
                frm.EmailEmpleado = dgvEmpleados.CurrentRow.Cells["StrEmail"].Value.ToString();

                frm.RolEmpleado = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdRolEmpleado"].Value);

                frm.FechaIngreso = Convert.ToDateTime(dgvEmpleados.CurrentRow.Cells["DtmIngreso"].Value);
                frm.FechaRetiro = Convert.ToDateTime(dgvEmpleados.CurrentRow.Cells["DtmRetiro"].Value);

                frm.ShowDialog();

                CargarEmpleados();
            }

            if (dgvEmpleados.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                int id = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdEmpleado"].Value);

                DialogResult r = MessageBox.Show(
                    "¿Desea eliminar este empleado?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {
                    empleados.Eliminar(id);
                    CargarEmpleados();
                }
            }
        }
    }
    
}
    
       
      

