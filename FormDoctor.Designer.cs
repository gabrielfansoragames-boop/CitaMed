namespace Programa_Visual
{
    partial class FormDoctor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDoctor));
            btnBack = new Button();
            CitaMedLogo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            txtPhone = new MaskedTextBox();
            label3 = new Label();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            txtDocument = new MaskedTextBox();
            label6 = new Label();
            txtArea = new TextBox();
            label7 = new Label();
            listDoctors = new ListBox();
            btnRegisterDoctor = new PictureBox();
            lbPhone = new Label();
            lbEmail = new Label();
            lbDocument = new Label();
            lbPhonenull = new Label();
            lbEmailnull = new Label();
            lbDocumentnull = new Label();
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRegisterDoctor).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnBack.Location = new Point(3, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(233, 43);
            btnBack.TabIndex = 0;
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
            CitaMedLogo.TabIndex = 1;
            CitaMedLogo.TabStop = false;
            CitaMedLogo.Click += CitaMedLogo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 42F, FontStyle.Bold);
            label1.Location = new Point(420, 240);
            label1.Name = "label1";
            label1.Size = new Size(550, 68);
            label1.TabIndex = 4;
            label1.Text = "Gestion de Doctores";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(53, 308);
            label2.Name = "label2";
            label2.Size = new Size(249, 21);
            label2.TabIndex = 5;
            label2.Text = "Nombre(s) y Apellido(s) del doctor";
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.ScrollBar;
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.Location = new Point(53, 332);
            txtName.Name = "txtName";
            txtName.Size = new Size(262, 29);
            txtName.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = SystemColors.ScrollBar;
            txtPhone.Font = new Font("Segoe UI", 12F);
            txtPhone.Location = new Point(368, 332);
            txtPhone.Mask = "000-000-0000";
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(141, 29);
            txtPhone.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(368, 308);
            label3.Name = "label3";
            label3.Size = new Size(68, 21);
            label3.TabIndex = 9;
            label3.Text = "Teléfono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(563, 308);
            label4.Name = "label4";
            label4.Size = new Size(138, 21);
            label4.TabIndex = 10;
            label4.Text = "Correo Electrónico";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.ScrollBar;
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.Location = new Point(563, 332);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(262, 29);
            txtEmail.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(858, 308);
            label5.Name = "label5";
            label5.Size = new Size(140, 21);
            label5.TabIndex = 12;
            label5.Text = "Cédula Profesional";
            // 
            // txtDocument
            // 
            txtDocument.BackColor = SystemColors.ScrollBar;
            txtDocument.Font = new Font("Segoe UI", 12F);
            txtDocument.Location = new Point(858, 332);
            txtDocument.Mask = "99999999999999999999999999";
            txtDocument.Name = "txtDocument";
            txtDocument.Size = new Size(181, 29);
            txtDocument.TabIndex = 13;
            txtDocument.ValidatingType = typeof(int);
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(1063, 308);
            label6.Name = "label6";
            label6.Size = new Size(95, 21);
            label6.TabIndex = 14;
            label6.Text = "Especialidad";
            // 
            // txtArea
            // 
            txtArea.BackColor = SystemColors.ScrollBar;
            txtArea.Font = new Font("Segoe UI", 12F);
            txtArea.Location = new Point(1063, 332);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(262, 29);
            txtArea.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(53, 402);
            label7.Name = "label7";
            label7.Size = new Size(140, 21);
            label7.TabIndex = 16;
            label7.Text = "Lista de Doctores";
            // 
            // listDoctors
            // 
            listDoctors.FormattingEnabled = true;
            listDoctors.Location = new Point(53, 426);
            listDoctors.Name = "listDoctors";
            listDoctors.Size = new Size(929, 259);
            listDoctors.TabIndex = 17;
            // 
            // btnRegisterDoctor
            // 
            btnRegisterDoctor.Image = (Image)resources.GetObject("btnRegisterDoctor.Image");
            btnRegisterDoctor.Location = new Point(1003, 426);
            btnRegisterDoctor.Name = "btnRegisterDoctor";
            btnRegisterDoctor.Size = new Size(267, 259);
            btnRegisterDoctor.SizeMode = PictureBoxSizeMode.StretchImage;
            btnRegisterDoctor.TabIndex = 18;
            btnRegisterDoctor.TabStop = false;
            btnRegisterDoctor.Click += pictureBox1_Click;
            // 
            // lbPhone
            // 
            lbPhone.ForeColor = Color.Red;
            lbPhone.Location = new Point(368, 364);
            lbPhone.Name = "lbPhone";
            lbPhone.Size = new Size(141, 53);
            lbPhone.TabIndex = 19;
            lbPhone.Text = "El Teléfono ingresado ya pertenece a un doctor registrado";
            lbPhone.Visible = false;
            // 
            // lbEmail
            // 
            lbEmail.ForeColor = Color.Red;
            lbEmail.Location = new Point(563, 364);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(262, 53);
            lbEmail.TabIndex = 20;
            lbEmail.Text = "El Correo Electrónico ingresado ya pertenece a un doctor registrado";
            lbEmail.Visible = false;
            // 
            // lbDocument
            // 
            lbDocument.ForeColor = Color.Red;
            lbDocument.Location = new Point(858, 364);
            lbDocument.Name = "lbDocument";
            lbDocument.Size = new Size(181, 53);
            lbDocument.TabIndex = 21;
            lbDocument.Text = "El Documento de Identidad ingresado ya pertenece a un doctor registrado";
            lbDocument.Visible = false;
            // 
            // lbPhonenull
            // 
            lbPhonenull.ForeColor = Color.Red;
            lbPhonenull.Location = new Point(368, 364);
            lbPhonenull.Name = "lbPhonenull";
            lbPhonenull.Size = new Size(141, 53);
            lbPhonenull.TabIndex = 22;
            lbPhonenull.Text = "El campo no puede quedarse vacío o incompleto";
            lbPhonenull.Visible = false;
            // 
            // lbEmailnull
            // 
            lbEmailnull.ForeColor = Color.Red;
            lbEmailnull.Location = new Point(563, 364);
            lbEmailnull.Name = "lbEmailnull";
            lbEmailnull.Size = new Size(141, 53);
            lbEmailnull.TabIndex = 23;
            lbEmailnull.Text = "El campo no puede quedarse vacío";
            lbEmailnull.Visible = false;
            // 
            // lbDocumentnull
            // 
            lbDocumentnull.ForeColor = Color.Red;
            lbDocumentnull.Location = new Point(858, 364);
            lbDocumentnull.Name = "lbDocumentnull";
            lbDocumentnull.Size = new Size(141, 53);
            lbDocumentnull.TabIndex = 24;
            lbDocumentnull.Text = "El campo no puede quedarse vacío";
            lbDocumentnull.Visible = false;
            // 
            // FormDoctor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lbDocumentnull);
            Controls.Add(lbEmailnull);
            Controls.Add(lbPhonenull);
            Controls.Add(lbDocument);
            Controls.Add(lbEmail);
            Controls.Add(lbPhone);
            Controls.Add(btnRegisterDoctor);
            Controls.Add(listDoctors);
            Controls.Add(label7);
            Controls.Add(txtArea);
            Controls.Add(label6);
            Controls.Add(txtDocument);
            Controls.Add(label5);
            Controls.Add(txtEmail);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtPhone);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(CitaMedLogo);
            Controls.Add(btnBack);
            Name = "FormDoctor";
            Size = new Size(1386, 700);
            Load += FormDoctor_Load;
            ((System.ComponentModel.ISupportInitialize)CitaMedLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRegisterDoctor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private PictureBox CitaMedLogo;
        private Label label1;
        private Label label2;
        private TextBox txtName;
        private MaskedTextBox txtPhone;
        private Label label3;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private MaskedTextBox txtDocument;
        private Label label6;
        private TextBox txtArea;
        private Label label7;
        private ListBox listDoctors;
        private PictureBox btnRegisterDoctor;
        private Label lbPhone;
        private Label lbEmail;
        private Label lbDocument;
        private Label lbPhonenull;
        private Label lbEmailnull;
        private Label lbDocumentnull;
    }
}
