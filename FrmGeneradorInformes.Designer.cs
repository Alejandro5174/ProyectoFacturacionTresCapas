namespace Pantallas_Sistema_Facturacion
{
    partial class FrmGeneradorInformes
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
            this.materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbExcel = new System.Windows.Forms.RadioButton();
            this.rbPdf = new System.Windows.Forms.RadioButton();
            this.rbPantalla = new System.Windows.Forms.RadioButton();
            this.dtFechaFin = new System.Windows.Forms.DateTimePicker();
            this.materialLabel5 = new MaterialSkin.Controls.MaterialLabel();
            this.dtFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            this.cmbOrdenado = new System.Windows.Forms.ComboBox();
            this.materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            this.cmbInforme = new System.Windows.Forms.ComboBox();
            this.materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgInforme = new System.Windows.Forms.DataGridView();
            this.bteditar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnborrar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.BtnGenerarInforme = new MaterialSkin.Controls.MaterialRaisedButton();
            this.BtnSalir = new MaterialSkin.Controls.MaterialRaisedButton();
            this.txtIdInfromes = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgInforme)).BeginInit();
            this.SuspendLayout();
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.BackColor = System.Drawing.Color.Transparent;
            this.materialLabel1.Depth = 0;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.materialLabel1.Location = new System.Drawing.Point(269, 95);
            this.materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(304, 24);
            this.materialLabel1.TabIndex = 6;
            this.materialLabel1.Text = "Generador informes de facturacion";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbExcel);
            this.panel1.Controls.Add(this.rbPdf);
            this.panel1.Controls.Add(this.rbPantalla);
            this.panel1.Controls.Add(this.dtFechaFin);
            this.panel1.Controls.Add(this.materialLabel5);
            this.panel1.Controls.Add(this.dtFechaInicio);
            this.panel1.Controls.Add(this.materialLabel4);
            this.panel1.Controls.Add(this.cmbOrdenado);
            this.panel1.Controls.Add(this.materialLabel3);
            this.panel1.Controls.Add(this.cmbInforme);
            this.panel1.Controls.Add(this.materialLabel2);
            this.panel1.Location = new System.Drawing.Point(21, 157);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(866, 184);
            this.panel1.TabIndex = 7;
            // 
            // rbExcel
            // 
            this.rbExcel.AutoSize = true;
            this.rbExcel.Location = new System.Drawing.Point(575, 138);
            this.rbExcel.Name = "rbExcel";
            this.rbExcel.Size = new System.Drawing.Size(61, 20);
            this.rbExcel.TabIndex = 18;
            this.rbExcel.TabStop = true;
            this.rbExcel.Text = "Excel";
            this.rbExcel.UseVisualStyleBackColor = true;
            // 
            // rbPdf
            // 
            this.rbPdf.AutoSize = true;
            this.rbPdf.Location = new System.Drawing.Point(388, 138);
            this.rbPdf.Name = "rbPdf";
            this.rbPdf.Size = new System.Drawing.Size(47, 20);
            this.rbPdf.TabIndex = 17;
            this.rbPdf.TabStop = true;
            this.rbPdf.Text = "pdf";
            this.rbPdf.UseVisualStyleBackColor = true;
            // 
            // rbPantalla
            // 
            this.rbPantalla.AutoSize = true;
            this.rbPantalla.Location = new System.Drawing.Point(202, 138);
            this.rbPantalla.Name = "rbPantalla";
            this.rbPantalla.Size = new System.Drawing.Size(95, 20);
            this.rbPantalla.TabIndex = 16;
            this.rbPantalla.TabStop = true;
            this.rbPantalla.Text = "En pantalla";
            this.rbPantalla.UseVisualStyleBackColor = true;
            // 
            // dtFechaFin
            // 
            this.dtFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFechaFin.Location = new System.Drawing.Point(628, 66);
            this.dtFechaFin.Name = "dtFechaFin";
            this.dtFechaFin.Size = new System.Drawing.Size(121, 22);
            this.dtFechaFin.TabIndex = 15;
            // 
            // materialLabel5
            // 
            this.materialLabel5.AutoSize = true;
            this.materialLabel5.Depth = 0;
            this.materialLabel5.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.materialLabel5.Location = new System.Drawing.Point(488, 64);
            this.materialLabel5.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel5.Name = "materialLabel5";
            this.materialLabel5.Size = new System.Drawing.Size(107, 24);
            this.materialLabel5.TabIndex = 14;
            this.materialLabel5.Text = "Fecha Final";
            // 
            // dtFechaInicio
            // 
            this.dtFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFechaInicio.Location = new System.Drawing.Point(202, 64);
            this.dtFechaInicio.Name = "dtFechaInicio";
            this.dtFechaInicio.Size = new System.Drawing.Size(121, 22);
            this.dtFechaInicio.TabIndex = 13;
            // 
            // materialLabel4
            // 
            this.materialLabel4.AutoSize = true;
            this.materialLabel4.Depth = 0;
            this.materialLabel4.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.materialLabel4.Location = new System.Drawing.Point(50, 63);
            this.materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel4.Name = "materialLabel4";
            this.materialLabel4.Size = new System.Drawing.Size(112, 24);
            this.materialLabel4.TabIndex = 12;
            this.materialLabel4.Text = "Fecha Inicio";
            // 
            // cmbOrdenado
            // 
            this.cmbOrdenado.FormattingEnabled = true;
            this.cmbOrdenado.Location = new System.Drawing.Point(628, 11);
            this.cmbOrdenado.Name = "cmbOrdenado";
            this.cmbOrdenado.Size = new System.Drawing.Size(193, 24);
            this.cmbOrdenado.TabIndex = 11;
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Depth = 0;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.materialLabel3.Location = new System.Drawing.Point(488, 11);
            this.materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(125, 24);
            this.materialLabel3.TabIndex = 10;
            this.materialLabel3.Text = "Ordenado por";
            // 
            // cmbInforme
            // 
            this.cmbInforme.FormattingEnabled = true;
            this.cmbInforme.Location = new System.Drawing.Point(202, 11);
            this.cmbInforme.Name = "cmbInforme";
            this.cmbInforme.Size = new System.Drawing.Size(193, 24);
            this.cmbInforme.TabIndex = 9;
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Depth = 0;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 11F);
            this.materialLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.materialLabel2.Location = new System.Drawing.Point(3, 11);
            this.materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(193, 24);
            this.materialLabel2.TabIndex = 8;
            this.materialLabel2.Text = "Seleccione el Informe";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dgInforme);
            this.panel2.Location = new System.Drawing.Point(17, 448);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(864, 211);
            this.panel2.TabIndex = 8;
            // 
            // dgInforme
            // 
            this.dgInforme.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dgInforme.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgInforme.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.bteditar,
            this.btnborrar});
            this.dgInforme.Location = new System.Drawing.Point(6, 3);
            this.dgInforme.Name = "dgInforme";
            this.dgInforme.RowHeadersWidth = 51;
            this.dgInforme.RowTemplate.Height = 24;
            this.dgInforme.Size = new System.Drawing.Size(853, 189);
            this.dgInforme.TabIndex = 10;
            // 
            // bteditar
            // 
            this.bteditar.HeaderText = "EDITAR";
            this.bteditar.MinimumWidth = 6;
            this.bteditar.Name = "bteditar";
            this.bteditar.Text = "EDITAR";
            this.bteditar.ToolTipText = "EDITAR";
            this.bteditar.UseColumnTextForButtonValue = true;
            this.bteditar.Width = 125;
            // 
            // btnborrar
            // 
            this.btnborrar.HeaderText = "BORRAR";
            this.btnborrar.MinimumWidth = 6;
            this.btnborrar.Name = "btnborrar";
            this.btnborrar.Text = "BORRAR";
            this.btnborrar.UseColumnTextForButtonValue = true;
            this.btnborrar.Width = 125;
            // 
            // BtnGenerarInforme
            // 
            this.BtnGenerarInforme.AutoSize = true;
            this.BtnGenerarInforme.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnGenerarInforme.Depth = 0;
            this.BtnGenerarInforme.Icon = null;
            this.BtnGenerarInforme.Location = new System.Drawing.Point(208, 364);
            this.BtnGenerarInforme.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnGenerarInforme.Name = "BtnGenerarInforme";
            this.BtnGenerarInforme.Primary = true;
            this.BtnGenerarInforme.Size = new System.Drawing.Size(176, 36);
            this.BtnGenerarInforme.TabIndex = 12;
            this.BtnGenerarInforme.Text = "Generar informe";
            this.BtnGenerarInforme.UseVisualStyleBackColor = true;
            this.BtnGenerarInforme.Click += new System.EventHandler(this.BtnGenerarInforme_Click);
            // 
            // BtnSalir
            // 
            this.BtnSalir.AutoSize = true;
            this.BtnSalir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BtnSalir.Depth = 0;
            this.BtnSalir.Icon = null;
            this.BtnSalir.Location = new System.Drawing.Point(504, 364);
            this.BtnSalir.MouseState = MaterialSkin.MouseState.HOVER;
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Primary = true;
            this.BtnSalir.Size = new System.Drawing.Size(69, 36);
            this.BtnSalir.TabIndex = 14;
            this.BtnSalir.Text = "SALIR";
            this.BtnSalir.UseVisualStyleBackColor = true;
            this.BtnSalir.Click += new System.EventHandler(this.BtnSalir_Click);
            // 
            // txtIdInfromes
            // 
            this.txtIdInfromes.Location = new System.Drawing.Point(29, 114);
            this.txtIdInfromes.Name = "txtIdInfromes";
            this.txtIdInfromes.Size = new System.Drawing.Size(34, 22);
            this.txtIdInfromes.TabIndex = 15;
            // 
            // FrmGeneradorInformes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 671);
            this.Controls.Add(this.txtIdInfromes);
            this.Controls.Add(this.BtnSalir);
            this.Controls.Add(this.BtnGenerarInforme);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.materialLabel1);
            this.Name = "FrmGeneradorInformes";
            this.Text = "FrmGeneradorInformes";
            this.Load += new System.EventHandler(this.FrmGeneradorInformes_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgInforme)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbOrdenado;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private System.Windows.Forms.ComboBox cmbInforme;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private System.Windows.Forms.RadioButton rbExcel;
        private System.Windows.Forms.RadioButton rbPdf;
        private System.Windows.Forms.RadioButton rbPantalla;
        private System.Windows.Forms.DateTimePicker dtFechaFin;
        private MaterialSkin.Controls.MaterialLabel materialLabel5;
        private System.Windows.Forms.DateTimePicker dtFechaInicio;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgInforme;
        private System.Windows.Forms.DataGridViewButtonColumn bteditar;
        private System.Windows.Forms.DataGridViewButtonColumn btnborrar;
        private MaterialSkin.Controls.MaterialRaisedButton BtnGenerarInforme;
        private MaterialSkin.Controls.MaterialRaisedButton BtnSalir;
        private System.Windows.Forms.TextBox txtIdInfromes;
    }
}