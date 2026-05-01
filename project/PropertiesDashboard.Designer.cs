namespace Adv_DBMS_Proj1
{
    partial class PropertiesDashbard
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
            this.projecttitle = new System.Windows.Forms.Label();
            this.backbutton = new System.Windows.Forms.Button();
            this.deletepropertiesbutton = new System.Windows.Forms.Button();
            this.editpropertiesbutton = new System.Windows.Forms.Button();
            this.viewpropertybutton = new System.Windows.Forms.Button();
            this.addpropertiesbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(85, 80);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 8;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(966, 12);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 50);
            this.backbutton.TabIndex = 9;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.logoutbutton_Click);
            // 
            // deletepropertiesbutton
            // 
            this.deletepropertiesbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletepropertiesbutton.Location = new System.Drawing.Point(764, 313);
            this.deletepropertiesbutton.Name = "deletepropertiesbutton";
            this.deletepropertiesbutton.Size = new System.Drawing.Size(250, 114);
            this.deletepropertiesbutton.TabIndex = 12;
            this.deletepropertiesbutton.Text = "DELETE PROPERTIES";
            this.deletepropertiesbutton.UseVisualStyleBackColor = true;
            this.deletepropertiesbutton.Click += new System.EventHandler(this.deletepropertiesbutton_Click);
            // 
            // editpropertiesbutton
            // 
            this.editpropertiesbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editpropertiesbutton.Location = new System.Drawing.Point(414, 313);
            this.editpropertiesbutton.Name = "editpropertiesbutton";
            this.editpropertiesbutton.Size = new System.Drawing.Size(250, 114);
            this.editpropertiesbutton.TabIndex = 11;
            this.editpropertiesbutton.Text = "EDIT PROPERTIES";
            this.editpropertiesbutton.UseVisualStyleBackColor = true;
            this.editpropertiesbutton.Click += new System.EventHandler(this.editpropertiesbutton_Click);
            // 
            // viewpropertybutton
            // 
            this.viewpropertybutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewpropertybutton.Location = new System.Drawing.Point(64, 313);
            this.viewpropertybutton.Name = "viewpropertybutton";
            this.viewpropertybutton.Size = new System.Drawing.Size(250, 114);
            this.viewpropertybutton.TabIndex = 10;
            this.viewpropertybutton.Text = "VIEW PROPERTIES";
            this.viewpropertybutton.UseVisualStyleBackColor = true;
            this.viewpropertybutton.Click += new System.EventHandler(this.viewpropertybutton_Click);
            // 
            // addpropertiesbutton
            // 
            this.addpropertiesbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addpropertiesbutton.Location = new System.Drawing.Point(414, 186);
            this.addpropertiesbutton.Name = "addpropertiesbutton";
            this.addpropertiesbutton.Size = new System.Drawing.Size(250, 114);
            this.addpropertiesbutton.TabIndex = 13;
            this.addpropertiesbutton.Text = "ADD PROPERTIES";
            this.addpropertiesbutton.UseVisualStyleBackColor = true;
            this.addpropertiesbutton.Click += new System.EventHandler(this.addpropertiesbutton_Click);
            // 
            // PropertiesDashbard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.addpropertiesbutton);
            this.Controls.Add(this.deletepropertiesbutton);
            this.Controls.Add(this.editpropertiesbutton);
            this.Controls.Add(this.viewpropertybutton);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "PropertiesDashbard";
            this.Text = "PropertiesDashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label projecttitle;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Button deletepropertiesbutton;
        private System.Windows.Forms.Button editpropertiesbutton;
        private System.Windows.Forms.Button viewpropertybutton;
        private System.Windows.Forms.Button addpropertiesbutton;
    }
}