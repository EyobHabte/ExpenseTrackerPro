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
    public partial class ReportForm : UserControl
    {
        public ReportForm()
        {
            InitializeComponent();
            defaultIndex();
            maximumIncome();
            minimumIncome();
            maximumExpense();
            minimumExpense();
            majorExpenditure();
            bestIncomeCategory();
        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            //defaultIndex();
            maximumIncome();
            minimumIncome();
            maximumExpense();
            minimumExpense();
            majorExpenditure();
            bestIncomeCategory();
        }
        public void defaultIndex()
        {
            showByCbx.SelectedIndex = 0;
        }
       
        public void maximumIncome()
        {
            
            if (showByCbx.SelectedIndex == 0)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT Max(amount) From income";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal maxFund = Convert.ToDecimal(result);
                            maximumincomeValueLbl.Text = "Birr " + maxFund.ToString("0.00");
                        }
                        else
                        {
                            maximumincomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if(showByCbx.SelectedIndex == 1)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startYear = new DateTime(today.Year, 1, 1);
                    DateTime endYear = startYear.AddYears(1).AddDays(-1);

                    string query = $"SELECT Max(amount) From income WHERE date_income>=@startYear AND date_income<=@endYear";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startYear", startYear);
                        cmd.Parameters.AddWithValue("@endYear", endYear);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisYearFund = Convert.ToDecimal(result);
                            maximumincomeValueLbl.Text = "Birr " + thisYearFund.ToString("0.00");

                        }
                        else
                        {
                            maximumincomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 2)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                    DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);
                    string query = $"SELECT MAX(amount) From income WHERE date_income>=@startMonth AND date_income<=@endMonth";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startMonth", startMonth);
                        cmd.Parameters.AddWithValue("@endMonth", endMonth);

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisMonthFund = Convert.ToDecimal(result);
                            maximumincomeValueLbl.Text = "Birr " + thisMonthFund.ToString("0.00");

                        }
                        else
                        {
                            maximumincomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if(showByCbx.SelectedIndex == 3) 
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT MAX(amount) From income WHERE date_income=@date_inc";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date_inc", today);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal todayFund = Convert.ToDecimal(result);
                            maximumincomeValueLbl.Text = "Birr " + todayFund.ToString("0.00");
                        }
                        else
                        {
                            maximumincomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


            }
            else
            {
                MessageBox.Show("Please select show option first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void minimumIncome()
        {

            if (showByCbx.SelectedIndex == 0)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT MIN(amount) From income";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal maxFund = Convert.ToDecimal(result);
                            minimumIncomeValueLbl.Text = "Birr " + maxFund.ToString("0.00");
                        }
                        else
                        {
                            minimumIncomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 1)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startYear = new DateTime(today.Year, 1, 1);
                    DateTime endYear = startYear.AddYears(1).AddDays(-1);

                    string query = $"SELECT MIN(amount) From income WHERE date_income>=@startYear AND date_income<=@endYear";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startYear", startYear);
                        cmd.Parameters.AddWithValue("@endYear", endYear);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisYearFund = Convert.ToDecimal(result);
                            minimumIncomeValueLbl.Text = "Birr " + thisYearFund.ToString("0.00");

                        }
                        else
                        {
                            minimumIncomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 2)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                    DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);
                    string query = $"SELECT MIN(amount) From income WHERE date_income>=@startMonth AND date_income<=@endMonth";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startMonth", startMonth);
                        cmd.Parameters.AddWithValue("@endMonth", endMonth);

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisMonthFund = Convert.ToDecimal(result);
                            minimumIncomeValueLbl.Text = "Birr " + thisMonthFund.ToString("0.00");

                        }
                        else
                        {
                            minimumIncomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 3)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT MIN(amount) From income WHERE date_income=@date_inc";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date_inc", today);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal todayFund = Convert.ToDecimal(result);
                            minimumIncomeValueLbl.Text = "Birr " + todayFund.ToString("0.00");
                        }
                        else
                        {
                            minimumIncomeValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


            }
            else
            {
                MessageBox.Show("Please select show option first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void maximumExpense()
        {

            if (showByCbx.SelectedIndex == 0)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT MAX(cost) From expenses";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal totalExpense = Convert.ToDecimal(result);
                            maximumExpenseValueLbl.Text = "Birr " + totalExpense.ToString("0.00");
                        }
                        else
                        {
                            maximumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


            }
            else if (showByCbx.SelectedIndex == 2)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                    DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);
                    string query = $"SELECT MAX(cost) From expenses WHERE date_expense>=@startMonth AND date_expense<=@endMonth";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startMonth", startMonth);
                        cmd.Parameters.AddWithValue("@endMonth", endMonth);

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisMonthExpense = Convert.ToDecimal(result);
                            maximumExpenseValueLbl.Text = "Birr " + thisMonthExpense.ToString("0.00");

                        }
                        else
                        {
                            maximumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 1)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startYear = new DateTime(today.Year, 1, 1);
                    DateTime endYear = startYear.AddYears(1).AddDays(-1);

                    string query = $"SELECT MAX(cost) From expenses WHERE date_expense>=@startYear AND date_expense<=@endYear";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startYear", startYear);
                        cmd.Parameters.AddWithValue("@endYear", endYear);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisYearExpense = Convert.ToDecimal(result);
                            maximumExpenseValueLbl.Text = "Birr " + thisYearExpense.ToString("0.00");

                        }
                        else
                        {
                            maximumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 3)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT MAX(cost) From expenses WHERE date_expense=@date_exp";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date_exp", today);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal todayExpense = Convert.ToDecimal(result);
                            maximumExpenseValueLbl.Text = "Birr " + todayExpense.ToString("0.00");
                        }
                        else
                        {
                            maximumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else
            {
                MessageBox.Show("Please select show option first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void minimumExpense()
        {

            if (showByCbx.SelectedIndex == 0)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT MIN(cost) From expenses";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal totalExpense = Convert.ToDecimal(result);
                            minimumExpenseValueLbl.Text = "Birr " + totalExpense.ToString("0.00");
                        }
                        else
                        {
                            minimumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }


            }
            else if (showByCbx.SelectedIndex == 2)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                    DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);
                    string query = $"SELECT MIN(cost) From expenses WHERE date_expense>=@startMonth AND date_expense<=@endMonth";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startMonth", startMonth);
                        cmd.Parameters.AddWithValue("@endMonth", endMonth);

                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisMonthExpense = Convert.ToDecimal(result);
                            minimumExpenseValueLbl.Text = "Birr " + thisMonthExpense.ToString("0.00");

                        }
                        else
                        {
                            minimumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 1)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startYear = new DateTime(today.Year, 1, 1);
                    DateTime endYear = startYear.AddYears(1).AddDays(-1);

                    string query = $"SELECT MIN(cost) From expenses WHERE date_expense>=@startYear AND date_expense<=@endYear";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@startYear", startYear);
                        cmd.Parameters.AddWithValue("@endYear", endYear);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal thisYearExpense = Convert.ToDecimal(result);
                            minimumExpenseValueLbl.Text = "Birr " + thisYearExpense.ToString("0.00");

                        }
                        else
                        {
                            minimumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 3)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string query = "SELECT MIN(cost) From expenses WHERE date_expense=@date_exp";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date_exp", today);
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value)
                        {
                            decimal todayExpense = Convert.ToDecimal(result);
                            minimumExpenseValueLbl.Text = "Birr " + todayExpense.ToString("0.00");
                        }
                        else
                        {
                            minimumExpenseValueLbl.Text = "Birr 0.00";

                        }
                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else
            {
                MessageBox.Show("Please select show option first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        public void majorExpenditure()
        {
            if (showByCbx.SelectedIndex == 0)
           { 
            try
            {
                
                SqlConnection con = new DBConnection().openConnection();

                string innerQuery = "SELECT MAX(cost) from expenses";
                DataTable dt1 = new DataTable();
                SqlDataAdapter sda1 = new SqlDataAdapter(innerQuery, con);
                sda1.Fill(dt1);
                string query = "SELECT category from expenses WHERE cost="+dt1.Rows[0][0].ToString();
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                majorExpenditureCategoryLbl.Text = dt.Rows[0][0].ToString();
             
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else if(showByCbx.SelectedIndex == 1)
            {
                try
                {
                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                        DateTime startYear = new DateTime(today.Year, 1, 1);
                        DateTime endYear = startYear.AddYears(1).AddDays(-1);

                        // Query to get the maximum cost within the specified date range
                        string getMaxCostQuery = "SELECT MAX(cost) FROM expenses WHERE date_expense >= @startYear AND date_expense <= @endYear";

                        using (SqlCommand getMaxCostCmd = new SqlCommand(getMaxCostQuery, con))
                        {
                            getMaxCostCmd.Parameters.AddWithValue("@startYear", startYear);
                            getMaxCostCmd.Parameters.AddWithValue("@endYear", endYear);

                            // Get the maximum cost
                            object maxCostObj = getMaxCostCmd.ExecuteScalar();
                            if (maxCostObj != null && maxCostObj != DBNull.Value)
                            {
                                decimal maxCost = Convert.ToDecimal(maxCostObj);

                                // Query to get the category with the maximum cost
                                string getCategoryQuery = "SELECT category FROM expenses WHERE cost = @maxCost";

                                using (SqlCommand getCategoryCmd = new SqlCommand(getCategoryQuery, con))
                                {
                                    getCategoryCmd.Parameters.AddWithValue("@maxCost", maxCost);

                                    DataTable dt = new DataTable();
                                    SqlDataAdapter sda = new SqlDataAdapter(getCategoryCmd);
                                    sda.Fill(dt);

  
                                        majorExpenditureCategoryLbl.Text = dt.Rows[0]["category"].ToString();
                                   
                                }
                            }
                            else
                            {

                            majorExpenditureCategoryLbl.Text = "";
                        }
                        }
                    
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 2)
            {
                try
                {
                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                    DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);

                    // Query to get the maximum cost within the specified date range
                    string getMaxCostQuery = "SELECT MAX(cost) FROM expenses WHERE date_expense >= @startMonth AND date_expense <= @endMonth";

                    using (SqlCommand getMaxCostCmd = new SqlCommand(getMaxCostQuery, con))
                    {
                        getMaxCostCmd.Parameters.AddWithValue("@startMonth", startMonth);
                        getMaxCostCmd.Parameters.AddWithValue("@endMonth", endMonth);

                        // Get the maximum cost
                        object maxCostObj = getMaxCostCmd.ExecuteScalar();
                        if (maxCostObj != null && maxCostObj != DBNull.Value)
                        {
                            decimal maxCost = Convert.ToDecimal(maxCostObj);

                            // Query to get the category with the maximum cost
                            string getCategoryQuery = "SELECT category FROM expenses WHERE cost = @maxCost";

                            using (SqlCommand getCategoryCmd = new SqlCommand(getCategoryQuery, con))
                            {
                                getCategoryCmd.Parameters.AddWithValue("@maxCost", maxCost);

                                DataTable dt = new DataTable();
                                SqlDataAdapter sda = new SqlDataAdapter(getCategoryCmd);
                                sda.Fill(dt);


                                majorExpenditureCategoryLbl.Text = dt.Rows[0]["category"].ToString();

                            }
                        }
                        else
                        {

                            majorExpenditureCategoryLbl.Text = "";
                        }
                    }

                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 3)
            {
                try
                {
                    SqlConnection con = new DBConnection().openConnection();
                    
                    string getMaxCostQuery = "SELECT MAX(cost) FROM expenses WHERE date_expense = @date_exp";

                    using (SqlCommand getMaxCostCmd = new SqlCommand(getMaxCostQuery, con))
                    {
                        DateTime today = DateTime.Today;
                        getMaxCostCmd.Parameters.AddWithValue("@date_exp", today);

                        object maxCostObj = getMaxCostCmd.ExecuteScalar();
                        if (maxCostObj != null && maxCostObj != DBNull.Value)
                        {
                            decimal maxCost = Convert.ToDecimal(maxCostObj);

                            string getCategoryQuery = "SELECT category FROM expenses WHERE cost = @maxCost";

                            using (SqlCommand getCategoryCmd = new SqlCommand(getCategoryQuery, con))
                            {
                                getCategoryCmd.Parameters.AddWithValue("@maxCost", maxCost);

                                DataTable dt = new DataTable();
                                SqlDataAdapter sda = new SqlDataAdapter(getCategoryCmd);
                                sda.Fill(dt);


                                majorExpenditureCategoryLbl.Text = dt.Rows[0]["category"].ToString();

                            }
                        }
                        else
                        {

                            majorExpenditureCategoryLbl.Text = "";
                        }
                    }

                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
        }
        public void bestIncomeCategory()
        {
            if (showByCbx.SelectedIndex == 0)
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string innerQuery = "SELECT MAX(amount) from income";
                    DataTable dt1 = new DataTable();
                    SqlDataAdapter sda1 = new SqlDataAdapter(innerQuery, con);
                    sda1.Fill(dt1);
                    string query = "SELECT category from income WHERE amount=" + dt1.Rows[0][0].ToString();
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    bestincomeCategoryLbl.Text = dt.Rows[0][0].ToString();

                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else if (showByCbx.SelectedIndex == 1)
            {
                try
                {
                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startYear = new DateTime(today.Year, 1, 1);
                    DateTime endYear = startYear.AddYears(1).AddDays(-1);

                    string getMaxCostQuery = "SELECT MAX(amount) FROM income WHERE date_income >= @startYear AND date_income <= @endYear";

                    using (SqlCommand getMaxCostCmd = new SqlCommand(getMaxCostQuery, con))
                    {
                        getMaxCostCmd.Parameters.AddWithValue("@startYear", startYear);
                        getMaxCostCmd.Parameters.AddWithValue("@endYear", endYear);

                        object maxCostObj = getMaxCostCmd.ExecuteScalar();
                        if (maxCostObj != null && maxCostObj != DBNull.Value)
                        {
                            decimal maxCost = Convert.ToDecimal(maxCostObj);

                            string getCategoryQuery = "SELECT category FROM income WHERE amount = @maxCost";

                            using (SqlCommand getCategoryCmd = new SqlCommand(getCategoryQuery, con))
                            {
                                getCategoryCmd.Parameters.AddWithValue("@maxCost", maxCost);

                                DataTable dt = new DataTable();
                                SqlDataAdapter sda = new SqlDataAdapter(getCategoryCmd);
                                sda.Fill(dt);


                               bestincomeCategoryLbl.Text = dt.Rows[0]["category"].ToString();

                            }
                        }
                        else
                        {

                            bestincomeCategoryLbl.Text = "";
                        }
                    }

                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 2)
            {
                try
                {
                    SqlConnection con = new DBConnection().openConnection();
                    DateTime today = DateTime.Now.Date;
                    DateTime startMonth = new DateTime(today.Year, today.Month, 1);
                    DateTime endMonth = startMonth.AddMonths(1).AddDays(-1);

                    
                    string getMaxCostQuery = "SELECT MAX(amount) FROM income WHERE date_income >= @startMonth AND date_income <= @endMonth";

                    using (SqlCommand getMaxCostCmd = new SqlCommand(getMaxCostQuery, con))
                    {
                        getMaxCostCmd.Parameters.AddWithValue("@startMonth", startMonth);
                        getMaxCostCmd.Parameters.AddWithValue("@endMonth", endMonth);

                        
                        object maxCostObj = getMaxCostCmd.ExecuteScalar();
                        if (maxCostObj != null && maxCostObj != DBNull.Value)
                        {
                            decimal maxCost = Convert.ToDecimal(maxCostObj);

                            
                            string getCategoryQuery = "SELECT category FROM income WHERE amount = @maxCost";

                            using (SqlCommand getCategoryCmd = new SqlCommand(getCategoryQuery, con))
                            {
                                getCategoryCmd.Parameters.AddWithValue("@maxCost", maxCost);

                                DataTable dt = new DataTable();
                                SqlDataAdapter sda = new SqlDataAdapter(getCategoryCmd);
                                sda.Fill(dt);


                                bestincomeCategoryLbl.Text = dt.Rows[0]["category"].ToString();

                            }
                        }
                        else
                        {

                            bestincomeCategoryLbl.Text = "";
                        }
                    }

                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
            else if (showByCbx.SelectedIndex == 3)
            {
                try
                {
                    SqlConnection con = new DBConnection().openConnection();

                    string getMaxCostQuery = "SELECT MAX(amount) FROM income WHERE date_income = @date_inc";

                    using (SqlCommand getMaxCostCmd = new SqlCommand(getMaxCostQuery, con))
                    {
                        DateTime today = DateTime.Today;
                        getMaxCostCmd.Parameters.AddWithValue("@date_inc", today);

                       
                        object maxCostObj = getMaxCostCmd.ExecuteScalar();
                        if (maxCostObj != null && maxCostObj != DBNull.Value)
                        {
                            decimal maxCost = Convert.ToDecimal(maxCostObj);

                            string getCategoryQuery = "SELECT category FROM income WHERE amount = @maxCost";

                            using (SqlCommand getCategoryCmd = new SqlCommand(getCategoryQuery, con))
                            {
                                getCategoryCmd.Parameters.AddWithValue("@maxCost", maxCost);

                                DataTable dt = new DataTable();
                                SqlDataAdapter sda = new SqlDataAdapter(getCategoryCmd);
                                sda.Fill(dt);


                                bestincomeCategoryLbl.Text = dt.Rows[0]["category"].ToString();

                            }
                        }
                        else
                        {

                            bestincomeCategoryLbl.Text = "";
                        }
                    }

                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
        }

        private void showBtn_Click(object sender, EventArgs e)
        {
            refreshData();
        }
    }
}
