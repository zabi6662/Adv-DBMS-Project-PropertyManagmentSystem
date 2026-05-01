namespace Adv_DBMS_Proj1
{
    partial class Dashboard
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
            this.manageownerbutton = new System.Windows.Forms.Button();
            this.managepropertiesbutton = new System.Windows.Forms.Button();
            this.managetenantbutton = new System.Windows.Forms.Button();
            this.reportsbutton = new System.Windows.Forms.Button();
            this.manageagreementbutton = new System.Windows.Forms.Button();
            this.managepaymentbutton = new System.Windows.Forms.Button();
            this.logoutbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // manageownerbutton
            // 
            this.manageownerbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageownerbutton.Location = new System.Drawing.Point(75, 250);
            this.manageownerbutton.Name = "manageownerbutton";
            this.manageownerbutton.Size = new System.Drawing.Size(250, 75);
            this.manageownerbutton.TabIndex = 0;
            this.manageownerbutton.Text = "MANAGE OWNER";
            this.manageownerbutton.UseVisualStyleBackColor = true;
            this.manageownerbutton.Click += new System.EventHandler(this.manageownerbutton_Click);
            // 
            // managepropertiesbutton
            // 
            this.managepropertiesbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.managepropertiesbutton.Location = new System.Drawing.Point(425, 250);
            this.managepropertiesbutton.Name = "managepropertiesbutton";
            this.managepropertiesbutton.Size = new System.Drawing.Size(250, 75);
            this.managepropertiesbutton.TabIndex = 1;
            this.managepropertiesbutton.Text = "MANAGE PROPERTIES";
            this.managepropertiesbutton.UseVisualStyleBackColor = true;
            this.managepropertiesbutton.Click += new System.EventHandler(this.managepropertiesbutton_Click);
            // 
            // managetenantbutton
            // 
            this.managetenantbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.managetenantbutton.Location = new System.Drawing.Point(775, 250);
            this.managetenantbutton.Name = "managetenantbutton";
            this.managetenantbutton.Size = new System.Drawing.Size(250, 75);
            this.managetenantbutton.TabIndex = 2;
            this.managetenantbutton.Text = "MANAGE TENANT";
            this.managetenantbutton.UseVisualStyleBackColor = true;
            this.managetenantbutton.Click += new System.EventHandler(this.managetenantbutton_Click);
            // 
            // reportsbutton
            // 
            this.reportsbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportsbutton.Location = new System.Drawing.Point(775, 356);
            this.reportsbutton.Name = "reportsbutton";
            this.reportsbutton.Size = new System.Drawing.Size(250, 75);
            this.reportsbutton.TabIndex = 5;
            this.reportsbutton.Text = "REPORTS";
            this.reportsbutton.UseVisualStyleBackColor = true;
            this.reportsbutton.Click += new System.EventHandler(this.reportsbutton_Click);
            // 
            // manageagreementbutton
            // 
            this.manageagreementbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.manageagreementbutton.Location = new System.Drawing.Point(425, 356);
            this.manageagreementbutton.Name = "manageagreementbutton";
            this.manageagreementbutton.Size = new System.Drawing.Size(250, 75);
            this.manageagreementbutton.TabIndex = 4;
            this.manageagreementbutton.Text = "MANAGE AGREEMENTS";
            this.manageagreementbutton.UseVisualStyleBackColor = true;
            this.manageagreementbutton.Click += new System.EventHandler(this.manageagreementbutton_Click);
            // 
            // managepaymentbutton
            // 
            this.managepaymentbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.managepaymentbutton.Location = new System.Drawing.Point(75, 356);
            this.managepaymentbutton.Name = "managepaymentbutton";
            this.managepaymentbutton.Size = new System.Drawing.Size(250, 75);
            this.managepaymentbutton.TabIndex = 3;
            this.managepaymentbutton.Text = "MANAGE PAYMENTS";
            this.managepaymentbutton.UseVisualStyleBackColor = true;
            this.managepaymentbutton.Click += new System.EventHandler(this.managepaymentbutton_Click);
            // 
            // logoutbutton
            // 
            this.logoutbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoutbutton.Location = new System.Drawing.Point(950, 15);
            this.logoutbutton.Name = "logoutbutton";
            this.logoutbutton.Size = new System.Drawing.Size(100, 50);
            this.logoutbutton.TabIndex = 6;
            this.logoutbutton.Text = "Logout";
            this.logoutbutton.UseVisualStyleBackColor = true;
            this.logoutbutton.Click += new System.EventHandler(this.logoutbutton_Click);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(65, 85);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 7;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.projecttitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.projecttitle);
            this.Controls.Add(this.logoutbutton);
            this.Controls.Add(this.reportsbutton);
            this.Controls.Add(this.manageagreementbutton);
            this.Controls.Add(this.managepaymentbutton);
            this.Controls.Add(this.managetenantbutton);
            this.Controls.Add(this.managepropertiesbutton);
            this.Controls.Add(this.manageownerbutton);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button manageownerbutton;
        private System.Windows.Forms.Button managepropertiesbutton;
        private System.Windows.Forms.Button managetenantbutton;
        private System.Windows.Forms.Button reportsbutton;
        private System.Windows.Forms.Button manageagreementbutton;
        private System.Windows.Forms.Button managepaymentbutton;
        private System.Windows.Forms.Button logoutbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}