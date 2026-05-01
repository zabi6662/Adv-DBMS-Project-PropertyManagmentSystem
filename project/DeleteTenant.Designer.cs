namespace Adv_DBMS_Proj1
{
    partial class DeleteTenant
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
            this.deletetenantbutton = new System.Windows.Forms.Button();
            this.tenantidcomboBox = new System.Windows.Forms.ComboBox();
            this.tenantidlabel = new System.Windows.Forms.Label();
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // deletetenantbutton
            // 
            this.deletetenantbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletetenantbutton.Location = new System.Drawing.Point(398, 251);
            this.deletetenantbutton.Name = "deletetenantbutton";
            this.deletetenantbutton.Size = new System.Drawing.Size(237, 43);
            this.deletetenantbutton.TabIndex = 98;
            this.deletetenantbutton.Text = "Delete Tenant";
            this.deletetenantbutton.UseVisualStyleBackColor = true;
            this.deletetenantbutton.Click += new System.EventHandler(this.deletetenantbutton_Click);
            // 
            // tenantidcomboBox
            // 
            this.tenantidcomboBox.FormattingEnabled = true;
            this.tenantidcomboBox.Location = new System.Drawing.Point(351, 96);
            this.tenantidcomboBox.Name = "tenantidcomboBox";
            this.tenantidcomboBox.Size = new System.Drawing.Size(284, 28);
            this.tenantidcomboBox.TabIndex = 97;
            // 
            // tenantidlabel
            // 
            this.tenantidlabel.AutoSize = true;
            this.tenantidlabel.Location = new System.Drawing.Point(32, 96);
            this.tenantidlabel.Name = "tenantidlabel";
            this.tenantidlabel.Size = new System.Drawing.Size(80, 20);
            this.tenantidlabel.TabIndex = 96;
            this.tenantidlabel.Text = "Tenant ID";
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(946, 38);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 31);
            this.backbutton.TabIndex = 95;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(32, 23);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 94;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DeleteTenant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.deletetenantbutton);
            this.Controls.Add(this.tenantidcomboBox);
            this.Controls.Add(this.tenantidlabel);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "DeleteTenant";
            this.Text = "Delete Tenant";
            this.Load += new System.EventHandler(this.DeleteTenant_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button deletetenantbutton;
        private System.Windows.Forms.ComboBox tenantidcomboBox;
        private System.Windows.Forms.Label tenantidlabel;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}