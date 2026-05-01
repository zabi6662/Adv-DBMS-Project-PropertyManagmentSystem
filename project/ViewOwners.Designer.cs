namespace Adv_DBMS_Proj1
{
    partial class ViewOwners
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
            this.ViewOwnersdataGridView = new System.Windows.Forms.DataGridView();
            this.backbutton = new System.Windows.Forms.Button();
            this.projecttitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ViewOwnersdataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ViewOwnersdataGridView
            // 
            this.ViewOwnersdataGridView.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.ViewOwnersdataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            this.ViewOwnersdataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ViewOwnersdataGridView.Location = new System.Drawing.Point(9, 85);
            this.ViewOwnersdataGridView.Name = "ViewOwnersdataGridView";
            this.ViewOwnersdataGridView.RowHeadersWidth = 62;
            this.ViewOwnersdataGridView.RowTemplate.Height = 28;
            this.ViewOwnersdataGridView.Size = new System.Drawing.Size(1053, 395);
            this.ViewOwnersdataGridView.TabIndex = 29;
            this.ViewOwnersdataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ViewAgreementsdataGridView_CellContentClick);
            // 
            // backbutton
            // 
            this.backbutton.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbutton.Location = new System.Drawing.Point(969, 30);
            this.backbutton.Name = "backbutton";
            this.backbutton.Size = new System.Drawing.Size(100, 31);
            this.backbutton.TabIndex = 28;
            this.backbutton.Text = "Back";
            this.backbutton.UseVisualStyleBackColor = true;
            this.backbutton.Click += new System.EventHandler(this.backbutton_Click);
            // 
            // projecttitle
            // 
            this.projecttitle.AutoSize = true;
            this.projecttitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.projecttitle.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.projecttitle.Location = new System.Drawing.Point(55, 15);
            this.projecttitle.Name = "projecttitle";
            this.projecttitle.Size = new System.Drawing.Size(903, 47);
            this.projecttitle.TabIndex = 27;
            this.projecttitle.Text = "PROPERTY RENTAL MANAGEMENT SYSTEM";
            this.projecttitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.projecttitle.Click += new System.EventHandler(this.projecttitle_Click);
            // 
            // ViewOwners
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 494);
            this.Controls.Add(this.ViewOwnersdataGridView);
            this.Controls.Add(this.backbutton);
            this.Controls.Add(this.projecttitle);
            this.Name = "ViewOwners";
            this.Text = "View Owners";
            ((System.ComponentModel.ISupportInitialize)(this.ViewOwnersdataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView ViewOwnersdataGridView;
        private System.Windows.Forms.Button backbutton;
        private System.Windows.Forms.Label projecttitle;
    }
}