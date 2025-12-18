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

namespace ExpenseTrackerPro
{
    public partial class RegisterForm2 : Form
    {
        //string connectionString = @"Data Source=192.168.1.9;Initial Catalog=expense;User ID=sa;Password=***********;Encrypt=False";
        //SqlConnection connect = new SqlConnection("Data Source=MACC1D4\\SQLEXPRESS;Initial Catalog=expense;Integrated Security=True;Encrypt=False");
        public RegisterForm2()
        {
            InitializeComponent();
        }
        //public bool checkConnection()
        //{
        // return (connect.State == ConnectionState.Closed) ? true : false;
        //}
        private void register_signinBtn_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();

            this.Hide();
        }

        private void regCloseLbl_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void register_showpass_chbx_CheckedChanged(object sender, EventArgs e)
        {
            if (register_showpass_chbx.Checked)
            {
                register_password_txbx.PasswordChar = '\0';
                register_confPassword_txbx.PasswordChar = '\0';
            }
            else
            {
                register_password_txbx.PasswordChar = '*';
                register_confPassword_txbx.PasswordChar = '*';
            }
        }

        private void signupBtn_Click(object sender, EventArgs e)
        {
            if (register_username_txbx.Text == "" || register_password_txbx.Text == "" || register_confPassword_txbx.Text == "")
            {
                MessageBox.Show("Please Fill all blank Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    //check if username already exist
                    string selectUsername = "SELECT * FROM users WHERE username= @usern";
                    using (SqlCommand checkUser = new SqlCommand(selectUsername, con))
                    {
                        checkUser.Parameters.AddWithValue("@usern", register_username_txbx.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(checkUser);
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        if (table.Rows.Count != 0)
                            MessageBox.Show("User Name already exists", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else if (register_password_txbx.Text.Length < 8)
                        {
                            MessageBox.Show("Your password must be atleast 8 characters", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (register_password_txbx.Text != register_confPassword_txbx.Text)
                        {
                            MessageBox.Show("Password doesn't match", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string insertData = "INSERT INTO users(username,password) VALUES(@usern,@pass)";
                            using (SqlCommand insertUser = new SqlCommand(insertData, con))
                            {
                                insertUser.Parameters.AddWithValue("@usern", register_username_txbx.Text.Trim());
                                insertUser.Parameters.AddWithValue("@pass", register_password_txbx.Text.Trim());
                                insertUser.ExecuteNonQuery();
                                MessageBox.Show("Registered successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                con.Close();
                                Form1 loginForm = new Form1();
                                loginForm.Show();
                                this.Hide();
                            }

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}
