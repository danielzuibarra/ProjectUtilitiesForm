namespace ProjectUtilitiesForm
{
    partial class Reports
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
            btnNCPAvailable = new Button();
            tBoxInputConnString = new TextBox();
            label1 = new Label();
            PBarReport = new ProgressBar();
            dGridResQuery = new DataGridView();
            btnExport = new Button();
            btnConnect = new Button();
            ((System.ComponentModel.ISupportInitialize)dGridResQuery).BeginInit();
            SuspendLayout();
            // 
            // btnNCPAvailable
            // 
            btnNCPAvailable.Location = new Point(12, 42);
            btnNCPAvailable.Name = "btnNCPAvailable";
            btnNCPAvailable.Size = new Size(150, 23);
            btnNCPAvailable.TabIndex = 0;
            btnNCPAvailable.Text = "NCPs Disponibles";
            btnNCPAvailable.UseVisualStyleBackColor = true;
            btnNCPAvailable.Enabled = false;
            btnNCPAvailable.Click += btnNCPAvailable_Click;
            // 
            // tBoxInputConnString
            // 
            tBoxInputConnString.Location = new Point(111, 13);
            tBoxInputConnString.Name = "tBoxInputConnString";
            tBoxInputConnString.Size = new Size(585, 23);
            tBoxInputConnString.TabIndex = 1;
            tBoxInputConnString.Text = "Data Source=ProjectUtilities.db";

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 16);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 2;
            label1.Text = "Connection string:";
            // 
            // PBarReport
            // 
            PBarReport.Location = new Point(114, 89);
            PBarReport.Name = "PBarReport";
            PBarReport.Size = new Size(653, 23);
            PBarReport.TabIndex = 3;
            // 
            // dGridResQuery
            // 
            dGridResQuery.AllowUserToOrderColumns = true;
            dGridResQuery.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGridResQuery.Dock = DockStyle.Bottom;
            dGridResQuery.Location = new Point(0, 128);
            dGridResQuery.Name = "dGridResQuery";
            dGridResQuery.ReadOnly = true;
            dGridResQuery.Size = new Size(800, 322);
            dGridResQuery.TabIndex = 4;
            // 
            // btnExport
            // 
            btnExport.Enabled = false;
            btnExport.Location = new Point(12, 89);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(96, 23);
            btnExport.TabIndex = 5;
            btnExport.Text = "Exportar";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_OnClick;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(713, 13);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 23);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Concectar";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_OnClick;
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConnect);
            Controls.Add(btnExport);
            Controls.Add(dGridResQuery);
            Controls.Add(PBarReport);
            Controls.Add(label1);
            Controls.Add(tBoxInputConnString);
            Controls.Add(btnNCPAvailable);
            MaximizeBox = false;
            Name = "Reports";
            Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)dGridResQuery).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNCPAvailable;
        private TextBox tBoxInputConnString;
        private Label label1;
        private ProgressBar PBarReport;
        private DataGridView dGridResQuery;
        private Button btnExport;
        private Button btnConnect;
    }
}