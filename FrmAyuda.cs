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
    public partial class FrmAyuda : MaterialForm
    {
        public FrmAyuda()
        {
            InitializeComponent();
        }

        private void FrmEyuda_Load(object sender, EventArgs e)
        {
            webAyuda.ScriptErrorsSuppressed = true;
            webAyuda.Navigate("https://www.microsoft.com");
        }

        private void webAyuda_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

        }
    }
}
