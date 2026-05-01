namespace Adv_DBMS_Proj1
{
    partial class PaymentsDashboard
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
            this.paymentdateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.selectdatelabel = new System.Windows.Forms.Label();
            this.viewpaymentsbutton = new System.Windows.Forms.Button();
            this.makepaymentbutton = new System.Windows.Forms.Button();
            this.selectagreementcomboBox = new System.Windows.Forms.ComboBox();
            this.selectagreementlabel = new System.Windows.Forms.Label();
            this.amountpaidlabel = new System.Windows.Forms.Label();
            this.amountpaidtextBox = new System.Windows.Forms.TextBox();
            this.paymentmethodlabel = new System.Windows.Forms.Label();
            this.paymentmethodcomboBox = new System.Windows.Forms.ComboBox();
            this.deletepaymentbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(55, 15);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 32;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(969, 12);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 49);
            this.backbutton.TabIndex = 33;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // paymentdateTimePicker
            // 
            this.paymentdateTimePicker.Location = new System.Drawing.Point(336, 285);
            this.paymentdateTimePicker.Name = "paymentdateTimePicker";
            this.paymentdateTimePicker.Size = new System.Drawing.Size(705, 26);
            this.paymentdateTimePicker.TabIndex = 41;
            // 
            // selectdatelabel
            // 
            this.selectdatelabel.AutoSize = true;
            this.selectdatelabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectdatelabel.Location = new System.Drawing.Point(50, 285);
            this.selectdatelabel.Name = "selectdatelabel";
            this.selectdatelabel.Size = new System.Drawing.Size(75, 26);
            this.selectdatelabel.TabIndex = 40;
            this.selectdatelabel.Text = "DATE";
            // 
            // viewpaymentsbutton
            // 
            this.viewpaymentsbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.viewpaymentsbutton.Location = new System.Drawing.Point(526, 408);
            this.viewpaymentsbutton.Name = "viewpaymentsbutton";
            this.viewpaymentsbutton.Size = new System.Drawing.Size(224, 50);
            this.viewpaymentsbutton.TabIndex = 39;
            this.viewpaymentsbutton.Text = "VIEW PAYMENTS";
            this.viewpaymentsbutton.UseVisualStyleBackColor = true;
            this.viewpaymentsbutton.Click += new System.EventHandler(this.viewpaymentsbutton_Click);
            // 
            // makepaymentbutton
            // 
            this.makepaymentbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.makepaymentbutton.Location = new System.Drawing.Point(812, 408);
            this.makepaymentbutton.Name = "makepaymentbutton";
            this.makepaymentbutton.Size = new System.Drawing.Size(224, 50);
            this.makepaymentbutton.TabIndex = 38;
            this.makepaymentbutton.Text = "MAKE PAYMENT";
            this.makepaymentbutton.UseVisualStyleBackColor = true;
            this.makepaymentbutton.Click += new System.EventHandler(this.makepaymentbutton_Click);
            // 
            // selectagreementcomboBox
            // 
            this.selectagreementcomboBox.FormattingEnabled = true;
            this.selectagreementcomboBox.Location = new System.Drawing.Point(336, 185);
            this.selectagreementcomboBox.Name = "selectagreementcomboBox";
            this.selectagreementcomboBox.Size = new System.Drawing.Size(700, 28);
            this.selectagreementcomboBox.TabIndex = 35;
            // 
            // selectagreementlabel
            // 
            this.selectagreementlabel.AutoSize = true;
            this.selectagreementlabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectagreementlabel.Location = new System.Drawing.Point(50, 185);
            this.selectagreementlabel.Name = "selectagreementlabel";
            this.selectagreementlabel.Size = new System.Drawing.Size(265, 26);
            this.selectagreementlabel.TabIndex = 34;
            this.selectagreementlabel.Text = "SELECT AGREEMENT";
            // 
            // amountpaidlabel
            // 
            this.amountpaidlabel.AutoSize = true;
            this.amountpaidlabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amountpaidlabel.Location = new System.Drawing.Point(50, 235);
            this.amountpaidlabel.Name = "amountpaidlabel";
            this.amountpaidlabel.Size = new System.Drawing.Size(165, 26);
            this.amountpaidlabel.TabIndex = 42;
            this.amountpaidlabel.Text = "AMOUT PAID";
            // 
            // amountpaidtextBox
            // 
            this.amountpaidtextBox.Location = new System.Drawing.Point(336, 235);
            this.amountpaidtextBox.Name = "amountpaidtextBox";
            this.amountpaidtextBox.Size = new System.Drawing.Size(700, 26);
            this.amountpaidtextBox.TabIndex = 43;
            // 
            // paymentmethodlabel
            // 
            this.paymentmethodlabel.AutoSize = true;
            this.paymentmethodlabel.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paymentmethodlabel.Location = new System.Drawing.Point(50, 335);
            this.paymentmethodlabel.Name = "paymentmethodlabel";
            this.paymentmethodlabel.Size = new System.Drawing.Size(243, 26);
            this.paymentmethodlabel.TabIndex = 44;
            this.paymentmethodlabel.Text = "PAYMENT METHOD";
            // 
            // paymentmethodcomboBox
            // 
            this.paymentmethodcomboBox.FormattingEnabled = true;
            this.paymentmethodcomboBox.Location = new System.Drawing.Point(336, 335);
            this.paymentmethodcomboBox.Name = "paymentmethodcomboBox";
            this.paymentmethodcomboBox.Size = new System.Drawing.Size(700, 28);
            this.paymentmethodcomboBox.TabIndex = 45;
            // 
            // deletepaymentbutton
            // 
            this.deletepaymentbutton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.deletepaymentbutton.Location = new System.Drawing.Point(211, 408);
            this.deletepaymentbutton.Name = "deletepaymentbutton";
            this.deletepaymentbutton.Size = new System.Drawing.Size(258, 50);
            this.deletepaymentbutton.TabIndex = 46;
            this.deletepaymentbutton.Text = "DELETE PAYMENTS";
            this.deletepaymentbutton.UseVisualStyleBackColor = true;
            this.deletepaymentbutton.Click += new System.EventHandler(this.deletepaymentbutton_Click);
            // 
            // PaymentsDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.deletepaymentbutton);
            this.Controls.Add(this.paymentmethodcomboBox);
            this.Controls.Add(this.paymentmethodlabel);
            this.Controls.Add(this.amountpaidtextBox);
            this.Controls.Add(this.amountpaidlabel);
            this.Controls.Add(this.paymentdateTimePicker);
            this.Controls.Add(this.selectdatelabel);
            this.Controls.Add(this.viewpaymentsbutton);
            this.Controls.Add(this.makepaymentbutton);
            this.Controls.Add(this.selectagreementcomboBox);
            this.Controls.Add(this.selectagreementlabel);
            this.Controls.Add(this.projecttitle);
            this.Controls.Add(this.backbutton);
            this.Name = "PaymentsDashboard";
            this.Text = "Payments Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label projecttitle;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.DateTimePicker paymentdateTimePicker;
        private System.Windows.Forms.Label selectdatelabel;
        private System.Windows.Forms.Button viewpaymentsbutton;
        private System.Windows.Forms.Button makepaymentbutton;
        private System.Windows.Forms.ComboBox selectagreementcomboBox;
        private System.Windows.Forms.Label selectagreementlabel;
        private System.Windows.Forms.Label amountpaidlabel;
        private System.Windows.Forms.TextBox amountpaidtextBox;
        private System.Windows.Forms.Label paymentmethodlabel;
        private System.Windows.Forms.ComboBox paymentmethodcomboBox;
        private System.Windows.Forms.Button deletepaymentbutton;
    }
}