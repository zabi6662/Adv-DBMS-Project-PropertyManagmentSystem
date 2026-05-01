namespace Adv_DBMS_Proj1
{
    partial class RentalAgreementDashboard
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
            this.selectpropertylabel = new System.Windows.Forms.Label();
            this.selectpropertycomboBox = new System.Windows.Forms.ComboBox();
            this.selecttenantcomboBox = new System.Windows.Forms.ComboBox();
            this.selecttenantlabel = new System.Windows.Forms.Label();
            this.createagreementbutton = new System.Windows.Forms.Button();
            this.viewageementsbutton = new System.Windows.Forms.Button();
            this.selectstartdatelabel = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.selectenddatelabel = new System.Windows.Forms.Label();
            this.rentlabel = new System.Windows.Forms.Label();
            this.renttextBox = new System.Windows.Forms.TextBox();
            this.deleteagreementbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(971, 49);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 50);
            this.backbutton.TabIndex = 23;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(59, 91);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 22;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // selectpropertylabel
            // 
            this.selectpropertylabel.AutoSize = true;
            this.selectpropertylabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectpropertylabel.Location = new System.Drawing.Point(54, 170);
            this.selectpropertylabel.Name = "selectpropertylabel";
            this.selectpropertylabel.Size = new System.Drawing.Size(241, 26);
            this.selectpropertylabel.TabIndex = 24;
            this.selectpropertylabel.Text = "SELECT PROPERTY";
            // 
            // selectpropertycomboBox
            // 
            this.selectpropertycomboBox.FormattingEnabled = true;
            this.selectpropertycomboBox.Location = new System.Drawing.Point(340, 170);
            this.selectpropertycomboBox.Name = "selectpropertycomboBox";
            this.selectpropertycomboBox.Size = new System.Drawing.Size(700, 28);
            this.selectpropertycomboBox.TabIndex = 25;
            // 
            // selecttenantcomboBox
            // 
            this.selecttenantcomboBox.FormattingEnabled = true;
            this.selecttenantcomboBox.Location = new System.Drawing.Point(340, 227);
            this.selecttenantcomboBox.Name = "selecttenantcomboBox";
            this.selecttenantcomboBox.Size = new System.Drawing.Size(700, 28);
            this.selecttenantcomboBox.TabIndex = 27;
            // 
            // selecttenantlabel
            // 
            this.selecttenantlabel.AutoSize = true;
            this.selecttenantlabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selecttenantlabel.Location = new System.Drawing.Point(54, 227);
            this.selecttenantlabel.Name = "selecttenantlabel";
            this.selecttenantlabel.Size = new System.Drawing.Size(208, 26);
            this.selecttenantlabel.TabIndex = 26;
            this.selecttenantlabel.Text = "SELECT TENANT";
            // 
            // createagreementbutton
            // 
            this.createagreementbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.createagreementbutton.Location = new System.Drawing.Point(816, 432);
            this.createagreementbutton.Name = "createagreementbutton";
            this.createagreementbutton.Size = new System.Drawing.Size(224, 50);
            this.createagreementbutton.TabIndex = 28;
            this.createagreementbutton.Text = "Create Agreement";
            this.createagreementbutton.UseVisualStyleBackColor = true;
            this.createagreementbutton.Click += new System.EventHandler(this.createagreementbutton_Click);
            // 
            // viewageementsbutton
            // 
            this.viewageementsbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.viewageementsbutton.Location = new System.Drawing.Point(530, 432);
            this.viewageementsbutton.Name = "viewageementsbutton";
            this.viewageementsbutton.Size = new System.Drawing.Size(224, 50);
            this.viewageementsbutton.TabIndex = 29;
            this.viewageementsbutton.Text = "View Agreements";
            this.viewageementsbutton.UseVisualStyleBackColor = true;
            this.viewageementsbutton.Click += new System.EventHandler(this.viewageementsbutton_Click);
            // 
            // selectstartdatelabel
            // 
            this.selectstartdatelabel.AutoSize = true;
            this.selectstartdatelabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectstartdatelabel.Location = new System.Drawing.Point(54, 284);
            this.selectstartdatelabel.Name = "selectstartdatelabel";
            this.selectstartdatelabel.Size = new System.Drawing.Size(155, 26);
            this.selectstartdatelabel.TabIndex = 30;
            this.selectstartdatelabel.Text = "START DATE";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(335, 284);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(705, 26);
            this.dateTimePicker1.TabIndex = 31;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(335, 341);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(705, 26);
            this.dateTimePicker2.TabIndex = 33;
            // 
            // selectenddatelabel
            // 
            this.selectenddatelabel.AutoSize = true;
            this.selectenddatelabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectenddatelabel.Location = new System.Drawing.Point(54, 341);
            this.selectenddatelabel.Name = "selectenddatelabel";
            this.selectenddatelabel.Size = new System.Drawing.Size(131, 26);
            this.selectenddatelabel.TabIndex = 32;
            this.selectenddatelabel.Text = "END DATE";
            // 
            // rentlabel
            // 
            this.rentlabel.AutoSize = true;
            this.rentlabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rentlabel.Location = new System.Drawing.Point(54, 399);
            this.rentlabel.Name = "rentlabel";
            this.rentlabel.Size = new System.Drawing.Size(77, 26);
            this.rentlabel.TabIndex = 34;
            this.rentlabel.Text = "RENT";
            // 
            // renttextBox
            // 
            this.renttextBox.Location = new System.Drawing.Point(335, 399);
            this.renttextBox.Name = "renttextBox";
            this.renttextBox.Size = new System.Drawing.Size(705, 26);
            this.renttextBox.TabIndex = 35;
            // 
            // deleteagreementbutton
            // 
            this.deleteagreementbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.deleteagreementbutton.Location = new System.Drawing.Point(225, 432);
            this.deleteagreementbutton.Name = "deleteagreementbutton";
            this.deleteagreementbutton.Size = new System.Drawing.Size(243, 50);
            this.deleteagreementbutton.TabIndex = 36;
            this.deleteagreementbutton.Text = "Delete Agreements";
            this.deleteagreementbutton.UseVisualStyleBackColor = true;
            this.deleteagreementbutton.Click += new System.EventHandler(this.button1_Click);
            // 
            // RentalAgreementDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.deleteagreementbutton);
            this.Controls.Add(this.renttextBox);
            this.Controls.Add(this.rentlabel);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.selectenddatelabel);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.selectstartdatelabel);
            this.Controls.Add(this.viewageementsbutton);
            this.Controls.Add(this.createagreementbutton);
            this.Controls.Add(this.selecttenantcomboBox);
            this.Controls.Add(this.selecttenantlabel);
            this.Controls.Add(this.selectpropertycomboBox);
            this.Controls.Add(this.selectpropertylabel);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "RentalAgreementDashboard";
            this.Text = "Rentl Agreement";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
        private System.Windows.Forms.Label selectpropertylabel;
        private System.Windows.Forms.ComboBox selectpropertycomboBox;
        private System.Windows.Forms.ComboBox selecttenantcomboBox;
        private System.Windows.Forms.Label selecttenantlabel;
        private System.Windows.Forms.Button createagreementbutton;
        private System.Windows.Forms.Button viewageementsbutton;
        private System.Windows.Forms.Label selectstartdatelabel;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label selectenddatelabel;
        private System.Windows.Forms.Label rentlabel;
        private System.Windows.Forms.TextBox renttextBox;
        private System.Windows.Forms.Button deleteagreementbutton;
    }
}