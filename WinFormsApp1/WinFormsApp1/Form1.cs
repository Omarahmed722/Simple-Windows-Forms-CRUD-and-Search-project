using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["Default"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'Default' is missing from App.config.");

        private string currentTable = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    MessageBox.Show("Connected to the database.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to the database." + Environment.NewLine + ex.Message);
            }
        }

        private void LoadData(string tableOrViewName)
        {
            try
            {
                string query = $"SELECT * FROM {tableOrViewName}";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }

                currentTable = tableOrViewName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loading data failed: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadData("Students");
        }

        private void Teacher_button_Click(object sender, EventArgs e)
        {
            LoadData("Teachers");
        }

        private void button_Subjects_Click(object sender, EventArgs e)
        {
            LoadData("Subjects");
        }

        private void Add4_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (currentTable == "Students")
                {
                    cmd.CommandText = "AddStudent";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Level", txtLevel.Text.Trim());
                }
                else if (currentTable == "Teachers")
                {
                    cmd.CommandText = "AddTeacher";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());

                    if (decimal.TryParse(txtLevel.Text.Trim(), out decimal salary))
                    {
                        cmd.Parameters.AddWithValue("@Salary", salary);
                    }
                    else
                    {
                        MessageBox.Show("Enter a valid salary in the Level field.");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Choose the Students or Teachers table first.");
                    return;
                }

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Added.");
                    LoadData(currentTable);

                    txtFirstName.Text = "";
                    txtLastName.Text = "";
                    txtLevel.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Delete5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a whole row to delete (click the arrow next to the row).");
                return;
            }

            var cellValue = dataGridView1.SelectedRows[0].Cells[0].Value;
            if (cellValue == null) return;

            int id = Convert.ToInt32(cellValue);
            string deleteQuery;

            if (currentTable == "Students")
            {
                deleteQuery = "DELETE FROM Students WHERE StudentID = @id";
            }
            else if (currentTable == "Teachers")
            {
                deleteQuery = "DELETE FROM Teachers WHERE TeacherID = @id";
            }
            else
            {
                MessageBox.Show("This table does not support delete.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Deleted.");
            LoadData(currentTable);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadData("V_StudentSubjects");
        }
    }
}
