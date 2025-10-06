using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proiect_PAW
{
    public partial class Form7 : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;" +
            "Initial Catalog=Rezervari;Integrated Security=True";
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            LoadRezervariData();
        }

        private void LoadRezervariData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Rezervari", connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridViewR.DataSource = dataTable;
            }
        }
    }
}
