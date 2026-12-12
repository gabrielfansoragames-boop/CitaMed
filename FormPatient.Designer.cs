namespace Programa_Visual
{
    partial class FormPatient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPatient));
            btnBack = new Button();
            CitaMedLogo = new PictureBox();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtPhone = new MaskedTextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            txtDocument = new MaskedTextBox();
            label6 = new Label();
            dateBirthday = new DateTimePicker();
            label7 = new Label();
            listPatients = new ListBox();
            btnRegisterPatient = new PictureBox();
            lbPhone = new Label();
            lbEmail = new Label();
            lbDocument = new Label();
            lbPhonenull = new Label();
            lbEmailnull = new Label();
            lbDocumentnull = new Label();
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRegisterPatient).BeginInit();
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
            CitaMedLogo.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 42F, FontStyle.Bold);
            label1.Location = new Point(420, 240);
            label1.Name = "label1";
            label1.Size = new Size(562, 68);
            label1.TabIndex = 3;
            label1.Text = "Gestion de Pacientes";
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.ScrollBar;
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.Location = new Point(53, 342);
            txtName.Name = "txtName";
            txtName.Size = new Size(262, 29);
            txtName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(53, 318);
            label2.Name = "label2";
            label2.Size = new Size(262, 21);
            label2.TabIndex = 4;
            label2.Text = "Nombre(s) y Apellido(s) del paciente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(331, 318);
            label3.Name = "label3";
            label3.Size = new Size(68, 21);
            label3.TabIndex = 5;
            label3.Text = "Teléfono";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = SystemColors.ScrollBar;
            txtPhone.Font = new Font("Segoe UI", 12F);
            txtPhone.Location = new Point(331, 342);
            txtPhone.Mask = "000-000-0000";
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(141, 29);
            txtPhone.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(508, 318);
            label4.Name = "label4";
            label4.Size = new Size(138, 21);
            label4.TabIndex = 7;
            label4.Text = "Correo Electrónico";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.ScrollBar;
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.Location = new Point(508, 342);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(262, 29);
            txtEmail.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(787, 318);
            label5.Name = "label5";
            label5.Size = new Size(181, 21);
            label5.TabIndex = 9;
            label5.Text = "Documento de Identidad";
            // 
            // txtDocument
            // 
            txtDocument.BackColor = SystemColors.ScrollBar;
            txtDocument.Font = new Font("Segoe UI", 12F);
            txtDocument.Location = new Point(787, 342);
            txtDocument.Mask = "99999999999999999999999999";
            txtDocument.Name = "txtDocument";
            txtDocument.Size = new Size(181, 29);
            txtDocument.TabIndex = 10;
            txtDocument.ValidatingType = typeof(int);
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(988, 318);
            label6.Name = "label6";
            label6.Size = new Size(155, 21);
            label6.TabIndex = 11;
            label6.Text = "Fecha de Nacimiento";
            // 
            // dateBirthday
            // 
            dateBirthday.CalendarFont = new Font("Segoe UI", 12F);
            dateBirthday.CalendarMonthBackground = SystemColors.ScrollBar;
            dateBirthday.Font = new Font("Segoe UI", 12F);
            dateBirthday.Location = new Point(988, 342);
            dateBirthday.Name = "dateBirthday";
            dateBirthday.Size = new Size(283, 29);
            dateBirthday.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(53, 406);
            label7.Name = "label7";
            label7.Size = new Size(145, 21);
            label7.TabIndex = 13;
            label7.Text = "Lista de Pacientes";
            // 
            // listPatients
            // 
            listPatients.FormattingEnabled = true;
            listPatients.Location = new Point(53, 432);
            listPatients.Name = "listPatients";
            listPatients.Size = new Size(929, 259);
            listPatients.TabIndex = 14;
            // 
            // btnRegisterPatient
            // 
            btnRegisterPatient.Image = (Image)resources.GetObject("btnRegisterPatient.Image");
            btnRegisterPatient.Location = new Point(1004, 432);
            btnRegisterPatient.Name = "btnRegisterPatient";
            btnRegisterPatient.Size = new Size(267, 259);
            btnRegisterPatient.SizeMode = PictureBoxSizeMode.StretchImage;
            btnRegisterPatient.TabIndex = 15;
            btnRegisterPatient.TabStop = false;
            btnRegisterPatient.Click += pictureBox1_Click;
            // 
            // lbPhone
            // 
            lbPhone.ForeColor = Color.Red;
            lbPhone.Location = new Point(331, 374);
            lbPhone.Name = "lbPhone";
            lbPhone.Size = new Size(141, 53);
            lbPhone.TabIndex = 16;
            lbPhone.Text = "El Teléfono ingresado ya pertenece a un paciente registrado";
            lbPhone.Visible = false;
            // 
            // lbEmail
            // 
            lbEmail.ForeColor = Color.Red;
            lbEmail.Location = new Point(508, 376);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(262, 53);
            lbEmail.TabIndex = 17;
            lbEmail.Text = "El Correo Electrónico ingresado ya pertenece a un paciente registrado";
            lbEmail.Visible = false;
            // 
            // lbDocument
            // 
            lbDocument.ForeColor = Color.Red;
            lbDocument.Location = new Point(787, 376);
            lbDocument.Name = "lbDocument";
            lbDocument.Size = new Size(181, 53);
            lbDocument.TabIndex = 18;
            lbDocument.Text = "El Documento de Identidad ingresado ya pertenece a un paciente registrado";
            lbDocument.Visible = false;
            // 
            // lbPhonenull
            // 
            lbPhonenull.ForeColor = Color.Red;
            lbPhonenull.Location = new Point(331, 374);
            lbPhonenull.Name = "lbPhonenull";
            lbPhonenull.Size = new Size(141, 53);
            lbPhonenull.TabIndex = 19;
            lbPhonenull.Text = "El campo no puede quedarse vacío o incompleto";
            lbPhonenull.Visible = false;
            // 
            // lbEmailnull
            // 
            lbEmailnull.ForeColor = Color.Red;
            lbEmailnull.Location = new Point(508, 374);
            lbEmailnull.Name = "lbEmailnull";
            lbEmailnull.Size = new Size(141, 53);
            lbEmailnull.TabIndex = 20;
            lbEmailnull.Text = "El campo no puede quedarse vacío";
            lbEmailnull.Visible = false;
            // 
            // lbDocumentnull
            // 
            lbDocumentnull.ForeColor = Color.Red;
            lbDocumentnull.Location = new Point(787, 374);
            lbDocumentnull.Name = "lbDocumentnull";
            lbDocumentnull.Size = new Size(141, 53);
            lbDocumentnull.TabIndex = 21;
            lbDocumentnull.Text = "El campo no puede quedarse vacío";
            lbDocumentnull.Visible = false;
            // 
            // FormPatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lbDocumentnull);
            Controls.Add(lbEmailnull);
            Controls.Add(lbPhonenull);
            Controls.Add(lbDocument);
            Controls.Add(lbEmail);
            Controls.Add(lbPhone);
            Controls.Add(btnRegisterPatient);
            Controls.Add(listPatients);
            Controls.Add(label7);
            Controls.Add(dateBirthday);
            Controls.Add(label6);
            Controls.Add(txtDocument);
            Controls.Add(label5);
            Controls.Add(txtEmail);
            Controls.Add(label4);
            Controls.Add(txtPhone);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(CitaMedLogo);
            Controls.Add(btnBack);
            Name = "FormPatient";
            Size = new Size(1386, 700);
            Load += FormPatient_Load;
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRegisterPatient).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnBack;
        private PictureBox CitaMedLogo;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private Label label3;
        private MaskedTextBox txtPhone;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private MaskedTextBox txtDocument;
        private Label label6;
        private DateTimePicker dateBirthday;
        private Label label7;
        private ListBox listPatients;
        private PictureBox btnRegisterPatient;
        private Label lbPhone;
        private Label lbEmail;
        private Label lbDocument;
        private Label lbPhonenull;
        private Label lbEmailnull;
        private Label lbDocumentnull;
    }
}
