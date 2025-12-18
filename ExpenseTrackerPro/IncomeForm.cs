using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace ExpenseTrackerPro
{
    public partial class IncomeForm : UserControl
    {
        public IncomeForm()
        {
            InitializeComponent();
            displayIncomeCategList();
            displayIncomeList();
        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayIncomeCategList();
            displayIncomeList();
        }
        public void displayIncomeCategList()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string selectData = "SELECT category FROM categories WHERE type= @type AND status= @status";
                using (SqlCommand cmd = new SqlCommand(selectData, con))
                {
                    cmd.Parameters.AddWithValue("@type", "Income");
                    cmd.Parameters.AddWithValue("@status", "Active");
                    income_categoryCbx.Items.Clear();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        income_categoryCbx.Items.Add(reader["category"].ToString());

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }
        public void displayIncomeList()
        {
            IncomeData idata = new IncomeData();
            List<IncomeData> listData = idata.incomeListData();

            incomeDataGrid.DataSource = listData;
        }
        private void incomeAddBtn_Click(object sender, EventArgs e)
        {
            if (income_categoryCbx.SelectedIndex == -1 || incomeAmountTxt.Text == "" || incomeDescTxt.Text == "")
            {
                MessageBox.Show("Please Fill all blank Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string insertData = "INSERT INTO income(category,amount,description,date_income,date_insert) VALUES(@cat,@amt,@desc,@date_inc,@date_ins)";
                    using (SqlCommand cmd = new SqlCommand(insertData, con))
                    {
                        cmd.Parameters.AddWithValue("@cat", income_categoryCbx.SelectedItem);
                        cmd.Parameters.AddWithValue("@amt", incomeAmountTxt.Text);
                        cmd.Parameters.AddWithValue("@desc", incomeDescTxt.Text);
                        cmd.Parameters.AddWithValue("@date_inc", incomedateTimePicker.Value);
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date_ins", today);
                        cmd.ExecuteNonQuery();
                        clearFields();
                        MessageBox.Show("Inserted Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            displayIncomeList();
        }
        public void clearFields()
        {
            income_categoryCbx.SelectedIndex = -1;
            incomeAmountTxt.Text = "";
            incomeDescTxt.Text = "";
        }
        private void incomeClearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void incomeUpdateBtn_Click(object sender, EventArgs e)
        {
            if (income_categoryCbx.SelectedIndex == -1 || incomeAmountTxt.Text == "" || incomeDescTxt.Text == "")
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

                        string updateData = "UPDATE income set category=@cat,amount=@amt,description=@desc," +
                            "date_income=@date_inc WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, con))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.Parameters.AddWithValue("@cat", income_categoryCbx.SelectedItem);
                            cmd.Parameters.AddWithValue("@amt", incomeAmountTxt.Text);
                            cmd.Parameters.AddWithValue("@desc", incomeDescTxt.Text);
                            cmd.Parameters.AddWithValue("@date_inc", incomedateTimePicker.Value);

                            cmd.ExecuteNonQuery();
                            clearFields();
                            MessageBox.Show("Updated Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                    }
                    catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }

            }
            displayIncomeList();
        }
        private int getID = 0;
        private void incomeDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = incomeDataGrid.Rows[e.RowIndex];
                getID = (int)row.Cells[0].Value;
                income_categoryCbx.SelectedItem = row.Cells[1].Value.ToString();
                incomeAmountTxt.Text = row.Cells[2].Value.ToString();
                incomeDescTxt.Text = row.Cells[3].Value.ToString();
                incomedateTimePicker.Value = Convert.ToDateTime(row.Cells[4].Value.ToString());
            }
        }

        private void incomeDeleteBtn_Click(object sender, EventArgs e)
        {
            if (income_categoryCbx.SelectedIndex == -1 || incomeAmountTxt.Text == "" || incomeDescTxt.Text == "")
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

                        string deleteData = "DELETE FROM income WHERE id=@id";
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
            displayIncomeList();
        }

        private void incomedateTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
