namespace CafeShopManagmentSystem
{
    partial class RegisterForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.register_sigin = new System.Windows.Forms.Button();
            this.password2 = new System.Windows.Forms.Label();
            this.username2 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.register = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.register_password = new System.Windows.Forms.TextBox();
            this.register_username = new System.Windows.Forms.TextBox();
            this.close = new System.Windows.Forms.Label();
            this.show_rPassword = new System.Windows.Forms.CheckBox();
            this.register_signup = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.confirm_password = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.register_sigin);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(329, 450);
            this.panel1.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Cursor = System.Windows.Forms.Cursors.Default;
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.Menu;
            this.label8.Location = new System.Drawing.Point(11, 218);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(290, 21);
            this.label8.TabIndex = 13;
            this.label8.Text = "Cafe Shop Management System";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::CafeShopManagmentSystem.Properties.Resources.cafe;
            this.pictureBox1.Location = new System.Drawing.Point(60, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(176, 160);
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Cursor = System.Windows.Forms.Cursors.Default;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Control;
            this.label6.Location = new System.Drawing.Point(38, 345);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(220, 20);
            this.label6.TabIndex = 11;
            this.label6.Text = "Already have an account?";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // register_sigin
            // 
            this.register_sigin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.register_sigin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.register_sigin.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register_sigin.ForeColor = System.Drawing.SystemColors.Control;
            this.register_sigin.Location = new System.Drawing.Point(25, 377);
            this.register_sigin.Name = "register_sigin";
            this.register_sigin.Size = new System.Drawing.Size(253, 38);
            this.register_sigin.TabIndex = 10;
            this.register_sigin.Text = "SIGN IN";
            this.register_sigin.UseVisualStyleBackColor = false;
            this.register_sigin.Click += new System.EventHandler(this.register_sigin_Click);
            // 
            // password2
            // 
            this.password2.AutoSize = true;
            this.password2.BackColor = System.Drawing.Color.Transparent;
            this.password2.Cursor = System.Windows.Forms.Cursors.Default;
            this.password2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.password2.Location = new System.Drawing.Point(364, 161);
            this.password2.Name = "password2";
            this.password2.Size = new System.Drawing.Size(104, 21);
            this.password2.TabIndex = 14;
            this.password2.Text = "Password:";
            // 
            // username2
            // 
            this.username2.AutoSize = true;
            this.username2.BackColor = System.Drawing.Color.Transparent;
            this.username2.Cursor = System.Windows.Forms.Cursors.Default;
            this.username2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.username2.Location = new System.Drawing.Point(366, 99);
            this.username2.Name = "username2";
            this.username2.Size = new System.Drawing.Size(108, 21);
            this.username2.TabIndex = 13;
            this.username2.Text = "Username:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(468, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 12;
            // 
            // register
            // 
            this.register.AutoSize = true;
            this.register.BackColor = System.Drawing.Color.Transparent;
            this.register.Cursor = System.Windows.Forms.Cursors.Default;
            this.register.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14F);
            this.register.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.register.Location = new System.Drawing.Point(422, 51);
            this.register.Name = "register";
            this.register.Size = new System.Drawing.Size(136, 28);
            this.register.TabIndex = 11;
            this.register.Text = "REGISTER";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(678, 378);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 16);
            this.label7.TabIndex = 21;
            // 
            // register_password
            // 
            this.register_password.BackColor = System.Drawing.SystemColors.Info;
            this.register_password.Location = new System.Drawing.Point(368, 185);
            this.register_password.Name = "register_password";
            this.register_password.PasswordChar = '*';
            this.register_password.Size = new System.Drawing.Size(251, 22);
            this.register_password.TabIndex = 18;
            // 
            // register_username
            // 
            this.register_username.BackColor = System.Drawing.SystemColors.Info;
            this.register_username.Location = new System.Drawing.Point(370, 123);
            this.register_username.Name = "register_username";
            this.register_username.Size = new System.Drawing.Size(251, 22);
            this.register_username.TabIndex = 17;
            this.register_username.TextChanged += new System.EventHandler(this.register_username_TextChanged);
            // 
            // close
            // 
            this.close.AutoSize = true;
            this.close.Location = new System.Drawing.Point(773, 9);
            this.close.Name = "close";
            this.close.Size = new System.Drawing.Size(15, 16);
            this.close.TabIndex = 16;
            this.close.Text = "X";
            this.close.Click += new System.EventHandler(this.close_Click);
            // 
            // show_rPassword
            // 
            this.show_rPassword.AutoSize = true;
            this.show_rPassword.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.show_rPassword.Location = new System.Drawing.Point(370, 296);
            this.show_rPassword.Name = "show_rPassword";
            this.show_rPassword.Size = new System.Drawing.Size(146, 21);
            this.show_rPassword.TabIndex = 19;
            this.show_rPassword.Text = "Show Password";
            this.show_rPassword.UseVisualStyleBackColor = true;
            this.show_rPassword.CheckedChanged += new System.EventHandler(this.show_rPassword_CheckedChanged);
            // 
            // register_signup
            // 
            this.register_signup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(99)))), ((int)(((byte)(102)))));
            this.register_signup.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register_signup.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.register_signup.ImageKey = "(nenhum/a)";
            this.register_signup.Location = new System.Drawing.Point(370, 345);
            this.register_signup.Name = "register_signup";
            this.register_signup.Size = new System.Drawing.Size(119, 43);
            this.register_signup.TabIndex = 20;
            this.register_signup.Text = "SIGN UP";
            this.register_signup.UseVisualStyleBackColor = false;
            this.register_signup.Click += new System.EventHandler(this.register_signup_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Cursor = System.Windows.Forms.Cursors.Default;
            this.label9.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(366, 231);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(179, 21);
            this.label9.TabIndex = 14;
            this.label9.Text = "Confirm Password:";
            // 
            // confirm_password
            // 
            this.confirm_password.BackColor = System.Drawing.SystemColors.Info;
            this.confirm_password.Location = new System.Drawing.Point(370, 255);
            this.confirm_password.Name = "confirm_password";
            this.confirm_password.PasswordChar = '*';
            this.confirm_password.Size = new System.Drawing.Size(251, 22);
            this.confirm_password.TabIndex = 18;
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.password2);
            this.Controls.Add(this.username2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.register);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.register_signup);
            this.Controls.Add(this.show_rPassword);
            this.Controls.Add(this.confirm_password);
            this.Controls.Add(this.register_password);
            this.Controls.Add(this.register_username);
            this.Controls.Add(this.close);
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegisterForm";
            this.Load += new System.EventHandler(this.RegisterForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button register_sigin;
        private System.Windows.Forms.Label password2;
        private System.Windows.Forms.Label username2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label register;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox register_password;
        private System.Windows.Forms.TextBox register_username;
        private System.Windows.Forms.Label close;
        private System.Windows.Forms.CheckBox show_rPassword;
        private System.Windows.Forms.Button register_signup;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox confirm_password;
    }
}