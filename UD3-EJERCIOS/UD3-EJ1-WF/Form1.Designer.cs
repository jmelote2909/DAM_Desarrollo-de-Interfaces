namespace UD3_EJ1_WF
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
            this.userControl = new UD3_EJ1_BIBLIOTECA.UserControl1();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // userControl
            // 
            this.userControl.Contrasena = "";
            this.userControl.Location = new System.Drawing.Point(59, 46);
            this.userControl.Name = "userControl";
            this.userControl.Nombre = "";
            this.userControl.Size = new System.Drawing.Size(260, 142);
            this.userControl.TabIndex = 0;
            this.userControl.Leave += new System.EventHandler(this.userControl_Leave);
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(59, 251);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(229, 87);
            this.btnEnviar.TabIndex = 1;
            this.btnEnviar.Text = "ENVIAR FORMULARIO";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.userControl);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private UD3_EJ1_BIBLIOTECA.UserControl1 userControl;
        private System.Windows.Forms.Button btnEnviar;
    }
}

