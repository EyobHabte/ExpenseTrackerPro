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
using System.Globalization;

namespace ExpenseTrackerPro
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            todayIncome();
            displayCategoryList();
            yesterdayIncome();
            thisMonthIncome();
            thisYearIncome();
            todayExpense();
            yesterdayExpense();
            thisMonthExpense();
            thisYearExpense();
            totalIncome();
            totalExpense();
            displayUsername();

        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            todayIncome();
            displayCategoryList();
            yesterdayIncome();
            thisMonthIncome();
            thisYearIncome();
            todayExpense();
            yesterdayExpense();
            thisMonthExpense();
            thisYearExpense();
            totalIncome();
            totalExpense();


        }
        string getUsername = Form1.username;
        public void displayUsername()
        {
            welcomeLbl.Text = "Welcome, " + getUsername;
        }
        private void mainFormCloseLbl_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void dashboardLogoutBtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Hide();
            }
        }
        public void displayCategoryList()
        {
            CategoryData cData = new CategoryData();
            List<CategoryData> listData = cData.categoryListData();
            categoryDataGrid.DataSource = listData;
        }
        private void categoryAddBtn_Click(object sender, EventArgs e)
        {
            if (category_categoryTxt.Text == "" || category_typeCbx.SelectedIndex == -1 || category_statusCbx.SelectedIndex == -1)
            {
                MessageBox.Show("Please Fill all blank Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    //check if username already exist
                    string insertData = "INSERT INTO categories (category,type,status,date_insert)" +
                        "VALUES(@cat,@type,@status,@date)";
                    using (SqlCommand cmd = new SqlCommand(insertData, con))
                    {
                        cmd.Parameters.AddWithValue("@cat", category_categoryTxt.Text.Trim());
                        cmd.Parameters.AddWithValue("@type", category_typeCbx.SelectedItem);
                        cmd.Parameters.AddWithValue("@status", category_statusCbx.SelectedItem);
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date", today);
                        cmd.ExecuteNonQuery();
                        clearFields();
                        MessageBox.Show("Inserted Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            displayCategoryList();
        }
        private int getID = 0;
        private void categoryDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = categoryDataGrid.Rows[e.RowIndex];
                getID = Convert.ToInt32(row.Cells[0].Value);
                category_categoryTxt.Text = row.Cells[1].Value.ToString();
                category_typeCbx.SelectedItem = row.Cells[2].Value.ToString();
                category_statusCbx.SelectedItem = row.Cells[3].Value.ToString();
                category_typeCbx.SelectedItem = row.Cells[2].Value.ToString();
            }
        }
        private void categoryUpdateBtn_Click(object sender, EventArgs e)
        {
            if (category_categoryTxt.Text == "" || category_typeCbx.SelectedIndex == -1 || category_statusCbx.SelectedIndex == -1)
            {
                MessageBox.Show("Please select item first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show("Are you sure you want to update ID: " + getID + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {

                        SqlConnection con = new DBConnection().openConnection();

                        string updateData = "UPDATE categories SET category=@cat,type=@type,status=@status where id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, con))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.Parameters.AddWithValue("@cat", category_categoryTxt.Text.Trim());
                            cmd.Parameters.AddWithValue("@type", category_typeCbx.SelectedItem);
                            cmd.Parameters.AddWithValue("@status", category_statusCbx.SelectedItem);

                            cmd.ExecuteNonQuery();
                            clearFields();
                            MessageBox.Show("Updated Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
            displayCategoryList();
        }
        public void clearFields()
        {
            category_categoryTxt.Text = "";
            category_typeCbx.SelectedIndex = -1;
            category_statusCbx.SelectedIndex = -1;
        }
        private void categoryClearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void categoryDeleteBtn_Click(object sender, EventArgs e)
        {
            if (category_categoryTxt.Text == "" || category_typeCbx.SelectedIndex == -1 || category_statusCbx.SelectedIndex == -1)
            {
                MessageBox.Show("Please select item first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show("Are you sure you want to Delete ID: " + getID + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {

                        SqlConnection con = new DBConnection().openConnection();

                        string deleteData = "Delete From categories WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(deleteData, con))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);


                            cmd.ExecuteNonQuery();
                            clearFields();
                            MessageBox.Show("Deleted Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


                }
            }
            displayCategoryList();
        }
        // DASHBOARD INCOME
        public void todayIncome()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string query = "SELECT SUM(amount) From income WHERE date_income=@date_inc";
                //string query = "SELECT user_id, SUM(amount) WHERE date_income = @date_inc GROUP BY user_id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    DateTime today = DateTime.Today;
                    cmd.Parameters.AddWithValue("@date_inc", today);
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal todayFund = Convert.ToDecimal(result);
                        todayIncomeValueLbl.Text = todayFund.ToString();
                        todayIncomeValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(todayIncomeValueLbl.Text));

                    }
                    else
                    {
                        todayIncomeValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void yesterdayIncome()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string query = "SELECT SUM(amount) From income WHERE CONVERT(DATE,date_income)=DATEADD(day,DATEDIFF(day,0,GETDATE()),-1)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal yesterdayFund = Convert.ToDecimal(result);
                        yesterdayIncomeValueLbl.Text = yesterdayFund.ToString();
                        yesterdayIncomeValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(yesterdayIncomeValueLbl.Text));

                    }
                    else
                    {
                        yesterdayIncomeValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void thisMonthIncome()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();
                DateTime today = DateTime.Now.Date;
                DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);
                string query = $"SELECT SUM(amount) From income WHERE date_income>=@startMonth AND date_income<=@endMonth";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@startMonth", startMonth);
                    cmd.Parameters.AddWithValue("@endMonth", endMonth);

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal thisMonthFund = Convert.ToDecimal(result);
                        thisMonthIncomeValueLbl.Text = thisMonthFund.ToString();
                        thisMonthIncomeValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(thisMonthIncomeValueLbl.Text));

                    }
                    else
                    {
                        thisMonthIncomeValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void thisYearIncome()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();
                DateTime today = DateTime.Now.Date;
                DateTime startYear = new DateTime(today.Year, 1, 1);
                DateTime endYear = startYear.AddYears(1).AddDays(-1);

                string query = $"SELECT SUM(amount) From income WHERE date_income>=@startYear AND date_income<=@endYear";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@startYear", startYear);
                    cmd.Parameters.AddWithValue("@endYear", endYear);
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal thisYearFund = Convert.ToDecimal(result);
                        thisYearIncomeValueLbl.Text = thisYearFund.ToString();
                        thisYearIncomeValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(thisYearIncomeValueLbl.Text));


                    }
                    else
                    {
                        thisYearIncomeValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void totalIncome()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string query = "SELECT SUM(amount) From income";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal totalFund = Convert.ToDecimal(result);
                        totalincomeValueLbl.Text = totalFund.ToString();
                        totalincomeValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(totalincomeValueLbl.Text));


                    }
                    else
                    {
                        totalincomeValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        // DASHBOARD Expenses
        public void todayExpense()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string query = "SELECT SUM(cost) From expenses WHERE date_expense=@date_exp";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    DateTime today = DateTime.Today;
                    cmd.Parameters.AddWithValue("@date_exp", today);
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal todayExpense = Convert.ToDecimal(result);
                        todayExpenseValueLbl.Text = todayExpense.ToString();
                        todayExpenseValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(todayExpenseValueLbl.Text));

                    }
                    else
                    {
                        todayExpenseValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void yesterdayExpense()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string query = "SELECT SUM(cost) From expenses WHERE CONVERT(DATE,date_expense)=DATEADD(day,DATEDIFF(day,0,GETDATE()),-1)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal yesterdayExpense = Convert.ToDecimal(result);
                        yesterdayExpenseValueLbl.Text = yesterdayExpense.ToString();
                        yesterdayExpenseValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(yesterdayExpenseValueLbl.Text));

                    }
                    else
                    {
                        yesterdayExpenseValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void thisMonthExpense()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();
                DateTime today = DateTime.Now.Date;
                DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);
                string query = $"SELECT SUM(cost) From expenses WHERE date_expense>=@startMonth AND date_expense<=@endMonth";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@startMonth", startMonth);
                    cmd.Parameters.AddWithValue("@endMonth", endMonth);

                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal thisMonthExpense = Convert.ToDecimal(result);
                        thisMonthExpenseValueLbl.Text = thisMonthExpense.ToString();
                        thisMonthExpenseValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(thisMonthExpenseValueLbl.Text));

                    }
                    else
                    {
                        thisMonthExpenseValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void thisYearExpense()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();
                DateTime today = DateTime.Now.Date;
                DateTime startYear = new DateTime(today.Year, 1, 1);
                DateTime endYear = startYear.AddYears(1).AddDays(-1);

                string query = $"SELECT SUM(cost) From expenses WHERE date_expense>=@startYear AND date_expense<=@endYear";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@startYear", startYear);
                    cmd.Parameters.AddWithValue("@endYear", endYear);
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal thisYearExpense = Convert.ToDecimal(result);
                        thisYearExpenseValueLbl.Text = thisYearExpense.ToString();
                        thisYearExpenseValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(thisYearExpenseValueLbl.Text));

                    }
                    else
                    {
                        thisYearExpenseValueLbl.Text = "ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        public void totalExpense()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string query = "SELECT SUM(cost) From expenses";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        decimal totalExpense = Convert.ToDecimal(result);
                        totalExpenseValueLbl.Text = totalExpense.ToString();
                        totalExpenseValueLbl.Text = string.Format(CultureInfo.CreateSpecificCulture("en-ET"), "{0:C}", double.Parse(totalExpenseValueLbl.Text));
                    }
                    else
                    {
                        totalExpenseValueLbl.Text = " ETB 0.00";

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


        }
        private void menuPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dashboardBtn_Click(object sender, EventArgs e)
        {
            dashboardPanel.Visible = true;
            categoryPanel.Visible = false;
            incomeForm.Visible = false;
            expensesForm.Visible = false;
            wishListForm1.Visible = false;
            reportForm1.Visible = false;
            changePwdPanel.Visible = false;
            refreshData();
        }


        private void IncomeBtn_Click(object sender, EventArgs e)
        {
            categoryPanel.Visible = false;
            incomeForm.Visible = true;
            expensesForm.Visible = false;
            dashboardPanel.Visible = false;
            wishListForm1.Visible = false;
            reportForm1.Visible = false;
            changePwdPanel.Visible = false;
            IncomeForm iForm = incomeForm as IncomeForm;
            if (iForm != null)
            {
                iForm.refreshData();
            }
        }

        private void expenseBtn_Click(object sender, EventArgs e)
        {
            categoryPanel.Visible = false;
            incomeForm.Visible = false;
            expensesForm.Visible = true;
            dashboardPanel.Visible = false;
            wishListForm1.Visible = false;
            reportForm1.Visible = false;
            changePwdPanel.Visible = false;
            ExpensesForm eForm = expensesForm as ExpensesForm;
            eForm.refreshData();
        }

        private void categoryBtn_Click_1(object sender, EventArgs e)
        {
            categoryPanel.Visible = true;
            incomeForm.Visible = false;
            expensesForm.Visible = false;
            dashboardPanel.Visible = false;
            wishListForm1.Visible = false;
            reportForm1.Visible = false;
            changePwdPanel.Visible = false;
            refreshData();
        }

        private void wishlistBtn_Click(object sender, EventArgs e)
        {
            categoryPanel.Visible = false;
            incomeForm.Visible = false;
            expensesForm.Visible = false;
            dashboardPanel.Visible = false;
            wishListForm1.Visible = true;
            reportForm1.Visible = false;
            changePwdPanel.Visible = false;
            WishListForm wForm = wishListForm1 as WishListForm;
            wForm.refreshData();
        }

        private void ReportBtn_Click(object sender, EventArgs e)
        {
            categoryPanel.Visible = false;
            incomeForm.Visible = false;
            expensesForm.Visible = false;
            dashboardPanel.Visible = false;
            wishListForm1.Visible = false;
            reportForm1.Visible = true;
            changePwdPanel.Visible = false;
            ReportForm rForm = reportForm1 as ReportForm;
            rForm.refreshData();
        }

        private void changePwdPanel_Paint(object sender, PaintEventArgs e)
        {

        }


        private void btnValidatePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;



            string username = getUsername;

            if (txtCurrentPassword.Text == "" || confirmPwdTxt.Text == "" || txtNewPassword.Text == "")
            {
                MessageBox.Show("Please Fill all blank Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (txtNewPassword.Text != confirmPwdTxt.Text)
            {
                MessageBox.Show("Password doesn't match", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    // Check if the current password matches the one in the database
                    string checkCurrentPasswordQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @CurrentPassword";
                    using (SqlCommand checkCurrentPasswordCmd = new SqlCommand(checkCurrentPasswordQuery, con))
                    {
                        checkCurrentPasswordCmd.Parameters.AddWithValue("@Username", username);
                        checkCurrentPasswordCmd.Parameters.AddWithValue("@CurrentPassword", currentPassword);

                        int count = Convert.ToInt32(checkCurrentPasswordCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            // Update the password with the new one
                            string changePasswordQuery = "UPDATE Users SET Password = @NewPassword WHERE Username = @Username";
                            using (SqlCommand changePasswordCmd = new SqlCommand(changePasswordQuery, con))
                            {
                                changePasswordCmd.Parameters.AddWithValue("@NewPassword", newPassword);
                                changePasswordCmd.Parameters.AddWithValue("@Username", username);

                                int rowsAffected = changePasswordCmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Password changed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    con.Close();
                                    Form1 loginForm = new Form1();
                                    loginForm.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Failed to change password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Incorrect current password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void changePwd_showpass_chbx_CheckedChanged(object sender, EventArgs e)
        {
            if (changePwd_showpass_chbx.Checked)
            {
                txtNewPassword.PasswordChar = '\0';
                confirmPwdTxt.PasswordChar = '\0';
            }
            else
            {
                txtNewPassword.PasswordChar = '*';
                confirmPwdTxt.PasswordChar = '*';
            }
        }

        private void changePwdBtn_Click(object sender, EventArgs e)
        {
            categoryPanel.Visible = false;
            incomeForm.Visible = false;
            expensesForm.Visible = false;
            dashboardPanel.Visible = false;
            wishListForm1.Visible = false;
            reportForm1.Visible = false;
            changePwdPanel.Visible = true;
        }

        private void todayIncomeValueLbl_Click(object sender, EventArgs e)
        {

        }

        private void todayIncomePanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
