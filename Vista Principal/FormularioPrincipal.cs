namespace Vista_Principal
{
    public partial class FormularioPrincipal : Form
    {
        public FormularioPrincipal()
        {
            InitializeComponent();
        }

        private void btnFacturacion_Click(object sender, EventArgs e)
        {
            var form = new FormularioFacturacion();
            form.ShowDialog();
        }

        private void btnGestor_Click(object sender, EventArgs e)
        {
            var form = new FormularioGestor();
            form.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            var form = new FormularioReportes();
            form.ShowDialog();
        }
    }
}
