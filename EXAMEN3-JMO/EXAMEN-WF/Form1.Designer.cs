namespace EXAMEN_WF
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
            this.btnMostrarDNI = new System.Windows.Forms.Button();
            this.gbDNI = new System.Windows.Forms.GroupBox();
            this.btnOcultar = new System.Windows.Forms.Button();
            this.lblDNI = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.libraryDNI1 = new EXAMEN_BIBLIOTECA.LibraryDNI();
            this.gbDNI.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(777, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "GIMNASIO DEL PATRONATO DE DEPORTES";
            // 
            // btnMostrarDNI
            // 
            this.btnMostrarDNI.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnMostrarDNI.Location = new System.Drawing.Point(0, 372);
            this.btnMostrarDNI.Name = "btnMostrarDNI";
            this.btnMostrarDNI.Size = new System.Drawing.Size(800, 23);
            this.btnMostrarDNI.TabIndex = 2;
            this.btnMostrarDNI.Text = "MOSTRAR DNI DEL CLIENTE";
            this.btnMostrarDNI.UseVisualStyleBackColor = true;
            this.btnMostrarDNI.Click += new System.EventHandler(this.btnMostrarDNI_Click);
            // 
            // gbDNI
            // 
            this.gbDNI.BackColor = System.Drawing.SystemColors.Info;
            this.gbDNI.Controls.Add(this.btnOcultar);
            this.gbDNI.Controls.Add(this.lblDNI);
            this.gbDNI.Location = new System.Drawing.Point(202, 195);
            this.gbDNI.Name = "gbDNI";
            this.gbDNI.Size = new System.Drawing.Size(371, 131);
            this.gbDNI.TabIndex = 3;
            this.gbDNI.TabStop = false;
            this.gbDNI.Text = "DNI DEL CLIENTE";
            // 
            // btnOcultar
            // 
            this.btnOcultar.Location = new System.Drawing.Point(27, 82);
            this.btnOcultar.Name = "btnOcultar";
            this.btnOcultar.Size = new System.Drawing.Size(75, 23);
            this.btnOcultar.TabIndex = 1;
            this.btnOcultar.Text = "Ocultar";
            this.btnOcultar.UseVisualStyleBackColor = true;
            this.btnOcultar.Click += new System.EventHandler(this.btnOcultar_Click);
            // 
            // lblDNI
            // 
            this.lblDNI.AutoSize = true;
            this.lblDNI.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblDNI.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDNI.Location = new System.Drawing.Point(22, 29);
            this.lblDNI.Name = "lblDNI";
            this.lblDNI.Size = new System.Drawing.Size(70, 25);
            this.lblDNI.TabIndex = 0;
            this.lblDNI.Text = "label2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(197, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(406, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "DNI DE LOS CLIENTES DEL GIMNASIO";
            // 
            // libraryDNI1
            // 
            this.libraryDNI1.Location = new System.Drawing.Point(177, 89);
            this.libraryDNI1.Name = "libraryDNI1";
            this.libraryDNI1.Size = new System.Drawing.Size(396, 80);
            this.libraryDNI1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCoral;
            this.ClientSize = new System.Drawing.Size(800, 395);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gbDNI);
            this.Controls.Add(this.btnMostrarDNI);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.libraryDNI1);
            this.Name = "Form1";
            this.Text = "Gimnasio del Patronato de Deportes";
            this.gbDNI.ResumeLayout(false);
            this.gbDNI.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private EXAMEN_BIBLIOTECA.LibraryDNI libraryDNI1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnMostrarDNI;
        private System.Windows.Forms.GroupBox gbDNI;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnOcultar;
        private System.Windows.Forms.Label lblDNI;
    }
}

