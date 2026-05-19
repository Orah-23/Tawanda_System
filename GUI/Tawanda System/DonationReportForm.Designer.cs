
namespace Tawanda_System
{
    partial class DonationReportForm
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
            this.DonationsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DBTawandaDataSet2 = new Tawanda_System.DBTawandaDataSet2();
            this.rwDonation = new Microsoft.Reporting.WinForms.ReportViewer();
            this.DonationsTableAdapter = new Tawanda_System.DBTawandaDataSet2TableAdapters.DonationsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.DonationsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet2)).BeginInit();
            this.SuspendLayout();
            // 
            // DonationsBindingSource
            // 
            this.DonationsBindingSource.DataMember = "Donations";
            this.DonationsBindingSource.DataSource = this.DBTawandaDataSet2;
            // 
            // DBTawandaDataSet2
            // 
            this.DBTawandaDataSet2.DataSetName = "DBTawandaDataSet2";
            this.DBTawandaDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rwDonation
            // 
            this.rwDonation.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DonationDataSet";
            reportDataSource1.Value = this.DonationsBindingSource;
            this.rwDonation.LocalReport.DataSources.Add(reportDataSource1);
            this.rwDonation.LocalReport.ReportEmbeddedResource = "Tawanda_System.DonationReport.rdlc";
            this.rwDonation.Location = new System.Drawing.Point(0, 0);
            this.rwDonation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rwDonation.Name = "rwDonation";
            this.rwDonation.ServerReport.BearerToken = null;
            this.rwDonation.Size = new System.Drawing.Size(1067, 554);
            this.rwDonation.TabIndex = 0;
            // 
            // DonationsTableAdapter
            // 
            this.DonationsTableAdapter.ClearBeforeFill = true;
            // 
            // DonationReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.rwDonation);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "DonationReportForm";
            this.Text = "DonationReportForm";
            this.Load += new System.EventHandler(this.DonationReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DonationsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rwDonation;
        private System.Windows.Forms.BindingSource DonationsBindingSource;
        private DBTawandaDataSet2 DBTawandaDataSet2;
        private DBTawandaDataSet2TableAdapters.DonationsTableAdapter DonationsTableAdapter;
    }
}