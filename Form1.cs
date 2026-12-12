namespace Programa_Visual
{
    public partial class CitaMed : Form
    {
        public CitaMed()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void Module_BackToPrincipal(object sender, EventArgs e)
        {
            MostrarInicio();
        }
        private void MostrarInicio()
        {
            this.Controls.Clear();

            InitializeComponent();
        }
        private void ShowModule(UserControl control)
        {
            this.Controls.Clear();

            control.Dock = DockStyle.Fill;

            if (control is FormDoctor doctor)
                doctor.BackToPrincipal += Module_BackToPrincipal;

            if (control is FormPatient patient)
                patient.BackToPrincipal += Module_BackToPrincipal;

            if (control is FormAppoint appoint)
                appoint.BackToPrincipal += Module_BackToPrincipal;

            this.Controls.Add(control);
        }

        private void btnAppoint_Click(object sender, EventArgs e)
        {
            ShowModule(new FormAppoint());
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            ShowModule(new FormPatient());
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            ShowModule(new FormDoctor());
        }
    }
}
