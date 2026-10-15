namespace UD1_EJ1_MOVIES
{
    partial class Movies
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
            this.BtnExit = new System.Windows.Forms.Button();
            this.txtMovie = new System.Windows.Forms.TextBox();
            this.CbMovies = new System.Windows.Forms.ComboBox();
            this.lblMovie = new System.Windows.Forms.Label();
            this.BtnAddMovie = new System.Windows.Forms.Button();
            this.LbMovie = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.Location = new System.Drawing.Point(-1, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(872, 58);
            this.label1.TabIndex = 0;
            this.label1.Text = "LISTADO DE PELÍCULAS DE LOS 80";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // BtnExit
            // 
            this.BtnExit.AutoSize = true;
            this.BtnExit.Location = new System.Drawing.Point(319, 370);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(227, 53);
            this.BtnExit.TabIndex = 1;
            this.BtnExit.Text = "CERRAR APLICACIÓN";
            this.BtnExit.UseVisualStyleBackColor = true;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // txtMovie
            // 
            this.txtMovie.Location = new System.Drawing.Point(183, 101);
            this.txtMovie.Name = "txtMovie";
            this.txtMovie.Size = new System.Drawing.Size(255, 22);
            this.txtMovie.TabIndex = 2;
            // 
            // CbMovies
            // 
            this.CbMovies.FormattingEnabled = true;
            this.CbMovies.Items.AddRange(new object[] {
            "hola",
            "saludo",
            "descpedida"});
            this.CbMovies.Location = new System.Drawing.Point(183, 146);
            this.CbMovies.Name = "CbMovies";
            this.CbMovies.Size = new System.Drawing.Size(255, 24);
            this.CbMovies.TabIndex = 3;
            this.CbMovies.SelectedIndexChanged += new System.EventHandler(this.CbMovies_SelectedIndexChanged);
            // 
            // lblMovie
            // 
            this.lblMovie.AutoSize = true;
            this.lblMovie.Location = new System.Drawing.Point(25, 104);
            this.lblMovie.Name = "lblMovie";
            this.lblMovie.Size = new System.Drawing.Size(79, 16);
            this.lblMovie.TabIndex = 4;
            this.lblMovie.Text = "PELÍCULAS";
            this.lblMovie.Click += new System.EventHandler(this.lblMovie_Click);
            // 
            // BtnAddMovie
            // 
            this.BtnAddMovie.AutoSize = true;
            this.BtnAddMovie.Location = new System.Drawing.Point(28, 146);
            this.BtnAddMovie.Name = "BtnAddMovie";
            this.BtnAddMovie.Size = new System.Drawing.Size(134, 26);
            this.BtnAddMovie.TabIndex = 5;
            this.BtnAddMovie.Text = "AÑADIR PELÍCULA";
            this.BtnAddMovie.UseVisualStyleBackColor = true;
            this.BtnAddMovie.Click += new System.EventHandler(this.BtnAddMovie_Click);
            // 
            // LbMovie
            // 
            this.LbMovie.AutoSize = true;
            this.LbMovie.ForeColor = System.Drawing.Color.Red;
            this.LbMovie.Location = new System.Drawing.Point(180, 187);
            this.LbMovie.Name = "LbMovie";
            this.LbMovie.Size = new System.Drawing.Size(44, 16);
            this.LbMovie.TabIndex = 6;
            this.LbMovie.Text = "label2";
            this.LbMovie.Visible = false;
            // 
            // Quiz2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(876, 446);
            this.Controls.Add(this.LbMovie);
            this.Controls.Add(this.BtnAddMovie);
            this.Controls.Add(this.lblMovie);
            this.Controls.Add(this.CbMovies);
            this.Controls.Add(this.txtMovie);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.label1);
            this.Name = "Quiz2";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnExit;
        private System.Windows.Forms.TextBox txtMovie;
        private System.Windows.Forms.ComboBox CbMovies;
        private System.Windows.Forms.Label lblMovie;
        private System.Windows.Forms.Button BtnAddMovie;
        private System.Windows.Forms.Label LbMovie;
    }
}

