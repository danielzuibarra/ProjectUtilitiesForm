using System.Data;

namespace ProjectUtilitiesForm
{
    public partial class MeasuresCalculator : Form
    {
        public MeasuresCalculator()
        {
            InitializeComponent();
            tBoxNominal.TabIndex = 1;
            tBoxHighTolerance.TabIndex = 2;
            tBoxLowTolerance.TabIndex = 3;
            tBoxActual.TabIndex = 4;
            tBoxUpperLimit.TabStop = false;
            tBoxLowLimit.TabStop = false;
            tBoxoMax.TabStop = false;
            tBoxUmin.TabStop = false;
            pGrafico.Paint += PGrafico_Paint;
        }

        public void btnCalcular_OnClick(object sender, EventArgs e)
        {
            try
            {
                tBoxResume.Text = "";
                ValidateInputTBoxFloat(tBoxNominal);
                ValidateInputTBoxFloat(tBoxHighTolerance);
                ValidateInputTBoxFloat(tBoxLowTolerance);
                ValidateInputTBoxFloat(tBoxActual);
                pGrafico.Invalidate();
                Draw();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void btnLimpiar_OnClick(object sender, EventArgs e)
        {

            var textboxes = GetAllControls(this).OfType<TextBox>();
            foreach (TextBox item in textboxes)
            {
                item.Text = "";
            }
            pGrafico.Invalidate();
        }

        private IEnumerable<Control> GetAllControls(Control control)
        {
            var controls = control.Controls.Cast<Control>();
            return controls.SelectMany(ctrl => GetAllControls(ctrl)).Concat(controls);
        }

        private void PGrafico_Paint(object sender, PaintEventArgs e)
        {
            Draw(e.Graphics);
        }

        private void ValidateInputTBoxFloat(TextBox textBox)
        {
            if (!decimal.TryParse(textBox.Text, out decimal _))
            {
                throw new Exception($"Entrada no valida para {textBox.Name}. Porfavor ingresa un valor valido.");
            }
        }

        public void Draw(Graphics g = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tBoxNominal.Text) ||
                    string.IsNullOrWhiteSpace(tBoxHighTolerance.Text) ||
                    string.IsNullOrWhiteSpace(tBoxLowTolerance.Text) ||
                    string.IsNullOrWhiteSpace(tBoxActual.Text))
                {
                    if (g == null)
                    {
                        using (Graphics graphics = pGrafico.CreateGraphics())
                        {
                            graphics.FillRectangle(Brushes.LightGray, 100, 20, 200, 525);
                        }
                    }
                    else
                    {
                        g.FillRectangle(Brushes.LightGray, 100, 20, 200, 525);
                    }
                    return;
                }


                if (g == null)
                {
                    using (Graphics graphics = pGrafico.CreateGraphics())
                    {
                        graphics.FillRectangle(Brushes.LightGray, 100, 20, 200, 525);
                    }
                }
                else
                {
                    //medidas
                    decimal nominal = decimal.Parse(tBoxNominal.Text);
                    decimal highTolerance = decimal.Parse(tBoxHighTolerance.Text);
                    decimal lowTolerance = decimal.Parse(tBoxLowTolerance.Text);
                    decimal actual = decimal.Parse(tBoxActual.Text);

                    if (highTolerance < lowTolerance)
                    {
                        throw new Exception("High tolerance debe ser mayor a Low Tolerance.");
                    }

                    decimal upperLimit = nominal + highTolerance;
                    decimal lowLimit = nominal + lowTolerance;
                    decimal? oMax = actual > upperLimit ? actual - upperLimit : null;
                    decimal? uMin = actual < lowLimit ? actual - lowLimit : null;

                    if (oMax == null && uMin == null)
                    {
                        tBoxResume.Text = "Actual esta dentro de los limites permitidos. No hay oMax u oMin para mostrar.";
                    }

                    // Calcular el rango dinámico basado en todos los valores
                    decimal maxValue = Math.Max(Math.Max(nominal, upperLimit), Math.Max(lowLimit, actual));
                    decimal minValue = Math.Min(Math.Min(nominal, upperLimit), Math.Min(lowLimit, actual));

                    // Agregar un margen del 10% para que los valores no queden en los bordes
                    decimal margin = (maxValue - minValue) * 0.1m;
                    decimal rangeMax = maxValue + margin;
                    decimal rangeMin = minValue - margin;

                    // Si el rango es muy pequeño, usar un rango mínimo de 2
                    if (rangeMax - rangeMin < 2)
                    {
                        decimal center = (rangeMax + rangeMin) / 2;
                        rangeMax = center + 1;
                        rangeMin = center - 1;
                    }

                    decimal rangeTotal = rangeMax - rangeMin;

                    g.FillRectangle(Brushes.LightGray, 100, 20, 200, 525); // Altura reducida a la mitad

                    // Determinar el intervalo de la regla según el rango total
                    decimal stepValue = rangeTotal <= 3 ? 0.5m : 1m;

                    // Ajustar el rango para que sea múltiplo del paso
                    rangeMax = (decimal)Math.Ceiling(rangeMax / stepValue) * stepValue;
                    rangeMin = (decimal)Math.Floor(rangeMin / stepValue) * stepValue;
                    rangeTotal = rangeMax - rangeMin;

                    // Calcular el número de marcas basado en el paso
                    int numberOfMarks = (int)(rangeTotal / stepValue) + 1;
                    float pixelsPerStep = 500f / (numberOfMarks - 1); // Altura reducida a la mitad

                    // Dibujar marcas del eje Y dinámicamente
                    for (int i = 0; i < numberOfMarks; i++)
                    {
                        float yPosition = 40 + (i * pixelsPerStep);
                        decimal value = rangeMax - (i * stepValue);

                        g.DrawLine(Pens.Black, 100, yPosition, 75, yPosition);
                        g.DrawString($"{value:F1} cm", new Font("Arial", 10), Brushes.Black, new PointF(20, yPosition - 15));
                    }

                    using (Font labelFont = new Font("Arial", 10))
                    {
                        // Función para calcular la posición Y basada en el rango dinámico
                        decimal CalculateY(decimal value)
                        {
                            return 40 + ((rangeMax - value) / rangeTotal) * 500; // Altura reducida a la mitad
                        }

                        // Linea Nominal
                        decimal nominalY = CalculateY(nominal);
                        g.DrawLine(Pens.Black, 100, (float)nominalY, 320, (float)nominalY);
                        g.DrawString($"Nominal ({nominal} cm)", labelFont, Brushes.Black, new PointF(320, (float)nominalY - 7));

                        // Linea Upper limit
                        decimal upperLimitY = CalculateY(upperLimit);
                        g.DrawLine(Pens.Orange, 100, (float)upperLimitY, 320, (float)upperLimitY);
                        g.DrawString($"Upper Limit ({upperLimit} cm)", labelFont, Brushes.Orange, new PointF(320, (float)upperLimitY - 7));

                        // Linea Lower limit 
                        decimal lowLimitY = CalculateY(lowLimit);
                        g.DrawLine(Pens.Green, 100, (float)lowLimitY, 320, (float)lowLimitY);
                        g.DrawString($"Low Limit ({lowLimit} cm)", labelFont, Brushes.Green, new PointF(320, (float)lowLimitY - 7));

                        // Linea Actual
                        decimal actualY = CalculateY(actual);
                        g.DrawLine(Pens.Red, 100, (float)actualY, 320, (float)actualY);
                        g.DrawString($"Actual ({actual} cm)", labelFont, Brushes.Red, new PointF(320, (float)actualY - 7));

                        if (oMax.HasValue)
                        {
                            using (Pen oMaxPen = new Pen(Color.DarkRed, 2))
                            {
                                oMaxPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                                g.DrawLine(oMaxPen, 150, (float)actualY, 150, (float)upperLimitY);

                                // Draw arrow heads
                                g.DrawLine(oMaxPen, 150, (float)actualY, 145, (float)actualY + 5);
                                g.DrawLine(oMaxPen, 150, (float)actualY, 155, (float)actualY + 5);
                                g.DrawLine(oMaxPen, 150, (float)upperLimitY, 145, (float)upperLimitY - 5);
                                g.DrawLine(oMaxPen, 150, (float)upperLimitY, 155, (float)upperLimitY - 5);
                            }

                            decimal oMaxMidY = (actualY + upperLimitY) / 2;
                            g.FillRectangle(Brushes.White, 155, (float)oMaxMidY - 10, 80, 20);
                            g.DrawString($"oMax: {oMax:F2} cm", labelFont, Brushes.DarkRed, new PointF(160, (float)oMaxMidY - 7));
                        }

                        if (uMin.HasValue)
                        {
                            using (Pen uMinPen = new Pen(Color.DarkGreen, 2))
                            {
                                uMinPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                                g.DrawLine(uMinPen, 150, (float)actualY, 150, (float)lowLimitY);

                                // Draw arrow heads
                                g.DrawLine(uMinPen, 150, (float)actualY, 145, (float)actualY - 5);
                                g.DrawLine(uMinPen, 150, (float)actualY, 155, (float)actualY - 5);
                                g.DrawLine(uMinPen, 150, (float)lowLimitY, 145, (float)lowLimitY + 5);
                                g.DrawLine(uMinPen, 150, (float)lowLimitY, 155, (float)lowLimitY + 5);
                            }

                            decimal uMinMidY = (actualY + lowLimitY) / 2;
                            g.FillRectangle(Brushes.White, 155, (float)uMinMidY - 10, 80, 20);
                            g.DrawString($"uMin: {uMin:F2} cm", labelFont, Brushes.DarkGreen, new PointF(160, (float)uMinMidY - 7));
                        }
                    }
                    //
                    tBoxUmin.Text = uMin?.ToString();
                    tBoxoMax.Text = oMax?.ToString();
                    tBoxUpperLimit.Text = upperLimit.ToString();
                    tBoxLowLimit.Text = lowLimit.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
