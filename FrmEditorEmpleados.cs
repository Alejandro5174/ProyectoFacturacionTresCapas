using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using CapaNegocios;
using MaterialSkin;
using MaterialSkin.Controls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmEditorEmpleados : MaterialForm
    {
        
        BLLEmpleados empleados = new BLLEmpleados();
        BLLRoles roles = new BLLRoles();
        public int IdEmpleado { get; set; }

        public string NombreEmpleado { get; set; }
        public string DocumentoEmpleado { get; set; }
        public string DireccionEmpleado { get; set; }
        public string TelefonoEmpleado { get; set; }
        public string EmailEmpleado { get; set; }

        public int RolEmpleado { get; set; }

        public DateTime FechaIngreso { get; set; }
        public DateTime FechaRetiro { get; set; }
        public FrmEditorEmpleados()
        {
            InitializeComponent();
        }

        public void FrmEditorEmpleados_Load(object sender, EventArgs e)
        {
            cmbRol.DataSource = roles.ListarRoles();
            cmbRol.DisplayMember = "StrDescripcion";
            cmbRol.ValueMember = "IdRolEmpleado";

            if (IdEmpleado != 0)
            {
                txtNombre.Text = NombreEmpleado;
                txtDocumento.Text = DocumentoEmpleado;
                txtDireccion.Text = DireccionEmpleado;
                txtTelefono.Text = TelefonoEmpleado;
                txtEmail.Text = EmailEmpleado;

                cmbRol.SelectedValue = RolEmpleado;

                dtIngreso.Value = FechaIngreso;
                dtRetiro.Value = FechaRetiro;
            }
        }

        public void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del empleado");
                return;
            }

            if (IdEmpleado == 0)
            {
                empleados.Insertar(
                    txtNombre.Text,
                    Convert.ToInt64(txtDocumento.Text),
                    txtDireccion.Text,
                    txtTelefono.Text,
                    txtEmail.Text,
                    Convert.ToInt32(cmbRol.SelectedValue),
                    dtIngreso.Value,
                    dtRetiro.Value
                );

                MessageBox.Show("Empleado registrado correctamente");
            }
            else
            {
                empleados.Editar(
                    IdEmpleado,
                    txtNombre.Text,
                    txtDocumento.Text,
                    txtDireccion.Text,
                    txtTelefono.Text,
                    txtEmail.Text,
                    Convert.ToInt32(cmbRol.SelectedValue),
                    dtIngreso.Value,
                    dtRetiro.Value
                );

                MessageBox.Show("Empleado actualizado correctamente");
            }

            this.Close();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
