namespace Adv_DBMS_Proj1
{
    partial class DeleteAgreement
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
            this.deleteagreementbutton = new System.Windows.Forms.Button();
            this.agreementidcomboBox = new System.Windows.Forms.ComboBox();
            this.agreementidlabel = new System.Windows.Forms.Label();
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // deleteagreementbutton
            // 
            this.deleteagreementbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteagreementbutton.Location = new System.Drawing.Point(398, 256);
            this.deleteagreementbutton.Name = "deleteagreementbutton";
            this.deleteagreementbutton.Size = new System.Drawing.Size(237, 43);
            this.deleteagreementbutton.TabIndex = 98;
            this.deleteagreementbutton.Text = "Delete Agreement";
            this.deleteagreementbutton.UseVisualStyleBackColor = true;
            this.deleteagreementbutton.Click += new System.EventHandler(this.deleteagreementbutton_Click);
            // 
            // agreementidcomboBox
            // 
            this.agreementidcomboBox.FormattingEnabled = true;
            this.agreementidcomboBox.Location = new System.Drawing.Point(351, 101);
            this.agreementidcomboBox.Name = "agreementidcomboBox";
            this.agreementidcomboBox.Size = new System.Drawing.Size(284, 28);
            this.agreementidcomboBox.TabIndex = 97;
            // 
            // agreementidlabel
            // 
            this.agreementidlabel.AutoSize = true;
            this.agreementidlabel.Location = new System.Drawing.Point(32, 101);
            this.agreementidlabel.Name = "agreementidlabel";
            this.agreementidlabel.Size = new System.Drawing.Size(109, 20);
            this.agreementidlabel.TabIndex = 96;
            this.agreementidlabel.Text = "Agreement ID";
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(946, 28);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 54);
            this.backbutton.TabIndex = 95;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click_1);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(32, 28);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 94;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DeleteAgreement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.deleteagreementbutton);
            this.Controls.Add(this.agreementidcomboBox);
            this.Controls.Add(this.agreementidlabel);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "DeleteAgreement";
            this.Text = "DeleteAgreement";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button deleteagreementbutton;
        private System.Windows.Forms.ComboBox agreementidcomboBox;
        private System.Windows.Forms.Label agreementidlabel;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}