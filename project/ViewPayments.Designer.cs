namespace Adv_DBMS_Proj1
{
    partial class ViewPayments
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
            this.ViewPaymentsdataGridView = new System.Windows.Forms.DataGridView();
            this.projecttitle = new System.Windows.Forms.Label();
            this.backbutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ViewPaymentsdataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ViewPaymentsdataGridView
            // 
            this.ViewPaymentsdataGridView.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.ViewPaymentsdataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            this.ViewPaymentsdataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ViewPaymentsdataGridView.Location = new System.Drawing.Point(9, 85);
            this.ViewPaymentsdataGridView.Name = "ViewPaymentsdataGridView";
            this.ViewPaymentsdataGridView.RowHeadersWidth = 62;
            this.ViewPaymentsdataGridView.RowTemplate.Height = 28;
            this.ViewPaymentsdataGridView.Size = new System.Drawing.Size(1053, 395);
            this.ViewPaymentsdataGridView.TabIndex = 32;
            this.ViewPaymentsdataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ViewAgreementsdataGridView_CellContentClick);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(55, 15);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 30;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.projecttitle.Click += new System.EventHandler(this.projecttitle_Click);
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(969, 12);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 49);
            this.backbutton.TabIndex = 31;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // ViewPayments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.ViewPaymentsdataGridView);
            this.Controls.Add(this.projecttitle);
            this.Controls.Add(this.backbutton);
            this.Name = "ViewPayments";
            this.Text = "View Payments";
            ((System.ComponentModel.ISupportInitialize)(this.ViewPaymentsdataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView ViewPaymentsdataGridView;
        private System.Windows.Forms.Label projecttitle;
        private System.Windows.Forms.Button backbutton;
    }
}