namespace GrupoE.EmpaquetarPedido
{
    partial class EmpaquetarPedidoForm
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
            lblOrdenActual = new Label();
            OrdenPrepNro = new Label();
            pnl1 = new Panel();
            pnl2 = new Panel();
            pnl3 = new Panel();
            Prodaprep = new Label();
            listViewProdPrep = new ListView();
            pnl4 = new Panel();
            pnl5 = new Panel();
            pnl6 = new Panel();
            buttonConfIEmp = new Button();
            pnl7 = new Panel();
            pnlPie = new Panel();
            lblSeccion = new Label();
            lblTituloPantalla = new Label();
            pnl9 = new Panel();
            pnl10 = new Panel();
            pnl11 = new Panel();
            pnl12 = new Panel();
            lblPaso = new Label();
            pnl13 = new Panel();
            pnlCabecera = new Panel();
            Producto = new ColumnHeader();
            Cantidad = new ColumnHeader();
            Tipo_de_Pedido = new ColumnHeader();
            components = new System.ComponentModel.Container();
            imgFilas = new ImageList(components);
            SuspendLayout();
            // 
            // imgFilas
            // 
            imgFilas.ColorDepth = ColorDepth.Depth32Bit;
            imgFilas.ImageSize = new Size(1, 28);
            imgFilas.TransparentColor = Color.Transparent;
            // 
            // lblOrdenActual
            // 
            lblOrdenActual.Location = new Point(45, 112);
            lblOrdenActual.Name = "lblOrdenActual";
            lblOrdenActual.TabIndex = 100;
            lblOrdenActual.AutoSize = true;
            lblOrdenActual.BackColor = Color.FromArgb(255, 255, 255);
            lblOrdenActual.Font = new Font("Segoe UI", 9F);
            lblOrdenActual.ForeColor = Color.FromArgb(88, 102, 108);
            lblOrdenActual.Text = "Orden en preparación";
            // 
            // OrdenPrepNro
            // 
            OrdenPrepNro.Location = new Point(42, 130);
            OrdenPrepNro.Name = "OrdenPrepNro";
            OrdenPrepNro.TabIndex = 101;
            OrdenPrepNro.AutoSize = true;
            OrdenPrepNro.BackColor = Color.FromArgb(255, 255, 255);
            OrdenPrepNro.Font = new Font("Bahnschrift", 22F, FontStyle.Bold);
            OrdenPrepNro.ForeColor = Color.FromArgb(23, 37, 44);
            OrdenPrepNro.Text = "[Orden de prep. Nro...]";
            // 
            // pnl1
            // 
            pnl1.Location = new Point(24, 104);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(5, 76);
            pnl1.TabIndex = 102;
            pnl1.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl2
            // 
            pnl2.Location = new Point(24, 104);
            pnl2.Name = "pnl2";
            pnl2.Size = new Size(752, 76);
            pnl2.TabIndex = 103;
            pnl2.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl3
            // 
            pnl3.Location = new Point(23, 103);
            pnl3.Name = "pnl3";
            pnl3.Size = new Size(754, 78);
            pnl3.TabIndex = 104;
            pnl3.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // Prodaprep
            // 
            Prodaprep.Location = new Point(41, 204);
            Prodaprep.Name = "Prodaprep";
            Prodaprep.TabIndex = 105;
            Prodaprep.AutoSize = true;
            Prodaprep.BackColor = Color.FromArgb(255, 255, 255);
            Prodaprep.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            Prodaprep.ForeColor = Color.FromArgb(23, 37, 44);
            Prodaprep.Text = "Productos a preparar";
            // 
            // listViewProdPrep
            // 
            listViewProdPrep.Location = new Point(44, 234);
            listViewProdPrep.Name = "listViewProdPrep";
            listViewProdPrep.Size = new Size(712, 280);
            listViewProdPrep.TabIndex = 0;
            listViewProdPrep.Columns.AddRange(new ColumnHeader[] { Producto, Cantidad, Tipo_de_Pedido });
            listViewProdPrep.BackColor = Color.White;
            listViewProdPrep.BorderStyle = BorderStyle.None;
            listViewProdPrep.ForeColor = Color.FromArgb(23, 37, 44);
            listViewProdPrep.FullRowSelect = true;
            listViewProdPrep.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewProdPrep.SmallImageList = imgFilas;
            listViewProdPrep.UseCompatibleStateImageBehavior = false;
            listViewProdPrep.View = View.Details;
            // 
            // pnl4
            // 
            pnl4.Location = new Point(43, 233);
            pnl4.Name = "pnl4";
            pnl4.Size = new Size(714, 282);
            pnl4.TabIndex = 106;
            pnl4.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnl5
            // 
            pnl5.Location = new Point(24, 194);
            pnl5.Name = "pnl5";
            pnl5.Size = new Size(752, 336);
            pnl5.TabIndex = 107;
            pnl5.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl6
            // 
            pnl6.Location = new Point(23, 193);
            pnl6.Name = "pnl6";
            pnl6.Size = new Size(754, 338);
            pnl6.TabIndex = 108;
            pnl6.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // buttonConfIEmp
            // 
            buttonConfIEmp.Location = new Point(556, 552);
            buttonConfIEmp.Name = "buttonConfIEmp";
            buttonConfIEmp.Size = new Size(220, 36);
            buttonConfIEmp.TabIndex = 1;
            buttonConfIEmp.Cursor = Cursors.Hand;
            buttonConfIEmp.FlatStyle = FlatStyle.Flat;
            buttonConfIEmp.BackColor = Color.FromArgb(245, 166, 35);
            buttonConfIEmp.FlatAppearance.BorderColor = Color.FromArgb(214, 138, 10);
            buttonConfIEmp.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 186, 73);
            buttonConfIEmp.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 138, 10);
            buttonConfIEmp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonConfIEmp.ForeColor = Color.FromArgb(23, 37, 44);
            buttonConfIEmp.Text = "Confirmar ingreso";
            buttonConfIEmp.UseVisualStyleBackColor = false;
            buttonConfIEmp.Click += buttonConfIEmp_Click;
            // 
            // pnl7
            // 
            pnl7.Location = new Point(0, 540);
            pnl7.Name = "pnl7";
            pnl7.Size = new Size(800, 1);
            pnl7.TabIndex = 109;
            pnl7.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnlPie
            // 
            pnlPie.Location = new Point(0, 540);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(800, 60);
            pnlPie.TabIndex = 110;
            pnlPie.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // lblSeccion
            // 
            lblSeccion.Location = new Point(24, 16);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.TabIndex = 111;
            lblSeccion.AutoSize = true;
            lblSeccion.BackColor = Color.FromArgb(14, 44, 58);
            lblSeccion.Font = new Font("Bahnschrift", 9F, FontStyle.Bold);
            lblSeccion.ForeColor = Color.FromArgb(245, 166, 35);
            lblSeccion.Text = "SALIDA DE MERCADERÍA";
            // 
            // lblTituloPantalla
            // 
            lblTituloPantalla.Location = new Point(21, 36);
            lblTituloPantalla.Name = "lblTituloPantalla";
            lblTituloPantalla.TabIndex = 112;
            lblTituloPantalla.AutoSize = true;
            lblTituloPantalla.BackColor = Color.FromArgb(14, 44, 58);
            lblTituloPantalla.Font = new Font("Bahnschrift", 19F, FontStyle.Bold);
            lblTituloPantalla.ForeColor = Color.FromArgb(255, 255, 255);
            lblTituloPantalla.Text = "Empaquetar pedido";
            // 
            // pnl9
            // 
            pnl9.Location = new Point(600, 50);
            pnl9.Name = "pnl9";
            pnl9.Size = new Size(38, 6);
            pnl9.TabIndex = 113;
            pnl9.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl10
            // 
            pnl10.Location = new Point(646, 50);
            pnl10.Name = "pnl10";
            pnl10.Size = new Size(38, 6);
            pnl10.TabIndex = 114;
            pnl10.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl11
            // 
            pnl11.Location = new Point(692, 50);
            pnl11.Name = "pnl11";
            pnl11.Size = new Size(38, 6);
            pnl11.TabIndex = 115;
            pnl11.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl12
            // 
            pnl12.Location = new Point(738, 50);
            pnl12.Name = "pnl12";
            pnl12.Size = new Size(38, 6);
            pnl12.TabIndex = 116;
            pnl12.BackColor = Color.FromArgb(38, 72, 88);
            // 
            // lblPaso
            // 
            lblPaso.Location = new Point(597, 26);
            lblPaso.Name = "lblPaso";
            lblPaso.TabIndex = 117;
            lblPaso.AutoSize = true;
            lblPaso.BackColor = Color.FromArgb(14, 44, 58);
            lblPaso.Font = new Font("Segoe UI", 9F);
            lblPaso.ForeColor = Color.FromArgb(176, 197, 206);
            lblPaso.Text = "Paso 3 de 4";
            // 
            // pnl13
            // 
            pnl13.Location = new Point(0, 84);
            pnl13.Name = "pnl13";
            pnl13.Size = new Size(800, 4);
            pnl13.TabIndex = 118;
            pnl13.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnlCabecera
            // 
            pnlCabecera.Location = new Point(0, 0);
            pnlCabecera.Name = "pnlCabecera";
            pnlCabecera.Size = new Size(800, 84);
            pnlCabecera.TabIndex = 119;
            pnlCabecera.BackColor = Color.FromArgb(14, 44, 58);
            // 
            // Producto
            // 
            Producto.Text = "Producto";
            Producto.Width = 300;
            // 
            // Cantidad
            // 
            Cantidad.Text = "Cantidad";
            Cantidad.Width = 140;
            Cantidad.TextAlign = HorizontalAlignment.Right;
            // 
            // Tipo_de_Pedido
            // 
            Tipo_de_Pedido.Text = "Tipo de pedido";
            Tipo_de_Pedido.Width = 245;
            // 
            // EmpaquetarPedidoForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            ClientSize = new Size(800, 600);
            Controls.Add(lblOrdenActual);
            Controls.Add(OrdenPrepNro);
            Controls.Add(pnl1);
            Controls.Add(pnl2);
            Controls.Add(pnl3);
            Controls.Add(Prodaprep);
            Controls.Add(listViewProdPrep);
            Controls.Add(pnl4);
            Controls.Add(pnl5);
            Controls.Add(pnl6);
            Controls.Add(buttonConfIEmp);
            Controls.Add(pnl7);
            Controls.Add(pnlPie);
            Controls.Add(lblSeccion);
            Controls.Add(lblTituloPantalla);
            Controls.Add(pnl9);
            Controls.Add(pnl10);
            Controls.Add(pnl11);
            Controls.Add(pnl12);
            Controls.Add(lblPaso);
            Controls.Add(pnl13);
            Controls.Add(pnlCabecera);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(23, 37, 44);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EmpaquetarPedidoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Empaquetar pedido y generar orden de entrega";
            FormClosing += EmpaquetarPedidoForm_FormClosing;
            Load += EmpaquetarPedidoForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOrdenActual;
        private Label OrdenPrepNro;
        private Panel pnl1;
        private Panel pnl2;
        private Panel pnl3;
        private Label Prodaprep;
        private ListView listViewProdPrep;
        private Panel pnl4;
        private Panel pnl5;
        private Panel pnl6;
        private Button buttonConfIEmp;
        private Panel pnl7;
        private Panel pnlPie;
        private Label lblSeccion;
        private Label lblTituloPantalla;
        private Panel pnl9;
        private Panel pnl10;
        private Panel pnl11;
        private Panel pnl12;
        private Label lblPaso;
        private Panel pnl13;
        private Panel pnlCabecera;
        private ColumnHeader Producto;
        private ColumnHeader Cantidad;
        private ColumnHeader Tipo_de_Pedido;
        private ImageList imgFilas;
    }
}
