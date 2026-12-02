namespace ProjectUtilitiesForm
{
    partial class Encrypt
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tBoxInputDecrypt = new TextBox();
            lblTitleInputDecrypt = new Label();
            btnEncrypt = new Button();
            btnClean = new Button();
            dGridEncrypt = new DataGridView();
            Key = new DataGridViewTextBoxColumn();
            Value = new DataGridViewTextBoxColumn();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dGridEncrypt).BeginInit();
            SuspendLayout();
            // 
            // tBoxInputDecrypt
            // 
            tBoxInputDecrypt.Location = new Point(74, 87);
            tBoxInputDecrypt.Multiline = true;
            tBoxInputDecrypt.Name = "tBoxInputDecrypt";
            tBoxInputDecrypt.Size = new Size(100, 303);
            tBoxInputDecrypt.TabIndex = 0;
            // 
            // lblTitleInputDecrypt
            // 
            lblTitleInputDecrypt.AutoSize = true;
            lblTitleInputDecrypt.Location = new Point(47, 36);
            lblTitleInputDecrypt.Name = "lblTitleInputDecrypt";
            lblTitleInputDecrypt.Size = new Size(173, 15);
            lblTitleInputDecrypt.TabIndex = 3;
            lblTitleInputDecrypt.Text = "Valor desencriptado (numerico)";
            // 
            // btnEncrypt
            // 
            btnEncrypt.Location = new Point(650, 67);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(75, 23);
            btnEncrypt.TabIndex = 4;
            btnEncrypt.Text = "Encriptar";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnClean
            // 
            btnClean.Location = new Point(650, 96);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(75, 23);
            btnClean.TabIndex = 5;
            btnClean.Text = "Limpiar";
            btnClean.UseVisualStyleBackColor = true;
            btnClean.Click += btnClean_Click;
            // 
            // dGridEncrypt
            // 
            dGridEncrypt.AllowUserToAddRows = false;
            dGridEncrypt.AllowUserToDeleteRows = false;
            dGridEncrypt.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            dGridEncrypt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGridEncrypt.Columns.AddRange(new DataGridViewColumn[] { Key, Value });
            dGridEncrypt.Location = new Point(252, 67);
            dGridEncrypt.Name = "dGridEncrypt";
            dGridEncrypt.ReadOnly = true;
            dGridEncrypt.RowTemplate.Height = 20;
            dGridEncrypt.Size = new Size(352, 323);
            dGridEncrypt.TabIndex = 6;
            // 
            // Key
            // 
            Key.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Key.FillWeight = 10F;
            Key.Frozen = true;
            Key.HeaderText = "Desencriptado";
            Key.Name = "Key";
            Key.ReadOnly = true;
            Key.Width = 90;
            // 
            // Value
            // 
            Value.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Value.FillWeight = 10F;
            Value.Frozen = true;
            Value.HeaderText = "Encriptado";
            Value.Name = "Value";
            Value.ReadOnly = true;
            Value.Width = 220;
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(252, 396);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(338, 23);
            textBox1.TabIndex = 7;
            textBox1.Text = "Puedes seleccionar los registros deseados y copiar con Ctl + V";
            // 
            // Encrypt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 450);
            Controls.Add(textBox1);
            Controls.Add(dGridEncrypt);
            Controls.Add(btnClean);
            Controls.Add(btnEncrypt);
            Controls.Add(lblTitleInputDecrypt);
            Controls.Add(tBoxInputDecrypt);
            Name = "Encrypt";
            Text = "Encriptar";
            ((System.ComponentModel.ISupportInitialize)dGridEncrypt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tBoxInputDecrypt;
        private Label lblTitleInputDecrypt;
        private Button btnEncrypt;
        private Button btnClean;
        private DataGridView dGridEncrypt;
        private DataGridViewTextBoxColumn Key;
        private DataGridViewTextBoxColumn Value;
        private TextBox textBox1;
    }
}