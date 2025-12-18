namespace ExpenseTrackerPro
{
    partial class IncomeForm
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
            incomeListPanel = new Panel();
            incomeDataGrid = new DataGridView();
            label1 = new Label();
            incomeFormPanel = new Panel();
            incomeClearBtn = new Button();
            incomeDeleteBtn = new Button();
            incomeUpdateBtn = new Button();
            incomeAddBtn = new Button();
            incomeDescTxt = new TextBox();
            label5 = new Label();
            incomeAmountTxt = new TextBox();
            label4 = new Label();
            incomedateTimePicker = new DateTimePicker();
            label3 = new Label();
            income_categoryCbx = new ComboBox();
            label2 = new Label();
            incomeListPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)incomeDataGrid).BeginInit();
            incomeFormPanel.SuspendLayout();
            SuspendLayout();
            // 
            // incomeListPanel
            // 
            incomeListPanel.BackColor = Color.White;
            incomeListPanel.Controls.Add(incomeDataGrid);
            incomeListPanel.Controls.Add(label1);
            incomeListPanel.Location = new Point(26, 37);
            incomeListPanel.Name = "incomeListPanel";
            incomeListPanel.Size = new Size(1417, 539);
            incomeListPanel.TabIndex = 0;
            // 
            // incomeDataGrid
            // 
            incomeDataGrid.AllowUserToAddRows = false;
            incomeDataGrid.AllowUserToDeleteRows = false;
            incomeDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            incomeDataGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(49, 121, 84);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            incomeDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            incomeDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            incomeDataGrid.EnableHeadersVisualStyles = false;
            incomeDataGrid.Location = new Point(19, 65);
            incomeDataGrid.Name = "incomeDataGrid";
            incomeDataGrid.ReadOnly = true;
            incomeDataGrid.RowHeadersVisible = false;
            incomeDataGrid.RowHeadersWidth = 82;
            incomeDataGrid.Size = new Size(1373, 447);
            incomeDataGrid.TabIndex = 2;
            incomeDataGrid.CellClick += incomeDataGrid_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 10);
            label1.Name = "label1";
            label1.Size = new Size(241, 52);
            label1.TabIndex = 1;
            label1.Text = "Income List";
            // 
            // incomeFormPanel
            // 
            incomeFormPanel.BackColor = Color.White;
            incomeFormPanel.Controls.Add(incomeClearBtn);
            incomeFormPanel.Controls.Add(incomeDeleteBtn);
            incomeFormPanel.Controls.Add(incomeUpdateBtn);
            incomeFormPanel.Controls.Add(incomeAddBtn);
            incomeFormPanel.Controls.Add(incomeDescTxt);
            incomeFormPanel.Controls.Add(label5);
            incomeFormPanel.Controls.Add(incomeAmountTxt);
            incomeFormPanel.Controls.Add(label4);
            incomeFormPanel.Controls.Add(incomedateTimePicker);
            incomeFormPanel.Controls.Add(label3);
            incomeFormPanel.Controls.Add(income_categoryCbx);
            incomeFormPanel.Controls.Add(label2);
            incomeFormPanel.Location = new Point(26, 600);
            incomeFormPanel.Name = "incomeFormPanel";
            incomeFormPanel.Size = new Size(1417, 432);
            incomeFormPanel.TabIndex = 2;
            // 
            // incomeClearBtn
            // 
            incomeClearBtn.BackColor = Color.FromArgb(49, 121, 84);
            incomeClearBtn.FlatAppearance.BorderSize = 0;
            incomeClearBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            incomeClearBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            incomeClearBtn.FlatStyle = FlatStyle.Flat;
            incomeClearBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            incomeClearBtn.ForeColor = Color.White;
            incomeClearBtn.Location = new Point(1041, 353);
            incomeClearBtn.Name = "incomeClearBtn";
            incomeClearBtn.Size = new Size(153, 60);
            incomeClearBtn.TabIndex = 12;
            incomeClearBtn.Text = "Clear";
            incomeClearBtn.UseVisualStyleBackColor = false;
            incomeClearBtn.Click += incomeClearBtn_Click;
            // 
            // incomeDeleteBtn
            // 
            incomeDeleteBtn.BackColor = Color.FromArgb(49, 121, 84);
            incomeDeleteBtn.FlatAppearance.BorderSize = 0;
            incomeDeleteBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            incomeDeleteBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            incomeDeleteBtn.FlatStyle = FlatStyle.Flat;
            incomeDeleteBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            incomeDeleteBtn.ForeColor = Color.White;
            incomeDeleteBtn.Location = new Point(803, 353);
            incomeDeleteBtn.Name = "incomeDeleteBtn";
            incomeDeleteBtn.Size = new Size(153, 60);
            incomeDeleteBtn.TabIndex = 11;
            incomeDeleteBtn.Text = "Delete";
            incomeDeleteBtn.UseVisualStyleBackColor = false;
            incomeDeleteBtn.Click += incomeDeleteBtn_Click;
            // 
            // incomeUpdateBtn
            // 
            incomeUpdateBtn.BackColor = Color.FromArgb(49, 121, 84);
            incomeUpdateBtn.FlatAppearance.BorderSize = 0;
            incomeUpdateBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            incomeUpdateBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            incomeUpdateBtn.FlatStyle = FlatStyle.Flat;
            incomeUpdateBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            incomeUpdateBtn.ForeColor = Color.White;
            incomeUpdateBtn.Location = new Point(446, 353);
            incomeUpdateBtn.Name = "incomeUpdateBtn";
            incomeUpdateBtn.Size = new Size(153, 60);
            incomeUpdateBtn.TabIndex = 10;
            incomeUpdateBtn.Text = "Update";
            incomeUpdateBtn.UseVisualStyleBackColor = false;
            incomeUpdateBtn.Click += incomeUpdateBtn_Click;
            // 
            // incomeAddBtn
            // 
            incomeAddBtn.BackColor = Color.FromArgb(49, 121, 84);
            incomeAddBtn.FlatAppearance.BorderSize = 0;
            incomeAddBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            incomeAddBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            incomeAddBtn.FlatStyle = FlatStyle.Flat;
            incomeAddBtn.Font = new Font("Microsoft Sans Serif", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            incomeAddBtn.ForeColor = Color.White;
            incomeAddBtn.Location = new Point(226, 353);
            incomeAddBtn.Name = "incomeAddBtn";
            incomeAddBtn.Size = new Size(153, 60);
            incomeAddBtn.TabIndex = 9;
            incomeAddBtn.Text = "Add";
            incomeAddBtn.UseVisualStyleBackColor = false;
            incomeAddBtn.Click += incomeAddBtn_Click;
            // 
            // incomeDescTxt
            // 
            incomeDescTxt.BorderStyle = BorderStyle.FixedSingle;
            incomeDescTxt.Location = new Point(896, 31);
            incomeDescTxt.Multiline = true;
            incomeDescTxt.Name = "incomeDescTxt";
            incomeDescTxt.Size = new Size(476, 115);
            incomeDescTxt.TabIndex = 8;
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
            // incomeAmountTxt
            // 
            incomeAmountTxt.BorderStyle = BorderStyle.FixedSingle;
            incomeAmountTxt.Location = new Point(226, 255);
            incomeAmountTxt.Name = "incomeAmountTxt";
            incomeAmountTxt.Size = new Size(400, 39);
            incomeAmountTxt.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(47, 252);
            label4.Name = "label4";
            label4.Size = new Size(138, 39);
            label4.TabIndex = 5;
            label4.Text = "Amount:";
            // 
            // incomedateTimePicker
            // 
            incomedateTimePicker.Location = new Point(226, 32);
            incomedateTimePicker.Name = "incomedateTimePicker";
            incomedateTimePicker.Size = new Size(400, 39);
            incomedateTimePicker.TabIndex = 4;
            incomedateTimePicker.ValueChanged += incomedateTimePicker_ValueChanged;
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
            // income_categoryCbx
            // 
            income_categoryCbx.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            income_categoryCbx.FormattingEnabled = true;
            income_categoryCbx.Location = new Point(226, 139);
            income_categoryCbx.Name = "income_categoryCbx";
            income_categoryCbx.Size = new Size(400, 48);
            income_categoryCbx.TabIndex = 2;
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
            // IncomeForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(incomeFormPanel);
            Controls.Add(incomeListPanel);
            Name = "IncomeForm";
            Size = new Size(1467, 1049);
            incomeListPanel.ResumeLayout(false);
            incomeListPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)incomeDataGrid).EndInit();
            incomeFormPanel.ResumeLayout(false);
            incomeFormPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel incomeListPanel;
        private Label label1;
        private Panel incomeFormPanel;
        private Label label2;
        private ComboBox income_categoryCbx;
        private TextBox incomeAmountTxt;
        private Label label4;
        private DateTimePicker incomedateTimePicker;
        private Label label3;
        private TextBox incomeDescTxt;
        private Label label5;
        private Button incomeClearBtn;
        private Button incomeDeleteBtn;
        private Button incomeUpdateBtn;
        private Button incomeAddBtn;
        private DataGridView incomeDataGrid;
    }
}
