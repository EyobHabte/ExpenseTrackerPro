namespace ExpenseTrackerPro
{
    partial class ExpensesForm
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
            expenseListPanel = new Panel();
            expenseDataGrid = new DataGridView();
            label1 = new Label();
            expenseFormPanel = new Panel();
            expenseClearBtn = new Button();
            expenseDeleteBtn = new Button();
            expenseUpdateBtn = new Button();
            expenseAddBtn = new Button();
            expenseDescTxt = new TextBox();
            label5 = new Label();
            expenseCostTxt = new TextBox();
            label4 = new Label();
            expenseDateTimePicker = new DateTimePicker();
            label3 = new Label();
            expense_categoryCbx = new ComboBox();
            label2 = new Label();
            expenseListPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)expenseDataGrid).BeginInit();
            expenseFormPanel.SuspendLayout();
            SuspendLayout();
            // 
            // expenseListPanel
            // 
            expenseListPanel.BackColor = Color.White;
            expenseListPanel.Controls.Add(expenseDataGrid);
            expenseListPanel.Controls.Add(label1);
            expenseListPanel.Location = new Point(25, 27);
            expenseListPanel.Name = "expenseListPanel";
            expenseListPanel.Size = new Size(1417, 539);
            expenseListPanel.TabIndex = 3;
            // 
            // expenseDataGrid
            // 
            expenseDataGrid.AllowUserToAddRows = false;
            expenseDataGrid.AllowUserToDeleteRows = false;
            expenseDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            expenseDataGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(49, 121, 84);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            expenseDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            expenseDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            expenseDataGrid.EnableHeadersVisualStyles = false;
            expenseDataGrid.Location = new Point(19, 65);
            expenseDataGrid.Name = "expenseDataGrid";
            expenseDataGrid.ReadOnly = true;
            expenseDataGrid.RowHeadersVisible = false;
            expenseDataGrid.RowHeadersWidth = 82;
            expenseDataGrid.Size = new Size(1373, 447);
            expenseDataGrid.TabIndex = 2;
            expenseDataGrid.CellClick += expenseDataGrid_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 10);
            label1.Name = "label1";
            label1.Size = new Size(276, 52);
            label1.TabIndex = 1;
            label1.Text = "Expenses List";
            // 
            // expenseFormPanel
            // 
            expenseFormPanel.BackColor = Color.White;
            expenseFormPanel.Controls.Add(expenseClearBtn);
            expenseFormPanel.Controls.Add(expenseDeleteBtn);
            expenseFormPanel.Controls.Add(expenseUpdateBtn);
            expenseFormPanel.Controls.Add(expenseAddBtn);
            expenseFormPanel.Controls.Add(expenseDescTxt);
            expenseFormPanel.Controls.Add(label5);
            expenseFormPanel.Controls.Add(expenseCostTxt);
            expenseFormPanel.Controls.Add(label4);
            expenseFormPanel.Controls.Add(expenseDateTimePicker);
            expenseFormPanel.Controls.Add(label3);
            expenseFormPanel.Controls.Add(expense_categoryCbx);
            expenseFormPanel.Controls.Add(label2);
            expenseFormPanel.Location = new Point(25, 590);
            expenseFormPanel.Name = "expenseFormPanel";
            expenseFormPanel.Size = new Size(1417, 432);
            expenseFormPanel.TabIndex = 4;
            // 
            // expenseClearBtn
            // 
            expenseClearBtn.BackColor = Color.FromArgb(49, 121, 84);
            expenseClearBtn.FlatAppearance.BorderSize = 0;
            expenseClearBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            expenseClearBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            expenseClearBtn.FlatStyle = FlatStyle.Flat;
            expenseClearBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            expenseClearBtn.ForeColor = Color.White;
            expenseClearBtn.Location = new Point(1041, 353);
            expenseClearBtn.Name = "expenseClearBtn";
            expenseClearBtn.Size = new Size(153, 60);
            expenseClearBtn.TabIndex = 12;
            expenseClearBtn.Text = "Clear";
            expenseClearBtn.UseVisualStyleBackColor = false;
            expenseClearBtn.Click += expenseClearBtn_Click;
            // 
            // expenseDeleteBtn
            // 
            expenseDeleteBtn.BackColor = Color.FromArgb(49, 121, 84);
            expenseDeleteBtn.FlatAppearance.BorderSize = 0;
            expenseDeleteBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            expenseDeleteBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            expenseDeleteBtn.FlatStyle = FlatStyle.Flat;
            expenseDeleteBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            expenseDeleteBtn.ForeColor = Color.White;
            expenseDeleteBtn.Location = new Point(803, 353);
            expenseDeleteBtn.Name = "expenseDeleteBtn";
            expenseDeleteBtn.Size = new Size(153, 60);
            expenseDeleteBtn.TabIndex = 11;
            expenseDeleteBtn.Text = "Delete";
            expenseDeleteBtn.UseVisualStyleBackColor = false;
            expenseDeleteBtn.Click += expenseDeleteBtn_Click;
            // 
            // expenseUpdateBtn
            // 
            expenseUpdateBtn.BackColor = Color.FromArgb(49, 121, 84);
            expenseUpdateBtn.FlatAppearance.BorderSize = 0;
            expenseUpdateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            expenseUpdateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            expenseUpdateBtn.FlatStyle = FlatStyle.Flat;
            expenseUpdateBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            expenseUpdateBtn.ForeColor = Color.White;
            expenseUpdateBtn.Location = new Point(446, 353);
            expenseUpdateBtn.Name = "expenseUpdateBtn";
            expenseUpdateBtn.Size = new Size(153, 60);
            expenseUpdateBtn.TabIndex = 10;
            expenseUpdateBtn.Text = "Update";
            expenseUpdateBtn.UseVisualStyleBackColor = false;
            expenseUpdateBtn.Click += expenseUpdateBtn_Click;
            // 
            // expenseAddBtn
            // 
            expenseAddBtn.BackColor = Color.FromArgb(49, 121, 84);
            expenseAddBtn.FlatAppearance.BorderSize = 0;
            expenseAddBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            expenseAddBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            expenseAddBtn.FlatStyle = FlatStyle.Flat;
            expenseAddBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            expenseAddBtn.ForeColor = Color.White;
            expenseAddBtn.Location = new Point(226, 353);
            expenseAddBtn.Name = "expenseAddBtn";
            expenseAddBtn.Size = new Size(153, 60);
            expenseAddBtn.TabIndex = 9;
            expenseAddBtn.Text = "Add";
            expenseAddBtn.UseVisualStyleBackColor = false;
            expenseAddBtn.Click += expenseAddBtn_Click;
            // 
            // expenseDescTxt
            // 
            expenseDescTxt.BorderStyle = BorderStyle.FixedSingle;
            expenseDescTxt.Location = new Point(896, 31);
            expenseDescTxt.Multiline = true;
            expenseDescTxt.Name = "expenseDescTxt";
            expenseDescTxt.Size = new Size(476, 115);
            expenseDescTxt.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(704, 31);
            label5.Name = "label5";
            label5.Size = new Size(186, 39);
            label5.TabIndex = 7;
            label5.Text = "Description:";
            // 
            // expenseCostTxt
            // 
            expenseCostTxt.BorderStyle = BorderStyle.FixedSingle;
            expenseCostTxt.Location = new Point(226, 255);
            expenseCostTxt.Name = "expenseCostTxt";
            expenseCostTxt.Size = new Size(400, 39);
            expenseCostTxt.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(96, 255);
            label4.Name = "label4";
            label4.Size = new Size(89, 39);
            label4.TabIndex = 5;
            label4.Text = "Cost:";
            // 
            // expenseDateTimePicker
            // 
            expenseDateTimePicker.Location = new Point(226, 32);
            expenseDateTimePicker.Name = "expenseDateTimePicker";
            expenseDateTimePicker.Size = new Size(400, 39);
            expenseDateTimePicker.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(90, 32);
            label3.Name = "label3";
            label3.Size = new Size(95, 39);
            label3.TabIndex = 3;
            label3.Text = "Date:";
            // 
            // expense_categoryCbx
            // 
            expense_categoryCbx.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            expense_categoryCbx.FormattingEnabled = true;
            expense_categoryCbx.Location = new Point(226, 139);
            expense_categoryCbx.Name = "expense_categoryCbx";
            expense_categoryCbx.Size = new Size(400, 48);
            expense_categoryCbx.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 139);
            label2.Name = "label2";
            label2.Size = new Size(155, 39);
            label2.TabIndex = 1;
            label2.Text = "Category:";
            // 
            // ExpensesForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(expenseListPanel);
            Controls.Add(expenseFormPanel);
            Name = "ExpensesForm";
            Size = new Size(1467, 1049);
            expenseListPanel.ResumeLayout(false);
            expenseListPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)expenseDataGrid).EndInit();
            expenseFormPanel.ResumeLayout(false);
            expenseFormPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel expenseListPanel;
        private DataGridView expenseDataGrid;
        private Label label1;
        private Panel expenseFormPanel;
        private Button expenseClearBtn;
        private Button expenseDeleteBtn;
        private Button expenseUpdateBtn;
        private Button expenseAddBtn;
        private TextBox expenseDescTxt;
        private Label label5;
        private TextBox expenseCostTxt;
        private Label label4;
        private DateTimePicker expenseDateTimePicker;
        private Label label3;
        private ComboBox expense_categoryCbx;
        private Label label2;
    }
}
