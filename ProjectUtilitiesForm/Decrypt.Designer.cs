namespace ProjectUtilitiesForm
{
    partial class Decrypt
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
            textBox1 = new TextBox();
            dGridDecrypt = new DataGridView();
            Key = new DataGridViewTextBoxColumn();
            Value = new DataGridViewTextBoxColumn();
            btnClean = new Button();
            btnDecrypt = new Button();
            lblTitleInputEncrypt = new Label();
            tBoxInputEncrypt = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dGridDecrypt).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(307, 394);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(338, 23);
            textBox1.TabIndex = 14;
            textBox1.Text = "Puedes seleccionar los registros deseados y copiar con Ctl + V";
            // 
            // dGridDecrypt
            // 
            dGridDecrypt.AllowUserToAddRows = false;
            dGridDecrypt.AllowUserToDeleteRows = false;
            dGridDecrypt.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            dGridDecrypt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGridDecrypt.Columns.AddRange(new DataGridViewColumn[] { Key, Value });
            dGridDecrypt.Location = new Point(307, 65);
            dGridDecrypt.Name = "dGridDecrypt";
            dGridDecrypt.ReadOnly = true;
            dGridDecrypt.RowTemplate.Height = 20;
            dGridDecrypt.Size = new Size(352, 323);
            dGridDecrypt.TabIndex = 13;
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
            // btnClean
            // 
            btnClean.Location = new Point(705, 94);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(87, 23);
            btnClean.TabIndex = 12;
            btnClean.Text = "Limpiar";
            btnClean.UseVisualStyleBackColor = true;
            btnClean.Click += btnClean_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Location = new Point(705, 65);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(87, 23);
            btnDecrypt.TabIndex = 11;
            btnDecrypt.Text = "Desencriptar";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // lblTitleInputEncrypt
            // 
            lblTitleInputEncrypt.AutoSize = true;
            lblTitleInputEncrypt.Location = new Point(34, 36);
            lblTitleInputEncrypt.Name = "lblTitleInputEncrypt";
            lblTitleInputEncrypt.Size = new Size(174, 15);
            lblTitleInputEncrypt.TabIndex = 10;
            lblTitleInputEncrypt.Text = "Valor encriptado (alfanumerico)";
            // 
            // tBoxInputEncrypt
            // 
            tBoxInputEncrypt.Location = new Point(34, 85);
            tBoxInputEncrypt.Multiline = true;
            tBoxInputEncrypt.Name = "tBoxInputEncrypt";
            tBoxInputEncrypt.Size = new Size(236, 303);
            tBoxInputEncrypt.TabIndex = 8;
            // 
            // Decrypt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(dGridDecrypt);
            Controls.Add(btnClean);
            Controls.Add(btnDecrypt);
            Controls.Add(lblTitleInputEncrypt);
            Controls.Add(tBoxInputEncrypt);
            Name = "Decrypt";
            Text = "Desencriptar";
            ((System.ComponentModel.ISupportInitialize)dGridDecrypt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private DataGridView dGridDecrypt;
        private DataGridViewTextBoxColumn Key;
        private DataGridViewTextBoxColumn Value;
        private Button btnClean;
        private Button btnDecrypt;
        private Label lblTitleInputEncrypt;
        private TextBox tBoxInputEncrypt;
    }
}