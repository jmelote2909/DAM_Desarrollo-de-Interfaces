namespace UD3_EJ4_WF
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.gbDatosCliente = new System.Windows.Forms.GroupBox();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.cbDestino = new System.Windows.Forms.ComboBox();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbFechasViaje = new System.Windows.Forms.GroupBox();
            this.userControl11 = new UD3_EJ4_BIBLIOTECA.UserControl1();
            this.btnCargar = new System.Windows.Forms.Button();
            this.btnResetear = new System.Windows.Forms.Button();
            this.gbResumen = new System.Windows.Forms.GroupBox();
            this.lblFechaFinRes = new System.Windows.Forms.Label();
            this.lblFechaInicioRes = new System.Windows.Forms.Label();
            this.lblPrecioRes = new System.Windows.Forms.Label();
            this.lblDestinoRes = new System.Windows.Forms.Label();
            this.lblClienteRes = new System.Windows.Forms.Label();
            this.gbDatosCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            this.gbFechasViaje.SuspendLayout();
            this.gbResumen.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(392, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "FORMULARIO DE REGISTRO DE VIAJE";
            // 
            // gbDatosCliente
            // 
            this.gbDatosCliente.Controls.Add(this.nudPrecio);
            this.gbDatosCliente.Controls.Add(this.cbDestino);
            this.gbDatosCliente.Controls.Add(this.txtCliente);
            this.gbDatosCliente.Controls.Add(this.label4);
            this.gbDatosCliente.Controls.Add(this.label3);
            this.gbDatosCliente.Controls.Add(this.label2);
            this.gbDatosCliente.Location = new System.Drawing.Point(24, 56);
            this.gbDatosCliente.Name = "gbDatosCliente";
            this.gbDatosCliente.Size = new System.Drawing.Size(280, 120);
            this.gbDatosCliente.TabIndex = 1;
            this.gbDatosCliente.TabStop = false;
            this.gbDatosCliente.Text = "Datos del Cliente";
            // 
            // nudPrecio
            // 
            this.nudPrecio.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPrecio.Location = new System.Drawing.Point(85, 83);
            this.nudPrecio.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudPrecio.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.Size = new System.Drawing.Size(175, 20);
            this.nudPrecio.TabIndex = 5;
            this.nudPrecio.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // cbDestino
            // 
            this.cbDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDestino.FormattingEnabled = true;
            this.cbDestino.Items.AddRange(new object[] {
            "Francia",
            "Japón",
            "Italia",
            "Alemania",
            "Estados Unidos"});
            this.cbDestino.Location = new System.Drawing.Point(85, 54);
            this.cbDestino.Name = "cbDestino";
            this.cbDestino.Size = new System.Drawing.Size(175, 21);
            this.cbDestino.TabIndex = 4;
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(85, 26);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(175, 20);
            this.txtCliente.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "PRECIO:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "DESTINO:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "CLIENTE:";
            // 
            // gbFechasViaje
            // 
            this.gbFechasViaje.Controls.Add(this.userControl11);
            this.gbFechasViaje.Location = new System.Drawing.Point(24, 190);
            this.gbFechasViaje.Name = "gbFechasViaje";
            this.gbFechasViaje.Size = new System.Drawing.Size(280, 165);
            this.gbFechasViaje.TabIndex = 2;
            this.gbFechasViaje.TabStop = false;
            this.gbFechasViaje.Text = "Fechas del Viaje";
            // 
            // userControl11
            // 
            this.userControl11.Location = new System.Drawing.Point(12, 22);
            this.userControl11.Name = "userControl11";
            this.userControl11.Size = new System.Drawing.Size(256, 130);
            this.userControl11.TabIndex = 0;
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(24, 372);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(130, 28);
            this.btnCargar.TabIndex = 3;
            this.btnCargar.Text = "Cargar Datos Vuelo";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // btnResetear
            // 
            this.btnResetear.Location = new System.Drawing.Point(174, 372);
            this.btnResetear.Name = "btnResetear";
            this.btnResetear.Size = new System.Drawing.Size(130, 28);
            this.btnResetear.TabIndex = 4;
            this.btnResetear.Text = "Resetear Formulario";
            this.btnResetear.UseVisualStyleBackColor = true;
            this.btnResetear.Click += new System.EventHandler(this.btnResetear_Click);
            // 
            // gbResumen
            // 
            this.gbResumen.Controls.Add(this.lblFechaFinRes);
            this.gbResumen.Controls.Add(this.lblFechaInicioRes);
            this.gbResumen.Controls.Add(this.lblPrecioRes);
            this.gbResumen.Controls.Add(this.lblDestinoRes);
            this.gbResumen.Controls.Add(this.lblClienteRes);
            this.gbResumen.Location = new System.Drawing.Point(340, 110);
            this.gbResumen.Name = "gbResumen";
            this.gbResumen.Size = new System.Drawing.Size(260, 210);
            this.gbResumen.TabIndex = 5;
            this.gbResumen.TabStop = false;
            this.gbResumen.Text = "Resumen del Ticket";
            this.gbResumen.Visible = false;
            // 
            // lblFechaFinRes
            // 
            this.lblFechaFinRes.AutoSize = true;
            this.lblFechaFinRes.Location = new System.Drawing.Point(18, 160);
            this.lblFechaFinRes.Name = "lblFechaFinRes";
            this.lblFechaFinRes.Size = new System.Drawing.Size(0, 13);
            this.lblFechaFinRes.TabIndex = 4;
            // 
            // lblFechaInicioRes
            // 
            this.lblFechaInicioRes.AutoSize = true;
            this.lblFechaInicioRes.Location = new System.Drawing.Point(18, 128);
            this.lblFechaInicioRes.Name = "lblFechaInicioRes";
            this.lblFechaInicioRes.Size = new System.Drawing.Size(0, 13);
            this.lblFechaInicioRes.TabIndex = 3;
            // 
            // lblPrecioRes
            // 
            this.lblPrecioRes.AutoSize = true;
            this.lblPrecioRes.Location = new System.Drawing.Point(18, 96);
            this.lblPrecioRes.Name = "lblPrecioRes";
            this.lblPrecioRes.Size = new System.Drawing.Size(0, 13);
            this.lblPrecioRes.TabIndex = 2;
            // 
            // lblDestinoRes
            // 
            this.lblDestinoRes.AutoSize = true;
            this.lblDestinoRes.Location = new System.Drawing.Point(18, 64);
            this.lblDestinoRes.Name = "lblDestinoRes";
            this.lblDestinoRes.Size = new System.Drawing.Size(0, 13);
            this.lblDestinoRes.TabIndex = 1;
            // 
            // lblClienteRes
            // 
            this.lblClienteRes.AutoSize = true;
            this.lblClienteRes.Location = new System.Drawing.Point(18, 32);
            this.lblClienteRes.Name = "lblClienteRes";
            this.lblClienteRes.Size = new System.Drawing.Size(0, 13);
            this.lblClienteRes.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 430);
            this.Controls.Add(this.gbResumen);
            this.Controls.Add(this.btnResetear);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.gbFechasViaje);
            this.Controls.Add(this.gbDatosCliente);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "VIAJES COMARES";
            this.gbDatosCliente.ResumeLayout(false);
            this.gbDatosCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            this.gbFechasViaje.ResumeLayout(false);
            this.gbResumen.ResumeLayout(false);
            this.gbResumen.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbDatosCliente;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.ComboBox cbDestino;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbFechasViaje;
        private UD3_EJ4_BIBLIOTECA.UserControl1 userControl11;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Button btnResetear;
        private System.Windows.Forms.GroupBox gbResumen;
        private System.Windows.Forms.Label lblFechaFinRes;
        private System.Windows.Forms.Label lblFechaInicioRes;
        private System.Windows.Forms.Label lblPrecioRes;
        private System.Windows.Forms.Label lblDestinoRes;
        private System.Windows.Forms.Label lblClienteRes;
    }
}
