namespace ExpenseTrackerPro
{
    partial class WishListForm
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            wishListPanel = new Panel();
            wishListDataGrid = new DataGridView();
            label1 = new Label();
            wishListFormPanel = new Panel();
            wishlistItemTxt = new TextBox();
            label6 = new Label();
            wishListClearBtn = new Button();
            wishListDeleteBtn = new Button();
            wishListUpdateBtn = new Button();
            wishListAddBtn = new Button();
            wishListDescTxt = new TextBox();
            label5 = new Label();
            wishlistPriceTxt = new TextBox();
            label4 = new Label();
            wishlistCategoryCbx = new ComboBox();
            label2 = new Label();
            wishListPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)wishListDataGrid).BeginInit();
            wishListFormPanel.SuspendLayout();
            SuspendLayout();
            // 
            // wishListPanel
            // 
            wishListPanel.BackColor = Color.White;
            wishListPanel.Controls.Add(wishListDataGrid);
            wishListPanel.Controls.Add(label1);
            wishListPanel.Location = new Point(25, 27);
            wishListPanel.Name = "wishListPanel";
            wishListPanel.Size = new Size(1417, 539);
            wishListPanel.TabIndex = 3;
            // 
            // wishListDataGrid
            // 
            wishListDataGrid.AllowUserToAddRows = false;
            wishListDataGrid.AllowUserToDeleteRows = false;
            wishListDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            wishListDataGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(49, 121, 84);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            wishListDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            wishListDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            wishListDataGrid.EnableHeadersVisualStyles = false;
            wishListDataGrid.Location = new Point(19, 65);
            wishListDataGrid.Name = "wishListDataGrid";
            wishListDataGrid.ReadOnly = true;
            wishListDataGrid.RowHeadersVisible = false;
            wishListDataGrid.RowHeadersWidth = 82;
            wishListDataGrid.Size = new Size(1373, 447);
            wishListDataGrid.TabIndex = 2;
            wishListDataGrid.CellClick += wishListDataGrid_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 10);
            label1.Name = "label1";
            label1.Size = new Size(178, 52);
            label1.TabIndex = 1;
            label1.Text = "WishList";
            // 
            // wishListFormPanel
            // 
            wishListFormPanel.BackColor = Color.White;
            wishListFormPanel.Controls.Add(wishlistItemTxt);
            wishListFormPanel.Controls.Add(label6);
            wishListFormPanel.Controls.Add(wishListClearBtn);
            wishListFormPanel.Controls.Add(wishListDeleteBtn);
            wishListFormPanel.Controls.Add(wishListUpdateBtn);
            wishListFormPanel.Controls.Add(wishListAddBtn);
            wishListFormPanel.Controls.Add(wishListDescTxt);
            wishListFormPanel.Controls.Add(label5);
            wishListFormPanel.Controls.Add(wishlistPriceTxt);
            wishListFormPanel.Controls.Add(label4);
            wishListFormPanel.Controls.Add(wishlistCategoryCbx);
            wishListFormPanel.Controls.Add(label2);
            wishListFormPanel.Location = new Point(25, 590);
            wishListFormPanel.Name = "wishListFormPanel";
            wishListFormPanel.Size = new Size(1417, 432);
            wishListFormPanel.TabIndex = 4;
            // 
            // wishlistItemTxt
            // 
            wishlistItemTxt.BorderStyle = BorderStyle.FixedSingle;
            wishlistItemTxt.Location = new Point(215, 28);
            wishlistItemTxt.Name = "wishlistItemTxt";
            wishlistItemTxt.Size = new Size(400, 39);
            wishlistItemTxt.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(36, 25);
            label6.Name = "label6";
            label6.Size = new Size(95, 39);
            label6.TabIndex = 13;
            label6.Text = "Item:";
            // 
            // wishListClearBtn
            // 
            wishListClearBtn.BackColor = Color.FromArgb(49, 121, 84);
            wishListClearBtn.FlatAppearance.BorderSize = 0;
            wishListClearBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            wishListClearBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            wishListClearBtn.FlatStyle = FlatStyle.Flat;
            wishListClearBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            wishListClearBtn.ForeColor = Color.White;
            wishListClearBtn.Location = new Point(1041, 353);
            wishListClearBtn.Name = "wishListClearBtn";
            wishListClearBtn.Size = new Size(153, 60);
            wishListClearBtn.TabIndex = 12;
            wishListClearBtn.Text = "Clear";
            wishListClearBtn.UseVisualStyleBackColor = false;
            wishListClearBtn.Click += wishListClearBtn_Click;
            // 
            // wishListDeleteBtn
            // 
            wishListDeleteBtn.BackColor = Color.FromArgb(49, 121, 84);
            wishListDeleteBtn.FlatAppearance.BorderSize = 0;
            wishListDeleteBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            wishListDeleteBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            wishListDeleteBtn.FlatStyle = FlatStyle.Flat;
            wishListDeleteBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            wishListDeleteBtn.ForeColor = Color.White;
            wishListDeleteBtn.Location = new Point(803, 353);
            wishListDeleteBtn.Name = "wishListDeleteBtn";
            wishListDeleteBtn.Size = new Size(153, 60);
            wishListDeleteBtn.TabIndex = 11;
            wishListDeleteBtn.Text = "Delete";
            wishListDeleteBtn.UseVisualStyleBackColor = false;
            wishListDeleteBtn.Click += wishListDeleteBtn_Click;
            // 
            // wishListUpdateBtn
            // 
            wishListUpdateBtn.BackColor = Color.FromArgb(49, 121, 84);
            wishListUpdateBtn.FlatAppearance.BorderSize = 0;
            wishListUpdateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            wishListUpdateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            wishListUpdateBtn.FlatStyle = FlatStyle.Flat;
            wishListUpdateBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            wishListUpdateBtn.ForeColor = Color.White;
            wishListUpdateBtn.Location = new Point(446, 353);
            wishListUpdateBtn.Name = "wishListUpdateBtn";
            wishListUpdateBtn.Size = new Size(153, 60);
            wishListUpdateBtn.TabIndex = 10;
            wishListUpdateBtn.Text = "Update";
            wishListUpdateBtn.UseVisualStyleBackColor = false;
            wishListUpdateBtn.Click += wishListUpdateBtn_Click;
            // 
            // wishListAddBtn
            // 
            wishListAddBtn.BackColor = Color.FromArgb(49, 121, 84);
            wishListAddBtn.FlatAppearance.BorderSize = 0;
            wishListAddBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            wishListAddBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            wishListAddBtn.FlatStyle = FlatStyle.Flat;
            wishListAddBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            wishListAddBtn.ForeColor = Color.White;
            wishListAddBtn.Location = new Point(226, 353);
            wishListAddBtn.Name = "wishListAddBtn";
            wishListAddBtn.Size = new Size(153, 60);
            wishListAddBtn.TabIndex = 9;
            wishListAddBtn.Text = "Add";
            wishListAddBtn.UseVisualStyleBackColor = false;
            wishListAddBtn.Click += wishListAddBtn_Click;
            // 
            // wishListDescTxt
            // 
            wishListDescTxt.BorderStyle = BorderStyle.FixedSingle;
            wishListDescTxt.Location = new Point(892, 29);
            wishListDescTxt.Multiline = true;
            wishListDescTxt.Name = "wishListDescTxt";
            wishListDescTxt.Size = new Size(476, 115);
            wishListDescTxt.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(700, 29);
            label5.Name = "label5";
            label5.Size = new Size(186, 39);
            label5.TabIndex = 7;
            label5.Text = "Description:";
            // 
            // wishlistPriceTxt
            // 
            wishlistPriceTxt.BorderStyle = BorderStyle.FixedSingle;
            wishlistPriceTxt.Location = new Point(215, 223);
            wishlistPriceTxt.Name = "wishlistPriceTxt";
            wishlistPriceTxt.Size = new Size(400, 39);
            wishlistPriceTxt.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(36, 220);
            label4.Name = "label4";
            label4.Size = new Size(89, 39);
            label4.TabIndex = 5;
            label4.Text = "Cost:";
            // 
            // wishlistCategoryCbx
            // 
            wishlistCategoryCbx.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            wishlistCategoryCbx.FormattingEnabled = true;
            wishlistCategoryCbx.Location = new Point(224, 113);
            wishlistCategoryCbx.Name = "wishlistCategoryCbx";
            wishlistCategoryCbx.Size = new Size(400, 48);
            wishlistCategoryCbx.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(28, 113);
            label2.Name = "label2";
            label2.Size = new Size(155, 39);
            label2.TabIndex = 1;
            label2.Text = "Category:";
            // 
            // WishListForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(wishListPanel);
            Controls.Add(wishListFormPanel);
            Name = "WishListForm";
            Size = new Size(1467, 1049);
            wishListPanel.ResumeLayout(false);
            wishListPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)wishListDataGrid).EndInit();
            wishListFormPanel.ResumeLayout(false);
            wishListFormPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel wishListPanel;
        private DataGridView wishListDataGrid;
        private Label label1;
        private Panel wishListFormPanel;
        private Button wishListClearBtn;
        private Button wishListDeleteBtn;
        private Button wishListUpdateBtn;
        private Button wishListAddBtn;
        private TextBox wishListDescTxt;
        private Label label5;
        private TextBox wishlistPriceTxt;
        private Label label4;
        private ComboBox wishlistCategoryCbx;
        private Label label2;
        private TextBox wishlistItemTxt;
        private Label label6;
    }
}
