namespace ExpenseTrackerPro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            login_signupBtn = new Button();
            label6 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            loginCloseLbl = new Label();
            label3 = new Label();
            label4 = new Label();
            login_username_txbx = new TextBox();
            login_password_txbx = new TextBox();
            label5 = new Label();
            loginBtn = new Button();
            login_showpass_chbx = new CheckBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(49, 121, 84);
            panel1.Controls.Add(login_signupBtn);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(674, 972);
            panel1.TabIndex = 0;
            // 
            // login_signupBtn
            // 
            login_signupBtn.BackColor = Color.FromArgb(49, 121, 84);
            login_signupBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            login_signupBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            login_signupBtn.FlatStyle = FlatStyle.Flat;
            login_signupBtn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_signupBtn.ForeColor = Color.White;
            login_signupBtn.Location = new Point(23, 850);
            login_signupBtn.Name = "login_signupBtn";
            login_signupBtn.Size = new Size(627, 80);
            login_signupBtn.TabIndex = 9;
            login_signupBtn.Text = "SIGNUP";
            login_signupBtn.UseVisualStyleBackColor = false;
            login_signupBtn.Click += login_signupBtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(224, 791);
            label6.Name = "label6";
            label6.Size = new Size(251, 39);
            label6.TabIndex = 9;
            label6.Text = "REGISTER HERE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(113, 464);
            label2.Name = "label2";
            label2.Size = new Size(413, 52);
            label2.TabIndex = 1;
            label2.Text = "Expense Tracker Pro";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(224, 195);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 200);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // loginCloseLbl
            // 
            loginCloseLbl.AutoSize = true;
            loginCloseLbl.Cursor = Cursors.Hand;
            loginCloseLbl.Font = new Font("Arial", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginCloseLbl.ForeColor = Color.Tomato;
            loginCloseLbl.Location = new Point(1334, 9);
            loginCloseLbl.Name = "loginCloseLbl";
            loginCloseLbl.Size = new Size(34, 34);
            loginCloseLbl.TabIndex = 1;
            loginCloseLbl.Text = "X";
            loginCloseLbl.Click += closeLbl_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(701, 123);
            label3.Name = "label3";
            label3.Size = new Size(178, 52);
            label3.TabIndex = 2;
            label3.Text = "SIGN IN";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(706, 233);
            label4.Name = "label4";
            label4.Size = new Size(173, 39);
            label4.TabIndex = 3;
            label4.Text = "User Name";
            // 
            // login_username_txbx
            // 
            login_username_txbx.BorderStyle = BorderStyle.FixedSingle;
            login_username_txbx.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_username_txbx.Location = new Point(720, 294);
            login_username_txbx.Name = "login_username_txbx";
            login_username_txbx.Size = new Size(617, 57);
            login_username_txbx.TabIndex = 4;
            // 
            // login_password_txbx
            // 
            login_password_txbx.BorderStyle = BorderStyle.FixedSingle;
            login_password_txbx.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_password_txbx.Location = new Point(720, 441);
            login_password_txbx.Name = "login_password_txbx";
            login_password_txbx.PasswordChar = '*';
            login_password_txbx.Size = new Size(617, 57);
            login_password_txbx.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(706, 380);
            label5.Name = "label5";
            label5.Size = new Size(151, 39);
            label5.TabIndex = 5;
            label5.Text = "Password";
            // 
            // loginBtn
            // 
            loginBtn.BackColor = Color.FromArgb(49, 121, 84);
            loginBtn.FlatAppearance.BorderSize = 0;
            loginBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            loginBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginBtn.ForeColor = Color.White;
            loginBtn.Location = new Point(701, 586);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(201, 80);
            loginBtn.TabIndex = 7;
            loginBtn.Text = "LOGIN";
            loginBtn.UseVisualStyleBackColor = false;
            loginBtn.Click += loginBtn_Click;
            // 
            // login_showpass_chbx
            // 
            login_showpass_chbx.AutoSize = true;
            login_showpass_chbx.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_showpass_chbx.Location = new Point(1061, 505);
            login_showpass_chbx.Name = "login_showpass_chbx";
            login_showpass_chbx.Size = new Size(271, 49);
            login_showpass_chbx.TabIndex = 8;
            login_showpass_chbx.Text = "Show Password";
            login_showpass_chbx.UseVisualStyleBackColor = true;
            login_showpass_chbx.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1380, 972);
            Controls.Add(login_showpass_chbx);
            Controls.Add(loginBtn);
            Controls.Add(login_password_txbx);
            Controls.Add(label5);
            Controls.Add(login_username_txbx);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(loginCloseLbl);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label loginCloseLbl;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label4;
        private TextBox login_username_txbx;
        private TextBox login_password_txbx;
        private Label label5;
        private Button loginBtn;
        private CheckBox login_showpass_chbx;
        private Button login_signupBtn;
        private Label label6;
    }
}
