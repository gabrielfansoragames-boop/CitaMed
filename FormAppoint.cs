using Microsoft.EntityFrameworkCore;
using Programa_Visual.Data;
using Programa_Visual.Objects;

namespace Programa_Visual
{
    public partial class FormAppoint : UserControl
    {
        List<Appoint> Appoints = new List<Appoint>();
        List<Doctor> Doctors = new List<Doctor>();
        List<Patient> Patients = new List<Patient>();
        public void CheckPast(ClinicaContext context)
        {
            context.Appoints
        .Where(a => a.State == "Pendiente" && a.Dateandtime < DateTime.Now)
        .ExecuteUpdate(s => s.SetProperty(a => a.State, "Realizada"));
        }
        public FormAppoint()
        {
            InitializeComponent();
            CitaMedLogo.Click += btnBack_Click;
            selectDoctor.DataSource = Doctors;
            selectDoctor.DisplayMember = "Name";
            selectDoctor.ValueMember = "Id";
            selectPatient.DataSource = Patients;
            selectPatient.DisplayMember = "Name";
            selectPatient.ValueMember = "Id";
            dateAppoint.MinDate = DateTime.Today.AddDays(1);
        }

        private void FormAppoint_Load(object sender, EventArgs e)
        {
            var context = new ClinicaContext();
            Patients = context.Patients.ToList();
            Doctors = context.Doctors.ToList();
            selectDoctor.DataSource = Doctors;
            selectPatient.DataSource = Patients;
            CheckPast(context);
            Appoints = context.Appoints
                .Include(a => a.RelatedDoctor)
                .Include(a => a.RelatedPatient)
                .ToList();
            listAppoint.DataSource = null;
            listAppoint.DataSource = Appoints;
            listAppoint.SelectedIndex = -1;
        }
        public event EventHandler BackToPrincipal;
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToPrincipal?.Invoke(this, EventArgs.Empty);
        }

