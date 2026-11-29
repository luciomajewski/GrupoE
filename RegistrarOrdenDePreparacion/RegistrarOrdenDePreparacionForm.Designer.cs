namespace GrupoE.RegistrarOrdenDePreparacion
{
    partial class RegistrarOrdenDePreparacionForm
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
            labusuario = new Label();
            combocliente = new ComboBox();
            pnl1 = new Panel();
            labdepo = new Label();
            combodepo = new ComboBox();
            pnl2 = new Panel();
            labmodalidad = new Label();
            radiocerrado = new RadioButton();
            radiofullfilment = new RadioButton();
            labprodretirar = new Label();
            comboprodretirar = new ComboBox();
            pnl3 = new Panel();
            labcantretirar = new Label();
            textcantretirar = new TextBox();
            btnagregar = new Button();
            listordenact = new ListView();
            btneliminar = new Button();
            pnl4 = new Panel();
            pnl5 = new Panel();
            pnl6 = new Panel();
            lblRetiro = new Label();
            labfecha = new Label();
            datefecha = new DateTimePicker();
            labdatostrans = new Label();
            labnomtrans = new Label();
            textnomtrans = new TextBox();
            labDNI = new Label();
            textDNI = new TextBox();
            labempresa = new Label();
            textempresatrans = new TextBox();
            labdatosetiq = new Label();
            labnombre = new Label();
            textnombre = new TextBox();
            labdireccion = new Label();
            textdireccion = new TextBox();
            lblAyudaEtiquetado = new Label();
            label8 = new Label();
            pnl7 = new Panel();
            pnl8 = new Panel();
            btncancelar = new Button();
            btnconfirmar = new Button();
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
            SKU = new ColumnHeader();
            Producto = new ColumnHeader();
            Cantidad = new ColumnHeader();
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
            // labusuario
            // 
            labusuario.Location = new Point(41, 114);
            labusuario.Name = "labusuario";
            labusuario.TabIndex = 100;
            labusuario.AutoSize = true;
            labusuario.BackColor = Color.FromArgb(255, 255, 255);
            labusuario.Font = new Font("Segoe UI", 9F);
            labusuario.ForeColor = Color.FromArgb(88, 102, 108);
            labusuario.Text = "Cliente:";
            // 
            // combocliente
            // 
            combocliente.Location = new Point(44, 134);
            combocliente.Name = "combocliente";
            combocliente.Size = new Size(260, 25);
            combocliente.TabIndex = 0;
            combocliente.FlatStyle = FlatStyle.Flat;
            combocliente.BackColor = Color.FromArgb(250, 248, 243);
            combocliente.ForeColor = Color.FromArgb(23, 37, 44);
            combocliente.FormattingEnabled = true;
            combocliente.DropDownStyle = ComboBoxStyle.DropDownList;
            combocliente.SelectedIndexChanged += combocliente_SelectedIndexChanged;
            // 
            // pnl1
            // 
            pnl1.Location = new Point(43, 133);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(262, 27);
            pnl1.TabIndex = 101;
            pnl1.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // labdepo
            // 
            labdepo.Location = new Point(313, 114);
            labdepo.Name = "labdepo";
            labdepo.TabIndex = 102;
            labdepo.AutoSize = true;
            labdepo.BackColor = Color.FromArgb(255, 255, 255);
            labdepo.Font = new Font("Segoe UI", 9F);
            labdepo.ForeColor = Color.FromArgb(88, 102, 108);
            labdepo.Text = "Depósito";
            // 
            // combodepo
            // 
            combodepo.Location = new Point(316, 134);
            combodepo.Name = "combodepo";
            combodepo.Size = new Size(260, 25);
            combodepo.TabIndex = 1;
            combodepo.FlatStyle = FlatStyle.Flat;
            combodepo.BackColor = Color.FromArgb(250, 248, 243);
            combodepo.ForeColor = Color.FromArgb(23, 37, 44);
            combodepo.FormattingEnabled = true;
            combodepo.DropDownStyle = ComboBoxStyle.DropDownList;
            combodepo.SelectedIndexChanged += combodepo_SelectedIndexChanged;
            // 
            // pnl2
            // 
            pnl2.Location = new Point(315, 133);
            pnl2.Name = "pnl2";
            pnl2.Size = new Size(262, 27);
            pnl2.TabIndex = 103;
            pnl2.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // labmodalidad
            // 
            labmodalidad.Location = new Point(41, 172);
            labmodalidad.Name = "labmodalidad";
            labmodalidad.TabIndex = 104;
            labmodalidad.AutoSize = true;
            labmodalidad.BackColor = Color.FromArgb(255, 255, 255);
            labmodalidad.Font = new Font("Segoe UI", 9F);
            labmodalidad.ForeColor = Color.FromArgb(88, 102, 108);
            labmodalidad.Text = "Modalidad de empaquetado";
            // 
            // radiocerrado
            // 
            radiocerrado.Location = new Point(44, 194);
            radiocerrado.Name = "radiocerrado";
            radiocerrado.Size = new Size(267, 36);
            radiocerrado.TabIndex = 2;
            radiocerrado.Appearance = Appearance.Button;
            radiocerrado.BackColor = Color.White;
            radiocerrado.Cursor = Cursors.Hand;
            radiocerrado.FlatStyle = FlatStyle.Flat;
            radiocerrado.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            radiocerrado.FlatAppearance.CheckedBackColor = Color.FromArgb(245, 166, 35);
            radiocerrado.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            radiocerrado.TabStop = true;
            radiocerrado.Text = "Palet cerrado";
            radiocerrado.TextAlign = ContentAlignment.MiddleCenter;
            radiocerrado.UseVisualStyleBackColor = false;
            radiocerrado.CheckedChanged += radiomodalidad_CheckedChanged;
            // 
            // radiofullfilment
            // 
            radiofullfilment.Location = new Point(309, 194);
            radiofullfilment.Name = "radiofullfilment";
            radiofullfilment.Size = new Size(267, 36);
            radiofullfilment.TabIndex = 3;
            radiofullfilment.Appearance = Appearance.Button;
            radiofullfilment.BackColor = Color.White;
            radiofullfilment.Cursor = Cursors.Hand;
            radiofullfilment.FlatStyle = FlatStyle.Flat;
            radiofullfilment.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            radiofullfilment.FlatAppearance.CheckedBackColor = Color.FromArgb(245, 166, 35);
            radiofullfilment.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            radiofullfilment.TabStop = true;
            radiofullfilment.Text = "Fulfillment";
            radiofullfilment.TextAlign = ContentAlignment.MiddleCenter;
            radiofullfilment.UseVisualStyleBackColor = false;
            radiofullfilment.CheckedChanged += radiomodalidad_CheckedChanged;
            // 
            // labprodretirar
            // 
            labprodretirar.Location = new Point(41, 244);
            labprodretirar.Name = "labprodretirar";
            labprodretirar.TabIndex = 105;
            labprodretirar.AutoSize = true;
            labprodretirar.BackColor = Color.FromArgb(255, 255, 255);
            labprodretirar.Font = new Font("Segoe UI", 9F);
            labprodretirar.ForeColor = Color.FromArgb(88, 102, 108);
            labprodretirar.Text = "Producto a retirar";
            // 
            // comboprodretirar
            // 
            comboprodretirar.Location = new Point(44, 264);
            comboprodretirar.Name = "comboprodretirar";
            comboprodretirar.Size = new Size(276, 25);
            comboprodretirar.TabIndex = 4;
            comboprodretirar.FlatStyle = FlatStyle.Flat;
            comboprodretirar.BackColor = Color.FromArgb(250, 248, 243);
            comboprodretirar.ForeColor = Color.FromArgb(23, 37, 44);
            comboprodretirar.FormattingEnabled = true;
            comboprodretirar.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // pnl3
            // 
            pnl3.Location = new Point(43, 263);
            pnl3.Name = "pnl3";
            pnl3.Size = new Size(278, 27);
            pnl3.TabIndex = 106;
            pnl3.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // labcantretirar
            // 
            labcantretirar.Location = new Point(329, 244);
            labcantretirar.Name = "labcantretirar";
            labcantretirar.TabIndex = 107;
            labcantretirar.AutoSize = true;
            labcantretirar.BackColor = Color.FromArgb(255, 255, 255);
            labcantretirar.Font = new Font("Segoe UI", 9F);
            labcantretirar.ForeColor = Color.FromArgb(88, 102, 108);
            labcantretirar.Text = "Cantidad";
            // 
            // textcantretirar
            // 
            textcantretirar.Location = new Point(332, 264);
            textcantretirar.Name = "textcantretirar";
            textcantretirar.Size = new Size(84, 25);
            textcantretirar.TabIndex = 5;
            textcantretirar.BorderStyle = BorderStyle.FixedSingle;
            textcantretirar.BackColor = Color.FromArgb(250, 248, 243);
            textcantretirar.ForeColor = Color.FromArgb(23, 37, 44);
            textcantretirar.TextChanged += textsolonumeros_TextChanged;
            textcantretirar.KeyPress += textsolonumeros_KeyPress;
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(428, 260);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(148, 32);
            btnagregar.TabIndex = 6;
            btnagregar.Cursor = Cursors.Hand;
            btnagregar.FlatStyle = FlatStyle.Flat;
            btnagregar.BackColor = Color.FromArgb(14, 44, 58);
            btnagregar.FlatAppearance.BorderColor = Color.FromArgb(14, 44, 58);
            btnagregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 72, 88);
            btnagregar.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 37, 44);
            btnagregar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnagregar.ForeColor = Color.White;
            btnagregar.Text = "Agregar a la orden";
            btnagregar.UseVisualStyleBackColor = false;
            btnagregar.Click += btnagregar_Click;
            // 
            // listordenact
            // 
            listordenact.Location = new Point(44, 308);
            listordenact.Name = "listordenact";
            listordenact.Size = new Size(532, 180);
            listordenact.TabIndex = 7;
            listordenact.Columns.AddRange(new ColumnHeader[] { SKU, Producto, Cantidad });
            listordenact.BackColor = Color.White;
            listordenact.BorderStyle = BorderStyle.None;
            listordenact.ForeColor = Color.FromArgb(23, 37, 44);
            listordenact.FullRowSelect = true;
            listordenact.MultiSelect = false;
            listordenact.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listordenact.SmallImageList = imgFilas;
            listordenact.UseCompatibleStateImageBehavior = false;
            listordenact.View = View.Details;
            // 
            // pnl4
            // 
            pnl4.Location = new Point(43, 307);
            pnl4.Name = "pnl4";
            pnl4.Size = new Size(534, 182);
            pnl4.TabIndex = 108;
            pnl4.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnl5
            // 
            pnl5.Location = new Point(24, 104);
            pnl5.Name = "pnl5";
            pnl5.Size = new Size(572, 444);
            pnl5.TabIndex = 109;
            pnl5.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl6
            // 
            pnl6.Location = new Point(23, 103);
            pnl6.Name = "pnl6";
            pnl6.Size = new Size(574, 446);
            pnl6.TabIndex = 110;
            pnl6.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblRetiro
            // 
            lblRetiro.Location = new Point(629, 114);
            lblRetiro.Name = "lblRetiro";
            lblRetiro.TabIndex = 111;
            lblRetiro.AutoSize = true;
            lblRetiro.BackColor = Color.FromArgb(255, 255, 255);
            lblRetiro.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            lblRetiro.ForeColor = Color.FromArgb(23, 37, 44);
            lblRetiro.Text = "Retiro";
            // 
            // labfecha
            // 
            labfecha.Location = new Point(629, 140);
            labfecha.Name = "labfecha";
            labfecha.TabIndex = 112;
            labfecha.AutoSize = true;
            labfecha.BackColor = Color.FromArgb(255, 255, 255);
            labfecha.Font = new Font("Segoe UI", 9F);
            labfecha.ForeColor = Color.FromArgb(88, 102, 108);
            labfecha.Text = "Fecha de retiro";
            // 
            // datefecha
            // 
            datefecha.Location = new Point(632, 160);
            datefecha.Name = "datefecha";
            datefecha.Size = new Size(384, 25);
            datefecha.TabIndex = 8;
            // 
            // labdatostrans
            // 
            labdatostrans.Location = new Point(629, 206);
            labdatostrans.Name = "labdatostrans";
            labdatostrans.TabIndex = 113;
            labdatostrans.AutoSize = true;
            labdatostrans.BackColor = Color.FromArgb(255, 255, 255);
            labdatostrans.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            labdatostrans.ForeColor = Color.FromArgb(23, 37, 44);
            labdatostrans.Text = "Datos del transportista autorizado a retirar";
            // 
            // labnomtrans
            // 
            labnomtrans.Location = new Point(629, 232);
            labnomtrans.Name = "labnomtrans";
            labnomtrans.TabIndex = 114;
            labnomtrans.AutoSize = true;
            labnomtrans.BackColor = Color.FromArgb(255, 255, 255);
            labnomtrans.Font = new Font("Segoe UI", 9F);
            labnomtrans.ForeColor = Color.FromArgb(88, 102, 108);
            labnomtrans.Text = "Nombre";
            // 
            // textnomtrans
            // 
            textnomtrans.Location = new Point(632, 252);
            textnomtrans.Name = "textnomtrans";
            textnomtrans.Size = new Size(246, 25);
            textnomtrans.TabIndex = 9;
            textnomtrans.BorderStyle = BorderStyle.FixedSingle;
            textnomtrans.BackColor = Color.FromArgb(250, 248, 243);
            textnomtrans.ForeColor = Color.FromArgb(23, 37, 44);
            textnomtrans.TextChanged += textsololetras_TextChanged;
            textnomtrans.KeyPress += textsololetras_KeyPress;
            // 
            // labDNI
            // 
            labDNI.Location = new Point(887, 232);
            labDNI.Name = "labDNI";
            labDNI.TabIndex = 115;
            labDNI.AutoSize = true;
            labDNI.BackColor = Color.FromArgb(255, 255, 255);
            labDNI.Font = new Font("Segoe UI", 9F);
            labDNI.ForeColor = Color.FromArgb(88, 102, 108);
            labDNI.Text = "DNI";
            // 
            // textDNI
            // 
            textDNI.Location = new Point(890, 252);
            textDNI.Name = "textDNI";
            textDNI.Size = new Size(126, 25);
            textDNI.TabIndex = 10;
            textDNI.BorderStyle = BorderStyle.FixedSingle;
            textDNI.BackColor = Color.FromArgb(250, 248, 243);
            textDNI.ForeColor = Color.FromArgb(23, 37, 44);
            textDNI.MaxLength = 8;
            textDNI.TextChanged += textsolonumeros_TextChanged;
            textDNI.KeyPress += textsolonumeros_KeyPress;
            // 
            // labempresa
            // 
            labempresa.Location = new Point(629, 288);
            labempresa.Name = "labempresa";
            labempresa.TabIndex = 116;
            labempresa.AutoSize = true;
            labempresa.BackColor = Color.FromArgb(255, 255, 255);
            labempresa.Font = new Font("Segoe UI", 9F);
            labempresa.ForeColor = Color.FromArgb(88, 102, 108);
            labempresa.Text = "Empresa de transporte";
            // 
            // textempresatrans
            // 
            textempresatrans.Location = new Point(632, 308);
            textempresatrans.Name = "textempresatrans";
            textempresatrans.Size = new Size(384, 25);
            textempresatrans.TabIndex = 11;
            textempresatrans.BorderStyle = BorderStyle.FixedSingle;
            textempresatrans.BackColor = Color.FromArgb(250, 248, 243);
            textempresatrans.ForeColor = Color.FromArgb(23, 37, 44);
            // 
            // labdatosetiq
            // 
            labdatosetiq.Location = new Point(629, 358);
            labdatosetiq.Name = "labdatosetiq";
            labdatosetiq.TabIndex = 117;
            labdatosetiq.AutoSize = true;
            labdatosetiq.BackColor = Color.FromArgb(255, 255, 255);
            labdatosetiq.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            labdatosetiq.ForeColor = Color.FromArgb(23, 37, 44);
            labdatosetiq.Text = "Datos para el etiquetado";
            // 
            // labnombre
            // 
            labnombre.Location = new Point(629, 384);
            labnombre.Name = "labnombre";
            labnombre.TabIndex = 118;
            labnombre.AutoSize = true;
            labnombre.BackColor = Color.FromArgb(255, 255, 255);
            labnombre.Font = new Font("Segoe UI", 9F);
            labnombre.ForeColor = Color.FromArgb(88, 102, 108);
            labnombre.Text = "Nombre del destinatario";
            // 
            // textnombre
            // 
            textnombre.Location = new Point(632, 404);
            textnombre.Name = "textnombre";
            textnombre.Size = new Size(384, 25);
            textnombre.TabIndex = 12;
            textnombre.BorderStyle = BorderStyle.FixedSingle;
            textnombre.BackColor = Color.FromArgb(250, 248, 243);
            textnombre.ForeColor = Color.FromArgb(23, 37, 44);
            textnombre.TextChanged += textsololetras_TextChanged;
            textnombre.KeyPress += textsololetras_KeyPress;
            // 
            // labdireccion
            // 
            labdireccion.Location = new Point(629, 440);
            labdireccion.Name = "labdireccion";
            labdireccion.TabIndex = 119;
            labdireccion.AutoSize = true;
            labdireccion.BackColor = Color.FromArgb(255, 255, 255);
            labdireccion.Font = new Font("Segoe UI", 9F);
            labdireccion.ForeColor = Color.FromArgb(88, 102, 108);
            labdireccion.Text = "Dirección de destino";
            // 
            // textdireccion
            // 
            textdireccion.Location = new Point(632, 460);
            textdireccion.Name = "textdireccion";
            textdireccion.Size = new Size(384, 25);
            textdireccion.TabIndex = 13;
            textdireccion.BorderStyle = BorderStyle.FixedSingle;
            textdireccion.BackColor = Color.FromArgb(250, 248, 243);
            textdireccion.ForeColor = Color.FromArgb(23, 37, 44);
            // 
            // lblAyudaEtiquetado
            // 
            lblAyudaEtiquetado.Location = new Point(629, 516);
            lblAyudaEtiquetado.Name = "lblAyudaEtiquetado";
            lblAyudaEtiquetado.TabIndex = 120;
            lblAyudaEtiquetado.AutoSize = true;
            lblAyudaEtiquetado.BackColor = Color.FromArgb(255, 255, 255);
            lblAyudaEtiquetado.Font = new Font("Segoe UI", 9F);
            lblAyudaEtiquetado.ForeColor = Color.FromArgb(88, 102, 108);
            lblAyudaEtiquetado.Text = "Los datos de etiquetado se piden solo con Fulfillment.";
            // 
            // label8
            // 
            label8.Location = new Point(880, 120);
            label8.Name = "label8";
            label8.TabIndex = 121;
            label8.AutoSize = true;
            label8.BackColor = Color.FromArgb(255, 255, 255);
            label8.Font = new Font("Segoe UI", 9F);
            label8.ForeColor = Color.FromArgb(88, 102, 108);
            label8.Text = "";
            // 
            // pnl7
            // 
            pnl7.Location = new Point(612, 104);
            pnl7.Name = "pnl7";
            pnl7.Size = new Size(424, 444);
            pnl7.TabIndex = 122;
            pnl7.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl8
            // 
            pnl8.Location = new Point(611, 103);
            pnl8.Name = "pnl8";
            pnl8.Size = new Size(426, 446);
            pnl8.TabIndex = 123;
            pnl8.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // btncancelar
            // 
            btncancelar.Location = new Point(696, 572);
            btncancelar.Name = "btncancelar";
            btncancelar.Size = new Size(128, 36);
            btncancelar.TabIndex = 14;
            btncancelar.Cursor = Cursors.Hand;
            btncancelar.FlatStyle = FlatStyle.Flat;
            btncancelar.BackColor = Color.White;
            btncancelar.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            btncancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            btncancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 199, 186);
            btncancelar.ForeColor = Color.FromArgb(23, 37, 44);
            btncancelar.Text = "Cancelar";
            btncancelar.UseVisualStyleBackColor = false;
            btncancelar.Click += btncancelar_Click;
            // 
            // btnconfirmar
            // 
            btnconfirmar.Location = new Point(836, 572);
            btnconfirmar.Name = "btnconfirmar";
            btnconfirmar.Size = new Size(200, 36);
            btnconfirmar.TabIndex = 15;
            btnconfirmar.Cursor = Cursors.Hand;
            btnconfirmar.FlatStyle = FlatStyle.Flat;
            btnconfirmar.BackColor = Color.FromArgb(245, 166, 35);
            btnconfirmar.FlatAppearance.BorderColor = Color.FromArgb(214, 138, 10);
            btnconfirmar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 186, 73);
            btnconfirmar.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 138, 10);
            btnconfirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnconfirmar.ForeColor = Color.FromArgb(23, 37, 44);
            btnconfirmar.Text = "Confirmar orden";
            btnconfirmar.UseVisualStyleBackColor = false;
            btnconfirmar.Click += btnconfirmar_Click;
            // 
            // pnl9
            // 
            pnl9.Location = new Point(0, 560);
            pnl9.Name = "pnl9";
            pnl9.Size = new Size(1060, 1);
            pnl9.TabIndex = 124;
            pnl9.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnlPie
            // 
            pnlPie.Location = new Point(0, 560);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(1060, 60);
            pnlPie.TabIndex = 125;
            pnlPie.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // lblSeccion
            // 
            lblSeccion.Location = new Point(24, 16);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.TabIndex = 126;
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
            lblTituloPantalla.TabIndex = 127;
            lblTituloPantalla.AutoSize = true;
            lblTituloPantalla.BackColor = Color.FromArgb(14, 44, 58);
            lblTituloPantalla.Font = new Font("Bahnschrift", 19F, FontStyle.Bold);
            lblTituloPantalla.ForeColor = Color.FromArgb(255, 255, 255);
            lblTituloPantalla.Text = "Registrar orden de preparación";
            // 
            // pnl11
            // 
            pnl11.Location = new Point(860, 50);
            pnl11.Name = "pnl11";
            pnl11.Size = new Size(38, 6);
            pnl11.TabIndex = 128;
            pnl11.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl12
            // 
            pnl12.Location = new Point(906, 50);
            pnl12.Name = "pnl12";
            pnl12.Size = new Size(38, 6);
            pnl12.TabIndex = 129;
            pnl12.BackColor = Color.FromArgb(38, 72, 88);
            // 
            // pnl13
            // 
            pnl13.Location = new Point(952, 50);
            pnl13.Name = "pnl13";
            pnl13.Size = new Size(38, 6);
            pnl13.TabIndex = 130;
            pnl13.BackColor = Color.FromArgb(38, 72, 88);
            // 
            // pnl14
            // 
            pnl14.Location = new Point(998, 50);
            pnl14.Name = "pnl14";
            pnl14.Size = new Size(38, 6);
            pnl14.TabIndex = 131;
            pnl14.BackColor = Color.FromArgb(38, 72, 88);
            // 
            // lblPaso
            // 
            lblPaso.Location = new Point(857, 26);
            lblPaso.Name = "lblPaso";
            lblPaso.TabIndex = 132;
            lblPaso.AutoSize = true;
            lblPaso.BackColor = Color.FromArgb(14, 44, 58);
            lblPaso.Font = new Font("Segoe UI", 9F);
            lblPaso.ForeColor = Color.FromArgb(176, 197, 206);
            lblPaso.Text = "Paso 1 de 4";
            // 
            // pnl15
            // 
            pnl15.Location = new Point(0, 84);
            pnl15.Name = "pnl15";
            pnl15.Size = new Size(1060, 4);
            pnl15.TabIndex = 133;
            pnl15.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnlCabecera
            // 
            pnlCabecera.Location = new Point(0, 0);
            pnlCabecera.Name = "pnlCabecera";
            pnlCabecera.Size = new Size(1060, 84);
            pnlCabecera.TabIndex = 134;
            pnlCabecera.BackColor = Color.FromArgb(14, 44, 58);
            //
            // btneliminar
            //
            btneliminar.Location = new Point(416, 500);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(160, 32);
            btneliminar.TabIndex = 7;
            btneliminar.Cursor = Cursors.Hand;
            btneliminar.FlatStyle = FlatStyle.Flat;
            btneliminar.BackColor = Color.White;
            btneliminar.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            btneliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            btneliminar.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 199, 186);
            btneliminar.ForeColor = Color.FromArgb(23, 37, 44);
            btneliminar.Text = "Eliminar selección";
            btneliminar.UseVisualStyleBackColor = false;
            btneliminar.Click += btneliminar_Click;
            //
            // SKU
            // 
            SKU.Text = "SKU";
            SKU.Width = 115;
            // 
            // Producto
            // 
            Producto.Text = "Producto";
            Producto.Width = 270;
            // 
            // Cantidad
            // 
            Cantidad.Text = "Cantidad";
            Cantidad.Width = 122;
            Cantidad.TextAlign = HorizontalAlignment.Right;
            // 
            // RegistrarOrdenDePreparacionForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            ClientSize = new Size(1060, 620);
            Controls.Add(labusuario);
            Controls.Add(combocliente);
            Controls.Add(pnl1);
            Controls.Add(labdepo);
            Controls.Add(combodepo);
            Controls.Add(pnl2);
            Controls.Add(labmodalidad);
            Controls.Add(radiocerrado);
            Controls.Add(radiofullfilment);
            Controls.Add(labprodretirar);
            Controls.Add(comboprodretirar);
            Controls.Add(pnl3);
            Controls.Add(labcantretirar);
            Controls.Add(textcantretirar);
            Controls.Add(btnagregar);
            Controls.Add(listordenact);
            Controls.Add(btneliminar);
            Controls.Add(pnl4);
            Controls.Add(pnl5);
            Controls.Add(pnl6);
            Controls.Add(lblRetiro);
            Controls.Add(labfecha);
            Controls.Add(datefecha);
            Controls.Add(labdatostrans);
            Controls.Add(labnomtrans);
            Controls.Add(textnomtrans);
            Controls.Add(labDNI);
            Controls.Add(textDNI);
            Controls.Add(labempresa);
            Controls.Add(textempresatrans);
            Controls.Add(labdatosetiq);
            Controls.Add(labnombre);
            Controls.Add(textnombre);
            Controls.Add(labdireccion);
            Controls.Add(textdireccion);
            Controls.Add(lblAyudaEtiquetado);
            Controls.Add(label8);
            Controls.Add(pnl7);
            Controls.Add(pnl8);
            Controls.Add(btncancelar);
            Controls.Add(btnconfirmar);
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
            Name = "RegistrarOrdenDePreparacionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar orden de preparación";
            Load += RegistrarOrdenDePreparacionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labusuario;
        private ComboBox combocliente;
        private Panel pnl1;
        private Label labdepo;
        private ComboBox combodepo;
        private Panel pnl2;
        private Label labmodalidad;
        private RadioButton radiocerrado;
        private RadioButton radiofullfilment;
        private Label labprodretirar;
        private ComboBox comboprodretirar;
        private Panel pnl3;
        private Label labcantretirar;
        private TextBox textcantretirar;
        private Button btnagregar;
        private ListView listordenact;
        private Button btneliminar;
        private Panel pnl4;
        private Panel pnl5;
        private Panel pnl6;
        private Label lblRetiro;
        private Label labfecha;
        private DateTimePicker datefecha;
        private Label labdatostrans;
        private Label labnomtrans;
        private TextBox textnomtrans;
        private Label labDNI;
        private TextBox textDNI;
        private Label labempresa;
        private TextBox textempresatrans;
        private Label labdatosetiq;
        private Label labnombre;
        private TextBox textnombre;
        private Label labdireccion;
        private TextBox textdireccion;
        private Label lblAyudaEtiquetado;
        private Label label8;
        private Panel pnl7;
        private Panel pnl8;
        private Button btncancelar;
        private Button btnconfirmar;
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
        private ColumnHeader SKU;
        private ColumnHeader Producto;
        private ColumnHeader Cantidad;
        private ImageList imgFilas;
    }
}
