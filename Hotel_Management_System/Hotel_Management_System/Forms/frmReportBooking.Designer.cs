namespace Hotel_Management_System.Forms
{
    partial class frmReportBooking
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
            this.dgvReportBooking = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportBooking)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvReportBooking
            // 
            this.dgvReportBooking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReportBooking.Location = new System.Drawing.Point(12, -1);
            this.dgvReportBooking.Name = "dgvReportBooking";
            this.dgvReportBooking.RowHeadersWidth = 62;
            this.dgvReportBooking.RowTemplate.Height = 28;
            this.dgvReportBooking.Size = new System.Drawing.Size(2043, 652);
            this.dgvReportBooking.TabIndex = 1;
            this.dgvReportBooking.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReportBooking_CellClick);
            // 
            // frmReportBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2059, 663);
            this.Controls.Add(this.dgvReportBooking);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReportBooking";
            this.Text = "frmReportBooking";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportBooking)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReportBooking;
    }
}