        private void btnRegisterAppoint_Click(object sender, EventArgs e)
        {
            var register = new Appoint();
            lbPatientnull.Visible = false;
            lbDoctornull.Visible = false;
            if (selectDoctor.SelectedValue != null && selectPatient.SelectedValue != null)
            {
                register.DoctorId = (int)selectDoctor.SelectedValue;
                register.PatientId = (int)selectPatient.SelectedValue;
            }
            else if (selectDoctor.SelectedValue == null && selectPatient.SelectedValue == null)
            {
                lbDoctornull.Visible = true;
                lbPatientnull.Visible = true;
            }
            else if (selectDoctor.SelectedValue == null && selectPatient.SelectedValue != null)
            {
                lbDoctornull.Visible = true;
            }
            else
            {
                lbPatientnull.Visible = true;
            }
            var doctorregister = Doctors.FirstOrDefault(d => d.Id == register.DoctorId);
            var patientregister = Patients.FirstOrDefault(p => p.Id == register.PatientId);
            DateTime fecha = dateAppoint.Value;
            DateTime hora = hourAppoint.Value;
            register.Dateandtime = new DateTime(fecha.Year, fecha.Month, fecha.Day, hora.Hour, hora.Minute, 0);
            register.State = "Pendiente";
            var context = new ClinicaContext();
            if (context.Appoints.Any(a => a.DoctorId == register.DoctorId && (a.Dateandtime < register.Dateandtime.AddHours(1) && a.Dateandtime > register.Dateandtime.AddHours(-1) && a.State == "Pendiente")))
            {
                MessageBox.Show($"El doctor {doctorregister.Name} estará ocupado con otra cita a la hora seleccionada\n por favor seleccione una diferente u otro doctor.");
            }
            else
            {
                if (selectDoctor.SelectedValue != null && selectPatient.SelectedValue != null)
                { 
                    context.Appoints.Add(register);
                    context.SaveChanges();
                    CheckPast(context);
                    Appoints = context.Appoints
                        .Include(a => a.RelatedDoctor)
                        .Include(a => a.RelatedPatient)
                        .ToList();
                    listAppoint.DataSource = null;
                    listAppoint.DataSource = Appoints;
                    listAppoint.SelectedIndex = -1;

                    MessageBox.Show("Cita registrada.");
                }

            }
        }
        private int editingId;
        private void listAppoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listAppoint.SelectedItem is Appoint Edited && Edited.Dateandtime > DateTime.Now)
            {
                editingId = Edited.Id;

                selectDoctor.SelectedValue = Edited.DoctorId;
                selectPatient.SelectedValue = Edited.PatientId;
                dateAppoint.Value = Edited.Dateandtime;
                hourAppoint.Value = Edited.Dateandtime;
            }
            else
            {
                editingId = 0;
            }
        }
        private void btnChangeAppoint_Click(object sender, EventArgs e)
        {
            lbDoctornull.Visible = false;

            if (editingId == 0)
            {
                MessageBox.Show("Debe seleccionar una cita para editarla y guardar los cambios");
                return;
            }

            if (selectDoctor.SelectedValue is not int newDoctorId)
            {
                lbDoctornull.Visible = true;
                return;
            }

            if (selectPatient.SelectedValue is not int patientId)
            {
                MessageBox.Show("No se puede cambiar el paciente de una cita");
                return;
            }

            DateTime fecha = dateAppoint.Value;
            DateTime hora = hourAppoint.Value;
            DateTime newDate = new DateTime(fecha.Year, fecha.Month, fecha.Day, hora.Hour, hora.Minute, 0);

            using (var context = new ClinicaContext())
            {
                var cita = context.Appoints.Find(editingId);

                if (cita == null)
                {
                    MessageBox.Show("La cita ya no existe.");
                    return;
                }
                if (patientId != cita.PatientId)
                {
                    MessageBox.Show("No se puede cambiar el paciente de una cita");
                    return;
                }
                if (cita.State != "Pendiente" || cita.Dateandtime <= DateTime.Now)
                {
                    MessageBox.Show("Solo se pueden editar citas pendientes que aún no han pasado.");
                    return;
                }
                if (newDate < cita.Dateandtime)
                {
                    MessageBox.Show("No se puede tomar una fecha anterior a la fecha original de la cita");
                    return;
                }
                bool ocupado = context.Appoints.Any(a =>
                    a.Id != cita.Id &&
                    a.DoctorId == newDoctorId &&
                    a.Dateandtime < newDate.AddHours(1) &&
                    a.Dateandtime > newDate.AddHours(-1));
                if (ocupado)
                {
                    MessageBox.Show("Ese doctor tiene otra cita a menos de una hora de la solicitada.");
                    return;
                }
                cita.DoctorId = newDoctorId;
                cita.Dateandtime = newDate;
                try
                {
                    context.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    MessageBox.Show("Esa hora acaba de ser ocupada por otra cita. Elige otra.");
                    return;
                }
                CheckPast(context);
                Appoints = context.Appoints
                    .Include(a => a.RelatedDoctor)
                    .Include(a => a.RelatedPatient)
                    .ToList();
            }
            listAppoint.DataSource = null;
            listAppoint.DataSource = Appoints;
            listAppoint.SelectedIndex = -1;
            MessageBox.Show("Cita actualizada.");
        }

        private void btnCancelAppoint_Click(object sender, EventArgs e)
        {
            if (editingId == 0)
            {
                MessageBox.Show("Debe seleccionar una cita para cancelarla.");
                return;
            }

            var confirm = MessageBox.Show("¿Seguro que desea cancelar esta cita?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            using (var context = new ClinicaContext())
            {
                var cita = context.Appoints.Find(editingId);

                if (cita == null)
                {
                    MessageBox.Show("La cita ya no existe.");
                    return;
                }

                if (cita.State != "Pendiente" || cita.Dateandtime <= DateTime.Now)
                {
                    MessageBox.Show("Solo se pueden cancelar citas pendientes que aún no han pasado.");
                    return;
                }

                cita.State = "Cancelada";
                context.SaveChanges();
                CheckPast(context);
                Appoints = context.Appoints
                    .Include(a => a.RelatedDoctor)
                    .Include(a => a.RelatedPatient)
                    .ToList();
            }

            listAppoint.DataSource = null;
            listAppoint.DataSource = Appoints;
            listAppoint.SelectedIndex = -1;

            MessageBox.Show("Cita cancelada.");
        }
    }
}
