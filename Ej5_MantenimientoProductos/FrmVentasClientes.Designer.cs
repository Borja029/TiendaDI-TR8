namespace TiendaDI
{
    partial class FrmVentasClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVentasClientes));
            pnlFiltros = new Panel();
            btnImprimir = new Button();
            btnExcel = new Button();
            btnPdf = new Button();
            btnVer = new Button();
            cmbEstado = new ComboBox();
            dtpHasta = new DateTimePicker();
            dtpDesde = new DateTimePicker();
            lblEstado = new Label();
            lblHasta = new Label();
            lblDesde = new Label();
            pnlFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(btnImprimir);
            pnlFiltros.Controls.Add(btnExcel);
            pnlFiltros.Controls.Add(btnPdf);
            pnlFiltros.Controls.Add(btnVer);
            pnlFiltros.Controls.Add(cmbEstado);
            pnlFiltros.Controls.Add(dtpHasta);
            pnlFiltros.Controls.Add(dtpDesde);
            pnlFiltros.Controls.Add(lblEstado);
            pnlFiltros.Controls.Add(lblHasta);
            pnlFiltros.Controls.Add(lblDesde);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(939, 107);
            pnlFiltros.TabIndex = 0;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(837, 69);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(75, 23);
            btnImprimir.TabIndex = 9;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(837, 40);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(75, 23);
            btnExcel.TabIndex = 8;
            btnExcel.Text = "Excel";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPdf
            // 
            btnPdf.Location = new Point(837, 11);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(75, 23);
            btnPdf.TabIndex = 7;
            btnPdf.Text = "Exportar";
            btnPdf.UseVisualStyleBackColor = true;
            btnPdf.Click += btnPdf_Click;
            // 
            // btnVer
            // 
            btnVer.Location = new Point(664, 37);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(132, 23);
            btnVer.TabIndex = 6;
            btnVer.Text = "Ver Informe";
            btnVer.UseVisualStyleBackColor = true;
            btnVer.Click += btnVer_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Todos", "Pendiente", "Enviado", "Entregado", "Cancelado" });
            cmbEstado.Location = new Point(481, 38);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(139, 23);
            cmbEstado.TabIndex = 5;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(274, 38);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(104, 23);
            dtpHasta.TabIndex = 4;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(83, 38);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(104, 23);
            dtpDesde.TabIndex = 3;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(430, 46);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Estado:";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(228, 46);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(40, 15);
            lblHasta.TabIndex = 1;
            lblHasta.Text = "Hasta:";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(35, 46);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(42, 15);
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Desde:";
            // 
            // FrmVentasClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(939, 450);
            Controls.Add(pnlFiltros);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmVentasClientes";
            Text = "Ventas por Cliente";
            WindowState = FormWindowState.Maximized;
            Load += FrmVentasClientes_Load;
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFiltros;
        private Label lblDesde;
        private ComboBox cmbEstado;
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private Label lblEstado;
        private Label lblHasta;
        private Button btnVer;
        private Button btnImprimir;
        private Button btnExcel;
        private Button btnPdf;
    }
}