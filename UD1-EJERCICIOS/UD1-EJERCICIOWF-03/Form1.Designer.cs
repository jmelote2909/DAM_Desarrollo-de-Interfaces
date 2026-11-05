namespace UD1_EJERCICIOWF_03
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
            this.lkLblClientesGimnasio = new System.Windows.Forms.LinkLabel();
            this.lkLblActs = new System.Windows.Forms.LinkLabel();
            this.linkLabel3 = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(327, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "GIMNASIO OLIMPIA";
            // 
            // lkLblClientesGimnasio
            // 
            this.lkLblClientesGimnasio.AutoSize = true;
            this.lkLblClientesGimnasio.Location = new System.Drawing.Point(154, 81);
            this.lkLblClientesGimnasio.Name = "lkLblClientesGimnasio";
            this.lkLblClientesGimnasio.Size = new System.Drawing.Size(139, 13);
            this.lkLblClientesGimnasio.TabIndex = 1;
            this.lkLblClientesGimnasio.TabStop = true;
            this.lkLblClientesGimnasio.Text = "CLIENTES DEL GIMNASIO";
            this.lkLblClientesGimnasio.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lkLblClientesGimnasio_LinkClicked);
            // 
            // lkLblActs
            // 
            this.lkLblActs.AutoSize = true;
            this.lkLblActs.Location = new System.Drawing.Point(157, 115);
            this.lkLblActs.Name = "lkLblActs";
            this.lkLblActs.Size = new System.Drawing.Size(150, 13);
            this.lkLblActs.TabIndex = 2;
            this.lkLblActs.TabStop = true;
            this.lkLblActs.Text = "ACTIVIDADES DEPORTIVAS";
            this.lkLblActs.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lkLblActs_LinkClicked);
            // 
            // linkLabel3
            // 
            this.linkLabel3.AutoSize = true;
            this.linkLabel3.Enabled = false;
            this.linkLabel3.Location = new System.Drawing.Point(157, 150);
            this.linkLabel3.Name = "linkLabel3";
            this.linkLabel3.Size = new System.Drawing.Size(126, 13);
            this.linkLabel3.TabIndex = 3;
            this.linkLabel3.TabStop = true;
            this.linkLabel3.Text = "RESERVAR ACTIVIDAD";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.linkLabel3);
            this.Controls.Add(this.lkLblActs);
            this.Controls.Add(this.lkLblClientesGimnasio);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel lkLblClientesGimnasio;
        private System.Windows.Forms.LinkLabel lkLblActs;
        private System.Windows.Forms.LinkLabel linkLabel3;
    }
}

