using System.Data;
using System.Data.SqlClient;
namespace ExpenseTrackerPro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (login_showpass_chbx.Checked)

                login_password_txbx.PasswordChar = '\0';
            else

                login_password_txbx.PasswordChar = '*';
        }

        private void closeLbl_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void login_signupBtn_Click(object sender, EventArgs e)
        {
            RegisterForm2 regForm2 = new RegisterForm2();
            regForm2.Show();
            this.Hide();
        }
        public static string username;
        private void loginBtn_Click(object sender, EventArgs e)
        {
            if (login_username_txbx.Text == "" || login_password_txbx.Text == "")
            {
                MessageBox.Show("Please Fill all blank Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    //check if username already exist
                    string selectData = "SELECT * FROM users WHERE username= @usern AND password= @pass";
                    using (SqlCommand cmd = new SqlCommand(selectData, con))
                    {
                        cmd.Parameters.AddWithValue("@usern", login_username_txbx.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", login_password_txbx.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();

                        adapter.Fill(table);

                        if (table.Rows.Count > 0)
                        {
                            username = login_username_txbx.Text;
                            MessageBox.Show("Login Successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            MainForm mForm = new MainForm();
                            mForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Incorrect username/password", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }
}
