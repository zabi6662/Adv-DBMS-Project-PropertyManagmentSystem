namespace Adv_DBMS_Proj1
{
    partial class DeletePayment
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
            this.deletepaymentbutton = new System.Windows.Forms.Button();
            this.paymentidcomboBox = new System.Windows.Forms.ComboBox();
            this.paymentidlabel = new System.Windows.Forms.Label();
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // deletepaymentbutton
            // 
            this.deletepaymentbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletepaymentbutton.Location = new System.Drawing.Point(398, 247);
            this.deletepaymentbutton.Name = "deletepaymentbutton";
            this.deletepaymentbutton.Size = new System.Drawing.Size(237, 43);
            this.deletepaymentbutton.TabIndex = 103;
            this.deletepaymentbutton.Text = "Delete Payment";
            this.deletepaymentbutton.UseVisualStyleBackColor = true;
            this.deletepaymentbutton.Click += new System.EventHandler(this.deletepaymentbutton_Click);
            // 
            // paymentidcomboBox
            // 
            this.paymentidcomboBox.FormattingEnabled = true;
            this.paymentidcomboBox.Location = new System.Drawing.Point(351, 92);
            this.paymentidcomboBox.Name = "paymentidcomboBox";
            this.paymentidcomboBox.Size = new System.Drawing.Size(284, 28);
            this.paymentidcomboBox.TabIndex = 102;
            // 
            // paymentidlabel
            // 
            this.paymentidlabel.AutoSize = true;
            this.paymentidlabel.Location = new System.Drawing.Point(32, 92);
            this.paymentidlabel.Name = "paymentidlabel";
            this.paymentidlabel.Size = new System.Drawing.Size(92, 20);
            this.paymentidlabel.TabIndex = 101;
            this.paymentidlabel.Text = "Payment ID";
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(946, 19);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 54);
            this.backbutton.TabIndex = 100;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(32, 19);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 99;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DeletePayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.deletepaymentbutton);
            this.Controls.Add(this.paymentidcomboBox);
            this.Controls.Add(this.paymentidlabel);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "DeletePayment";
            this.Text = "DeletePayment";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button deletepaymentbutton;
        private System.Windows.Forms.ComboBox paymentidcomboBox;
        private System.Windows.Forms.Label paymentidlabel;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}