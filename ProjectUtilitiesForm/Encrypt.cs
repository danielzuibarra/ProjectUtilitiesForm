namespace ProjectUtilitiesForm
{
    public partial class Encrypt : Form
    {
        public Encrypt()
        {
            InitializeComponent();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                Security.Security security = new Security.Security();
                List<string> idsToEncrypt = tBoxInputDecrypt.Lines.ToList();
                for (int i = 0; i < idsToEncrypt.Count; i++)
                {
                    if (!int.TryParse(idsToEncrypt[i], out _))
                    {
                        if (idsToEncrypt[i] == "") { continue; }
                        throw new ArgumentException($"El valor desencriptado '{idsToEncrypt[i]}' en la posicion [{i}] no es valido para encriptar.");
                    }
                }
                dGridEncrypt.Rows.Clear();
                var idsEncrypted = EncryptIds(idsToEncrypt);

                foreach (var idEncrypted in idsEncrypted)
                {
                    dGridEncrypt.Rows.Add(idEncrypted.Value, idEncrypted.Key);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static List<KeyValuePair<string, string>> EncryptIds(List<string> idsToEncrypt)
        {
            Security.Security security = new Security.Security();
            List<KeyValuePair<string, string>> encryptedValues = new List<KeyValuePair<string, string>>();
            foreach (var idToDecrypt in idsToEncrypt)
            {
                encryptedValues.Add(new KeyValuePair<string, string>(security.Encryp(idToDecrypt), idToDecrypt));
            }
            return encryptedValues;
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            tBoxInputDecrypt.Text = "";
            dGridEncrypt.Rows.Clear();
        }

    }
}
