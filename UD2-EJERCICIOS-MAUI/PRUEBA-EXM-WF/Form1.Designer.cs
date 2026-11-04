namespace PRUEBA_EXM_WF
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nupEdad = new System.Windows.Forms.NumericUpDown();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.gpDistancias = new System.Windows.Forms.GroupBox();
            this.rbMedia = new System.Windows.Forms.RadioButton();
            this.rb10km = new System.Windows.Forms.RadioButton();
            this.rb5km = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.cbTalla = new System.Windows.Forms.ComboBox();
            this.chkSocio = new System.Windows.Forms.CheckBox();
            this.btnResumen = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nupEdad)).BeginInit();
            this.gpDistancias.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(201, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "CARRERA PROFESIONAL DE LUCENA";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(45, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Edad";
            // 
            // nupEdad
            // 
            this.nupEdad.Location = new System.Drawing.Point(114, 119);
            this.nupEdad.Maximum = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.nupEdad.Minimum = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nupEdad.Name = "nupEdad";
            this.nupEdad.Size = new System.Drawing.Size(120, 20);
            this.nupEdad.TabIndex = 3;
            this.nupEdad.Value = new decimal(new int[] {
            14,
            0,
            0,
            0});
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(114, 85);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(533, 20);
            this.txtNombre.TabIndex = 4;
            // 
            // gpDistancias
            // 
            this.gpDistancias.Controls.Add(this.rbMedia);
            this.gpDistancias.Controls.Add(this.rb10km);
            this.gpDistancias.Controls.Add(this.rb5km);
            this.gpDistancias.Location = new System.Drawing.Point(48, 186);
            this.gpDistancias.Name = "gpDistancias";
            this.gpDistancias.Size = new System.Drawing.Size(635, 77);
            this.gpDistancias.TabIndex = 5;
            this.gpDistancias.TabStop = false;
            this.gpDistancias.Text = "DISTANCIAS";
            // 
            // rbMedia
            // 
            this.rbMedia.AutoSize = true;
            this.rbMedia.Location = new System.Drawing.Point(456, 35);
            this.rbMedia.Name = "rbMedia";
            this.rbMedia.Size = new System.Drawing.Size(143, 17);
            this.rbMedia.TabIndex = 2;
            this.rbMedia.TabStop = true;
            this.rbMedia.Text = "MEDIA MARATON (18€)";
            this.rbMedia.UseVisualStyleBackColor = true;
            // 
            // rb10km
            // 
            this.rb10km.AutoSize = true;
            this.rb10km.Location = new System.Drawing.Point(283, 35);
            this.rb10km.Name = "rb10km";
            this.rb10km.Size = new System.Drawing.Size(80, 17);
            this.rb10km.TabIndex = 1;
            this.rb10km.TabStop = true;
            this.rb10km.Text = "10KM (12€)";
            this.rb10km.UseVisualStyleBackColor = true;
            // 
            // rb5km
            // 
            this.rb5km.AutoSize = true;
            this.rb5km.Location = new System.Drawing.Point(41, 35);
            this.rb5km.Name = "rb5km";
            this.rb5km.Size = new System.Drawing.Size(68, 17);
            this.rb5km.TabIndex = 0;
            this.rb5km.TabStop = true;
            this.rb5km.Text = "5KM (8€)";
            this.rb5km.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(48, 288);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "TALLA CAMISETA";
            // 
            // cbTalla
            // 
            this.cbTalla.FormattingEnabled = true;
            this.cbTalla.Items.AddRange(new object[] {
            "S",
            "M",
            "L",
            "XL"});
            this.cbTalla.Location = new System.Drawing.Point(161, 279);
            this.cbTalla.Name = "cbTalla";
            this.cbTalla.Size = new System.Drawing.Size(285, 21);
            this.cbTalla.TabIndex = 7;
            // 
            // chkSocio
            // 
            this.chkSocio.AutoSize = true;
            this.chkSocio.Location = new System.Drawing.Point(45, 341);
            this.chkSocio.Name = "chkSocio";
            this.chkSocio.Size = new System.Drawing.Size(202, 17);
            this.chkSocio.TabIndex = 8;
            this.chkSocio.Text = "SOCIO DEL CLUB ATLETISMO (-3€)";
            this.chkSocio.UseVisualStyleBackColor = true;
            // 
            // btnResumen
            // 
            this.btnResumen.Location = new System.Drawing.Point(12, 396);
            this.btnResumen.Name = "btnResumen";
            this.btnResumen.Size = new System.Drawing.Size(298, 71);
            this.btnResumen.TabIndex = 9;
            this.btnResumen.Text = "VER RESUMEN";
            this.btnResumen.UseVisualStyleBackColor = true;
            this.btnResumen.Click += new System.EventHandler(this.btnResumen_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(490, 396);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(298, 71);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "GUARDAR INSCRIPCION";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnResumen);
            this.Controls.Add(this.chkSocio);
            this.Controls.Add(this.cbTalla);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.gpDistancias);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.nupEdad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(816, 559);
            this.MinimumSize = new System.Drawing.Size(816, 559);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nupEdad)).EndInit();
            this.gpDistancias.ResumeLayout(false);
            this.gpDistancias.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nupEdad;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.GroupBox gpDistancias;
        private System.Windows.Forms.RadioButton rb10km;
        private System.Windows.Forms.RadioButton rb5km;
        private System.Windows.Forms.RadioButton rbMedia;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbTalla;
        private System.Windows.Forms.CheckBox chkSocio;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnGuardar;
    }
}

