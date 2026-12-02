namespace UD3_EJ2_WF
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
            this.userControl11 = new UD3_EJ2_BIBLIOTECA.UserControl1();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.gbResultados = new System.Windows.Forms.GroupBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblCodigoRes = new System.Windows.Forms.Label();
            this.lblApellidosRes = new System.Windows.Forms.Label();
            this.lblNombreRes = new System.Windows.Forms.Label();
            this.gbResultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // userControl11
            // 
            this.userControl11.CodigoPostal = "28001";
            this.userControl11.Location = new System.Drawing.Point(47, 107);
            this.userControl11.MaximumSize = new System.Drawing.Size(297, 327);
            this.userControl11.MinimumSize = new System.Drawing.Size(297, 327);
            this.userControl11.Name = "userControl11";
            this.userControl11.Size = new System.Drawing.Size(297, 327);
            this.userControl11.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(58, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "FORMULARIO CLIENTE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombre: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(64, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Apellidos: ";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(131, 54);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 20);
            this.txtNombre.TabIndex = 4;
            // 
            // txtApellidos
            // 
            this.txtApellidos.Location = new System.Drawing.Point(131, 81);
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(100, 20);
            this.txtApellidos.TabIndex = 5;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(47, 446);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(75, 23);
            this.btnEnviar.TabIndex = 6;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // gbResultados
            // 
            this.gbResultados.Controls.Add(this.btnCerrar);
            this.gbResultados.Controls.Add(this.lblCodigoRes);
            this.gbResultados.Controls.Add(this.lblApellidosRes);
            this.gbResultados.Controls.Add(this.lblNombreRes);
            this.gbResultados.Location = new System.Drawing.Point(380, 107);
            this.gbResultados.Name = "gbResultados";
            this.gbResultados.Size = new System.Drawing.Size(250, 210);
            this.gbResultados.TabIndex = 7;
            this.gbResultados.TabStop = false;
            this.gbResultados.Text = "Resultados";
            this.gbResultados.Visible = false;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(22, 145);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // lblCodigoRes
            // 
            this.lblCodigoRes.AutoSize = true;
            this.lblCodigoRes.Location = new System.Drawing.Point(22, 101);
            this.lblCodigoRes.Name = "lblCodigoRes";
            this.lblCodigoRes.Size = new System.Drawing.Size(0, 13);
            this.lblCodigoRes.TabIndex = 2;
            // 
            // lblApellidosRes
            // 
            this.lblApellidosRes.AutoSize = true;
            this.lblApellidosRes.Location = new System.Drawing.Point(22, 68);
            this.lblApellidosRes.Name = "lblApellidosRes";
            this.lblApellidosRes.Size = new System.Drawing.Size(0, 13);
            this.lblApellidosRes.TabIndex = 1;
            // 
            // lblNombreRes
            // 
            this.lblNombreRes.AutoSize = true;
            this.lblNombreRes.Location = new System.Drawing.Point(22, 35);
            this.lblNombreRes.Name = "lblNombreRes";
            this.lblNombreRes.Size = new System.Drawing.Size(0, 13);
            this.lblNombreRes.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 490);
            this.Controls.Add(this.gbResultados);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.txtApellidos);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.userControl11);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbResultados.ResumeLayout(false);
            this.gbResultados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UD3_EJ2_BIBLIOTECA.UserControl1 userControl11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.GroupBox gbResultados;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblCodigoRes;
        private System.Windows.Forms.Label lblApellidosRes;
        private System.Windows.Forms.Label lblNombreRes;
    }
}

