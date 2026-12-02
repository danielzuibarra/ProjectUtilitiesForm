namespace ProjectUtilitiesForm
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            Encrypt encryptForm = new Encrypt();
            encryptForm.Show();
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            Decrypt decryptForm = new Decrypt();
            decryptForm.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Reports reportsForm = new Reports();
            reportsForm.Show();
        }

        private void btnMeasuresCalc_Click(object sender, EventArgs e)
        {
            MeasuresCalculator measuresCalForm = new MeasuresCalculator();
            measuresCalForm.Show();
        }
    }
}
