namespace Programa_Visual
{
    partial class FormAppoint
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAppoint));
            btnBack = new Button();
            CitaMedLogo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnRegisterAppoint = new PictureBox();
            btnCancelAppoint = new PictureBox();
            btnChangeAppoint = new PictureBox();
            selectPatient = new ComboBox();
            selectDoctor = new ComboBox();
            dateAppoint = new DateTimePicker();
            hourAppoint = new DateTimePicker();
            label7 = new Label();
            listAppoint = new ListBox();
            lbPatientnull = new Label();
            lbDoctornull = new Label();
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRegisterAppoint).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelAppoint).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnChangeAppoint).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnBack.Location = new Point(3, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(233, 43);
            btnBack.TabIndex = 1;
            btnBack.Text = "Volver a la pagina principal";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // CitaMedLogo
            // 
            CitaMedLogo.Image = (Image)resources.GetObject("CitaMedLogo.Image");
            CitaMedLogo.Location = new Point(543, 26);
            CitaMedLogo.Name = "CitaMedLogo";
            CitaMedLogo.Size = new Size(300, 200);
            CitaMedLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            CitaMedLogo.TabIndex = 2;
            CitaMedLogo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 42F, FontStyle.Bold);
            label1.Location = new Point(480, 240);
            label1.Name = "label1";
            label1.Size = new Size(453, 68);
            label1.TabIndex = 4;
            label1.Text = "Gestion de Citas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(53, 308);
            label2.Name = "label2";
            label2.Size = new Size(71, 21);
            label2.TabIndex = 6;
            label2.Text = "Paciente ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(377, 308);
            label3.Name = "label3";
            label3.Size = new Size(57, 21);
            label3.TabIndex = 7;
            label3.Text = "Doctor";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(662, 308);
            label4.Name = "label4";
            label4.Size = new Size(98, 21);
            label4.TabIndex = 8;
            label4.Text = "Día de la cita";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(875, 308);
            label5.Name = "label5";
            label5.Size = new Size(109, 21);
            label5.TabIndex = 9;
            label5.Text = "Hora de la cita";
            // 
            // btnRegisterAppoint
            // 
            btnRegisterAppoint.Image = (Image)resources.GetObject("btnRegisterAppoint.Image");
            btnRegisterAppoint.Location = new Point(1096, 159);
            btnRegisterAppoint.Name = "btnRegisterAppoint";
            btnRegisterAppoint.Size = new Size(170, 170);
            btnRegisterAppoint.SizeMode = PictureBoxSizeMode.StretchImage;
            btnRegisterAppoint.TabIndex = 16;
            btnRegisterAppoint.TabStop = false;
            btnRegisterAppoint.Click += btnRegisterAppoint_Click;
            // 
            // btnCancelAppoint
            // 
            btnCancelAppoint.Image = (Image)resources.GetObject("btnCancelAppoint.Image");
            btnCancelAppoint.Location = new Point(1096, 511);
            btnCancelAppoint.Name = "btnCancelAppoint";
            btnCancelAppoint.Size = new Size(170, 170);
            btnCancelAppoint.SizeMode = PictureBoxSizeMode.StretchImage;
            btnCancelAppoint.TabIndex = 17;
            btnCancelAppoint.TabStop = false;
            btnCancelAppoint.Click += btnCancelAppoint_Click;
            // 
            // btnChangeAppoint
            // 
            btnChangeAppoint.Image = (Image)resources.GetObject("btnChangeAppoint.Image");
            btnChangeAppoint.Location = new Point(1096, 335);
            btnChangeAppoint.Name = "btnChangeAppoint";
            btnChangeAppoint.Size = new Size(170, 170);
            btnChangeAppoint.SizeMode = PictureBoxSizeMode.StretchImage;
            btnChangeAppoint.TabIndex = 18;
            btnChangeAppoint.TabStop = false;
            btnChangeAppoint.Click += btnChangeAppoint_Click;
            // 
            // selectPatient
            // 
            selectPatient.BackColor = SystemColors.ScrollBar;
            selectPatient.Font = new Font("Segoe UI", 12F);
            selectPatient.FormattingEnabled = true;
            selectPatient.Location = new Point(53, 339);
            selectPatient.Name = "selectPatient";
            selectPatient.Size = new Size(272, 29);
            selectPatient.TabIndex = 19;
            // 
            // selectDoctor
            // 
            selectDoctor.BackColor = SystemColors.ScrollBar;
            selectDoctor.Font = new Font("Segoe UI", 12F);
            selectDoctor.FormattingEnabled = true;
            selectDoctor.Location = new Point(377, 339);
            selectDoctor.Name = "selectDoctor";
            selectDoctor.Size = new Size(243, 29);
            selectDoctor.TabIndex = 20;
            // 
            // dateAppoint
            // 
            dateAppoint.CalendarFont = new Font("Segoe UI", 12F);
            dateAppoint.Font = new Font("Segoe UI", 12F);
            dateAppoint.Location = new Point(662, 339);
            dateAppoint.Name = "dateAppoint";
            dateAppoint.Size = new Size(200, 29);
            dateAppoint.TabIndex = 21;
            // 
            // hourAppoint
            // 
            hourAppoint.CalendarFont = new Font("Segoe UI", 12F);
            hourAppoint.CustomFormat = "hh:mm tt";
            hourAppoint.Font = new Font("Segoe UI", 12F);
            hourAppoint.Format = DateTimePickerFormat.Custom;
            hourAppoint.Location = new Point(875, 339);
            hourAppoint.Name = "hourAppoint";
            hourAppoint.ShowUpDown = true;
            hourAppoint.Size = new Size(200, 29);
            hourAppoint.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(53, 430);
            label7.Name = "label7";
            label7.Size = new Size(109, 21);
            label7.TabIndex = 23;
            label7.Text = "Lista de Citas";
            // 
            // listAppoint
            // 
            listAppoint.FormattingEnabled = true;
            listAppoint.Location = new Point(55, 454);
            listAppoint.Name = "listAppoint";
            listAppoint.Size = new Size(1020, 229);
            listAppoint.TabIndex = 24;
            listAppoint.SelectedIndexChanged += listAppoint_SelectedIndexChanged;
            // 
            // lbPatientnull
            // 
            lbPatientnull.ForeColor = Color.Red;
            lbPatientnull.Location = new Point(53, 377);
            lbPatientnull.Name = "lbPatientnull";
            lbPatientnull.Size = new Size(234, 53);
            lbPatientnull.TabIndex = 25;
            lbPatientnull.Text = "El campo no puede quedarse vacío";
            lbPatientnull.Visible = false;
            // 
            // lbDoctornull
            // 
            lbDoctornull.ForeColor = Color.Red;
            lbDoctornull.Location = new Point(377, 377);
            lbDoctornull.Name = "lbDoctornull";
            lbDoctornull.Size = new Size(243, 53);
            lbDoctornull.TabIndex = 26;
            lbDoctornull.Text = "El campo no puede quedarse vacío";
            lbDoctornull.Visible = false;
            // 
            // FormAppoint
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lbDoctornull);
            Controls.Add(lbPatientnull);
            Controls.Add(listAppoint);
            Controls.Add(label7);
            Controls.Add(hourAppoint);
            Controls.Add(dateAppoint);
            Controls.Add(selectDoctor);
            Controls.Add(selectPatient);
            Controls.Add(btnChangeAppoint);
            Controls.Add(btnCancelAppoint);
            Controls.Add(btnRegisterAppoint);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CitaMedLogo);
            Controls.Add(btnBack);
            Name = "FormAppoint";
            Size = new Size(1386, 700);
            Load += FormAppoint_Load;
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRegisterAppoint).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnCancelAppoint).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnChangeAppoint).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnBack;
        private PictureBox CitaMedLogo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private PictureBox btnRegisterAppoint;
        private PictureBox pictureBox1;
        private PictureBox btnCancelAppoint;
        private PictureBox btnChangeAppoint;
        private ComboBox selectPatient;
        private ComboBox selectDoctor;
        private DateTimePicker dateAppoint;
        private DateTimePicker hourAppoint;
        private Label label7;
        private ListBox listAppoint;
        private Label lbPatientnull;
        private Label lbDoctornull;
    }
}
