using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Data;


namespace StudentCRUDApp_Surname
{
    public partial class Form1 : Form
    {

        SqlConnection conn = new SqlConnection(
               "Server=.\\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;Encrypt=False;"
               );

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Students (FullName, Course, Age) VALUES (@FullName, @Course, @Age)", conn);

                cmd.Parameters.AddWithValue("@FullName", txtName.Text);
                cmd.Parameters.AddWithValue("@Course", txtCourse.Text);
                cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text));

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Added successfully");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Students SET FullName=@FullName, Course=@Course, Age=@Age WHERE StudentID=@StudentID", conn);

                cmd.Parameters.AddWithValue("@StudentID", txtID.Text);
                cmd.Parameters.AddWithValue("@FullName", txtName.Text);
                cmd.Parameters.AddWithValue("@Course", txtCourse.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Updated successfully");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Students WHERE StudentID=@StudentID", conn);

                cmd.Parameters.AddWithValue("@StudentID", txtID.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Deleted successfully");
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                conn.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtID.Text = row.Cells["StudentID"].Value.ToString();
                txtName.Text = row.Cells["FullName"].Value.ToString();
                txtCourse.Text = row.Cells["Course"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
            }
        }


        private void ClearFields()
        {
            txtID.Clear();
            txtName.Clear();
            txtCourse.Clear();
            txtAge.Clear();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
