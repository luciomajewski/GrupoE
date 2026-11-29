namespace GrupoE.RecepcionMercaderia
{
    partial class RecepcionMercaderiaForm
    {
        
        private System.ComponentModel.IContainer components = null;

        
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

        
        private void InitializeComponent()
        {
            ClieRem = new Label();
            NRem = new Label();
            FecRem = new Label();
            TranspRem = new Label();
            NARem = new Label();
            PatenR = new Label();
            comboBoxClieR = new ComboBox();
            pnl1 = new Panel();
            textBoxNRem = new TextBox();
            dateTimePickerFRem = new DateTimePicker();
            textBoxTransRem = new TextBox();
            textBoxNARem = new TextBox();
            As = new TextBox();
            Remito = new ListBox();
            checkBoxPalletCliente = new CheckBox();
            buttonNuevoPallet = new Button();
            labelPalletActual = new Label();
            pnl2 = new Panel();
            SKUREM = new Label();
            CantContRem = new Label();
            CantRem = new Label();
            textBoxSKURem = new TextBox();
            textBoxCatnCRem = new TextBox();
            textBoxCanRem = new TextBox();
            buttonAgregIRem = new Button();
            DetMercRRem = new Label();
            buttonQuitIRem = new Button();
            listViewRem = new ListView();
            pnl3 = new Panel();
            pnl4 = new Panel();
            pnl5 = new Panel();
            ObsRem = new Label();
            textBoxObsRem = new TextBox();
            pnl6 = new Panel();
            pnl7 = new Panel();
            CancRem = new Button();
            ConfRem = new Button();
            pnl8 = new Panel();
            pnlPie = new Panel();
            lblSeccion = new Label();
            lblTituloPantalla = new Label();
            pnl10 = new Panel();
            pnl11 = new Panel();
            lblPaso = new Label();
            pnl12 = new Panel();
            pnlCabecera = new Panel();
            SkuCodigo = new ColumnHeader();
            Descripción = new ColumnHeader();
            CantcR = new ColumnHeader();
            CantR = new ColumnHeader();
            PalletCol = new ColumnHeader();
            components = new System.ComponentModel.Container();
            imgFilas = new ImageList(components);
            fileSystemWatcher1 = new FileSystemWatcher();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // imgFilas
            // 
            imgFilas.ColorDepth = ColorDepth.Depth32Bit;
            imgFilas.ImageSize = new Size(1, 28);
            imgFilas.TransparentColor = Color.Transparent;
            // 
            // ClieRem
            // 
            ClieRem.Location = new Point(41, 114);
            ClieRem.Name = "ClieRem";
            ClieRem.TabIndex = 100;
            ClieRem.AutoSize = true;
            ClieRem.BackColor = Color.FromArgb(255, 255, 255);
            ClieRem.Font = new Font("Segoe UI", 9F);
            ClieRem.ForeColor = Color.FromArgb(88, 102, 108);
            ClieRem.Text = "Cliente";
            // 
            // NRem
            // 
            NRem.Location = new Point(349, 114);
            NRem.Name = "NRem";
            NRem.TabIndex = 101;
            NRem.AutoSize = true;
            NRem.BackColor = Color.FromArgb(255, 255, 255);
            NRem.Font = new Font("Segoe UI", 9F);
            NRem.ForeColor = Color.FromArgb(88, 102, 108);
            NRem.Text = "N° Remito";
            // 
            // FecRem
            // 
            FecRem.Location = new Point(657, 114);
            FecRem.Name = "FecRem";
            FecRem.TabIndex = 102;
            FecRem.AutoSize = true;
            FecRem.BackColor = Color.FromArgb(255, 255, 255);
            FecRem.Font = new Font("Segoe UI", 9F);
            FecRem.ForeColor = Color.FromArgb(88, 102, 108);
            FecRem.Text = "Fecha del Remito";
            // 
            // TranspRem
            // 
            TranspRem.Location = new Point(41, 174);
            TranspRem.Name = "TranspRem";
            TranspRem.TabIndex = 103;
            TranspRem.AutoSize = true;
            TranspRem.BackColor = Color.FromArgb(255, 255, 255);
            TranspRem.Font = new Font("Segoe UI", 9F);
            TranspRem.ForeColor = Color.FromArgb(88, 102, 108);
            TranspRem.Text = "Transportista";
            // 
            // NARem
            // 
            NARem.Location = new Point(349, 174);
            NARem.Name = "NARem";
            NARem.TabIndex = 104;
            NARem.AutoSize = true;
            NARem.BackColor = Color.FromArgb(255, 255, 255);
            NARem.Font = new Font("Segoe UI", 9F);
            NARem.ForeColor = Color.FromArgb(88, 102, 108);
            NARem.Text = "Nombre y Apellido";
            // 
            // PatenR
            // 
            PatenR.Location = new Point(657, 174);
            PatenR.Name = "PatenR";
            PatenR.TabIndex = 105;
            PatenR.AutoSize = true;
            PatenR.BackColor = Color.FromArgb(255, 255, 255);
            PatenR.Font = new Font("Segoe UI", 9F);
            PatenR.ForeColor = Color.FromArgb(88, 102, 108);
            PatenR.Text = "Patente";
            // 
            // comboBoxClieR
            // 
            comboBoxClieR.Location = new Point(44, 134);
            comboBoxClieR.Name = "comboBoxClieR";
            comboBoxClieR.Size = new Size(284, 25);
            comboBoxClieR.TabIndex = 0;
            comboBoxClieR.FlatStyle = FlatStyle.Flat;
            comboBoxClieR.BackColor = Color.FromArgb(250, 248, 243);
            comboBoxClieR.ForeColor = Color.FromArgb(23, 37, 44);
            comboBoxClieR.FormattingEnabled = true;
            comboBoxClieR.SelectedIndexChanged += comboBoxClieR_SelectedIndexChanged;
            comboBoxClieR.KeyPress += comboBoxClieR_KeyPress;
            comboBoxClieR.Leave += comboBoxClieR_Leave;
            // 
            // pnl1
            // 
            pnl1.Location = new Point(43, 133);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(286, 27);
            pnl1.TabIndex = 106;
            pnl1.BackColor = Color.FromArgb(112, 122, 126);
            // 
            // textBoxNRem
            // 
            textBoxNRem.Location = new Point(352, 134);
            textBoxNRem.Name = "textBoxNRem";
            textBoxNRem.Size = new Size(284, 25);
            textBoxNRem.TabIndex = 1;
            textBoxNRem.BorderStyle = BorderStyle.FixedSingle;
            textBoxNRem.BackColor = Color.FromArgb(250, 248, 243);
            textBoxNRem.ForeColor = Color.FromArgb(23, 37, 44);
            textBoxNRem.TextChanged += textBoxNRem_TextChanged;
            textBoxNRem.KeyPress += textBoxNRem_KeyPress;
            textBoxNRem.Leave += textBoxNRem_Leave;
            // 
            // dateTimePickerFRem
            // 
            dateTimePickerFRem.Location = new Point(660, 134);
            dateTimePickerFRem.Name = "dateTimePickerFRem";
            dateTimePickerFRem.Size = new Size(296, 25);
            dateTimePickerFRem.TabIndex = 2;
            // 
            // textBoxTransRem
            // 
            textBoxTransRem.Location = new Point(44, 194);
            textBoxTransRem.Name = "textBoxTransRem";
            textBoxTransRem.Size = new Size(284, 25);
            textBoxTransRem.TabIndex = 3;
            textBoxTransRem.BorderStyle = BorderStyle.FixedSingle;
            textBoxTransRem.BackColor = Color.FromArgb(250, 248, 243);
            textBoxTransRem.ForeColor = Color.FromArgb(23, 37, 44);
            textBoxTransRem.KeyPress += textBoxTransRem_KeyPress;
            // 
            // textBoxNARem
            // 
            textBoxNARem.Location = new Point(352, 194);
            textBoxNARem.Name = "textBoxNARem";
            textBoxNARem.Size = new Size(284, 25);
            textBoxNARem.TabIndex = 4;
            textBoxNARem.BorderStyle = BorderStyle.FixedSingle;
            textBoxNARem.BackColor = Color.FromArgb(250, 248, 243);
            textBoxNARem.ForeColor = Color.FromArgb(23, 37, 44);
            textBoxNARem.KeyPress += textBoxNARem_KeyPress;
            // 
            // As
            // 
            As.Location = new Point(660, 194);
            As.Name = "As";
            As.Size = new Size(296, 25);
            As.TabIndex = 5;
            As.BorderStyle = BorderStyle.FixedSingle;
            As.BackColor = Color.FromArgb(250, 248, 243);
            As.ForeColor = Color.FromArgb(23, 37, 44);
            As.PlaceholderText = "AB123CD";
            // 
            // Remito
            // 
            Remito.Location = new Point(24, 104);
            Remito.Name = "Remito";
            Remito.Size = new Size(952, 128);
            Remito.TabIndex = 17;
            Remito.BackColor = Color.White;
            Remito.BorderStyle = BorderStyle.FixedSingle;
            Remito.FormattingEnabled = true;
            Remito.IntegralHeight = false;
            Remito.TabStop = false;
            Remito.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // checkBoxPalletCliente
            // 
            checkBoxPalletCliente.Location = new Point(44, 252);
            checkBoxPalletCliente.Name = "checkBoxPalletCliente";
            checkBoxPalletCliente.TabIndex = 6;
            checkBoxPalletCliente.AutoSize = true;
            checkBoxPalletCliente.BackColor = Color.White;
            checkBoxPalletCliente.Cursor = Cursors.Hand;
            checkBoxPalletCliente.Text = "Pallet armado por el cliente";
            checkBoxPalletCliente.UseVisualStyleBackColor = false;
            checkBoxPalletCliente.CheckedChanged += checkBoxPalletCliente_CheckedChanged;
            // 
            // buttonNuevoPallet
            // 
            buttonNuevoPallet.Location = new Point(44, 276);
            buttonNuevoPallet.Name = "buttonNuevoPallet";
            buttonNuevoPallet.Size = new Size(120, 30);
            buttonNuevoPallet.TabIndex = 7;
            buttonNuevoPallet.Cursor = Cursors.Hand;
            buttonNuevoPallet.FlatStyle = FlatStyle.Flat;
            buttonNuevoPallet.BackColor = Color.White;
            buttonNuevoPallet.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            buttonNuevoPallet.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            buttonNuevoPallet.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 199, 186);
            buttonNuevoPallet.ForeColor = Color.FromArgb(23, 37, 44);
            buttonNuevoPallet.Enabled = false;
            buttonNuevoPallet.Text = "Nuevo pallet";
            buttonNuevoPallet.UseVisualStyleBackColor = false;
            buttonNuevoPallet.Click += buttonNuevoPallet_Click;
            // 
            // labelPalletActual
            // 
            labelPalletActual.Location = new Point(172, 276);
            labelPalletActual.Name = "labelPalletActual";
            labelPalletActual.Size = new Size(164, 30);
            labelPalletActual.TabIndex = 107;
            labelPalletActual.BackColor = Color.FromArgb(255, 240, 209);
            labelPalletActual.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelPalletActual.ForeColor = Color.FromArgb(23, 37, 44);
            labelPalletActual.Text = "Pallet: carga suelta";
            labelPalletActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnl2
            // 
            pnl2.Location = new Point(355, 254);
            pnl2.Name = "pnl2";
            pnl2.Size = new Size(1, 52);
            pnl2.TabIndex = 108;
            pnl2.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // SKUREM
            // 
            SKUREM.Location = new Point(371, 252);
            SKUREM.Name = "SKUREM";
            SKUREM.TabIndex = 109;
            SKUREM.AutoSize = true;
            SKUREM.BackColor = Color.FromArgb(255, 255, 255);
            SKUREM.Font = new Font("Segoe UI", 9F);
            SKUREM.ForeColor = Color.FromArgb(88, 102, 108);
            SKUREM.Text = "SKU / Código";
            SKUREM.Click += label7_Click_1;
            // 
            // CantContRem
            // 
            CantContRem.Location = new Point(541, 252);
            CantContRem.Name = "CantContRem";
            CantContRem.TabIndex = 110;
            CantContRem.AutoSize = true;
            CantContRem.BackColor = Color.FromArgb(255, 255, 255);
            CantContRem.Font = new Font("Segoe UI", 9F);
            CantContRem.ForeColor = Color.FromArgb(88, 102, 108);
            CantContRem.Text = "Cant. Contada";
            CantContRem.Click += label11_Click;
            // 
            // CantRem
            // 
            CantRem.Location = new Point(671, 252);
            CantRem.Name = "CantRem";
            CantRem.TabIndex = 111;
            CantRem.AutoSize = true;
            CantRem.BackColor = Color.FromArgb(255, 255, 255);
            CantRem.Font = new Font("Segoe UI", 9F);
            CantRem.ForeColor = Color.FromArgb(88, 102, 108);
            CantRem.Text = "Cant. Remito";
            CantRem.Click += label10_Click;
            // 
            // textBoxSKURem
            // 
            textBoxSKURem.Location = new Point(374, 278);
            textBoxSKURem.Name = "textBoxSKURem";
            textBoxSKURem.Size = new Size(158, 25);
            textBoxSKURem.TabIndex = 8;
            textBoxSKURem.BorderStyle = BorderStyle.FixedSingle;
            textBoxSKURem.BackColor = Color.FromArgb(250, 248, 243);
            textBoxSKURem.ForeColor = Color.FromArgb(23, 37, 44);
            // 
            // textBoxCatnCRem
            // 
            textBoxCatnCRem.Location = new Point(544, 278);
            textBoxCatnCRem.Name = "textBoxCatnCRem";
            textBoxCatnCRem.Size = new Size(118, 25);
            textBoxCatnCRem.TabIndex = 9;
            textBoxCatnCRem.BorderStyle = BorderStyle.FixedSingle;
            textBoxCatnCRem.BackColor = Color.FromArgb(250, 248, 243);
            textBoxCatnCRem.ForeColor = Color.FromArgb(23, 37, 44);
            textBoxCatnCRem.KeyPress += textBoxCatnCRem_KeyPress;
            // 
            // textBoxCanRem
            // 
            textBoxCanRem.Location = new Point(674, 278);
            textBoxCanRem.Name = "textBoxCanRem";
            textBoxCanRem.Size = new Size(118, 25);
            textBoxCanRem.TabIndex = 10;
            textBoxCanRem.BorderStyle = BorderStyle.FixedSingle;
            textBoxCanRem.BackColor = Color.FromArgb(250, 248, 243);
            textBoxCanRem.ForeColor = Color.FromArgb(23, 37, 44);
            textBoxCanRem.KeyPress += textBoxCanRem_KeyPress;
            // 
            // buttonAgregIRem
            // 
            buttonAgregIRem.Location = new Point(808, 274);
            buttonAgregIRem.Name = "buttonAgregIRem";
            buttonAgregIRem.Size = new Size(148, 32);
            buttonAgregIRem.TabIndex = 11;
            buttonAgregIRem.Cursor = Cursors.Hand;
            buttonAgregIRem.FlatStyle = FlatStyle.Flat;
            buttonAgregIRem.BackColor = Color.FromArgb(14, 44, 58);
            buttonAgregIRem.FlatAppearance.BorderColor = Color.FromArgb(14, 44, 58);
            buttonAgregIRem.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 72, 88);
            buttonAgregIRem.FlatAppearance.MouseDownBackColor = Color.FromArgb(23, 37, 44);
            buttonAgregIRem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            buttonAgregIRem.ForeColor = Color.White;
            buttonAgregIRem.Text = "+ Agregar ítem";
            buttonAgregIRem.UseVisualStyleBackColor = false;
            buttonAgregIRem.Click += buttonAgregIRem_Click;
            // 
            // DetMercRRem
            // 
            DetMercRRem.Location = new Point(41, 328);
            DetMercRRem.Name = "DetMercRRem";
            DetMercRRem.TabIndex = 112;
            DetMercRRem.AutoSize = true;
            DetMercRRem.BackColor = Color.FromArgb(255, 255, 255);
            DetMercRRem.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            DetMercRRem.ForeColor = Color.FromArgb(23, 37, 44);
            DetMercRRem.Text = "Detalle de mercadería recibida";
            DetMercRRem.Click += label8_Click;
            // 
            // buttonQuitIRem
            // 
            buttonQuitIRem.Location = new Point(816, 320);
            buttonQuitIRem.Name = "buttonQuitIRem";
            buttonQuitIRem.Size = new Size(140, 30);
            buttonQuitIRem.TabIndex = 13;
            buttonQuitIRem.Cursor = Cursors.Hand;
            buttonQuitIRem.FlatStyle = FlatStyle.Flat;
            buttonQuitIRem.BackColor = Color.White;
            buttonQuitIRem.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            buttonQuitIRem.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            buttonQuitIRem.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 199, 186);
            buttonQuitIRem.ForeColor = Color.FromArgb(23, 37, 44);
            buttonQuitIRem.Text = "− Quitar ítem";
            buttonQuitIRem.UseVisualStyleBackColor = false;
            buttonQuitIRem.Click += buttonQuitIRem_Click;
            // 
            // listViewRem
            // 
            listViewRem.Location = new Point(44, 356);
            listViewRem.Name = "listViewRem";
            listViewRem.Size = new Size(912, 136);
            listViewRem.TabIndex = 12;
            listViewRem.Columns.AddRange(new ColumnHeader[] { SkuCodigo, Descripción, CantcR, CantR, PalletCol });
            listViewRem.BackColor = Color.White;
            listViewRem.BorderStyle = BorderStyle.None;
            listViewRem.ForeColor = Color.FromArgb(23, 37, 44);
            listViewRem.FullRowSelect = true;
            listViewRem.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listViewRem.SmallImageList = imgFilas;
            listViewRem.UseCompatibleStateImageBehavior = false;
            listViewRem.View = View.Details;
            listViewRem.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // pnl3
            // 
            pnl3.Location = new Point(43, 355);
            pnl3.Name = "pnl3";
            pnl3.Size = new Size(914, 138);
            pnl3.TabIndex = 113;
            pnl3.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnl4
            // 
            pnl4.Location = new Point(24, 242);
            pnl4.Name = "pnl4";
            pnl4.Size = new Size(952, 264);
            pnl4.TabIndex = 114;
            pnl4.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl5
            // 
            pnl5.Location = new Point(23, 241);
            pnl5.Name = "pnl5";
            pnl5.Size = new Size(954, 266);
            pnl5.TabIndex = 115;
            pnl5.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // ObsRem
            // 
            ObsRem.Location = new Point(41, 529);
            ObsRem.Name = "ObsRem";
            ObsRem.TabIndex = 116;
            ObsRem.AutoSize = true;
            ObsRem.BackColor = Color.FromArgb(255, 255, 255);
            ObsRem.Font = new Font("Segoe UI", 9F);
            ObsRem.ForeColor = Color.FromArgb(88, 102, 108);
            ObsRem.Text = "Observaciones:";
            // 
            // textBoxObsRem
            // 
            textBoxObsRem.Location = new Point(148, 526);
            textBoxObsRem.Name = "textBoxObsRem";
            textBoxObsRem.Size = new Size(808, 25);
            textBoxObsRem.TabIndex = 14;
            textBoxObsRem.BorderStyle = BorderStyle.FixedSingle;
            textBoxObsRem.BackColor = Color.FromArgb(250, 248, 243);
            textBoxObsRem.ForeColor = Color.FromArgb(23, 37, 44);
            textBoxObsRem.PlaceholderText = "Caja con golpes visibles...";
            // 
            // pnl6
            // 
            pnl6.Location = new Point(24, 516);
            pnl6.Name = "pnl6";
            pnl6.Size = new Size(952, 44);
            pnl6.TabIndex = 117;
            pnl6.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl7
            // 
            pnl7.Location = new Point(23, 515);
            pnl7.Name = "pnl7";
            pnl7.Size = new Size(954, 46);
            pnl7.TabIndex = 118;
            pnl7.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // CancRem
            // 
            CancRem.Location = new Point(636, 582);
            CancRem.Name = "CancRem";
            CancRem.Size = new Size(128, 36);
            CancRem.TabIndex = 15;
            CancRem.Cursor = Cursors.Hand;
            CancRem.FlatStyle = FlatStyle.Flat;
            CancRem.BackColor = Color.White;
            CancRem.FlatAppearance.BorderColor = Color.FromArgb(205, 199, 186);
            CancRem.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 209);
            CancRem.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 199, 186);
            CancRem.ForeColor = Color.FromArgb(23, 37, 44);
            CancRem.Text = "Cancelar";
            CancRem.UseVisualStyleBackColor = false;
            CancRem.Click += CancRem_Click;
            // 
            // ConfRem
            // 
            ConfRem.Location = new Point(776, 582);
            ConfRem.Name = "ConfRem";
            ConfRem.Size = new Size(200, 36);
            ConfRem.TabIndex = 16;
            ConfRem.Cursor = Cursors.Hand;
            ConfRem.FlatStyle = FlatStyle.Flat;
            ConfRem.BackColor = Color.FromArgb(245, 166, 35);
            ConfRem.FlatAppearance.BorderColor = Color.FromArgb(214, 138, 10);
            ConfRem.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 186, 73);
            ConfRem.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 138, 10);
            ConfRem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ConfRem.ForeColor = Color.FromArgb(23, 37, 44);
            ConfRem.Text = "Confirmar Recepción";
            ConfRem.UseVisualStyleBackColor = false;
            ConfRem.Click += button5_Click;
            // 
            // pnl8
            // 
            pnl8.Location = new Point(0, 570);
            pnl8.Name = "pnl8";
            pnl8.Size = new Size(1000, 1);
            pnl8.TabIndex = 119;
            pnl8.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnlPie
            // 
            pnlPie.Location = new Point(0, 570);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(1000, 60);
            pnlPie.TabIndex = 120;
            pnlPie.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // lblSeccion
            // 
            lblSeccion.Location = new Point(24, 16);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.TabIndex = 121;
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
            lblTituloPantalla.TabIndex = 122;
            lblTituloPantalla.AutoSize = true;
            lblTituloPantalla.BackColor = Color.FromArgb(14, 44, 58);
            lblTituloPantalla.Font = new Font("Bahnschrift", 19F, FontStyle.Bold);
            lblTituloPantalla.ForeColor = Color.FromArgb(255, 255, 255);
            lblTituloPantalla.Text = "Recepción de mercadería";
            // 
            // pnl10
            // 
            pnl10.Location = new Point(892, 50);
            pnl10.Name = "pnl10";
            pnl10.Size = new Size(38, 6);
            pnl10.TabIndex = 123;
            pnl10.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl11
            // 
            pnl11.Location = new Point(938, 50);
            pnl11.Name = "pnl11";
            pnl11.Size = new Size(38, 6);
            pnl11.TabIndex = 124;
            pnl11.BackColor = Color.FromArgb(38, 72, 88);
            // 
            // lblPaso
            // 
            lblPaso.Location = new Point(889, 26);
            lblPaso.Name = "lblPaso";
            lblPaso.TabIndex = 125;
            lblPaso.AutoSize = true;
            lblPaso.BackColor = Color.FromArgb(14, 44, 58);
            lblPaso.Font = new Font("Segoe UI", 9F);
            lblPaso.ForeColor = Color.FromArgb(176, 197, 206);
            lblPaso.Text = "Paso 1 de 2";
            // 
            // pnl12
            // 
            pnl12.Location = new Point(0, 84);
            pnl12.Name = "pnl12";
            pnl12.Size = new Size(1000, 4);
            pnl12.TabIndex = 126;
            pnl12.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnlCabecera
            // 
            pnlCabecera.Location = new Point(0, 0);
            pnlCabecera.Name = "pnlCabecera";
            pnlCabecera.Size = new Size(1000, 84);
            pnlCabecera.TabIndex = 127;
            pnlCabecera.BackColor = Color.FromArgb(14, 44, 58);
            // 
            // SkuCodigo
            // 
            SkuCodigo.Text = "SKU";
            SkuCodigo.Width = 130;
            // 
            // Descripción
            // 
            Descripción.Text = "Descripción";
            Descripción.Width = 360;
            // 
            // CantcR
            // 
            CantcR.Text = "Cant. contada";
            CantcR.Width = 125;
            CantcR.TextAlign = HorizontalAlignment.Right;
            // 
            // CantR
            // 
            CantR.Text = "Cant. remito";
            CantR.Width = 125;
            CantR.TextAlign = HorizontalAlignment.Right;
            // 
            // PalletCol
            // 
            PalletCol.Text = "Pallet";
            PalletCol.Width = 145;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // RecepcionMercaderiaForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            ClientSize = new Size(1000, 630);
            Controls.Add(ClieRem);
            Controls.Add(NRem);
            Controls.Add(FecRem);
            Controls.Add(TranspRem);
            Controls.Add(NARem);
            Controls.Add(PatenR);
            Controls.Add(comboBoxClieR);
            Controls.Add(pnl1);
            Controls.Add(textBoxNRem);
            Controls.Add(dateTimePickerFRem);
            Controls.Add(textBoxTransRem);
            Controls.Add(textBoxNARem);
            Controls.Add(As);
            Controls.Add(Remito);
            Controls.Add(checkBoxPalletCliente);
            Controls.Add(buttonNuevoPallet);
            Controls.Add(labelPalletActual);
            Controls.Add(pnl2);
            Controls.Add(SKUREM);
            Controls.Add(CantContRem);
            Controls.Add(CantRem);
            Controls.Add(textBoxSKURem);
            Controls.Add(textBoxCatnCRem);
            Controls.Add(textBoxCanRem);
            Controls.Add(buttonAgregIRem);
            Controls.Add(DetMercRRem);
            Controls.Add(buttonQuitIRem);
            Controls.Add(listViewRem);
            Controls.Add(pnl3);
            Controls.Add(pnl4);
            Controls.Add(pnl5);
            Controls.Add(ObsRem);
            Controls.Add(textBoxObsRem);
            Controls.Add(pnl6);
            Controls.Add(pnl7);
            Controls.Add(CancRem);
            Controls.Add(ConfRem);
            Controls.Add(pnl8);
            Controls.Add(pnlPie);
            Controls.Add(lblSeccion);
            Controls.Add(lblTituloPantalla);
            Controls.Add(pnl10);
            Controls.Add(pnl11);
            Controls.Add(lblPaso);
            Controls.Add(pnl12);
            Controls.Add(pnlCabecera);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(23, 37, 44);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RecepcionMercaderiaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Recepción de mercadería";
            FormClosing += RecepcionMercaderiaForm_FormClosing;
            Load += RecepcionMercaderiaForm_Load;
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ClieRem;
        private Label NRem;
        private Label FecRem;
        private Label TranspRem;
        private Label NARem;
        private Label PatenR;
        private ComboBox comboBoxClieR;
        private Panel pnl1;
        private TextBox textBoxNRem;
        private DateTimePicker dateTimePickerFRem;
        private TextBox textBoxTransRem;
        private TextBox textBoxNARem;
        private TextBox As;
        private ListBox Remito;
        private CheckBox checkBoxPalletCliente;
        private Button buttonNuevoPallet;
        private Label labelPalletActual;
        private Panel pnl2;
        private Label SKUREM;
        private Label CantContRem;
        private Label CantRem;
        private TextBox textBoxSKURem;
        private TextBox textBoxCatnCRem;
        private TextBox textBoxCanRem;
        private Button buttonAgregIRem;
        private Label DetMercRRem;
        private Button buttonQuitIRem;
        private ListView listViewRem;
        private Panel pnl3;
        private Panel pnl4;
        private Panel pnl5;
        private Label ObsRem;
        private TextBox textBoxObsRem;
        private Panel pnl6;
        private Panel pnl7;
        private Button CancRem;
        private Button ConfRem;
        private Panel pnl8;
        private Panel pnlPie;
        private Label lblSeccion;
        private Label lblTituloPantalla;
        private Panel pnl10;
        private Panel pnl11;
        private Label lblPaso;
        private Panel pnl12;
        private Panel pnlCabecera;
        private ColumnHeader SkuCodigo;
        private ColumnHeader Descripción;
        private ColumnHeader CantcR;
        private ColumnHeader CantR;
        private ColumnHeader PalletCol;
        private FileSystemWatcher fileSystemWatcher1;
        private ImageList imgFilas;
    }
}
