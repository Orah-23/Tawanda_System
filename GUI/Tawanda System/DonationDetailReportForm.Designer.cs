
namespace Tawanda_System
{
    partial class DonationDetailReportForm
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
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.Donation_DetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DBTawandaDataSet4 = new Tawanda_System.DBTawandaDataSet4();
            this.rwDonationDetail = new Microsoft.Reporting.WinForms.ReportViewer();
            this.Donation_DetailsTableAdapter = new Tawanda_System.DBTawandaDataSet4TableAdapters.Donation_DetailsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.Donation_DetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet4)).BeginInit();
            this.SuspendLayout();
            // 
            // Donation_DetailsBindingSource
            // 
            this.Donation_DetailsBindingSource.DataMember = "Donation_Details";
            this.Donation_DetailsBindingSource.DataSource = this.DBTawandaDataSet4;
            // 
            // DBTawandaDataSet4
            // 
            this.DBTawandaDataSet4.DataSetName = "DBTawandaDataSet4";
            this.DBTawandaDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rwDonationDetail
            // 
            this.rwDonationDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DonationDetailDataSet";
            reportDataSource1.Value = this.Donation_DetailsBindingSource;
            this.rwDonationDetail.LocalReport.DataSources.Add(reportDataSource1);
            this.rwDonationDetail.LocalReport.ReportEmbeddedResource = "Tawanda_System.DonationDetailReport.rdlc";
            this.rwDonationDetail.Location = new System.Drawing.Point(0, 0);
            this.rwDonationDetail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rwDonationDetail.Name = "rwDonationDetail";
            this.rwDonationDetail.ServerReport.BearerToken = null;
            this.rwDonationDetail.Size = new System.Drawing.Size(1067, 554);
            this.rwDonationDetail.TabIndex = 0;
            // 
            // Donation_DetailsTableAdapter
            // 
            this.Donation_DetailsTableAdapter.ClearBeforeFill = true;
            // 
            // DonationDetailReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.rwDonationDetail);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "DonationDetailReportForm";
            this.Text = "DonationDetailReportForm";
            this.Load += new System.EventHandler(this.DonationDetailReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Donation_DetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rwDonationDetail;
        private System.Windows.Forms.BindingSource Donation_DetailsBindingSource;
        private DBTawandaDataSet4 DBTawandaDataSet4;
        private DBTawandaDataSet4TableAdapters.Donation_DetailsTableAdapter Donation_DetailsTableAdapter;
    }
}