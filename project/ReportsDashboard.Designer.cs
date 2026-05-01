namespace Adv_DBMS_Proj1
{
    partial class ReportsDashboard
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
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.viewownersbutton = new System.Windows.Forms.Button();
            this.viewtenantsbutton = new System.Windows.Forms.Button();
            this.viewpropertiesbutton = new System.Windows.Forms.Button();
            this.viewpaymentsbutton = new System.Windows.Forms.Button();
            this.viewagreementsbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(973, 32);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 47);
            this.backbutton.TabIndex = 27;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(88, 82);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 26;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // viewownersbutton
            // 
            this.viewownersbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewownersbutton.Location = new System.Drawing.Point(764, 237);
            this.viewownersbutton.Name = "viewownersbutton";
            this.viewownersbutton.Size = new System.Drawing.Size(250, 114);
            this.viewownersbutton.TabIndex = 30;
            this.viewownersbutton.Text = "VIEW OWNERS";
            this.viewownersbutton.UseVisualStyleBackColor = true;
            this.viewownersbutton.Click += new System.EventHandler(this.viewownersbutton_Click);
            // 
            // viewtenantsbutton
            // 
            this.viewtenantsbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewtenantsbutton.Location = new System.Drawing.Point(414, 237);
            this.viewtenantsbutton.Name = "viewtenantsbutton";
            this.viewtenantsbutton.Size = new System.Drawing.Size(250, 114);
            this.viewtenantsbutton.TabIndex = 29;
            this.viewtenantsbutton.Text = "VIEW TENANTS";
            this.viewtenantsbutton.UseVisualStyleBackColor = true;
            this.viewtenantsbutton.Click += new System.EventHandler(this.viewtenantsbutton_Click);
            // 
            // viewpropertiesbutton
            // 
            this.viewpropertiesbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewpropertiesbutton.Location = new System.Drawing.Point(64, 237);
            this.viewpropertiesbutton.Name = "viewpropertiesbutton";
            this.viewpropertiesbutton.Size = new System.Drawing.Size(250, 114);
            this.viewpropertiesbutton.TabIndex = 28;
            this.viewpropertiesbutton.Text = "VIEW PROPERTIES";
            this.viewpropertiesbutton.UseVisualStyleBackColor = true;
            this.viewpropertiesbutton.Click += new System.EventHandler(this.viewpropertiesbutton_Click);
            // 
            // viewpaymentsbutton
            // 
            this.viewpaymentsbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewpaymentsbutton.Location = new System.Drawing.Point(64, 368);
            this.viewpaymentsbutton.Name = "viewpaymentsbutton";
            this.viewpaymentsbutton.Size = new System.Drawing.Size(250, 114);
            this.viewpaymentsbutton.TabIndex = 31;
            this.viewpaymentsbutton.Text = "VIEW PAYMENTS";
            this.viewpaymentsbutton.UseVisualStyleBackColor = true;
            this.viewpaymentsbutton.Click += new System.EventHandler(this.viewpaymentsbutton_Click);
            // 
            // viewagreementsbutton
            // 
            this.viewagreementsbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewagreementsbutton.Location = new System.Drawing.Point(764, 368);
            this.viewagreementsbutton.Name = "viewagreementsbutton";
            this.viewagreementsbutton.Size = new System.Drawing.Size(250, 114);
            this.viewagreementsbutton.TabIndex = 32;
            this.viewagreementsbutton.Text = "VIEW AGREEMENTS";
            this.viewagreementsbutton.UseVisualStyleBackColor = true;
            this.viewagreementsbutton.Click += new System.EventHandler(this.viewagreementsbutton_Click);
            // 
            // ReportsDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.viewagreementsbutton);
            this.Controls.Add(this.viewpaymentsbutton);
            this.Controls.Add(this.viewownersbutton);
            this.Controls.Add(this.viewtenantsbutton);
            this.Controls.Add(this.viewpropertiesbutton);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "ReportsDashboard";
            this.Text = "Reports Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
        private System.Windows.Forms.Button viewownersbutton;
        private System.Windows.Forms.Button viewtenantsbutton;
        private System.Windows.Forms.Button viewpropertiesbutton;
        private System.Windows.Forms.Button viewpaymentsbutton;
        private System.Windows.Forms.Button viewagreementsbutton;
    }
}