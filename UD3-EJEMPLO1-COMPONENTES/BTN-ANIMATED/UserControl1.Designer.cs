namespace BTN_ANIMATED
{
    partial class UserControl1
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

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAnimator = new System.Windows.Forms.Button();
            this.lblAnimator = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAnimator
            // 
            this.btnAnimator.Location = new System.Drawing.Point(14, 13);
            this.btnAnimator.Name = "btnAnimator";
            this.btnAnimator.Size = new System.Drawing.Size(115, 40);
            this.btnAnimator.TabIndex = 0;
            this.btnAnimator.Text = "ENVIAR DATOS";
            this.btnAnimator.UseVisualStyleBackColor = true;
            this.btnAnimator.Click += new System.EventHandler(this.btnAnimator_Click);
            this.btnAnimator.MouseLeave += new System.EventHandler(this.btnAnimator_MouseLeave);
            this.btnAnimator.MouseHover += new System.EventHandler(this.btnAnimator_MouseHover);
            // 
            // lblAnimator
            // 
            this.lblAnimator.AutoSize = true;
            this.lblAnimator.Location = new System.Drawing.Point(24, 56);
            this.lblAnimator.Name = "lblAnimator";
            this.lblAnimator.Size = new System.Drawing.Size(0, 13);
            this.lblAnimator.TabIndex = 1;
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblAnimator);
            this.Controls.Add(this.btnAnimator);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(149, 77);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAnimator;
        private System.Windows.Forms.Label lblAnimator;
    }
}
