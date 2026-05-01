namespace Adv_DBMS_Proj1
{
    partial class TenantDshboard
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
            this.addtenantbutton = new System.Windows.Forms.Button();
            this.deletetenantbutton = new System.Windows.Forms.Button();
            this.edittenantbutton = new System.Windows.Forms.Button();
            this.viewtenantbutton = new System.Windows.Forms.Button();
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // addtenantbutton
            // 
            this.addtenantbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addtenantbutton.Location = new System.Drawing.Point(388, 214);
            this.addtenantbutton.Name = "addtenantbutton";
            this.addtenantbutton.Size = new System.Drawing.Size(250, 114);
            this.addtenantbutton.TabIndex = 25;
            this.addtenantbutton.Text = "ADD TENANT";
            this.addtenantbutton.UseVisualStyleBackColor = true;
            this.addtenantbutton.Click += new System.EventHandler(this.addtenantbutton_Click);
            // 
            // deletetenantbutton
            // 
            this.deletetenantbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletetenantbutton.Location = new System.Drawing.Point(738, 341);
            this.deletetenantbutton.Name = "deletetenantbutton";
            this.deletetenantbutton.Size = new System.Drawing.Size(250, 114);
            this.deletetenantbutton.TabIndex = 24;
            this.deletetenantbutton.Text = "DELETE TENANT";
            this.deletetenantbutton.UseVisualStyleBackColor = true;
            this.deletetenantbutton.Click += new System.EventHandler(this.deletetenantbutton_Click);
            // 
            // edittenantbutton
            // 
            this.edittenantbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.edittenantbutton.Location = new System.Drawing.Point(388, 341);
            this.edittenantbutton.Name = "edittenantbutton";
            this.edittenantbutton.Size = new System.Drawing.Size(250, 114);
            this.edittenantbutton.TabIndex = 23;
            this.edittenantbutton.Text = "EDIT TENANT";
            this.edittenantbutton.UseVisualStyleBackColor = true;
            this.edittenantbutton.Click += new System.EventHandler(this.edittenantbutton_Click);
            // 
            // viewtenantbutton
            // 
            this.viewtenantbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewtenantbutton.Location = new System.Drawing.Point(38, 341);
            this.viewtenantbutton.Name = "viewtenantbutton";
            this.viewtenantbutton.Size = new System.Drawing.Size(250, 114);
            this.viewtenantbutton.TabIndex = 22;
            this.viewtenantbutton.Text = "VIEW TENANT";
            this.viewtenantbutton.UseVisualStyleBackColor = true;
            this.viewtenantbutton.Click += new System.EventHandler(this.viewtenantbutton_Click);
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(940, 40);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 50);
            this.backbutton.TabIndex = 21;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(59, 108);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 20;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TenantDshboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.addtenantbutton);
            this.Controls.Add(this.deletetenantbutton);
            this.Controls.Add(this.edittenantbutton);
            this.Controls.Add(this.viewtenantbutton);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "TenantDshboard";
            this.Text = "Tenant Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button addtenantbutton;
        private System.Windows.Forms.Button deletetenantbutton;
        private System.Windows.Forms.Button edittenantbutton;
        private System.Windows.Forms.Button viewtenantbutton;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}