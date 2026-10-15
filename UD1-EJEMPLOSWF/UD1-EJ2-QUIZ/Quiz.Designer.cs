namespace UD1_EJ2_QUIZ
{
    partial class Quiz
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.NudHours = new System.Windows.Forms.NumericUpDown();
            this.BtnInform = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.RbWindows = new System.Windows.Forms.RadioButton();
            this.RbLinux = new System.Windows.Forms.RadioButton();
            this.RbMac = new System.Windows.Forms.RadioButton();
            this.ChkProgram = new System.Windows.Forms.CheckBox();
            this.ChkDesign = new System.Windows.Forms.CheckBox();
            this.ChkNetWork = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudHours)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Salmon;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(282, 56);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.Location = new System.Drawing.Point(15, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(255, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "MINI ENCUESTA DE INFORMÁTICA";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Salmon;
            this.panel2.Controls.Add(this.BtnInform);
            this.panel2.Controls.Add(this.NudHours);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 278);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(282, 175);
            this.panel2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label2.Location = new System.Drawing.Point(32, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(220, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "HORAS QUE DEDICAS AL PC: ";
            // 
            // NudHours
            // 
            this.NudHours.Location = new System.Drawing.Point(32, 39);
            this.NudHours.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.NudHours.Name = "NudHours";
            this.NudHours.Size = new System.Drawing.Size(148, 22);
            this.NudHours.TabIndex = 2;
            // 
            // BtnInform
            // 
            this.BtnInform.AutoSize = true;
            this.BtnInform.Location = new System.Drawing.Point(32, 68);
            this.BtnInform.Name = "BtnInform";
            this.BtnInform.Size = new System.Drawing.Size(148, 26);
            this.BtnInform.TabIndex = 3;
            this.BtnInform.Text = "GENERAR INFORME";
            this.BtnInform.UseVisualStyleBackColor = true;
            this.BtnInform.Click += new System.EventHandler(this.BtnInform_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.RbMac);
            this.groupBox1.Controls.Add(this.RbLinux);
            this.groupBox1.Controls.Add(this.RbWindows);
            this.groupBox1.Location = new System.Drawing.Point(13, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SISTEMA OPERATIVO";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ChkNetWork);
            this.groupBox2.Controls.Add(this.ChkDesign);
            this.groupBox2.Controls.Add(this.ChkProgram);
            this.groupBox2.Location = new System.Drawing.Point(13, 170);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 100);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ESPECIALIDAD";
            // 
            // RbWindows
            // 
            this.RbWindows.AutoSize = true;
            this.RbWindows.Location = new System.Drawing.Point(7, 22);
            this.RbWindows.Name = "RbWindows";
            this.RbWindows.Size = new System.Drawing.Size(96, 20);
            this.RbWindows.TabIndex = 0;
            this.RbWindows.TabStop = true;
            this.RbWindows.Text = "WINDOWS";
            this.RbWindows.UseVisualStyleBackColor = true;
            // 
            // RbLinux
            // 
            this.RbLinux.AutoSize = true;
            this.RbLinux.Location = new System.Drawing.Point(7, 49);
            this.RbLinux.Name = "RbLinux";
            this.RbLinux.Size = new System.Drawing.Size(66, 20);
            this.RbLinux.TabIndex = 1;
            this.RbLinux.TabStop = true;
            this.RbLinux.Text = "LINUX";
            this.RbLinux.UseVisualStyleBackColor = true;
            // 
            // RbMac
            // 
            this.RbMac.AutoSize = true;
            this.RbMac.Location = new System.Drawing.Point(7, 74);
            this.RbMac.Name = "RbMac";
            this.RbMac.Size = new System.Drawing.Size(79, 20);
            this.RbMac.TabIndex = 2;
            this.RbMac.TabStop = true;
            this.RbMac.Text = "MAC OS";
            this.RbMac.UseVisualStyleBackColor = true;
            this.RbMac.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // ChkProgram
            // 
            this.ChkProgram.AutoSize = true;
            this.ChkProgram.Location = new System.Drawing.Point(7, 22);
            this.ChkProgram.Name = "ChkProgram";
            this.ChkProgram.Size = new System.Drawing.Size(139, 20);
            this.ChkProgram.TabIndex = 0;
            this.ChkProgram.Text = "PROGRAMACIÓN";
            this.ChkProgram.UseVisualStyleBackColor = true;
            this.ChkProgram.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // ChkDesign
            // 
            this.ChkDesign.AutoSize = true;
            this.ChkDesign.Location = new System.Drawing.Point(7, 49);
            this.ChkDesign.Name = "ChkDesign";
            this.ChkDesign.Size = new System.Drawing.Size(142, 20);
            this.ChkDesign.TabIndex = 1;
            this.ChkDesign.Text = "DISEÑO GRÁFICO";
            this.ChkDesign.UseVisualStyleBackColor = true;
            // 
            // ChkNetWork
            // 
            this.ChkNetWork.AutoSize = true;
            this.ChkNetWork.Location = new System.Drawing.Point(7, 74);
            this.ChkNetWork.Name = "ChkNetWork";
            this.ChkNetWork.Size = new System.Drawing.Size(194, 20);
            this.ChkNetWork.TabIndex = 2;
            this.ChkNetWork.Text = "ADMINISTRACIÓN REDES";
            this.ChkNetWork.UseVisualStyleBackColor = true;
            this.ChkNetWork.CheckedChanged += new System.EventHandler(this.ChkNetWork_CheckedChanged);
            // 
            // Quiz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(282, 453);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.MaximumSize = new System.Drawing.Size(300, 500);
            this.MinimumSize = new System.Drawing.Size(300, 500);
            this.Name = "Quiz";
            this.ShowIcon = false;
            this.Text = "MINI ENCUESTA INFORMÁTICA";
            this.Load += new System.EventHandler(this.Quiz_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudHours)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button BtnInform;
        private System.Windows.Forms.NumericUpDown NudHours;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton RbMac;
        private System.Windows.Forms.RadioButton RbLinux;
        private System.Windows.Forms.RadioButton RbWindows;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox ChkNetWork;
        private System.Windows.Forms.CheckBox ChkDesign;
        private System.Windows.Forms.CheckBox ChkProgram;
    }
}

