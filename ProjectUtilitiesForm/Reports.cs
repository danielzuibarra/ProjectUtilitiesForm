using Excel = Microsoft.Office.Interop.Excel;
using DataTable = System.Data.DataTable;
using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.Data.SqlClient;

namespace ProjectUtilitiesForm
{
    public partial class Reports : Form
    {
        private string connectionString;

        public Reports()
        {
            InitializeComponent();

            // for sqlite connection, set the connection string to point to the project database (ProjectUtilitiesForm\Data), delete this lines if you want to use the connection string from the text box
            string projectDbPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\Data\ProjectUtilities.db"));
            tBoxInputConnString.Text = $"Data Source={projectDbPath}";
        }

        private void btnNCPAvailable_Click(object sender, EventArgs e)
        {
            try
            {
                btnNCPAvailable.Enabled = false;
                var dt = GetNCPAvailable();
                dGridResQuery.DataSource = dt;
                btnNCPAvailable.Enabled = true;
                btnExport.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // original method using SqlDataAdapter
        private DataTable GetNCPAvailableSQLServer()
        {
            using (SqlConnection cnn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT o.OrderId, o.OrderNumber, o.Reference, o.BatchCode, o.Quantity,
                           o.Dimension, o.Weight, o.SerialNumber, o.Revision,
                           p.ProductCode, p.Description, pr.ProjectName
                    FROM Orders o
                    LEFT JOIN Shipments s ON s.OrderId = o.OrderId
                    JOIN Products p ON p.ProductId = o.ProductId
                    JOIN Projects pr ON pr.ProjectId = p.ProjectId
                    WHERE s.ShipmentId IS NULL";
                SqlCommand cmd = new SqlCommand(query, cnn);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter dad = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                dad.Fill(dt);
                return dt;
            }
        }

        private DataTable GetNCPAvailable()
        {
            using (SqliteConnection cnn = new SqliteConnection(connectionString))
            {
                string query = @"
            SELECT o.OrderId, o.OrderNumber, o.Reference, o.BatchCode, o.Quantity,
                   o.Dimension, o.Weight, o.SerialNumber, o.Revision,
                   p.ProductCode, p.Description, pr.ProjectName
            FROM Orders o
            LEFT JOIN Shipments s ON s.OrderId = o.OrderId
            JOIN Products p ON p.ProductId = o.ProductId
            JOIN Projects pr ON pr.ProjectId = p.ProjectId
            WHERE s.ShipmentId IS NULL";

                cnn.Open();
                using (SqliteCommand cmd = new SqliteCommand(query, cnn))
                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
        }

        public void btnExport_OnClick(object sender, EventArgs e)
        {
            btnNCPAvailable.Enabled = false;
            btnExport.Enabled = false;
            PBarReport.Value = 5;
            Excel.Application excelApp = new Excel.Application();
            excelApp.Visible = false;

            Excel.Workbook workbook = excelApp.Workbooks.Add();
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

            PBarReport.Value = 15;

            int columnsCount = dGridResQuery.ColumnCount;
            for (int i = 0; i < columnsCount; i++)
            {
                worksheet.Cells[1, i + 1] = dGridResQuery.Columns[i].HeaderText;
            }
            PBarReport.Value = 20;

            int rowsCount = dGridResQuery.RowCount;
            float progressIncrement = rowsCount > 0 ? 80f / rowsCount : 0;
            float currentProgress = 20;

            for (int i = 0; i < rowsCount; i++)
            {
                for (int j = 0; j < columnsCount; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = dGridResQuery.Rows[i].Cells[j].Value;
                }

                currentProgress += progressIncrement;
                PBarReport.Value = Math.Min((int)Math.Abs(currentProgress), 100);
            }

            PBarReport.Value = 100;
            string tempFile = $"Report-{DateTime.Now.ToString("ddMMyyyyHHmmss")}.xlsx";
            workbook.SaveAs(tempFile);
            excelApp.Visible = true;
            btnExport.Enabled = true;
            btnNCPAvailable.Enabled = true;
        }

        public void btnConnect_OnClick(object sender, EventArgs e)
        {
            try
            {
                connectionString = tBoxInputConnString.Text;
                //using (SqlConnection cnn = new SqlConnection(connectionString)) // Original code for SQL Server connection
                using (SqliteConnection cnn = new SqliteConnection(connectionString))
                {
                    btnConnect.Enabled = false;
                    cnn.Open();
                    MessageBox.Show("Conexion exitosa", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tBoxInputConnString.Enabled = false;
                    btnNCPAvailable.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Conexion fallida: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConnect.Enabled = true;
            }
        }

    }
}
