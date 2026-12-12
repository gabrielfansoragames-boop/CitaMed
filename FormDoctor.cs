using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Programa_Visual.Data;
using Programa_Visual.Objects;

namespace Programa_Visual
{
    public partial class FormDoctor : UserControl
    {
        List<Doctor> Doctors = new List<Doctor>();
        public FormDoctor()
        {
            InitializeComponent();
            CitaMedLogo.Click += btnBack_Click;
        }

        private void FormDoctor_Load(object sender, EventArgs e)
        {
            var context = new ClinicaContext();
            Doctors = context.Doctors.ToList();
            listDoctors.DataSource = null;
            listDoctors.DataSource = Doctors;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToPrincipal?.Invoke(this, EventArgs.Empty);
        }

        private void CitaMedLogo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            lbPhone.Visible = false;
            lbPhonenull.Visible = false;
            lbEmail.Visible = false;
            lbEmailnull.Visible = false;
            lbDocument.Visible = false;
            lbDocumentnull.Visible = false;
            var register = new Doctor();
            register.Name = txtName.Text;
            register.Phonenumber = txtPhone.Text;
            foreach (Doctor d in Doctors)
            {
                if (d.Phonenumber == txtPhone.Text)
                {
                    lbPhone.Visible = true;
                }
            }
            if (!txtPhone.MaskCompleted)
            {
                lbPhonenull.Visible = true;
            }
            register.Email = txtEmail.Text;
            foreach (Doctor d in Doctors)
            {
                if (d.Email == txtEmail.Text)
                {
                    lbEmail.Visible = true;
                }
            }
            if (String.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lbEmailnull.Visible = true;
            }
            register.Document = txtDocument.Text;
            foreach (Doctor d in Doctors)
            {
                if (d.Document == txtDocument.Text)
                {
                    lbDocument.Visible = true;
                }
            }
            if (String.IsNullOrWhiteSpace(txtDocument.Text))
            {
                lbDocumentnull.Visible = true;
            }
            if (lbPhone.Visible == false && lbEmail.Visible == false && lbDocument.Visible == false && lbDocumentnull.Visible == false && lbEmailnull.Visible == false && lbPhonenull.Visible == false)
            {
                register.Area = txtArea.Text;
                Doctors.Add(register);
                var context = new ClinicaContext();
                context.Doctors.Add(register);
                context.SaveChanges();
                listDoctors.DataSource = null;
                listDoctors.DataSource = Doctors;
            }
        }

        public event EventHandler BackToPrincipal;
    }
}
