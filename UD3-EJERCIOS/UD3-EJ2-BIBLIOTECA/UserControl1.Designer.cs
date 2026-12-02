namespace UD3_EJ2_BIBLIOTECA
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lbCodigos = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbCodigos = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "BUSCAR CODIGO POSTAL";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(26, 49);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(138, 20);
            this.txtCodigo.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(184, 45);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lbCodigos
            // 
            this.lbCodigos.FormattingEnabled = true;
            this.lbCodigos.Location = new System.Drawing.Point(26, 87);
            this.lbCodigos.Name = "lbCodigos";
            this.lbCodigos.Size = new System.Drawing.Size(138, 121);
            this.lbCodigos.TabIndex = 3;
            this.lbCodigos.SelectedIndexChanged += new System.EventHandler(this.lbCodigos_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 238);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "CODIGO POSTAL";
            // 
            // cbCodigos
            // 
            this.cbCodigos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCodigos.FormattingEnabled = true;
            this.cbCodigos.Items.AddRange(new object[] {
            "28001",
            "08001",
            "41001",
            "29001",
            "50001",
            "14900",
            "14007",
            "25002",
            "48031",
            "46052",
            "27018",
            "50301",
            "14790",
            "18907"});
            this.cbCodigos.Location = new System.Drawing.Point(26, 267);
            this.cbCodigos.Name = "cbCodigos";
            this.cbCodigos.Size = new System.Drawing.Size(121, 21);
            this.cbCodigos.TabIndex = 5;
            this.cbCodigos.SelectedIndexChanged += new System.EventHandler(this.cbCodigos_SelectedIndexChanged);
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cbCodigos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbCodigos);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(297, 327);
            this.MinimumSize = new System.Drawing.Size(297, 327);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(297, 327);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.ListBox lbCodigos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbCodigos;
    }
}
