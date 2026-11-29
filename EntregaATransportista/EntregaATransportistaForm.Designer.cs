namespace GrupoE.EntregaATransportista
{
    partial class EntregaATransportistaForm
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
            lblDni = new Label();
            txtDni = new TextBox();
            btnBuscar = new Button();
            pnl1 = new Panel();
            lblTransportista = new Label();
            txtTransportista = new TextBox();
            pnl2 = new Panel();
            pnl3 = new Panel();
            lblDetalle = new Label();
            lstDetalle = new ListView();
            pnl4 = new Panel();
            pnl5 = new Panel();
            pnl6 = new Panel();
            btnGenerarRemito = new Button();
            chkRemitoFirmado = new CheckBox();
            lblAyudaFirma = new Label();
            pnl7 = new Panel();
            pnl8 = new Panel();
            btnCancelar = new Button();
            btnConfirmarDespacho = new Button();
            pnl9 = new Panel();
            pnlPie = new Panel();
            lblSeccion = new Label();
            lblTituloPantalla = new Label();
            pnl11 = new Panel();
            pnl12 = new Panel();
            pnl13 = new Panel();
            pnl14 = new Panel();
            lblPaso = new Label();
            pnl15 = new Panel();
            pnlCabecera = new Panel();
            colOrden = new ColumnHeader();
            colPaquetes = new ColumnHeader();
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
            // lblDni
            // 
            lblDni.Location = new Point(41, 114);
            lblDni.Name = "lblDni";
            lblDni.TabIndex = 100;
            lblDni.AutoSize = true;
            lblDni.BackColor = Color.FromArgb(255, 255, 255);
            lblDni.Font = new Font("Segoe UI", 9F);
            lblDni.ForeColor = Color.FromArgb(88, 102, 108);
            lblDni.Text = "DNI";
            // 
            // txtDni
            // 
            txtDni.Location = new Point(44, 136);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(170, 25);
            txtDni.TabIndex = 0;
            txtDni.BorderStyle = BorderStyle.FixedSingle;
            txtDni.BackColor = Color.FromArgb(250, 248, 243);
            txtDni.ForeColor = Color.FromArgb(23, 37, 44);
            txtDni.MaxLength = 8;
            txtDni.TextChanged += txtDni_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(226, 132);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 32);
            btnBuscar.TabIndex = 1;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.BackColor = Color.FromArgb(14, 44, 58);
            btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(14, 44, 58);
            btnBuscar.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 72, 88);
            btnBuscar.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 37, 44);
            btnBuscar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // pnl1
            // 
            pnl1.Location = new Point(353, 116);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(1, 46);
            pnl1.TabIndex = 101;
            pnl1.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblTransportista
            // 
            lblTransportista.Location = new Point(369, 114);
            lblTransportista.Name = "lblTransportista";
            lblTransportista.TabIndex = 102;
            lblTransportista.AutoSize = true;
            lblTransportista.BackColor = Color.FromArgb(255, 255, 255);
            lblTransportista.Font = new Font("Segoe UI", 9F);
            lblTransportista.ForeColor = Color.FromArgb(88, 102, 108);
            lblTransportista.Text = "Transportista";
            // 
            // txtTransportista
            // 
            txtTransportista.Location = new Point(372, 136);
            txtTransportista.Name = "txtTransportista";
            txtTransportista.Size = new Size(384, 25);
            txtTransportista.TabIndex = 2;
            txtTransportista.BorderStyle = BorderStyle.FixedSingle;
            txtTransportista.BackColor = Color.FromArgb(250, 248, 243);
            txtTransportista.ForeColor = Color.FromArgb(23, 37, 44);
            txtTransportista.MaxLength = 50;
            txtTransportista.ReadOnly = true;
            txtTransportista.TabStop = false;
            // 
            // pnl2
            // 
            pnl2.Location = new Point(24, 104);
            pnl2.Name = "pnl2";
            pnl2.Size = new Size(752, 72);
            pnl2.TabIndex = 103;
            pnl2.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl3
            // 
            pnl3.Location = new Point(23, 103);
            pnl3.Name = "pnl3";
            pnl3.Size = new Size(754, 74);
            pnl3.TabIndex = 104;
            pnl3.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblDetalle
            // 
            lblDetalle.Location = new Point(41, 200);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.TabIndex = 105;
            lblDetalle.AutoSize = true;
            lblDetalle.BackColor = Color.FromArgb(255, 255, 255);
            lblDetalle.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            lblDetalle.ForeColor = Color.FromArgb(23, 37, 44);
            lblDetalle.Text = "Detalle de la entrega";
            // 
            // lstDetalle
            // 
            lstDetalle.Location = new Point(44, 230);
            lstDetalle.Name = "lstDetalle";
            lstDetalle.Size = new Size(712, 222);
            lstDetalle.TabIndex = 3;
            lstDetalle.Columns.AddRange(new ColumnHeader[] { colOrden, colPaquetes });
            lstDetalle.BackColor = Color.White;
            lstDetalle.BorderStyle = BorderStyle.None;
            lstDetalle.ForeColor = Color.FromArgb(23, 37, 44);
            lstDetalle.FullRowSelect = true;
            lstDetalle.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lstDetalle.SmallImageList = imgFilas;
            lstDetalle.MultiSelect = false;
            lstDetalle.UseCompatibleStateImageBehavior = false;
            lstDetalle.View = View.Details;
            // 
            // pnl4
            // 
            pnl4.Location = new Point(43, 229);
            pnl4.Name = "pnl4";
            pnl4.Size = new Size(714, 224);
            pnl4.TabIndex = 106;
            pnl4.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnl5
            // 
            pnl5.Location = new Point(24, 190);
            pnl5.Name = "pnl5";
            pnl5.Size = new Size(752, 278);
            pnl5.TabIndex = 107;
            pnl5.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl6
            // 
            pnl6.Location = new Point(23, 189);
            pnl6.Name = "pnl6";
            pnl6.Size = new Size(754, 280);
            pnl6.TabIndex = 108;
            pnl6.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // btnGenerarRemito
            // 
            btnGenerarRemito.Location = new Point(44, 496);
            btnGenerarRemito.Name = "btnGenerarRemito";
            btnGenerarRemito.Size = new Size(180, 36);
            btnGenerarRemito.TabIndex = 4;
            btnGenerarRemito.Cursor = Cursors.Hand;
            btnGenerarRemito.FlatStyle = FlatStyle.Flat;
            btnGenerarRemito.BackColor = Color.White;
            btnGenerarRemito.FlatAppearance.BorderColor = Color.FromArgb(14, 44, 58);
            btnGenerarRemito.FlatAppearance.BorderSize = 2;
            btnGenerarRemito.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            btnGenerarRemito.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 166, 35);
            btnGenerarRemito.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenerarRemito.ForeColor = Color.FromArgb(23, 37, 44);
            btnGenerarRemito.Enabled = false;
            btnGenerarRemito.Text = "Generar remito";
            btnGenerarRemito.UseVisualStyleBackColor = false;
            btnGenerarRemito.Click += btnGenerarRemito_Click;
            // 
            // chkRemitoFirmado
            // 
            chkRemitoFirmado.Location = new Point(252, 503);
            chkRemitoFirmado.Name = "chkRemitoFirmado";
            chkRemitoFirmado.TabIndex = 5;
            chkRemitoFirmado.AutoSize = true;
            chkRemitoFirmado.BackColor = Color.White;
            chkRemitoFirmado.Cursor = Cursors.Hand;
            chkRemitoFirmado.Enabled = false;
            chkRemitoFirmado.Text = "Remito firmado";
            chkRemitoFirmado.UseVisualStyleBackColor = false;
            chkRemitoFirmado.CheckedChanged += chkRemitoFirmado_CheckedChanged;
            // 
            // lblAyudaFirma
            // 
            lblAyudaFirma.Location = new Point(412, 505);
            lblAyudaFirma.Name = "lblAyudaFirma";
            lblAyudaFirma.TabIndex = 109;
            lblAyudaFirma.AutoSize = true;
            lblAyudaFirma.BackColor = Color.FromArgb(255, 255, 255);
            lblAyudaFirma.Font = new Font("Segoe UI", 9F);
            lblAyudaFirma.ForeColor = Color.FromArgb(88, 102, 108);
            lblAyudaFirma.Text = "El despacho requiere la copia firmada.";
            // 
            // pnl7
            // 
            pnl7.Location = new Point(24, 482);
            pnl7.Name = "pnl7";
            pnl7.Size = new Size(752, 64);
            pnl7.TabIndex = 110;
            pnl7.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl8
            // 
            pnl8.Location = new Point(23, 481);
            pnl8.Name = "pnl8";
            pnl8.Size = new Size(754, 66);
            pnl8.TabIndex = 111;
            pnl8.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(416, 572);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(128, 36);
            btnCancelar.TabIndex = 6;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.BackColor = Color.White;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 199, 186);
            btnCancelar.ForeColor = Color.FromArgb(23, 37, 44);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnConfirmarDespacho
            // 
            btnConfirmarDespacho.Location = new Point(556, 572);
            btnConfirmarDespacho.Name = "btnConfirmarDespacho";
            btnConfirmarDespacho.Size = new Size(220, 36);
            btnConfirmarDespacho.TabIndex = 7;
            btnConfirmarDespacho.Cursor = Cursors.Hand;
            btnConfirmarDespacho.FlatStyle = FlatStyle.Flat;
            btnConfirmarDespacho.BackColor = Color.White;
            btnConfirmarDespacho.FlatAppearance.BorderColor = Color.FromArgb(245, 166, 35);
            btnConfirmarDespacho.FlatAppearance.BorderSize = 2;
            btnConfirmarDespacho.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            btnConfirmarDespacho.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 166, 35);
            btnConfirmarDespacho.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmarDespacho.ForeColor = Color.FromArgb(23, 37, 44);
            btnConfirmarDespacho.Enabled = false;
            btnConfirmarDespacho.Text = "Confirmar despacho";
            btnConfirmarDespacho.UseVisualStyleBackColor = false;
            btnConfirmarDespacho.Click += btnConfirmarDespacho_Click;
            // 
            // pnl9
            // 
            pnl9.Location = new Point(0, 560);
            pnl9.Name = "pnl9";
            pnl9.Size = new Size(800, 1);
            pnl9.TabIndex = 112;
            pnl9.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnlPie
            // 
            pnlPie.Location = new Point(0, 560);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(800, 60);
            pnlPie.TabIndex = 113;
            pnlPie.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // lblSeccion
            // 
            lblSeccion.Location = new Point(24, 16);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.TabIndex = 114;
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
            lblTituloPantalla.TabIndex = 115;
            lblTituloPantalla.AutoSize = true;
            lblTituloPantalla.BackColor = Color.FromArgb(14, 44, 58);
            lblTituloPantalla.Font = new Font("Bahnschrift", 19F, FontStyle.Bold);
            lblTituloPantalla.ForeColor = Color.FromArgb(255, 255, 255);
            lblTituloPantalla.Text = "Entrega a transportista";
            // 
            // pnl11
            // 
            pnl11.Location = new Point(600, 50);
            pnl11.Name = "pnl11";
            pnl11.Size = new Size(38, 6);
            pnl11.TabIndex = 116;
            pnl11.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl12
            // 
            pnl12.Location = new Point(646, 50);
            pnl12.Name = "pnl12";
            pnl12.Size = new Size(38, 6);
            pnl12.TabIndex = 117;
            pnl12.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl13
            // 
            pnl13.Location = new Point(692, 50);
            pnl13.Name = "pnl13";
            pnl13.Size = new Size(38, 6);
            pnl13.TabIndex = 118;
            pnl13.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl14
            // 
            pnl14.Location = new Point(738, 50);
            pnl14.Name = "pnl14";
            pnl14.Size = new Size(38, 6);
            pnl14.TabIndex = 119;
            pnl14.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // lblPaso
            // 
            lblPaso.Location = new Point(597, 26);
            lblPaso.Name = "lblPaso";
            lblPaso.TabIndex = 120;
            lblPaso.AutoSize = true;
            lblPaso.BackColor = Color.FromArgb(14, 44, 58);
            lblPaso.Font = new Font("Segoe UI", 9F);
            lblPaso.ForeColor = Color.FromArgb(176, 197, 206);
            lblPaso.Text = "Paso 4 de 4";
            // 
            // pnl15
            // 
            pnl15.Location = new Point(0, 84);
            pnl15.Name = "pnl15";
            pnl15.Size = new Size(800, 4);
            pnl15.TabIndex = 121;
            pnl15.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnlCabecera
            // 
            pnlCabecera.Location = new Point(0, 0);
            pnlCabecera.Name = "pnlCabecera";
            pnlCabecera.Size = new Size(800, 84);
            pnlCabecera.TabIndex = 122;
            pnlCabecera.BackColor = Color.FromArgb(14, 44, 58);
            // 
            // colOrden
            // 
            colOrden.Text = "Orden";
            colOrden.Width = 480;
            // 
            // colPaquetes
            // 
            colPaquetes.Text = "Paquetes";
            colPaquetes.Width = 205;
            colPaquetes.TextAlign = HorizontalAlignment.Right;
            // 
            // EntregaATransportistaForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            ClientSize = new Size(800, 620);
            Controls.Add(lblDni);
            Controls.Add(txtDni);
            Controls.Add(btnBuscar);
            Controls.Add(pnl1);
            Controls.Add(lblTransportista);
            Controls.Add(txtTransportista);
            Controls.Add(pnl2);
            Controls.Add(pnl3);
            Controls.Add(lblDetalle);
            Controls.Add(lstDetalle);
            Controls.Add(pnl4);
            Controls.Add(pnl5);
            Controls.Add(pnl6);
            Controls.Add(btnGenerarRemito);
            Controls.Add(chkRemitoFirmado);
            Controls.Add(lblAyudaFirma);
            Controls.Add(pnl7);
            Controls.Add(pnl8);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmarDespacho);
            Controls.Add(pnl9);
            Controls.Add(pnlPie);
            Controls.Add(lblSeccion);
            Controls.Add(lblTituloPantalla);
            Controls.Add(pnl11);
            Controls.Add(pnl12);
            Controls.Add(pnl13);
            Controls.Add(pnl14);
            Controls.Add(lblPaso);
            Controls.Add(pnl15);
            Controls.Add(pnlCabecera);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(23, 37, 44);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "EntregaATransportistaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Entrega a transportista";
            FormClosing += EntregaATransportistaForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDni;
        private TextBox txtDni;
        private Button btnBuscar;
        private Panel pnl1;
        private Label lblTransportista;
        private TextBox txtTransportista;
        private Panel pnl2;
        private Panel pnl3;
        private Label lblDetalle;
        private ListView lstDetalle;
        private Panel pnl4;
        private Panel pnl5;
        private Panel pnl6;
        private Button btnGenerarRemito;
        private CheckBox chkRemitoFirmado;
        private Label lblAyudaFirma;
        private Panel pnl7;
        private Panel pnl8;
        private Button btnCancelar;
        private Button btnConfirmarDespacho;
        private Panel pnl9;
        private Panel pnlPie;
        private Label lblSeccion;
        private Label lblTituloPantalla;
        private Panel pnl11;
        private Panel pnl12;
        private Panel pnl13;
        private Panel pnl14;
        private Label lblPaso;
        private Panel pnl15;
        private Panel pnlCabecera;
        private ColumnHeader colOrden;
        private ColumnHeader colPaquetes;
        private ImageList imgFilas;
    }
}
