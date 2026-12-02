namespace ProjectUtilitiesForm
{
    public partial class Decrypt : Form
    {
        public Decrypt()
        {
            InitializeComponent();
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                Security.Security security = new Security.Security();
                List<string> idsToDecrypt = tBoxInputEncrypt.Lines.ToList();
                dGridDecrypt.Rows.Clear();
                var idsEncrypted = DecryptIds(idsToDecrypt);

                foreach (var idEncrypted in idsEncrypted)
                {
                    dGridDecrypt.Rows.Add(idEncrypted.Key, idEncrypted.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static List<KeyValuePair<int, string>> DecryptIds(List<string> idsToDecrypt)
        {
            Security.Security security = new Security.Security();
            List<KeyValuePair<int, string>> decryptedValues = new List<KeyValuePair<int, string>>();
            foreach (var idToDecrypt in idsToDecrypt)
            {
                decryptedValues.Add(new KeyValuePair<int, string>(security.DecrypID(idToDecrypt), idToDecrypt));
            }
            return decryptedValues;
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            tBoxInputEncrypt.Text = "";
            dGridDecrypt.Rows.Clear();
        }

    }
}
