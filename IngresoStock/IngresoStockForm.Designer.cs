namespace GrupoE.IngresoStock
{
    partial class IngresoStockForm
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
            label1 = new Label();
            txtNroOrden = new TextBox();
            btnBuscar = new Button();
            label2 = new Label();
            txtClienteOrigen = new TextBox();
            pnl1 = new Panel();
            pnl2 = new Panel();
            pnl3 = new Panel();
            lblItems = new Label();
            listViewSkus = new ListView();
            pnl4 = new Panel();
            pnl5 = new Panel();
            pnl6 = new Panel();
            lblUbicacionRack = new Label();
            label4 = new Label();
            cmbSkuSeleccionado = new ComboBox();
            pnl7 = new Panel();
            label8 = new Label();
            txtCantidadUbicar = new TextBox();
            label5 = new Label();
            cmbPasilloX = new ComboBox();
            pnl8 = new Panel();
            label6 = new Label();
            cmbFilaY = new ComboBox();
            pnl9 = new Panel();
            label7 = new Label();
            cmbNivelZ = new ComboBox();
            pnl10 = new Panel();
            btnAgregarUbicacion = new Button();
            pnl11 = new Panel();
            pnl12 = new Panel();
            lblUbicaciones = new Label();
            listView1 = new ListView();
            pnl13 = new Panel();
            button1 = new Button();
            pnl14 = new Panel();
            pnl15 = new Panel();
            btnCancelar = new Button();
            btnConfirmar = new Button();
            pnl16 = new Panel();
            pnlPie = new Panel();
            lblSeccion = new Label();
            lblTituloPantalla = new Label();
            pnl18 = new Panel();
            pnl19 = new Panel();
            lblPaso = new Label();
            pnl20 = new Panel();
            pnlCabecera = new Panel();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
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
            // label1
            // 
            label1.Location = new Point(41, 112);
            label1.Name = "label1";
            label1.TabIndex = 100;
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 255, 255);
            label1.Font = new Font("Segoe UI", 9F);
            label1.ForeColor = Color.FromArgb(88, 102, 108);
            label1.Text = "N° Orden Recepción:";
            // 
            // txtNroOrden
            // 
            txtNroOrden.Location = new Point(44, 134);
            txtNroOrden.Name = "txtNroOrden";
            txtNroOrden.Size = new Size(180, 25);
            txtNroOrden.TabIndex = 0;
            txtNroOrden.BorderStyle = BorderStyle.FixedSingle;
            txtNroOrden.BackColor = Color.FromArgb(250, 248, 243);
            txtNroOrden.ForeColor = Color.FromArgb(23, 37, 44);
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(236, 130);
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
            // label2
            // 
            label2.Location = new Point(379, 112);
            label2.Name = "label2";
            label2.TabIndex = 101;
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(255, 255, 255);
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.FromArgb(88, 102, 108);
            label2.Text = "Cliente / Origen:";
            // 
            // txtClienteOrigen
            // 
            txtClienteOrigen.Location = new Point(382, 134);
            txtClienteOrigen.Name = "txtClienteOrigen";
            txtClienteOrigen.Size = new Size(694, 25);
            txtClienteOrigen.TabIndex = 2;
            txtClienteOrigen.BorderStyle = BorderStyle.FixedSingle;
            txtClienteOrigen.BackColor = Color.FromArgb(250, 248, 243);
            txtClienteOrigen.ForeColor = Color.FromArgb(23, 37, 44);
            txtClienteOrigen.ReadOnly = true;
            txtClienteOrigen.TabStop = false;
            // 
            // pnl1
            // 
            pnl1.Location = new Point(363, 114);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(1, 46);
            pnl1.TabIndex = 102;
            pnl1.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnl2
            // 
            pnl2.Location = new Point(24, 104);
            pnl2.Name = "pnl2";
            pnl2.Size = new Size(1072, 68);
            pnl2.TabIndex = 103;
            pnl2.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl3
            // 
            pnl3.Location = new Point(23, 103);
            pnl3.Name = "pnl3";
            pnl3.Size = new Size(1074, 70);
            pnl3.TabIndex = 104;
            pnl3.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblItems
            // 
            lblItems.Location = new Point(41, 194);
            lblItems.Name = "lblItems";
            lblItems.TabIndex = 105;
            lblItems.AutoSize = true;
            lblItems.BackColor = Color.FromArgb(255, 255, 255);
            lblItems.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            lblItems.ForeColor = Color.FromArgb(23, 37, 44);
            lblItems.Text = "Ítems y SKUs a ubicar";
            // 
            // listViewSkus
            // 
            listViewSkus.Location = new Point(44, 222);
            listViewSkus.Name = "listViewSkus";
            listViewSkus.Size = new Size(640, 164);
            listViewSkus.TabIndex = 3;
            listViewSkus.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            listViewSkus.BackColor = Color.White;
            listViewSkus.BorderStyle = BorderStyle.None;
            listViewSkus.ForeColor = Color.FromArgb(23, 37, 44);
            listViewSkus.FullRowSelect = true;
            listViewSkus.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewSkus.SmallImageList = imgFilas;
            listViewSkus.UseCompatibleStateImageBehavior = false;
            listViewSkus.View = View.Details;
            // 
            // pnl4
            // 
            pnl4.Location = new Point(43, 221);
            pnl4.Name = "pnl4";
            pnl4.Size = new Size(642, 166);
            pnl4.TabIndex = 106;
            pnl4.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnl5
            // 
            pnl5.Location = new Point(24, 184);
            pnl5.Name = "pnl5";
            pnl5.Size = new Size(680, 218);
            pnl5.TabIndex = 107;
            pnl5.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl6
            // 
            pnl6.Location = new Point(23, 183);
            pnl6.Name = "pnl6";
            pnl6.Size = new Size(682, 220);
            pnl6.TabIndex = 108;
            pnl6.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblUbicacionRack
            // 
            lblUbicacionRack.Location = new Point(41, 422);
            lblUbicacionRack.Name = "lblUbicacionRack";
            lblUbicacionRack.TabIndex = 109;
            lblUbicacionRack.AutoSize = true;
            lblUbicacionRack.BackColor = Color.FromArgb(255, 255, 255);
            lblUbicacionRack.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            lblUbicacionRack.ForeColor = Color.FromArgb(23, 37, 44);
            lblUbicacionRack.Text = "Ubicación física en racks";
            // 
            // label4
            // 
            label4.Location = new Point(41, 448);
            label4.Name = "label4";
            label4.TabIndex = 110;
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(255, 255, 255);
            label4.Font = new Font("Segoe UI", 9F);
            label4.ForeColor = Color.FromArgb(88, 102, 108);
            label4.Text = "SKU seleccionado:";
            // 
            // cmbSkuSeleccionado
            // 
            cmbSkuSeleccionado.Location = new Point(44, 468);
            cmbSkuSeleccionado.Name = "cmbSkuSeleccionado";
            cmbSkuSeleccionado.Size = new Size(516, 25);
            cmbSkuSeleccionado.TabIndex = 4;
            cmbSkuSeleccionado.FlatStyle = FlatStyle.Flat;
            cmbSkuSeleccionado.BackColor = Color.FromArgb(250, 248, 243);
            cmbSkuSeleccionado.ForeColor = Color.FromArgb(23, 37, 44);
            cmbSkuSeleccionado.FormattingEnabled = true;
            // 
            // pnl7
            // 
            pnl7.Location = new Point(43, 467);
            pnl7.Name = "pnl7";
            pnl7.Size = new Size(518, 27);
            pnl7.TabIndex = 111;
            pnl7.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // label8
            // 
            label8.Location = new Point(569, 448);
            label8.Name = "label8";
            label8.TabIndex = 112;
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(255, 255, 255);
            label8.Font = new Font("Segoe UI", 9F);
            label8.ForeColor = Color.FromArgb(88, 102, 108);
            label8.Text = "Cantidad:";
            // 
            // txtCantidadUbicar
            // 
            txtCantidadUbicar.Location = new Point(572, 468);
            txtCantidadUbicar.Name = "txtCantidadUbicar";
            txtCantidadUbicar.Size = new Size(112, 25);
            txtCantidadUbicar.TabIndex = 5;
            txtCantidadUbicar.BorderStyle = BorderStyle.FixedSingle;
            txtCantidadUbicar.BackColor = Color.FromArgb(250, 248, 243);
            txtCantidadUbicar.ForeColor = Color.FromArgb(23, 37, 44);
            // 
            // label5
            // 
            label5.Location = new Point(41, 504);
            label5.Name = "label5";
            label5.TabIndex = 113;
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(255, 255, 255);
            label5.Font = new Font("Segoe UI", 9F);
            label5.ForeColor = Color.FromArgb(88, 102, 108);
            label5.Text = "Pasillo/Rack (X):";
            // 
            // cmbPasilloX
            // 
            cmbPasilloX.Location = new Point(44, 524);
            cmbPasilloX.Name = "cmbPasilloX";
            cmbPasilloX.Size = new Size(142, 25);
            cmbPasilloX.TabIndex = 6;
            cmbPasilloX.FlatStyle = FlatStyle.Flat;
            cmbPasilloX.BackColor = Color.FromArgb(250, 248, 243);
            cmbPasilloX.ForeColor = Color.FromArgb(23, 37, 44);
            cmbPasilloX.FormattingEnabled = true;
            // 
            // pnl8
            // 
            pnl8.Location = new Point(43, 523);
            pnl8.Name = "pnl8";
            pnl8.Size = new Size(144, 27);
            pnl8.TabIndex = 114;
            pnl8.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // label6
            // 
            label6.Location = new Point(195, 504);
            label6.Name = "label6";
            label6.TabIndex = 115;
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(255, 255, 255);
            label6.Font = new Font("Segoe UI", 9F);
            label6.ForeColor = Color.FromArgb(88, 102, 108);
            label6.Text = "Fila (Y):";
            // 
            // cmbFilaY
            // 
            cmbFilaY.Location = new Point(198, 524);
            cmbFilaY.Name = "cmbFilaY";
            cmbFilaY.Size = new Size(142, 25);
            cmbFilaY.TabIndex = 7;
            cmbFilaY.FlatStyle = FlatStyle.Flat;
            cmbFilaY.BackColor = Color.FromArgb(250, 248, 243);
            cmbFilaY.ForeColor = Color.FromArgb(23, 37, 44);
            cmbFilaY.FormattingEnabled = true;
            // 
            // pnl9
            // 
            pnl9.Location = new Point(197, 523);
            pnl9.Name = "pnl9";
            pnl9.Size = new Size(144, 27);
            pnl9.TabIndex = 116;
            pnl9.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // label7
            // 
            label7.Location = new Point(349, 504);
            label7.Name = "label7";
            label7.TabIndex = 117;
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(255, 255, 255);
            label7.Font = new Font("Segoe UI", 9F);
            label7.ForeColor = Color.FromArgb(88, 102, 108);
            label7.Text = "Nivel/Altura (Z):";
            // 
            // cmbNivelZ
            // 
            cmbNivelZ.Location = new Point(352, 524);
            cmbNivelZ.Name = "cmbNivelZ";
            cmbNivelZ.Size = new Size(142, 25);
            cmbNivelZ.TabIndex = 8;
            cmbNivelZ.FlatStyle = FlatStyle.Flat;
            cmbNivelZ.BackColor = Color.FromArgb(250, 248, 243);
            cmbNivelZ.ForeColor = Color.FromArgb(23, 37, 44);
            cmbNivelZ.FormattingEnabled = true;
            // 
            // pnl10
            // 
            pnl10.Location = new Point(351, 523);
            pnl10.Name = "pnl10";
            pnl10.Size = new Size(144, 27);
            pnl10.TabIndex = 118;
            pnl10.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // btnAgregarUbicacion
            // 
            btnAgregarUbicacion.Location = new Point(512, 520);
            btnAgregarUbicacion.Name = "btnAgregarUbicacion";
            btnAgregarUbicacion.Size = new Size(172, 32);
            btnAgregarUbicacion.TabIndex = 9;
            btnAgregarUbicacion.Cursor = Cursors.Hand;
            btnAgregarUbicacion.FlatStyle = FlatStyle.Flat;
            btnAgregarUbicacion.BackColor = Color.FromArgb(14, 44, 58);
            btnAgregarUbicacion.FlatAppearance.BorderColor = Color.FromArgb(14, 44, 58);
            btnAgregarUbicacion.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 72, 88);
            btnAgregarUbicacion.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 37, 44);
            btnAgregarUbicacion.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAgregarUbicacion.ForeColor = Color.White;
            btnAgregarUbicacion.Text = "Agregar ubicación";
            btnAgregarUbicacion.UseVisualStyleBackColor = false;
            btnAgregarUbicacion.Click += btnAgregarUbicacion_Click;
            // 
            // pnl11
            // 
            pnl11.Location = new Point(24, 412);
            pnl11.Name = "pnl11";
            pnl11.Size = new Size(680, 148);
            pnl11.TabIndex = 119;
            pnl11.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl12
            // 
            pnl12.Location = new Point(23, 411);
            pnl12.Name = "pnl12";
            pnl12.Size = new Size(682, 150);
            pnl12.TabIndex = 120;
            pnl12.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblUbicaciones
            // 
            lblUbicaciones.Location = new Point(733, 194);
            lblUbicaciones.Name = "lblUbicaciones";
            lblUbicaciones.TabIndex = 121;
            lblUbicaciones.AutoSize = true;
            lblUbicaciones.BackColor = Color.FromArgb(255, 255, 255);
            lblUbicaciones.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            lblUbicaciones.ForeColor = Color.FromArgb(23, 37, 44);
            lblUbicaciones.Text = "Ubicaciones asignadas";
            // 
            // listView1
            // 
            listView1.Location = new Point(736, 222);
            listView1.Name = "listView1";
            listView1.Size = new Size(340, 284);
            listView1.TabIndex = 10;
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader5, columnHeader6, columnHeader7 });
            listView1.BackColor = Color.White;
            listView1.BorderStyle = BorderStyle.None;
            listView1.ForeColor = Color.FromArgb(23, 37, 44);
            listView1.FullRowSelect = true;
            listView1.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView1.SmallImageList = imgFilas;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // pnl13
            // 
            pnl13.Location = new Point(735, 221);
            pnl13.Name = "pnl13";
            pnl13.Size = new Size(342, 286);
            pnl13.TabIndex = 122;
            pnl13.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // button1
            // 
            button1.Location = new Point(736, 516);
            button1.Name = "button1";
            button1.Size = new Size(340, 32);
            button1.TabIndex = 11;
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.BackColor = Color.White;
            button1.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 199, 186);
            button1.ForeColor = Color.FromArgb(23, 37, 44);
            button1.Text = "Quitar seleccionada";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pnl14
            // 
            pnl14.Location = new Point(716, 184);
            pnl14.Name = "pnl14";
            pnl14.Size = new Size(380, 376);
            pnl14.TabIndex = 123;
            pnl14.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl15
            // 
            pnl15.Location = new Point(715, 183);
            pnl15.Name = "pnl15";
            pnl15.Size = new Size(382, 378);
            pnl15.TabIndex = 124;
            pnl15.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(756, 582);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(128, 36);
            btnCancelar.TabIndex = 12;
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
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(896, 582);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(200, 36);
            btnConfirmar.TabIndex = 13;
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.BackColor = Color.FromArgb(245, 166, 35);
            btnConfirmar.FlatAppearance.BorderColor = Color.FromArgb(214, 138, 10);
            btnConfirmar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 186, 73);
            btnConfirmar.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 138, 10);
            btnConfirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.FromArgb(23, 37, 44);
            btnConfirmar.Text = "Confirmar ingreso";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // pnl16
            // 
            pnl16.Location = new Point(0, 570);
            pnl16.Name = "pnl16";
            pnl16.Size = new Size(1120, 1);
            pnl16.TabIndex = 125;
            pnl16.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnlPie
            // 
            pnlPie.Location = new Point(0, 570);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(1120, 60);
            pnlPie.TabIndex = 126;
            pnlPie.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // lblSeccion
            // 
            lblSeccion.Location = new Point(24, 16);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.TabIndex = 127;
            lblSeccion.AutoSize = true;
            lblSeccion.BackColor = Color.FromArgb(14, 44, 58);
            lblSeccion.Font = new Font("Bahnschrift", 9F, FontStyle.Bold);
            lblSeccion.ForeColor = Color.FromArgb(245, 166, 35);
            lblSeccion.Text = "ENTRADA DE MERCADERÍA";
            // 
            // lblTituloPantalla
            // 
            lblTituloPantalla.Location = new Point(21, 36);
            lblTituloPantalla.Name = "lblTituloPantalla";
            lblTituloPantalla.TabIndex = 128;
            lblTituloPantalla.AutoSize = true;
            lblTituloPantalla.BackColor = Color.FromArgb(14, 44, 58);
            lblTituloPantalla.Font = new Font("Bahnschrift", 19F, FontStyle.Bold);
            lblTituloPantalla.ForeColor = Color.FromArgb(255, 255, 255);
            lblTituloPantalla.Text = "Ingreso a stock";
            // 
            // pnl18
            // 
            pnl18.Location = new Point(1012, 50);
            pnl18.Name = "pnl18";
            pnl18.Size = new Size(38, 6);
            pnl18.TabIndex = 129;
            pnl18.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl19
            // 
            pnl19.Location = new Point(1058, 50);
            pnl19.Name = "pnl19";
            pnl19.Size = new Size(38, 6);
            pnl19.TabIndex = 130;
            pnl19.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // lblPaso
            // 
            lblPaso.Location = new Point(1009, 26);
            lblPaso.Name = "lblPaso";
            lblPaso.TabIndex = 131;
            lblPaso.AutoSize = true;
            lblPaso.BackColor = Color.FromArgb(14, 44, 58);
            lblPaso.Font = new Font("Segoe UI", 9F);
            lblPaso.ForeColor = Color.FromArgb(176, 197, 206);
            lblPaso.Text = "Paso 2 de 2";
            // 
            // pnl20
            // 
            pnl20.Location = new Point(0, 84);
            pnl20.Name = "pnl20";
            pnl20.Size = new Size(1120, 4);
            pnl20.TabIndex = 132;
            pnl20.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnlCabecera
            // 
            pnlCabecera.Location = new Point(0, 0);
            pnlCabecera.Name = "pnlCabecera";
            pnlCabecera.Size = new Size(1120, 84);
            pnlCabecera.TabIndex = 133;
            pnlCabecera.BackColor = Color.FromArgb(14, 44, 58);
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "SKU";
            columnHeader1.Width = 95;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Descripción";
            columnHeader2.Width = 290;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Cant. recepcionada";
            columnHeader3.Width = 135;
            columnHeader3.TextAlign = HorizontalAlignment.Right;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Cant. a ubicar";
            columnHeader4.Width = 95;
            columnHeader4.TextAlign = HorizontalAlignment.Right;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SKU";
            columnHeader5.Width = 120;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Cantidad";
            columnHeader6.Width = 85;
            columnHeader6.TextAlign = HorizontalAlignment.Right;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Posición";
            columnHeader7.Width = 112;
            // 
            // IngresoStockForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            ClientSize = new Size(1120, 630);
            Controls.Add(label1);
            Controls.Add(txtNroOrden);
            Controls.Add(btnBuscar);
            Controls.Add(label2);
            Controls.Add(txtClienteOrigen);
            Controls.Add(pnl1);
            Controls.Add(pnl2);
            Controls.Add(pnl3);
            Controls.Add(lblItems);
            Controls.Add(listViewSkus);
            Controls.Add(pnl4);
            Controls.Add(pnl5);
            Controls.Add(pnl6);
            Controls.Add(lblUbicacionRack);
            Controls.Add(label4);
            Controls.Add(cmbSkuSeleccionado);
            Controls.Add(pnl7);
            Controls.Add(label8);
            Controls.Add(txtCantidadUbicar);
            Controls.Add(label5);
            Controls.Add(cmbPasilloX);
            Controls.Add(pnl8);
            Controls.Add(label6);
            Controls.Add(cmbFilaY);
            Controls.Add(pnl9);
            Controls.Add(label7);
            Controls.Add(cmbNivelZ);
            Controls.Add(pnl10);
            Controls.Add(btnAgregarUbicacion);
            Controls.Add(pnl11);
            Controls.Add(pnl12);
            Controls.Add(lblUbicaciones);
            Controls.Add(listView1);
            Controls.Add(pnl13);
            Controls.Add(button1);
            Controls.Add(pnl14);
            Controls.Add(pnl15);
            Controls.Add(btnCancelar);
            Controls.Add(btnConfirmar);
            Controls.Add(pnl16);
            Controls.Add(pnlPie);
            Controls.Add(lblSeccion);
            Controls.Add(lblTituloPantalla);
            Controls.Add(pnl18);
            Controls.Add(pnl19);
            Controls.Add(lblPaso);
            Controls.Add(pnl20);
            Controls.Add(pnlCabecera);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(23, 37, 44);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "IngresoStockForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pampazon S.A. - Ingreso a Stock";
            Load += IngresoStockForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNroOrden;
        private Button btnBuscar;
        private Label label2;
        private TextBox txtClienteOrigen;
        private Panel pnl1;
        private Panel pnl2;
        private Panel pnl3;
        private Label lblItems;
        private ListView listViewSkus;
        private Panel pnl4;
        private Panel pnl5;
        private Panel pnl6;
        private Label lblUbicacionRack;
        private Label label4;
        private ComboBox cmbSkuSeleccionado;
        private Panel pnl7;
        private Label label8;
        private TextBox txtCantidadUbicar;
        private Label label5;
        private ComboBox cmbPasilloX;
        private Panel pnl8;
        private Label label6;
        private ComboBox cmbFilaY;
        private Panel pnl9;
        private Label label7;
        private ComboBox cmbNivelZ;
        private Panel pnl10;
        private Button btnAgregarUbicacion;
        private Panel pnl11;
        private Panel pnl12;
        private Label lblUbicaciones;
        private ListView listView1;
        private Panel pnl13;
        private Button button1;
        private Panel pnl14;
        private Panel pnl15;
        private Button btnCancelar;
        private Button btnConfirmar;
        private Panel pnl16;
        private Panel pnlPie;
        private Label lblSeccion;
        private Label lblTituloPantalla;
        private Panel pnl18;
        private Panel pnl19;
        private Label lblPaso;
        private Panel pnl20;
        private Panel pnlCabecera;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ImageList imgFilas;
    }
}
