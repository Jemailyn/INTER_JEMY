using crud;
using MySql.Data.MySqlClient;
using System.Data;
using System.Xml.Linq;

namespace StudentGradingSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void LoadData()
        {


            // clear fields
            txtStudentName.Clear();
            txtCourse.Clear();
            txtPrelim.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {

                db.Open();

                string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                cmd.Dispose();


                if (count > 0)
                {
                    MessageBox.Show("Login Successfuly");

                    // open main form (optional)
                    // Form2 f = new Form2();
                    // f.Show();
                    // this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            {


                DBConnect db = new DBConnect();

                try
                {

                    db.Open();

                    // check inputs
                    if (txtStudentName.Text == "" || txtCourse.Text == "" ||
                        txtPrelim.Text == "" || txtMidterm.Text == "" || txtFinal.Text == "")
                    {
                        MessageBox.Show("Complete all fields!");
                        return;
                    }

                    // compute grades
                    double prelim = Convert.ToDouble(txtPrelim.Text);
                    double midterm = Convert.ToDouble(txtMidterm.Text);
                    double final = Convert.ToDouble(txtFinal.Text);

                    double average = (prelim + midterm + final) / 3;

                    // insert query
                    string query = "INSERT INTO students (name, course, prelim, midterm, final, average) " +
                                   "VALUES(@name, @course, @prelim, @midterm, @final, @avg)";

                    MySql.Data.MySqlClient.MySqlCommand cmd =
                   new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                    cmd.Parameters.AddWithValue("@name", txtStudentName.Text);
                    cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                    cmd.Parameters.AddWithValue("@prelim", prelim);
                    cmd.Parameters.AddWithValue("@midterm", midterm);
                    cmd.Parameters.AddWithValue("@final", final);
                    cmd.Parameters.AddWithValue("@avg", average);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Added Successfully!");

                    LoadData(); // refresh table

                    // clear fields
                    txtStudentName.Clear();
                    txtCourse.Clear();
                    txtPrelim.Clear();
                    txtMidterm.Clear();
                    txtFinal.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    db.Close();
                }

            }
        }
        void ComputeAverage()
        {
            double p = 0, m = 0, f = 0;

            double.TryParse(txtPrelim.Text, out p);
            double.TryParse(txtMidterm.Text, out m);
            double.TryParse(txtFinal.Text, out f);

            double avg = (p + m + f) / 3;

            txtAverage.Text = avg.ToString("0.00");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            {
                string connString = "server=localhost;database=student_db;uid=root;pwd=;";
                MySqlConnection db = new MySqlConnection(connString);

                try
                {
                    db.Open();

                    double prelim = Convert.ToDouble(txtPrelim.Text);
                    double midterm = Convert.ToDouble(txtMidterm.Text);
                    double final = Convert.ToDouble(txtFinal.Text);

                    double average = (prelim + midterm + final) / 3;

                    string remarks = (average >= 75) ? "Pass" : "Fail";

                    string query = "UPDATE students SET " +
                                   "name=@name, course=@course, prelim=@prelim, midterm=@midterm, final=@final, average=@avg  " +
                                   "WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(query, db);


                    cmd.Parameters.AddWithValue("@name", txtStudentName.Text);
                    cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                    cmd.Parameters.AddWithValue("@prelim", prelim);
                    cmd.Parameters.AddWithValue("@midterm", midterm);
                    cmd.Parameters.AddWithValue("@final", final);
                    cmd.Parameters.AddWithValue("@avg", average);
                    cmd.Parameters.AddWithValue("@remarks", remarks);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Updated Successfully!");

                    db.Close();

                    // refresh table
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Refresh();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                
                txtStudentName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtCourse.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                txtPrelim.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                txtMidterm.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
                txtFinal.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            }
        }
    }
}
