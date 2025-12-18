using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ExpenseTrackerPro
{
    public partial class ExpensesForm : UserControl
    {
        public ExpensesForm()
        {
            InitializeComponent();
            displayCategList();
            displayExpensesList();

        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayCategList();
            displayExpensesList();
        }
        public void displayExpensesList()
        {
            ExpensesData edata = new ExpensesData();
            List<ExpensesData> listData = edata.expensesListData();

            expenseDataGrid.DataSource = listData;
        }
        public void displayCategList()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string selectData = "SELECT category FROM categories WHERE type= @type AND status= @status";
                using (SqlCommand cmd = new SqlCommand(selectData, con))
                {
                    cmd.Parameters.AddWithValue("@type", "Expenses");
                    cmd.Parameters.AddWithValue("@status", "Active");
                    expense_categoryCbx.Items.Clear();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        expense_categoryCbx.Items.Add(reader["category"].ToString());
                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }

        private void expenseAddBtn_Click(object sender, EventArgs e)
        {
            if (expense_categoryCbx.SelectedIndex == -1 || expenseCostTxt.Text == "" || expenseDescTxt.Text == "")
            {
                MessageBox.Show("Please Fill all blank Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string insertData = "INSERT INTO expenses(category,cost,description,date_expense,date_insert) VALUES(@cat,@cost,@desc,@date_exp,@date_ins)";
                    using (SqlCommand cmd = new SqlCommand(insertData, con))
                    {
                        cmd.Parameters.AddWithValue("@cat", expense_categoryCbx.SelectedItem);
                        cmd.Parameters.AddWithValue("@cost", expenseCostTxt.Text);
                        cmd.Parameters.AddWithValue("@desc", expenseDescTxt.Text);
                        cmd.Parameters.AddWithValue("@date_exp", expenseDateTimePicker.Value);
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date_ins", today);
                        cmd.ExecuteNonQuery();
                        clearFields();
                        MessageBox.Show("Inserted Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            displayExpensesList();
        }
        public void clearFields()
        {
            expense_categoryCbx.SelectedIndex = -1;
            expenseCostTxt.Text = "";
            expenseDescTxt.Text = "";
        }

        private void expenseClearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }
        private int getID = 0;
        private void expenseUpdateBtn_Click(object sender, EventArgs e)
        {
            if (expense_categoryCbx.SelectedIndex == -1 || expenseCostTxt.Text == "" || expenseDescTxt.Text == "")
            {
                MessageBox.Show("Please Select item first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show("Are you sure you want to update ID: " + getID + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {

                        SqlConnection con = new DBConnection().openConnection();

                        string updateData = "UPDATE expenses set category=@cat,cost=@cost,description=@desc," +
                            "date_expense=@date_exp WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, con))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.Parameters.AddWithValue("@cat", expense_categoryCbx.SelectedItem);
                            cmd.Parameters.AddWithValue("@cost", expenseCostTxt.Text);
                            cmd.Parameters.AddWithValue("@desc", expenseDescTxt.Text);
                            cmd.Parameters.AddWithValue("@date_exp", expenseDateTimePicker.Value);

                            cmd.ExecuteNonQuery();
                            clearFields();
                            MessageBox.Show("Updated Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                    }
                    catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }

            }
            displayExpensesList();
        }

        private void expenseDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = expenseDataGrid.Rows[e.RowIndex];
                getID = (int)row.Cells[0].Value;
                expense_categoryCbx.SelectedItem = row.Cells[1].Value.ToString();
                expenseCostTxt.Text = row.Cells[2].Value.ToString();
                expenseDescTxt.Text = row.Cells[3].Value.ToString();
                expenseDateTimePicker.Value = Convert.ToDateTime(row.Cells[4].Value.ToString());
            }
        }

        private void expenseDeleteBtn_Click(object sender, EventArgs e)
        {
            if (expense_categoryCbx.SelectedIndex == -1 || expenseCostTxt.Text == "" || expenseDescTxt.Text == "")
            {
                MessageBox.Show("Please Select item first", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (MessageBox.Show("Are you sure you want to Delete ID: " + getID + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {

                        SqlConnection con = new DBConnection().openConnection();

                        string deleteData = "DELETE FROM expenses WHERE id=@id";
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
            displayExpensesList();
        }
    }
}
