namespace UD1_EJERCICIOWF_03
{
    partial class ActividadesForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.LvActis = new System.Windows.Forms.ListView();
            this.ListCod = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ListNombre = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ListSala = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ListDescripcion = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(92, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(199, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Actividades Deportivas Gimnasio Olimpia";
            // 
            // LvActis
            // 
            this.LvActis.BackColor = System.Drawing.SystemColors.Info;
            this.LvActis.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ListCod,
            this.ListNombre,
            this.ListSala,
            this.ListDescripcion});
            this.LvActis.FullRowSelect = true;
            this.LvActis.HideSelection = false;
            this.LvActis.Location = new System.Drawing.Point(13, 60);
            this.LvActis.Name = "LvActis";
            this.LvActis.Size = new System.Drawing.Size(775, 336);
            this.LvActis.TabIndex = 1;
            this.LvActis.UseCompatibleStateImageBehavior = false;
            this.LvActis.View = System.Windows.Forms.View.Details;
            // 
            // ListCod
            // 
            this.ListCod.Text = "Código";
            // 
            // ListNombre
            // 
            this.ListNombre.Text = "Nombre";
            // 
            // ListSala
            // 
            this.ListSala.Text = "Sala";
            // 
            // ListDescripcion
            // 
            this.ListDescripcion.Text = "Descripción";
            // 
            // ActividadesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LvActis);
            this.Controls.Add(this.label1);
            this.Name = "ActividadesForm";
            this.Text = "ActividadesForm";
            this.Load += new System.EventHandler(this.ActividadesForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView LvActis;
        private System.Windows.Forms.ColumnHeader ListCod;
        private System.Windows.Forms.ColumnHeader ListNombre;
        private System.Windows.Forms.ColumnHeader ListSala;
        private System.Windows.Forms.ColumnHeader ListDescripcion;
    }
}