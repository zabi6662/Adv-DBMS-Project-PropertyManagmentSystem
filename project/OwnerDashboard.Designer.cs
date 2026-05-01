namespace Adv_DBMS_Proj1
{
    partial class OwnerDashboard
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
            this.addownerbutton = new System.Windows.Forms.Button();
            this.deleteownerbutton = new System.Windows.Forms.Button();
            this.editownerbutton = new System.Windows.Forms.Button();
            this.viewownerbutton = new System.Windows.Forms.Button();
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // addownerbutton
            // 
            this.addownerbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addownerbutton.Location = new System.Drawing.Point(388, 214);
            this.addownerbutton.Name = "addownerbutton";
            this.addownerbutton.Size = new System.Drawing.Size(250, 114);
            this.addownerbutton.TabIndex = 19;
            this.addownerbutton.Text = "ADD OWNER";
            this.addownerbutton.UseVisualStyleBackColor = true;
            this.addownerbutton.Click += new System.EventHandler(this.addownerbutton_Click);
            // 
            // deleteownerbutton
            // 
            this.deleteownerbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteownerbutton.Location = new System.Drawing.Point(738, 341);
            this.deleteownerbutton.Name = "deleteownerbutton";
            this.deleteownerbutton.Size = new System.Drawing.Size(250, 114);
            this.deleteownerbutton.TabIndex = 18;
            this.deleteownerbutton.Text = "DELETE OWNER";
            this.deleteownerbutton.UseVisualStyleBackColor = true;
            this.deleteownerbutton.Click += new System.EventHandler(this.deleteownerbutton_Click);
            // 
            // editownerbutton
            // 
            this.editownerbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editownerbutton.Location = new System.Drawing.Point(388, 341);
            this.editownerbutton.Name = "editownerbutton";
            this.editownerbutton.Size = new System.Drawing.Size(250, 114);
            this.editownerbutton.TabIndex = 17;
            this.editownerbutton.Text = "EDIT OWNER";
            this.editownerbutton.UseVisualStyleBackColor = true;
            this.editownerbutton.Click += new System.EventHandler(this.editownerbutton_Click);
            // 
            // viewownerbutton
            // 
            this.viewownerbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewownerbutton.Location = new System.Drawing.Point(38, 341);
            this.viewownerbutton.Name = "viewownerbutton";
            this.viewownerbutton.Size = new System.Drawing.Size(250, 114);
            this.viewownerbutton.TabIndex = 16;
            this.viewownerbutton.Text = "VIEW OWNER";
            this.viewownerbutton.UseVisualStyleBackColor = true;
            this.viewownerbutton.Click += new System.EventHandler(this.viewownerbutton_Click);
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(940, 40);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 50);
            this.backbutton.TabIndex = 15;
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
            this.projecttitle.TabIndex = 14;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OwnerDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.addownerbutton);
            this.Controls.Add(this.deleteownerbutton);
            this.Controls.Add(this.editownerbutton);
            this.Controls.Add(this.viewownerbutton);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "OwnerDashboard";
            this.Text = "Owner Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button addownerbutton;
        private System.Windows.Forms.Button deleteownerbutton;
        private System.Windows.Forms.Button editownerbutton;
        private System.Windows.Forms.Button viewownerbutton;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}