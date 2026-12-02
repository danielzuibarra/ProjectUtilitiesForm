namespace ProjectUtilitiesForm
{
    partial class MeasuresCalculator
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
            pGrafico = new Panel();
            tBoxNominal = new TextBox();
            lblNominal = new Label();
            lblLowTolerance = new Label();
            tBoxLowTolerance = new TextBox();
            tBoxHighTolerance = new TextBox();
            lblHighTolerance = new Label();
            lblActual = new Label();
            tBoxActual = new TextBox();
            tBoxoMax = new TextBox();
            lbloMax = new Label();
            tBoxUmin = new TextBox();
            lbluMin = new Label();
            tBoxLowLimit = new TextBox();
            lblLowLimit = new Label();
            tBoxUpperLimit = new TextBox();
            lblUpperLimit = new Label();
            btnCalcular = new Button();
            btnClean = new Button();
            tBoxResume = new TextBox();
            SuspendLayout();
            // 
            // pGrafico
            // 
            pGrafico.BackColor = Color.White;
            pGrafico.Location = new Point(45, 25);
            pGrafico.Margin = new Padding(2);
            pGrafico.Name = "pGrafico";
            pGrafico.Size = new Size(478, 563);
            pGrafico.TabIndex = 0;
            // 
            // tBoxNominal
            // 
            tBoxNominal.Location = new Point(556, 42);
            tBoxNominal.Margin = new Padding(2);
            tBoxNominal.Name = "tBoxNominal";
            tBoxNominal.Size = new Size(106, 23);
            tBoxNominal.TabIndex = 1;
            // 
            // lblNominal
            // 
            lblNominal.AutoSize = true;
            lblNominal.Location = new Point(556, 25);
            lblNominal.Margin = new Padding(2, 0, 2, 0);
            lblNominal.Name = "lblNominal";
            lblNominal.Size = new Size(53, 15);
            lblNominal.TabIndex = 2;
            lblNominal.Text = "Nominal";
            // 
            // lblLowTolerance
            // 
            lblLowTolerance.AutoSize = true;
            lblLowTolerance.Location = new Point(556, 131);
            lblLowTolerance.Margin = new Padding(2, 0, 2, 0);
            lblLowTolerance.Name = "lblLowTolerance";
            lblLowTolerance.Size = new Size(82, 15);
            lblLowTolerance.TabIndex = 3;
            lblLowTolerance.Text = "Low Tolerance";
            // 
            // tBoxLowTolerance
            // 
            tBoxLowTolerance.Location = new Point(556, 148);
            tBoxLowTolerance.Margin = new Padding(2);
            tBoxLowTolerance.Name = "tBoxLowTolerance";
            tBoxLowTolerance.Size = new Size(106, 23);
            tBoxLowTolerance.TabIndex = 4;
            // 
            // tBoxHighTolerance
            // 
            tBoxHighTolerance.Location = new Point(556, 106);
            tBoxHighTolerance.Margin = new Padding(2);
            tBoxHighTolerance.Name = "tBoxHighTolerance";
            tBoxHighTolerance.Size = new Size(106, 23);
            tBoxHighTolerance.TabIndex = 6;
            // 
            // lblHighTolerance
            // 
            lblHighTolerance.AutoSize = true;
            lblHighTolerance.Location = new Point(556, 89);
            lblHighTolerance.Margin = new Padding(2, 0, 2, 0);
            lblHighTolerance.Name = "lblHighTolerance";
            lblHighTolerance.Size = new Size(86, 15);
            lblHighTolerance.TabIndex = 5;
            lblHighTolerance.Text = "High Tolerance";
            // 
            // lblActual
            // 
            lblActual.AutoSize = true;
            lblActual.Location = new Point(556, 209);
            lblActual.Margin = new Padding(2, 0, 2, 0);
            lblActual.Name = "lblActual";
            lblActual.Size = new Size(41, 15);
            lblActual.TabIndex = 8;
            lblActual.Text = "Actual";
            // 
            // tBoxActual
            // 
            tBoxActual.Location = new Point(556, 226);
            tBoxActual.Margin = new Padding(2);
            tBoxActual.Name = "tBoxActual";
            tBoxActual.Size = new Size(106, 23);
            tBoxActual.TabIndex = 7;
            // 
            // tBoxoMax
            // 
            tBoxoMax.Location = new Point(556, 481);
            tBoxoMax.Margin = new Padding(2);
            tBoxoMax.Name = "tBoxoMax";
            tBoxoMax.ReadOnly = true;
            tBoxoMax.Size = new Size(106, 23);
            tBoxoMax.TabIndex = 12;
            // 
            // lbloMax
            // 
            lbloMax.AutoSize = true;
            lbloMax.Location = new Point(556, 464);
            lbloMax.Margin = new Padding(2, 0, 2, 0);
            lbloMax.Name = "lbloMax";
            lbloMax.Size = new Size(37, 15);
            lbloMax.TabIndex = 11;
            lbloMax.Text = "oMax";
            // 
            // tBoxUmin
            // 
            tBoxUmin.Location = new Point(556, 523);
            tBoxUmin.Margin = new Padding(2);
            tBoxUmin.Name = "tBoxUmin";
            tBoxUmin.ReadOnly = true;
            tBoxUmin.Size = new Size(106, 23);
            tBoxUmin.TabIndex = 10;
            // 
            // lbluMin
            // 
            lbluMin.AutoSize = true;
            lbluMin.Location = new Point(556, 506);
            lbluMin.Margin = new Padding(2, 0, 2, 0);
            lbluMin.Name = "lbluMin";
            lbluMin.Size = new Size(35, 15);
            lbluMin.TabIndex = 9;
            lbluMin.Text = "uMin";
            // 
            // tBoxLowLimit
            // 
            tBoxLowLimit.Location = new Point(556, 410);
            tBoxLowLimit.Margin = new Padding(2);
            tBoxLowLimit.Name = "tBoxLowLimit";
            tBoxLowLimit.ReadOnly = true;
            tBoxLowLimit.Size = new Size(106, 23);
            tBoxLowLimit.TabIndex = 16;
            // 
            // lblLowLimit
            // 
            lblLowLimit.AutoSize = true;
            lblLowLimit.Location = new Point(556, 393);
            lblLowLimit.Margin = new Padding(2, 0, 2, 0);
            lblLowLimit.Name = "lblLowLimit";
            lblLowLimit.Size = new Size(59, 15);
            lblLowLimit.TabIndex = 15;
            lblLowLimit.Text = "Low Limit";
            // 
            // tBoxUpperLimit
            // 
            tBoxUpperLimit.Location = new Point(556, 368);
            tBoxUpperLimit.Margin = new Padding(2);
            tBoxUpperLimit.Name = "tBoxUpperLimit";
            tBoxUpperLimit.ReadOnly = true;
            tBoxUpperLimit.Size = new Size(106, 23);
            tBoxUpperLimit.TabIndex = 14;
            // 
            // lblUpperLimit
            // 
            lblUpperLimit.AutoSize = true;
            lblUpperLimit.Location = new Point(556, 351);
            lblUpperLimit.Margin = new Padding(2, 0, 2, 0);
            lblUpperLimit.Name = "lblUpperLimit";
            lblUpperLimit.Size = new Size(69, 15);
            lblUpperLimit.TabIndex = 13;
            lblUpperLimit.Text = "Upper Limit";
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(556, 258);
            btnCalcular.Margin = new Padding(2);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(78, 20);
            btnCalcular.TabIndex = 17;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_OnClick;
            // 
            // btnClean
            // 
            btnClean.Location = new Point(556, 283);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(75, 23);
            btnClean.TabIndex = 18;
            btnClean.Text = "Limpiar";
            btnClean.UseVisualStyleBackColor = true;
            btnClean.Click += btnLimpiar_OnClick;
            // 
            // tBoxResume
            // 
            tBoxResume.Location = new Point(528, 551);
            tBoxResume.Multiline = true;
            tBoxResume.Name = "tBoxResume";
            tBoxResume.ReadOnly = true;
            tBoxResume.Size = new Size(182, 49);
            tBoxResume.TabIndex = 19;
            // 
            // MeasuresCalculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(722, 612);
            Controls.Add(tBoxResume);
            Controls.Add(btnClean);
            Controls.Add(btnCalcular);
            Controls.Add(tBoxLowLimit);
            Controls.Add(lblLowLimit);
            Controls.Add(tBoxUpperLimit);
            Controls.Add(lblUpperLimit);
            Controls.Add(tBoxoMax);
            Controls.Add(lbloMax);
            Controls.Add(tBoxUmin);
            Controls.Add(lbluMin);
            Controls.Add(lblActual);
            Controls.Add(tBoxActual);
            Controls.Add(tBoxHighTolerance);
            Controls.Add(lblHighTolerance);
            Controls.Add(tBoxLowTolerance);
            Controls.Add(lblLowTolerance);
            Controls.Add(lblNominal);
            Controls.Add(tBoxNominal);
            Controls.Add(pGrafico);
            Margin = new Padding(2);
            Name = "MeasuresCalculator";
            Text = "Calculadora de medidas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pGrafico;
        private TextBox tBoxNominal;
        private Label lblNominal;
        private Label lblLowTolerance;
        private TextBox tBoxLowTolerance;
        private TextBox tBoxHighTolerance;
        private Label lblHighTolerance;
        private Label lblActual;
        private TextBox tBoxActual;
        private TextBox tBoxoMax;
        private Label lbloMax;
        private TextBox tBoxUmin;
        private Label lbluMin;
        private TextBox tBoxLowLimit;
        private Label lblLowLimit;
        private TextBox tBoxUpperLimit;
        private Label lblUpperLimit;
        private Button btnCalcular;
        private Button btnClean;
        private TextBox tBoxResume;
    }
}