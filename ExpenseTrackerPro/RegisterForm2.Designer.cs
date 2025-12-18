namespace ExpenseTrackerPro
{
    partial class RegisterForm2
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            register_signinBtn = new Button();
            label6 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            register_confPassword_txbx = new TextBox();
            label1 = new Label();
            register_showpass_chbx = new CheckBox();
            signupBtn = new Button();
            register_password_txbx = new TextBox();
            label5 = new Label();
            register_username_txbx = new TextBox();
            label4 = new Label();
            label3 = new Label();
            regCloseLbl = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(49, 121, 84);
            panel1.Controls.Add(register_signinBtn);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(674, 972);
            panel1.TabIndex = 20;
            // 
            // register_signinBtn
            // 
            register_signinBtn.BackColor = Color.FromArgb(49, 121, 84);
            register_signinBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            register_signinBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            register_signinBtn.FlatStyle = FlatStyle.Flat;
            register_signinBtn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_signinBtn.ForeColor = Color.White;
            register_signinBtn.Location = new Point(23, 850);
            register_signinBtn.Name = "register_signinBtn";
            register_signinBtn.Size = new Size(627, 80);
            register_signinBtn.TabIndex = 9;
            register_signinBtn.Text = "SIGN IN";
            register_signinBtn.UseVisualStyleBackColor = false;
            register_signinBtn.Click += register_signinBtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(224, 791);
            label6.Name = "label6";
            label6.Size = new Size(220, 39);
            label6.TabIndex = 9;
            label6.Text = "SIGN IN HERE";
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
            pictureBox1.Location = new Point(224, 195);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 200);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // register_confPassword_txbx
            // 
            register_confPassword_txbx.BorderStyle = BorderStyle.FixedSingle;
            register_confPassword_txbx.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_confPassword_txbx.Location = new Point(724, 576);
            register_confPassword_txbx.Name = "register_confPassword_txbx";
            register_confPassword_txbx.PasswordChar = '*';
            register_confPassword_txbx.Size = new Size(617, 57);
            register_confPassword_txbx.TabIndex = 30;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(710, 515);
            label1.Name = "label1";
            label1.Size = new Size(271, 39);
            label1.TabIndex = 29;
            label1.Text = "Confirm Password";
            // 
            // register_showpass_chbx
            // 
            register_showpass_chbx.AutoSize = true;
            register_showpass_chbx.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_showpass_chbx.Location = new Point(1070, 648);
            register_showpass_chbx.Name = "register_showpass_chbx";
            register_showpass_chbx.Size = new Size(271, 49);
            register_showpass_chbx.TabIndex = 28;
            register_showpass_chbx.Text = "Show Password";
            register_showpass_chbx.UseVisualStyleBackColor = true;
            register_showpass_chbx.CheckedChanged += register_showpass_chbx_CheckedChanged;
            // 
            // signupBtn
            // 
            signupBtn.BackColor = Color.FromArgb(49, 121, 84);
            signupBtn.FlatAppearance.BorderSize = 0;
            signupBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(93, 160, 108);
            signupBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(93, 160, 108);
            signupBtn.FlatStyle = FlatStyle.Flat;
            signupBtn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signupBtn.ForeColor = Color.White;
            signupBtn.Location = new Point(698, 707);
            signupBtn.Name = "signupBtn";
            signupBtn.Size = new Size(201, 80);
            signupBtn.TabIndex = 27;
            signupBtn.Text = "SIGNUP";
            signupBtn.UseVisualStyleBackColor = false;
            signupBtn.Click += signupBtn_Click;
            // 
            // register_password_txbx
            // 
            register_password_txbx.BorderStyle = BorderStyle.FixedSingle;
            register_password_txbx.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_password_txbx.Location = new Point(724, 430);
            register_password_txbx.Name = "register_password_txbx";
            register_password_txbx.PasswordChar = '*';
            register_password_txbx.Size = new Size(617, 57);
            register_password_txbx.TabIndex = 26;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(710, 369);
            label5.Name = "label5";
            label5.Size = new Size(151, 39);
            label5.TabIndex = 25;
            label5.Text = "Password";
            // 
            // register_username_txbx
            // 
            register_username_txbx.BorderStyle = BorderStyle.FixedSingle;
            register_username_txbx.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_username_txbx.Location = new Point(724, 290);
            register_username_txbx.Name = "register_username_txbx";
            register_username_txbx.Size = new Size(617, 57);
            register_username_txbx.TabIndex = 24;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(710, 229);
            label4.Name = "label4";
            label4.Size = new Size(173, 39);
            label4.TabIndex = 23;
            label4.Text = "User Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(698, 123);
            label3.Name = "label3";
            label3.Size = new Size(218, 52);
            label3.TabIndex = 22;
            label3.Text = "REGISTER";
            // 
            // regCloseLbl
            // 
            regCloseLbl.AutoSize = true;
            regCloseLbl.Cursor = Cursors.Hand;
            regCloseLbl.Font = new Font("Arial", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            regCloseLbl.ForeColor = Color.Tomato;
            regCloseLbl.Location = new Point(1324, 9);
            regCloseLbl.Name = "regCloseLbl";
            regCloseLbl.Size = new Size(34, 34);
            regCloseLbl.TabIndex = 21;
            regCloseLbl.Text = "X";
            regCloseLbl.Click += regCloseLbl_Click;
            // 
            // RegisterForm2
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1380, 972);
            Controls.Add(panel1);
            Controls.Add(register_confPassword_txbx);
            Controls.Add(label1);
            Controls.Add(register_showpass_chbx);
            Controls.Add(signupBtn);
            Controls.Add(register_password_txbx);
            Controls.Add(label5);
            Controls.Add(register_username_txbx);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(regCloseLbl);
            FormBorderStyle = FormBorderStyle.None;
            Location = new Point(719, 208);
            Name = "RegisterForm2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm2";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button register_signinBtn;
        private Label label6;
        private Label label2;
        private PictureBox pictureBox1;
        private TextBox register_confPassword_txbx;
        private Label label1;
        private CheckBox register_showpass_chbx;
        private Button signupBtn;
        private TextBox register_password_txbx;
        private Label label5;
        private TextBox register_username_txbx;
        private Label label4;
        private Label label3;
        private Label regCloseLbl;
    }
}