namespace Cafeteria
{
    partial class frmPedidos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbPedir = new GroupBox();
            pnlDatosProd = new FlowLayoutPanel();
            lblProducto = new Label();
            cmbProducto = new ComboBox();
            lblPrecioUnitario = new Label();
            txtPrecio = new TextBox();
            lblCantidad = new Label();
            numCantidad = new NumericUpDown();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnVaciar = new Button();
            chkLlevar = new CheckBox();
            dgvPedidos = new DataGridView();
            label1 = new Label();
            lblTotal = new Label();
            gbPedir.SuspendLayout();
            pnlDatosProd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).BeginInit();
            SuspendLayout();
            // 
            // gbPedir
            // 
            gbPedir.Controls.Add(pnlDatosProd);
            gbPedir.Controls.Add(flowLayoutPanel1);
            gbPedir.Controls.Add(chkLlevar);
            gbPedir.Location = new Point(12, 35);
            gbPedir.Name = "gbPedir";
            gbPedir.Size = new Size(255, 192);
            gbPedir.TabIndex = 0;
            gbPedir.TabStop = false;
            // 
            // pnlDatosProd
            // 
            pnlDatosProd.Controls.Add(lblProducto);
            pnlDatosProd.Controls.Add(cmbProducto);
            pnlDatosProd.Controls.Add(lblPrecioUnitario);
            pnlDatosProd.Controls.Add(txtPrecio);
            pnlDatosProd.Controls.Add(lblCantidad);
            pnlDatosProd.Controls.Add(numCantidad);
            pnlDatosProd.Location = new Point(18, 22);
            pnlDatosProd.Name = "pnlDatosProd";
            pnlDatosProd.Size = new Size(210, 83);
            pnlDatosProd.TabIndex = 6;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(3, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(56, 15);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto";
            lblProducto.Click += label1_Click;
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.Location = new Point(65, 3);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(121, 23);
            cmbProducto.TabIndex = 1;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            // 
            // lblPrecioUnitario
            // 
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Location = new Point(3, 29);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(85, 15);
            lblPrecioUnitario.TabIndex = 2;
            lblPrecioUnitario.Text = "Precio Unitario";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(94, 32);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.ReadOnly = true;
            txtPrecio.Size = new Size(92, 23);
            txtPrecio.TabIndex = 6;
            txtPrecio.TextChanged += txtPrecio_TextChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(3, 58);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad";
            // 
            // numCantidad
            // 
            numCantidad.Location = new Point(64, 61);
            numCantidad.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(120, 23);
            numCantidad.TabIndex = 7;
            numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnAgregar);
            flowLayoutPanel1.Controls.Add(btnEliminar);
            flowLayoutPanel1.Controls.Add(btnVaciar);
            flowLayoutPanel1.Location = new Point(18, 145);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(213, 31);
            flowLayoutPanel1.TabIndex = 5;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(3, 3);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(65, 23);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(74, 3);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(65, 23);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnVaciar
            // 
            btnVaciar.Location = new Point(145, 3);
            btnVaciar.Name = "btnVaciar";
            btnVaciar.Size = new Size(65, 23);
            btnVaciar.TabIndex = 2;
            btnVaciar.Text = "Vaciar";
            btnVaciar.UseVisualStyleBackColor = true;
            btnVaciar.Click += btnVaciar_Click;
            // 
            // chkLlevar
            // 
            chkLlevar.AutoSize = true;
            chkLlevar.Location = new Point(17, 111);
            chkLlevar.Name = "chkLlevar";
            chkLlevar.Size = new Size(178, 19);
            chkLlevar.TabIndex = 4;
            chkLlevar.Text = "Para llevar ( + $5 por pedido)";
            chkLlevar.UseVisualStyleBackColor = true;
            chkLlevar.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // dgvPedidos
            // 
            dgvPedidos.AllowUserToAddRows = false;
            dgvPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidos.Location = new Point(296, 62);
            dgvPedidos.Name = "dgvPedidos";
            dgvPedidos.ReadOnly = true;
            dgvPedidos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidos.Size = new Size(356, 117);
            dgvPedidos.TabIndex = 1;
            dgvPedidos.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(296, 44);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 2;
            label1.Text = "Pedidos registrados";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(520, 237);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(69, 15);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total : $0.00";
            lblTotal.Click += lblTotal_Click;
            // 
            // frmPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(727, 311);
            Controls.Add(lblTotal);
            Controls.Add(label1);
            Controls.Add(dgvPedidos);
            Controls.Add(gbPedir);
            Name = "frmPedidos";
            Text = "Pedidos Cafetería";
            gbPedir.ResumeLayout(false);
            gbPedir.PerformLayout();
            pnlDatosProd.ResumeLayout(false);
            pnlDatosProd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedidos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbPedir;
        private Label lblPrecioUnitario;
        private ComboBox cmbProducto;
        private Label lblProducto;
        private CheckBox chkLlevar;
        private Label lblCantidad;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnVaciar;
        private FlowLayoutPanel pnlDatosProd;
        private TextBox txtPrecio;
        private DataGridView dgvPedidos;
        private Label label1;
        private Label lblTotal;
        private NumericUpDown numCantidad;
    }
}
