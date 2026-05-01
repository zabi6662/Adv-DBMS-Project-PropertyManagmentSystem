namespace Adv_DBMS_Proj1
{
    partial class DeleteProperty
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
            this.propertyidcomboBox = new System.Windows.Forms.ComboBox();
            this.propertyidlabel = new System.Windows.Forms.Label();
            this.deletepropertybutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(32, 23);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 67;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(946, 38);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 31);
            this.backbutton.TabIndex = 68;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // propertyidcomboBox
            // 
            this.propertyidcomboBox.FormattingEnabled = true;
            this.propertyidcomboBox.Location = new System.Drawing.Point(351, 96);
            this.propertyidcomboBox.Name = "propertyidcomboBox";
            this.propertyidcomboBox.Size = new System.Drawing.Size(284, 28);
            this.propertyidcomboBox.TabIndex = 87;
            // 
            // propertyidlabel
            // 
            this.propertyidlabel.AutoSize = true;
            this.propertyidlabel.Location = new System.Drawing.Point(32, 96);
            this.propertyidlabel.Name = "propertyidlabel";
            this.propertyidlabel.Size = new System.Drawing.Size(89, 20);
            this.propertyidlabel.TabIndex = 86;
            this.propertyidlabel.Text = "Property ID";
            // 
            // deletepropertybutton
            // 
            this.deletepropertybutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletepropertybutton.Location = new System.Drawing.Point(398, 251);
            this.deletepropertybutton.Name = "deletepropertybutton";
            this.deletepropertybutton.Size = new System.Drawing.Size(237, 43);
            this.deletepropertybutton.TabIndex = 88;
            this.deletepropertybutton.Text = "Delete Property";
            this.deletepropertybutton.UseVisualStyleBackColor = true;
            this.deletepropertybutton.Click += new System.EventHandler(this.deletepropertybutton_Click_1);
            // 
            // DeleteProperty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.deletepropertybutton);
            this.Controls.Add(this.propertyidcomboBox);
            this.Controls.Add(this.propertyidlabel);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "DeleteProperty";
            this.Text = "Delete Property";
            this.Load += new System.EventHandler(this.DeleteProperty_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label projecttitle;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.ComboBox propertyidcomboBox;
        private System.Windows.Forms.Label propertyidlabel;
        private System.Windows.Forms.Button deletepropertybutton;
    }
}