namespace UD1_EJ3_COLORDIALOG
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
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.GBColor = new System.Windows.Forms.GroupBox();
            this.BtnPanel = new System.Windows.Forms.Button();
            this.BtnForm = new System.Windows.Forms.Button();
            this.GBColor.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(95, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "EJEMPLO DE COLOR DIALOGO";
            // 
            // GBColor
            // 
            this.GBColor.Controls.Add(this.BtnForm);
            this.GBColor.Controls.Add(this.BtnPanel);
            this.GBColor.Location = new System.Drawing.Point(98, 81);
            this.GBColor.Name = "GBColor";
            this.GBColor.Size = new System.Drawing.Size(525, 268);
            this.GBColor.TabIndex = 1;
            this.GBColor.TabStop = false;
            this.GBColor.Text = "PANEL DE COLOR";
            // 
            // BtnPanel
            // 
            this.BtnPanel.Location = new System.Drawing.Point(6, 91);
            this.BtnPanel.Name = "BtnPanel";
            this.BtnPanel.Size = new System.Drawing.Size(249, 171);
            this.BtnPanel.TabIndex = 0;
            this.BtnPanel.Text = "COLOR DEL PANEL";
            this.BtnPanel.UseVisualStyleBackColor = true;
            this.BtnPanel.Click += new System.EventHandler(this.BtnPanel_Click);
            // 
            // BtnForm
            // 
            this.BtnForm.Location = new System.Drawing.Point(261, 91);
            this.BtnForm.Name = "BtnForm";
            this.BtnForm.Size = new System.Drawing.Size(258, 171);
            this.BtnForm.TabIndex = 1;
            this.BtnForm.Text = "COLOR DE LA VENTANA";
            this.BtnForm.UseVisualStyleBackColor = true;
            this.BtnForm.Click += new System.EventHandler(this.BtnForm_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.GBColor);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.GBColor.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GBColor;
        private System.Windows.Forms.Button BtnPanel;
        private System.Windows.Forms.Button BtnForm;
    }
}

