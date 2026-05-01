namespace Adv_DBMS_Proj1
{
    partial class SignUpPage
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
            this.signupbutton = new System.Windows.Forms.Button();
            this.passwordtextBox = new System.Windows.Forms.TextBox();
            this.enterpasswordlabel = new System.Windows.Forms.Label();
            this.usernametextBox = new System.Windows.Forms.TextBox();
            this.enterusernamelabel = new System.Windows.Forms.Label();
            this.loginbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // signupbutton
            // 
            this.signupbutton.BackColor = System.Drawing.Color.Red;
            this.signupbutton.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.signupbutton.Location = new System.Drawing.Point(464, 278);
            this.signupbutton.Name = "signupbutton";
            this.signupbutton.Size = new System.Drawing.Size(150, 50);
            this.signupbutton.TabIndex = 11;
            this.signupbutton.Text = "SIGNUP";
            this.signupbutton.UseVisualStyleBackColor = false;
            this.signupbutton.Click += new System.EventHandler(this.signupbutton_Click);
            // 
            // passwordtextBox
            // 
            this.passwordtextBox.BackColor = System.Drawing.Color.White;
            this.passwordtextBox.Location = new System.Drawing.Point(439, 222);
            this.passwordtextBox.Name = "passwordtextBox";
            this.passwordtextBox.Size = new System.Drawing.Size(200, 26);
            this.passwordtextBox.TabIndex = 10;
            // 
            // enterpasswordlabel
            // 
            this.enterpasswordlabel.AutoSize = true;
            this.enterpasswordlabel.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enterpasswordlabel.Location = new System.Drawing.Point(475, 185);
            this.enterpasswordlabel.Name = "enterpasswordlabel";
            this.enterpasswordlabel.Size = new System.Drawing.Size(143, 23);
            this.enterpasswordlabel.TabIndex = 9;
            this.enterpasswordlabel.Text = "Enter Password";
            this.enterpasswordlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // usernametextBox
            // 
            this.usernametextBox.Location = new System.Drawing.Point(439, 127);
            this.usernametextBox.Name = "usernametextBox";
            this.usernametextBox.Size = new System.Drawing.Size(200, 26);
            this.usernametextBox.TabIndex = 8;
            // 
            // enterusernamelabel
            // 
            this.enterusernamelabel.AutoSize = true;
            this.enterusernamelabel.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enterusernamelabel.Location = new System.Drawing.Point(475, 74);
            this.enterusernamelabel.Name = "enterusernamelabel";
            this.enterusernamelabel.Size = new System.Drawing.Size(148, 23);
            this.enterusernamelabel.TabIndex = 7;
            this.enterusernamelabel.Text = "Enter Username";
            this.enterusernamelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // loginbutton
            // 
            this.loginbutton.BackColor = System.Drawing.Color.Red;
            this.loginbutton.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.loginbutton.Location = new System.Drawing.Point(464, 339);
            this.loginbutton.Name = "loginbutton";
            this.loginbutton.Size = new System.Drawing.Size(150, 50);
            this.loginbutton.TabIndex = 12;
            this.loginbutton.Text = "LOGIN";
            this.loginbutton.UseVisualStyleBackColor = false;
            this.loginbutton.Click += new System.EventHandler(this.loginbutton_Click);
            // 
            // SignUpPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.loginbutton);
            this.Controls.Add(this.signupbutton);
            this.Controls.Add(this.passwordtextBox);
            this.Controls.Add(this.enterpasswordlabel);
            this.Controls.Add(this.usernametextBox);
            this.Controls.Add(this.enterusernamelabel);
            this.Name = "SignUpPage";
            this.Text = "SignUp Page";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button signupbutton;
        private System.Windows.Forms.TextBox passwordtextBox;
        private System.Windows.Forms.Label enterpasswordlabel;
        private System.Windows.Forms.TextBox usernametextBox;
        private System.Windows.Forms.Label enterusernamelabel;
        private System.Windows.Forms.Button loginbutton;
    }
}