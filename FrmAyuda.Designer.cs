namespace Pantallas_Sistema_Facturacion
{
    partial class FrmAyuda
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.webAyuda = new System.Windows.Forms.WebBrowser();
            this.SuspendLayout();
            // 
            // webAyuda
            // 
            this.webAyuda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webAyuda.Location = new System.Drawing.Point(0, 0);
            this.webAyuda.MinimumSize = new System.Drawing.Size(20, 20);
            this.webAyuda.Name = "webAyuda";
            this.webAyuda.Size = new System.Drawing.Size(800, 592);
            this.webAyuda.TabIndex = 0;
            this.webAyuda.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.webAyuda_DocumentCompleted);
            // 
            // FrmAyuda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 592);
            this.Controls.Add(this.webAyuda);
            this.Name = "FrmAyuda";
            this.Text = "FrmEyuda";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmEyuda_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.WebBrowser webAyuda;
    }
}