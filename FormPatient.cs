using Microsoft.EntityFrameworkCore;
using Programa_Visual.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Programa_Visual.Data;

namespace Programa_Visual
{
    public partial class FormPatient : UserControl
    {
        List<Patient> Patients = new List<Patient>();
        public FormPatient()
        {
            InitializeComponent();
            CitaMedLogo.Click += btnBack_Click;
        }

        private void FormPatient_Load(object sender, EventArgs e)
        {
            dateBirthday.MaxDate = DateTime.Today.AddDays(-1);
            var context = new ClinicaContext();
            Patients = context.Patients.ToList();
            listPatients.DataSource = null;
            listPatients.DataSource = Patients;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToPrincipal?.Invoke(this, EventArgs.Empty);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            lbDocument.Visible = false;
            lbDocumentnull.Visible = false;
            lbEmail.Visible = false;
            lbEmailnull.Visible = false;
            lbPhone.Visible = false;
            lbPhonenull.Visible = false;
            var register = new Patient();
            register.Name = txtName.Text;
            register.Phonenumber = txtPhone.Text;
            foreach (Patient p in Patients)
            {
                if (txtPhone.Text == p.Phonenumber)
                {
                    lbPhone.Visible = true;
                }
            }
            if (!txtPhone.MaskCompleted)
            {
                lbPhonenull.Visible = true;
            }
            register.Email = txtEmail.Text;
            foreach (Patient p in Patients)
            {
                if (txtEmail.Text == p.Email)
                {
                    lbEmail.Visible = true;
                }
            }
            if (String.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lbEmailnull.Visible = true;
            }
            register.Document = txtDocument.Text;
            foreach (Patient p in Patients)
            {
                if (txtDocument.Text == p.Document)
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
                register.Birthday = DateOnly.FromDateTime(dateBirthday.Value);
                Patients.Add(register);
                var context = new ClinicaContext();
                context.Patients.Add(register);
                context.SaveChanges();
                listPatients.DataSource = null;
                listPatients.DataSource = Patients;
            }
        }
        public event EventHandler BackToPrincipal;
    }
}
