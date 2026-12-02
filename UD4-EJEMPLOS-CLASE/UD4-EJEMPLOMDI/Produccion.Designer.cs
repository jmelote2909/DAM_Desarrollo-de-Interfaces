namespace UD4_EJEMPLOMDI
{
    partial class Produccion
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
            this.mCalendarProd = new System.Windows.Forms.MonthCalendar();
            this.label2 = new System.Windows.Forms.Label();
            this.nudKilos = new System.Windows.Forms.NumericUpDown();
            this.btnAnadir = new System.Windows.Forms.Button();
            this.lbKilos = new System.Windows.Forms.ListBox();
            this.lblTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudKilos)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 35F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(755, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "PRODUCCIÓN DE LA ALMAZARA";
            // 
            // mCalendarProd
            // 
            this.mCalendarProd.Location = new System.Drawing.Point(33, 90);
            this.mCalendarProd.Name = "mCalendarProd";
            this.mCalendarProd.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(271, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "KILOS MOLIDOS: ";
            // 
            // nudKilos
            // 
            this.nudKilos.Location = new System.Drawing.Point(274, 116);
            this.nudKilos.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nudKilos.Name = "nudKilos";
            this.nudKilos.Size = new System.Drawing.Size(120, 20);
            this.nudKilos.TabIndex = 3;
            // 
            // btnAnadir
            // 
            this.btnAnadir.Location = new System.Drawing.Point(441, 116);
            this.btnAnadir.Name = "btnAnadir";
            this.btnAnadir.Size = new System.Drawing.Size(75, 23);
            this.btnAnadir.TabIndex = 4;
            this.btnAnadir.Text = "AÑADIR";
            this.btnAnadir.UseVisualStyleBackColor = true;
            this.btnAnadir.Click += new System.EventHandler(this.btnAnadir_Click);
            // 
            // lbKilos
            // 
            this.lbKilos.FormattingEnabled = true;
            this.lbKilos.Location = new System.Drawing.Point(274, 152);
            this.lbKilos.Name = "lbKilos";
            this.lbKilos.Size = new System.Drawing.Size(242, 95);
            this.lbKilos.TabIndex = 5;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.lblTotal.Location = new System.Drawing.Point(274, 280);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(83, 13);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "TOTAL: 0 KG";
            // 
            // Produccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 525);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lbKilos);
            this.Controls.Add(this.btnAnadir);
            this.Controls.Add(this.nudKilos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.mCalendarProd);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Produccion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Produccion";
            ((System.ComponentModel.ISupportInitialize)(this.nudKilos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MonthCalendar mCalendarProd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudKilos;
        private System.Windows.Forms.Button btnAnadir;
        private System.Windows.Forms.ListBox lbKilos;
        private System.Windows.Forms.Label lblTotal;
    }
}