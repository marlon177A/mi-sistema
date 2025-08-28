namespace StreamingVentas
{
    partial class UpdateClientForm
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
            this.components = new System.ComponentModel.Container();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.rbNombre = new System.Windows.Forms.RadioButton();
            this.rbTelefono = new System.Windows.Forms.RadioButton();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.Buscar = new System.Windows.Forms.GroupBox();
            this.detalle_del_cliente = new System.Windows.Forms.GroupBox();
            this.btnQuitarPlataforma = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.clbPlataformas = new System.Windows.Forms.CheckedListBox();
            this.dtpVencimiento = new System.Windows.Forms.DateTimePicker();
            this.dtpContratacion = new System.Windows.Forms.DateTimePicker();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.Buscar.SuspendLayout();
            this.detalle_del_cliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(26, 50);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(350, 22);
            this.txtBuscar.TabIndex = 0;
            // 
            // rbNombre
            // 
            this.rbNombre.AutoSize = true;
            this.rbNombre.Checked = true;
            this.rbNombre.Location = new System.Drawing.Point(71, 21);
            this.rbNombre.Name = "rbNombre";
            this.rbNombre.Size = new System.Drawing.Size(74, 20);
            this.rbNombre.TabIndex = 1;
            this.rbNombre.TabStop = true;
            this.rbNombre.Text = "nombre";
            this.rbNombre.UseVisualStyleBackColor = true;
            // 
            // rbTelefono
            // 
            this.rbTelefono.AutoSize = true;
            this.rbTelefono.Location = new System.Drawing.Point(188, 21);
            this.rbTelefono.Name = "rbTelefono";
            this.rbTelefono.Size = new System.Drawing.Size(82, 20);
            this.rbTelefono.TabIndex = 2;
            this.rbTelefono.Text = "Telefono";
            this.rbTelefono.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(412, 50);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // Buscar
            // 
            this.Buscar.Controls.Add(this.txtBuscar);
            this.Buscar.Controls.Add(this.rbNombre);
            this.Buscar.Controls.Add(this.rbTelefono);
            this.Buscar.Controls.Add(this.btnBuscar);
            this.Buscar.Location = new System.Drawing.Point(12, 12);
            this.Buscar.Name = "Buscar";
            this.Buscar.Size = new System.Drawing.Size(538, 108);
            this.Buscar.TabIndex = 4;
            this.Buscar.TabStop = false;
            this.Buscar.Text = "buscar Cliente";
            // 
            // detalle_del_cliente
            // 
            this.detalle_del_cliente.Controls.Add(this.btnQuitarPlataforma);
            this.detalle_del_cliente.Controls.Add(this.btnCancelar);
            this.detalle_del_cliente.Controls.Add(this.btnGuardar);
            this.detalle_del_cliente.Controls.Add(this.clbPlataformas);
            this.detalle_del_cliente.Controls.Add(this.dtpVencimiento);
            this.detalle_del_cliente.Controls.Add(this.dtpContratacion);
            this.detalle_del_cliente.Controls.Add(this.nudPrecio);
            this.detalle_del_cliente.Controls.Add(this.txtTelefono);
            this.detalle_del_cliente.Controls.Add(this.label5);
            this.detalle_del_cliente.Controls.Add(this.label4);
            this.detalle_del_cliente.Controls.Add(this.label3);
            this.detalle_del_cliente.Controls.Add(this.label2);
            this.detalle_del_cliente.Controls.Add(this.txtNombre);
            this.detalle_del_cliente.Controls.Add(this.label1);
            this.detalle_del_cliente.Location = new System.Drawing.Point(556, 26);
            this.detalle_del_cliente.Name = "detalle_del_cliente";
            this.detalle_del_cliente.Size = new System.Drawing.Size(586, 478);
            this.detalle_del_cliente.TabIndex = 5;
            this.detalle_del_cliente.TabStop = false;
            this.detalle_del_cliente.Text = "Detalle del cliente";
            // 
            // btnQuitarPlataforma
            // 
            this.btnQuitarPlataforma.Location = new System.Drawing.Point(339, 7);
            this.btnQuitarPlataforma.Name = "btnQuitarPlataforma";
            this.btnQuitarPlataforma.Size = new System.Drawing.Size(75, 23);
            this.btnQuitarPlataforma.TabIndex = 12;
            this.btnQuitarPlataforma.Text = "Quitar plataforma";
            this.btnQuitarPlataforma.UseVisualStyleBackColor = true;
            this.btnQuitarPlataforma.Click += new System.EventHandler(this.btnQuitarPlataforma_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(95, 245);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(9, 245);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 11;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // clbPlataformas
            // 
            this.clbPlataformas.CheckOnClick = true;
            this.clbPlataformas.FormattingEnabled = true;
            this.clbPlataformas.Items.AddRange(new object[] {
            "NETFLIX",
            "HBO MAX PLATINO",
            "HBO MAX ESTANDAR",
            "DISNEY+ ESTANDAR",
            "DISNEY+ PREMIUM",
            "PRIME VIDEO",
            "PARAMOUNT+",
            "CROUNCHYROLL",
            "IPTV",
            "SPOTIFY",
            "CHAT GPT PLUS INDIVIDUAL(TEAMS)",
            "CHAT GPT COMPARTIDA(TEAMS)",
            "CANVA PRO",
            "CAPCUT PRO",
            "PORNHUB",
            "MOVISTAR PLAY",
            "APPLE TV",
            "APPLE MUSIC",
            "MAGIS TV",
            "GEMINIS PRO",
            "VIKI ",
            "VIX",
            "BRAZZERS"});
            this.clbPlataformas.Location = new System.Drawing.Point(289, 36);
            this.clbPlataformas.Name = "clbPlataformas";
            this.clbPlataformas.Size = new System.Drawing.Size(279, 259);
            this.clbPlataformas.TabIndex = 10;
            this.clbPlataformas.Tag = "";
            this.clbPlataformas.SelectedIndexChanged += new System.EventHandler(this.clbPlataformas_SelectedIndexChanged);
            // 
            // dtpVencimiento
            // 
            this.dtpVencimiento.Location = new System.Drawing.Point(95, 178);
            this.dtpVencimiento.Name = "dtpVencimiento";
            this.dtpVencimiento.Size = new System.Drawing.Size(200, 22);
            this.dtpVencimiento.TabIndex = 9;
            // 
            // dtpContratacion
            // 
            this.dtpContratacion.Location = new System.Drawing.Point(93, 130);
            this.dtpContratacion.Name = "dtpContratacion";
            this.dtpContratacion.Size = new System.Drawing.Size(200, 22);
            this.dtpContratacion.TabIndex = 9;
            // 
            // nudPrecio
            // 
            this.nudPrecio.DecimalPlaces = 2;
            this.nudPrecio.Location = new System.Drawing.Point(71, 88);
            this.nudPrecio.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.Size = new System.Drawing.Size(212, 22);
            this.nudPrecio.TabIndex = 8;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(71, 60);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(212, 22);
            this.txtTelefono.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 32);
            this.label5.TabIndex = 6;
            this.label5.Text = " fecha de\r\nvencimiento";
            this.label5.UseMnemonic = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 48);
            this.label4.TabIndex = 6;
            this.label4.Text = "fecha de\r\ncontratacion \r\n\r\n";
            this.label4.UseMnemonic = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "precio";
            this.label3.UseMnemonic = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Telefono";
            this.label2.UseMnemonic = false;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(71, 32);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(212, 22);
            this.txtNombre.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Nombre";
            this.label1.UseMnemonic = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // dgvResultados
            // 
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultados.Location = new System.Drawing.Point(3, 142);
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.RowHeadersWidth = 51;
            this.dgvResultados.RowTemplate.Height = 24;
            this.dgvResultados.Size = new System.Drawing.Size(547, 293);
            this.dgvResultados.TabIndex = 6;
            this.dgvResultados.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvResultados_CellDoubleClick);
            // 
            // UpdateClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1154, 501);
            this.Controls.Add(this.detalle_del_cliente);
            this.Controls.Add(this.Buscar);
            this.Controls.Add(this.dgvResultados);
            this.Name = "UpdateClientForm";
            this.Text = "UpdateClientForm";
            this.Load += new System.EventHandler(this.UpdateClientForm_Load);
            this.Buscar.ResumeLayout(false);
            this.Buscar.PerformLayout();
            this.detalle_del_cliente.ResumeLayout(false);
            this.detalle_del_cliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.RadioButton rbNombre;
        private System.Windows.Forms.RadioButton rbTelefono;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.GroupBox Buscar;
        private System.Windows.Forms.GroupBox detalle_del_cliente;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpContratacion;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpVencimiento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckedListBox clbPlataformas;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.Button btnQuitarPlataforma;
    }
}