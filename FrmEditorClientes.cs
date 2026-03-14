using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Pantallas_Sistema_Facturacion
{



    public partial class FrmEditorClientes : MaterialForm
    {

        public int IdCliente { get; set; }

        Acceso_datos Acceso = new Acceso_datos();
        DataTable dt = new DataTable();

        public FrmEditorClientes()
        {
            InitializeComponent();
        }

        private void FrmEditorClientes_Load(object sender, EventArgs e)
        {
            LLENAR_CLIENTE();
        }

        private void LLENAR_CLIENTE()
        {
            try
            {
                if (IdCliente == 0)
                {
                    lblTitulo.Text = "INGRESO NUEVO CLIENTE";
                }
                else
                {
                    lblTitulo.Text = "MODIFICAR CLIENTE";

                    string sentencia = $"SELECT * FROM TBLCLIENTES WHERE IdCliente = {IdCliente}";

                    dt = Acceso.EjecutarComandoDatos(sentencia);

                    if (dt.Rows.Count > 0)
                    {
                        TxtNombre.Text = dt.Rows[0]["StrNombre"].ToString();
                        TxtDocumento.Text = dt.Rows[0]["NumDocumento"].ToString();
                        TxtDireccion.Text = dt.Rows[0]["StrDireccion"].ToString();
                        TxtTelefono.Text = dt.Rows[0]["StrTelefono"].ToString();
                        TxtEmail.Text = dt.Rows[0]["StrEmail"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cliente: " + ex.Message);
            }
        }
        private bool Validar()
        {
            if (TxtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el nombre");
                return false;
            }
            if (TxtDocumento.Text.Trim() == "")
            {
                MessageBox.Show("Debe ingresar el documento");
                return false;
            }
            return true;
        }
        public bool Guardar()
        {
            if (!Validar())
                return false;

            try
            {
                string sentencia =
                "EXEC actualizar_cliente " +
                IdCliente + ", '" +
                TxtNombre.Text + "', " +
                TxtDocumento.Text + ", '" +
                TxtDireccion.Text + "', '" +
                TxtTelefono.Text + "', '" +
                TxtEmail.Text + "', '" +
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', 'AdminSistema'";

                MessageBox.Show(Acceso.EjecutarComando(sentencia));

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
                return false;
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (Guardar())
            {
                this.Close();
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            if (Guardar())
            {
                this.Close();
            }
        }
    }
}

