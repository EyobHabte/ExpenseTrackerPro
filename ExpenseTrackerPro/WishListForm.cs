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
    public partial class WishListForm : UserControl
    {
        public WishListForm()
        {
            InitializeComponent();
            displayWishList();
            displayWishListCategList();
        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayWishList();
            displayWishListCategList();
        }
        public void displayWishList()
        {
            wishListData wdata = new wishListData();
            List<wishListData> listData = wdata.wishlsData();

            wishListDataGrid.DataSource = listData;
        }
        public void displayWishListCategList()
        {
            try
            {

                SqlConnection con = new DBConnection().openConnection();

                string selectData = "SELECT category FROM categories WHERE type= @type AND status= @status";
                using (SqlCommand cmd = new SqlCommand(selectData, con))
                {
                    cmd.Parameters.AddWithValue("@type", "Expenses");
                    cmd.Parameters.AddWithValue("@status", "Active");
                    wishlistCategoryCbx.Items.Clear();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        wishlistCategoryCbx.Items.Add(reader["category"].ToString());

                    }
                }
            }
            catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }

        private void wishListAddBtn_Click(object sender, EventArgs e)
        {
            if (wishlistItemTxt.Text == "" || wishlistCategoryCbx.SelectedIndex == -1 || wishlistPriceTxt.Text == "")
            {
                MessageBox.Show("Please Fill all blank Fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {

                    SqlConnection con = new DBConnection().openConnection();

                    string insertData = "INSERT INTO wishlist1(item,category,cost,description,date_insert) VALUES(@item,@cat,@cost,@desc,@date_ins)";
                    using (SqlCommand cmd = new SqlCommand(insertData, con))
                    {
                        cmd.Parameters.AddWithValue("@item", wishlistItemTxt.Text);
                        cmd.Parameters.AddWithValue("@cat", wishlistCategoryCbx.SelectedItem);
                        cmd.Parameters.AddWithValue("@cost", wishlistPriceTxt.Text);
                        cmd.Parameters.AddWithValue("@desc", wishListDescTxt.Text);
                        DateTime today = DateTime.Today;
                        cmd.Parameters.AddWithValue("@date_ins", today);
                        cmd.ExecuteNonQuery();
                        clearFields();
                        MessageBox.Show("Inserted Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
                catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            displayWishList();
        }
        public void clearFields()
        {
            wishlistItemTxt.Text = "";
            wishlistCategoryCbx.SelectedIndex = -1;
            wishlistPriceTxt.Text = "";
            wishListDescTxt.Text = "";
        }

        private void wishListClearBtn_Click(object sender, EventArgs e)
        {
            clearFields();
        }
        private int getID = 0;

        private void wishListUpdateBtn_Click(object sender, EventArgs e)
        {
            if (wishlistItemTxt.Text == "" || wishlistCategoryCbx.SelectedIndex == -1 || wishlistPriceTxt.Text == "" || wishListDescTxt.Text == "")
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

                        string updateData = "UPDATE wishlist1 set item=@item,category=@cat,cost=@cost,description=@desc WHERE id=@id";
                        using (SqlCommand cmd = new SqlCommand(updateData, con))
                        {
                            cmd.Parameters.AddWithValue("@id", getID);
                            cmd.Parameters.AddWithValue("@item", wishlistItemTxt.Text);
                            cmd.Parameters.AddWithValue("@cat", wishlistCategoryCbx.SelectedItem);
                            cmd.Parameters.AddWithValue("@cost", wishlistPriceTxt.Text);
                            cmd.Parameters.AddWithValue("@desc", wishListDescTxt.Text);

                            cmd.ExecuteNonQuery();
                            clearFields();
                            MessageBox.Show("Updated Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                    }
                    catch (Exception dbEx) { MessageBox.Show(dbEx.Message, "Database Error in DBConnection", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }

            }
            displayWishList();
        }

        private void wishListDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = wishListDataGrid.Rows[e.RowIndex];
                getID = (int)row.Cells[0].Value;
                wishlistItemTxt.Text = row.Cells[1].Value.ToString();
                wishlistCategoryCbx.SelectedItem = row.Cells[2].Value.ToString();
                wishlistPriceTxt.Text = row.Cells[3].Value.ToString();
                wishListDescTxt.Text = row.Cells[4].Value.ToString();
            }
        }

        private void wishListDeleteBtn_Click(object sender, EventArgs e)
        {
            if (wishlistItemTxt.Text == "" || wishlistCategoryCbx.SelectedIndex == -1 || wishlistPriceTxt.Text == "" || wishListDescTxt.Text=="")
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

                        string deleteData = "DELETE FROM wishlist1 WHERE id=@id";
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
            displayWishList();
        }
    }

}
