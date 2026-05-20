using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace NADAL_IT201NS_LABACT4_CRUD
{
    public partial class Form1 : Form
    {
        // Connection String
        private readonly string connectionString = "server=localhost;database=studentdb;uid=root;pwd=1234;";

        public Form1()
        {
            InitializeComponent();

            // Wire up event handlers (designer may not have wired them)
            this.btnAdd.Click += this.btnAdd_Click;
            this.btnUpdate.Click += this.btnUpdate_Click;
            this.btnDelete.Click += this.btnDelete_Click;
            this.btnLoad.Click += this.btnLoad_Click;
            this.dgvStudents.CellClick += this.dgvStudents_CellClick;
        }

        // LOAD STUDENTS
        private void LoadStudents()
        {
            using (MySqlConnection conn = new MySqlConnection(this.connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM students";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                this.dgvStudents.DataSource = dt;
            }
        }

        // ADD BUTTON
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(this.connectionString))
            {
                conn.Open();

                string query = "INSERT INTO students(firstname, lastname, course) VALUES(@firstname,@lastname,@course)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@firstname", this.txtFirstname.Text);
                cmd.Parameters.AddWithValue("@lastname", this.txtLastname.Text);
                cmd.Parameters.AddWithValue("@course", this.txtCourse.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student Added!");

                LoadStudents();
            }
        }

        // UPDATE BUTTON
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (this.dgvStudents.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(this.dgvStudents.SelectedRows[0].Cells["student_id"].Value);

                using (MySqlConnection conn = new MySqlConnection(this.connectionString))
                {
                    conn.Open();

                    string query = "UPDATE students SET firstname=@firstname, lastname=@lastname, course=@course WHERE student_id=@id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@firstname", this.txtFirstname.Text);
                    cmd.Parameters.AddWithValue("@lastname", this.txtLastname.Text);
                    cmd.Parameters.AddWithValue("@course", this.txtCourse.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Updated!");

                    LoadStudents();
                }
            }
        }

        // DELETE BUTTON
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.dgvStudents.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(this.dgvStudents.SelectedRows[0].Cells["student_id"].Value);

                using (MySqlConnection conn = new MySqlConnection(this.connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM students WHERE student_id=@id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Deleted!");

                    LoadStudents();
                }
            }
        }

        // LOAD BUTTON
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        // DATAGRIDVIEW CELL CLICK
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvStudents.Rows[e.RowIndex];

                this.txtFirstname.Text = row.Cells["firstname"].Value?.ToString() ?? string.Empty;
                this.txtLastname.Text = row.Cells["lastname"].Value?.ToString() ?? string.Empty;
                this.txtCourse.Text = row.Cells["course"].Value?.ToString() ?? string.Empty;
            }
        }
    }
}
