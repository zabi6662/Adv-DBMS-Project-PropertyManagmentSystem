namespace Adv_DBMS_Proj1
{
    partial class DeleteOwner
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
            this.deleteownerbutton = new System.Windows.Forms.Button();
            this.owneridcomboBox = new System.Windows.Forms.ComboBox();
            this.owneridlabel = new System.Windows.Forms.Label();
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // deleteownerbutton
            // 
            this.deleteownerbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteownerbutton.Location = new System.Drawing.Point(398, 251);
            this.deleteownerbutton.Name = "deleteownerbutton";
            this.deleteownerbutton.Size = new System.Drawing.Size(237, 43);
            this.deleteownerbutton.TabIndex = 93;
            this.deleteownerbutton.Text = "Delete Owner";
            this.deleteownerbutton.UseVisualStyleBackColor = true;
            this.deleteownerbutton.Click += new System.EventHandler(this.deleteownerbutton_Click);
            // 
            // owneridcomboBox
            // 
            this.owneridcomboBox.FormattingEnabled = true;
            this.owneridcomboBox.Location = new System.Drawing.Point(351, 96);
            this.owneridcomboBox.Name = "owneridcomboBox";
            this.owneridcomboBox.Size = new System.Drawing.Size(284, 28);
            this.owneridcomboBox.TabIndex = 92;
            // 
            // owneridlabel
            // 
            this.owneridlabel.AutoSize = true;
            this.owneridlabel.Location = new System.Drawing.Point(32, 96);
            this.owneridlabel.Name = "owneridlabel";
            this.owneridlabel.Size = new System.Drawing.Size(76, 20);
            this.owneridlabel.TabIndex = 91;
            this.owneridlabel.Text = "Owner ID";
            this.owneridlabel.Click += new System.EventHandler(this.propertyidlabel_Click);
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(946, 38);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 31);
            this.backbutton.TabIndex = 90;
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
            this.projecttitle.TabIndex = 89;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DeleteOwner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.deleteownerbutton);
            this.Controls.Add(this.owneridcomboBox);
            this.Controls.Add(this.owneridlabel);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "DeleteOwner";
            this.Text = "Delete Owner";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button deleteownerbutton;
        private System.Windows.Forms.ComboBox owneridcomboBox;
        private System.Windows.Forms.Label owneridlabel;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}