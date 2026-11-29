namespace GrupoE.CumplirOrdenSeleccion
{
    partial class CumplirOrdenSeleccionForm
    {
        private System.ComponentModel.IContainer components = null;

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
            lblOrdenTitulo = new Label();
            lblOrden = new Label();
            pnl1 = new Panel();
            pnl2 = new Panel();
            pnl3 = new Panel();
            lblFechaTitulo = new Label();
            lblFecha = new Label();
            pnl4 = new Panel();
            pnl5 = new Panel();
            pnl6 = new Panel();
            lblMercaderia = new Label();
            lblRecorrido = new Label();
            lvMercaderia = new ListView();
            pnl7 = new Panel();
            pnl8 = new Panel();
            pnl9 = new Panel();
            btnConfirmar = new Button();
            pnl10 = new Panel();
            pnlPie = new Panel();
            lblSeccion = new Label();
            lblTituloPantalla = new Label();
            pnl12 = new Panel();
            pnl13 = new Panel();
            pnl14 = new Panel();
            pnl15 = new Panel();
            lblPaso = new Label();
            pnl16 = new Panel();
            pnlCabecera = new Panel();
            colPosicion = new ColumnHeader();
            colSKU = new ColumnHeader();
            colDescripcion = new ColumnHeader();
            colCantidad = new ColumnHeader();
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
            // lblOrdenTitulo
            // 
            lblOrdenTitulo.Location = new Point(45, 114);
            lblOrdenTitulo.Name = "lblOrdenTitulo";
            lblOrdenTitulo.TabIndex = 100;
            lblOrdenTitulo.AutoSize = true;
            lblOrdenTitulo.BackColor = Color.FromArgb(255, 255, 255);
            lblOrdenTitulo.Font = new Font("Segoe UI", 9F);
            lblOrdenTitulo.ForeColor = Color.FromArgb(88, 102, 108);
            lblOrdenTitulo.Text = "Orden de selección";
            // 
            // lblOrden
            // 
            lblOrden.Location = new Point(42, 134);
            lblOrden.Name = "lblOrden";
            lblOrden.TabIndex = 101;
            lblOrden.AutoSize = true;
            lblOrden.BackColor = Color.FromArgb(255, 255, 255);
            lblOrden.Font = new Font("Bahnschrift", 22F, FontStyle.Bold);
            lblOrden.ForeColor = Color.FromArgb(23, 37, 44);
            lblOrden.Text = "[nro]";
            // 
            // pnl1
            // 
            pnl1.Location = new Point(24, 104);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(5, 84);
            pnl1.TabIndex = 102;
            pnl1.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl2
            // 
            pnl2.Location = new Point(24, 104);
            pnl2.Name = "pnl2";
            pnl2.Size = new Size(418, 84);
            pnl2.TabIndex = 103;
            pnl2.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl3
            // 
            pnl3.Location = new Point(23, 103);
            pnl3.Name = "pnl3";
            pnl3.Size = new Size(420, 86);
            pnl3.TabIndex = 104;
            pnl3.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblFechaTitulo
            // 
            lblFechaTitulo.Location = new Point(477, 114);
            lblFechaTitulo.Name = "lblFechaTitulo";
            lblFechaTitulo.TabIndex = 105;
            lblFechaTitulo.AutoSize = true;
            lblFechaTitulo.BackColor = Color.FromArgb(255, 255, 255);
            lblFechaTitulo.Font = new Font("Segoe UI", 9F);
            lblFechaTitulo.ForeColor = Color.FromArgb(88, 102, 108);
            lblFechaTitulo.Text = "Fecha";
            // 
            // lblFecha
            // 
            lblFecha.Location = new Point(474, 134);
            lblFecha.Name = "lblFecha";
            lblFecha.TabIndex = 106;
            lblFecha.AutoSize = true;
            lblFecha.BackColor = Color.FromArgb(255, 255, 255);
            lblFecha.Font = new Font("Bahnschrift", 22F, FontStyle.Bold);
            lblFecha.ForeColor = Color.FromArgb(23, 37, 44);
            lblFecha.Text = "dd/MM/yy [hoy]";
            // 
            // pnl4
            // 
            pnl4.Location = new Point(456, 104);
            pnl4.Name = "pnl4";
            pnl4.Size = new Size(5, 84);
            pnl4.TabIndex = 107;
            pnl4.BackColor = Color.FromArgb(14, 44, 58);
            // 
            // pnl5
            // 
            pnl5.Location = new Point(456, 104);
            pnl5.Name = "pnl5";
            pnl5.Size = new Size(420, 84);
            pnl5.TabIndex = 108;
            pnl5.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl6
            // 
            pnl6.Location = new Point(455, 103);
            pnl6.Name = "pnl6";
            pnl6.Size = new Size(422, 86);
            pnl6.TabIndex = 109;
            pnl6.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // lblMercaderia
            // 
            lblMercaderia.Location = new Point(41, 212);
            lblMercaderia.Name = "lblMercaderia";
            lblMercaderia.TabIndex = 110;
            lblMercaderia.AutoSize = true;
            lblMercaderia.BackColor = Color.FromArgb(255, 255, 255);
            lblMercaderia.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
            lblMercaderia.ForeColor = Color.FromArgb(23, 37, 44);
            lblMercaderia.Text = "Mercadería a bajar";
            // 
            // lblRecorrido
            // 
            lblRecorrido.Location = new Point(200, 214);
            lblRecorrido.Name = "lblRecorrido";
            lblRecorrido.TabIndex = 111;
            lblRecorrido.AutoSize = true;
            lblRecorrido.BackColor = Color.FromArgb(255, 255, 255);
            lblRecorrido.Font = new Font("Segoe UI", 9F);
            lblRecorrido.ForeColor = Color.FromArgb(88, 102, 108);
            lblRecorrido.Text = "Ordenada según el recorrido del depósito";
            // 
            // lvMercaderia
            // 
            lvMercaderia.Location = new Point(44, 242);
            lvMercaderia.Name = "lvMercaderia";
            lvMercaderia.Size = new Size(812, 280);
            lvMercaderia.TabIndex = 0;
            lvMercaderia.Columns.AddRange(new ColumnHeader[] { colPosicion, colSKU, colDescripcion, colCantidad });
            lvMercaderia.BackColor = Color.White;
            lvMercaderia.BorderStyle = BorderStyle.None;
            lvMercaderia.ForeColor = Color.FromArgb(23, 37, 44);
            lvMercaderia.FullRowSelect = true;
            lvMercaderia.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvMercaderia.SmallImageList = imgFilas;
            lvMercaderia.MultiSelect = false;
            lvMercaderia.UseCompatibleStateImageBehavior = false;
            lvMercaderia.View = View.Details;
            // 
            // pnl7
            // 
            pnl7.Location = new Point(43, 241);
            pnl7.Name = "pnl7";
            pnl7.Size = new Size(814, 282);
            pnl7.TabIndex = 112;
            pnl7.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnl8
            // 
            pnl8.Location = new Point(24, 202);
            pnl8.Name = "pnl8";
            pnl8.Size = new Size(852, 336);
            pnl8.TabIndex = 113;
            pnl8.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // pnl9
            // 
            pnl9.Location = new Point(23, 201);
            pnl9.Name = "pnl9";
            pnl9.Size = new Size(854, 338);
            pnl9.TabIndex = 114;
            pnl9.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(596, 562);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(280, 36);
            btnConfirmar.TabIndex = 1;
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.BackColor = Color.FromArgb(245, 166, 35);
            btnConfirmar.FlatAppearance.BorderColor = Color.FromArgb(214, 138, 10);
            btnConfirmar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 186, 73);
            btnConfirmar.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 138, 10);
            btnConfirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmar.ForeColor = Color.FromArgb(23, 37, 44);
            btnConfirmar.Text = "Confirmar entrega a Preparación";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // pnl10
            // 
            pnl10.Location = new Point(0, 550);
            pnl10.Name = "pnl10";
            pnl10.Size = new Size(900, 1);
            pnl10.TabIndex = 115;
            pnl10.BackColor = Color.FromArgb(205, 199, 186);
            // 
            // pnlPie
            // 
            pnlPie.Location = new Point(0, 550);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(900, 60);
            pnlPie.TabIndex = 116;
            pnlPie.BackColor = Color.FromArgb(255, 255, 255);
            // 
            // lblSeccion
            // 
            lblSeccion.Location = new Point(24, 16);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.TabIndex = 117;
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
            lblTituloPantalla.TabIndex = 118;
            lblTituloPantalla.AutoSize = true;
            lblTituloPantalla.BackColor = Color.FromArgb(14, 44, 58);
            lblTituloPantalla.Font = new Font("Bahnschrift", 19F, FontStyle.Bold);
            lblTituloPantalla.ForeColor = Color.FromArgb(255, 255, 255);
            lblTituloPantalla.Text = "Cumplir orden de selección";
            // 
            // pnl12
            // 
            pnl12.Location = new Point(700, 50);
            pnl12.Name = "pnl12";
            pnl12.Size = new Size(38, 6);
            pnl12.TabIndex = 119;
            pnl12.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl13
            // 
            pnl13.Location = new Point(746, 50);
            pnl13.Name = "pnl13";
            pnl13.Size = new Size(38, 6);
            pnl13.TabIndex = 120;
            pnl13.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnl14
            // 
            pnl14.Location = new Point(792, 50);
            pnl14.Name = "pnl14";
            pnl14.Size = new Size(38, 6);
            pnl14.TabIndex = 121;
            pnl14.BackColor = Color.FromArgb(38, 72, 88);
            // 
            // pnl15
            // 
            pnl15.Location = new Point(838, 50);
            pnl15.Name = "pnl15";
            pnl15.Size = new Size(38, 6);
            pnl15.TabIndex = 122;
            pnl15.BackColor = Color.FromArgb(38, 72, 88);
            // 
            // lblPaso
            // 
            lblPaso.Location = new Point(697, 26);
            lblPaso.Name = "lblPaso";
            lblPaso.TabIndex = 123;
            lblPaso.AutoSize = true;
            lblPaso.BackColor = Color.FromArgb(14, 44, 58);
            lblPaso.Font = new Font("Segoe UI", 9F);
            lblPaso.ForeColor = Color.FromArgb(176, 197, 206);
            lblPaso.Text = "Paso 2 de 4";
            // 
            // pnl16
            // 
            pnl16.Location = new Point(0, 84);
            pnl16.Name = "pnl16";
            pnl16.Size = new Size(900, 4);
            pnl16.TabIndex = 124;
            pnl16.BackColor = Color.FromArgb(245, 166, 35);
            // 
            // pnlCabecera
            // 
            pnlCabecera.Location = new Point(0, 0);
            pnlCabecera.Name = "pnlCabecera";
            pnlCabecera.Size = new Size(900, 84);
            pnlCabecera.TabIndex = 125;
            pnlCabecera.BackColor = Color.FromArgb(14, 44, 58);
            // 
            // colPosicion
            // 
            colPosicion.Text = "Posición";
            colPosicion.Width = 110;
            // 
            // colSKU
            // 
            colSKU.Text = "SKU";
            colSKU.Width = 120;
            // 
            // colDescripcion
            // 
            colDescripcion.Text = "Descripción";
            colDescripcion.Width = 455;
            // 
            // colCantidad
            // 
            colCantidad.Text = "Cantidad";
            colCantidad.Width = 100;
            colCantidad.TextAlign = HorizontalAlignment.Right;
            // 
            // CumplirOrdenSeleccionForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            ClientSize = new Size(900, 610);
            Controls.Add(lblOrdenTitulo);
            Controls.Add(lblOrden);
            Controls.Add(pnl1);
            Controls.Add(pnl2);
            Controls.Add(pnl3);
            Controls.Add(lblFechaTitulo);
            Controls.Add(lblFecha);
            Controls.Add(pnl4);
            Controls.Add(pnl5);
            Controls.Add(pnl6);
            Controls.Add(lblMercaderia);
            Controls.Add(lblRecorrido);
            Controls.Add(lvMercaderia);
            Controls.Add(pnl7);
            Controls.Add(pnl8);
            Controls.Add(pnl9);
            Controls.Add(btnConfirmar);
            Controls.Add(pnl10);
            Controls.Add(pnlPie);
            Controls.Add(lblSeccion);
            Controls.Add(lblTituloPantalla);
            Controls.Add(pnl12);
            Controls.Add(pnl13);
            Controls.Add(pnl14);
            Controls.Add(pnl15);
            Controls.Add(lblPaso);
            Controls.Add(pnl16);
            Controls.Add(pnlCabecera);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(23, 37, 44);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CumplirOrdenSeleccionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cumplir orden de selección";
            Shown += CumplirOrdenSeleccionForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOrdenTitulo;
        private Label lblOrden;
        private Panel pnl1;
        private Panel pnl2;
        private Panel pnl3;
        private Label lblFechaTitulo;
        private Label lblFecha;
        private Panel pnl4;
        private Panel pnl5;
        private Panel pnl6;
        private Label lblMercaderia;
        private Label lblRecorrido;
        private ListView lvMercaderia;
        private Panel pnl7;
        private Panel pnl8;
        private Panel pnl9;
        private Button btnConfirmar;
        private Panel pnl10;
        private Panel pnlPie;
        private Label lblSeccion;
        private Label lblTituloPantalla;
        private Panel pnl12;
        private Panel pnl13;
        private Panel pnl14;
        private Panel pnl15;
        private Label lblPaso;
        private Panel pnl16;
        private Panel pnlCabecera;
        private ColumnHeader colPosicion;
        private ColumnHeader colSKU;
        private ColumnHeader colDescripcion;
        private ColumnHeader colCantidad;
        private ImageList imgFilas;
    }
}
