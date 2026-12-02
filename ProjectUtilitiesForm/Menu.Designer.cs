namespace ProjectUtilitiesForm
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            btnReports = new Button();
            btnMeasuresCalc = new Button();
            SuspendLayout();
            // 
            // btnEncrypt
            // 
            btnEncrypt.Location = new Point(78, 38);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(88, 23);
            btnEncrypt.TabIndex = 0;
            btnEncrypt.Text = "Encriptar";
            btnEncrypt.UseVisualStyleBackColor = true;
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Location = new Point(78, 82);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(88, 23);
            btnDecrypt.TabIndex = 1;
            btnDecrypt.Text = "Desencriptar";
            btnDecrypt.UseVisualStyleBackColor = true;
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(78, 127);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(88, 23);
            btnReports.TabIndex = 3;
            btnReports.Text = "Reportes";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnMeasuresCalc
            // 
            btnMeasuresCalc.Location = new Point(78, 172);
            btnMeasuresCalc.Name = "btnMeasuresCalc";
            btnMeasuresCalc.Size = new Size(88, 46);
            btnMeasuresCalc.TabIndex = 4;
            btnMeasuresCalc.Text = "Calculadora de medidas";
            btnMeasuresCalc.UseVisualStyleBackColor = true;
            btnMeasuresCalc.Click += btnMeasuresCalc_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(255, 295);
            Controls.Add(btnMeasuresCalc);
            Controls.Add(btnReports);
            Controls.Add(btnDecrypt);
            Controls.Add(btnEncrypt);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Menu";
            Text = "Utilities V3";
            ResumeLayout(false);
        }

        #endregion

        private Button btnEncrypt;
        private Button btnDecrypt;
        private Button btnReports;
        private Button btnMeasuresCalc;
    }
}