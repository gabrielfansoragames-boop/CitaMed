namespace Programa_Visual
{
    partial class CitaMed
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CitaMed));
            btnPatients = new PictureBox();
            btnDoctor = new PictureBox();
            btnAppoint = new PictureBox();
            CitaMedLogo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)btnPatients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnDoctor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnAppoint).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).BeginInit();
            SuspendLayout();
            // 
            // btnPatients
            // 
            btnPatients.Image = (Image)resources.GetObject("btnPatients.Image");
            btnPatients.Location = new Point(478, 400);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(400, 210);
            btnPatients.SizeMode = PictureBoxSizeMode.StretchImage;
            btnPatients.TabIndex = 0;
            btnPatients.TabStop = false;
            btnPatients.Click += btnPatients_Click;
            // 
            // btnDoctor
            // 
            btnDoctor.Image = (Image)resources.GetObject("btnDoctor.Image");
            btnDoctor.Location = new Point(925, 400);
            btnDoctor.Name = "btnDoctor";
            btnDoctor.Size = new Size(400, 210);
            btnDoctor.SizeMode = PictureBoxSizeMode.StretchImage;
            btnDoctor.TabIndex = 1;
            btnDoctor.TabStop = false;
            btnDoctor.Click += btnDoctor_Click;
            // 
            // btnAppoint
            // 
            btnAppoint.Image = (Image)resources.GetObject("btnAppoint.Image");
            btnAppoint.Location = new Point(33, 400);
            btnAppoint.Name = "btnAppoint";
            btnAppoint.Size = new Size(400, 210);
            btnAppoint.SizeMode = PictureBoxSizeMode.StretchImage;
            btnAppoint.TabIndex = 2;
            btnAppoint.TabStop = false;
            btnAppoint.Click += btnAppoint_Click;
            // 
            // CitaMedLogo
            // 
            CitaMedLogo.Image = (Image)resources.GetObject("CitaMedLogo.Image");
            CitaMedLogo.Location = new Point(543, 26);
            CitaMedLogo.Name = "CitaMedLogo";
            CitaMedLogo.Size = new Size(300, 200);
            CitaMedLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            CitaMedLogo.TabIndex = 3;
            CitaMedLogo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Book Antiqua", 42F, FontStyle.Bold);
            label1.Location = new Point(420, 240);
            label1.Name = "label1";
            label1.Size = new Size(606, 70);
            label1.TabIndex = 4;
            label1.Text = "Bienvenido a CitaMed";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 32F);
            label2.Location = new Point(170, 320);
            label2.Name = "label2";
            label2.Size = new Size(1065, 59);
            label2.TabIndex = 5;
            label2.Text = "Seleccione el módulo al que desea acceder con un click";
            // 
            // CitaMed
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 661);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CitaMedLogo);
            Controls.Add(btnAppoint);
            Controls.Add(btnDoctor);
            Controls.Add(btnPatients);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "CitaMed";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CitaMed Principal";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)btnPatients).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnDoctor).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnAppoint).EndInit();
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox btnPatients;
        private PictureBox btnDoctor;
        private PictureBox btnAppoint;
        private PictureBox CitaMedLogo;
        private Label label1;
        private Label label2;
    }
}
