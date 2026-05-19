
namespace Tawanda_System
{
    partial class DonationTypeReportForm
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
            this.Donation_TypesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DBTawandaDataSet3 = new Tawanda_System.DBTawandaDataSet3();
            this.rwDonationType = new Microsoft.Reporting.WinForms.ReportViewer();
            this.Donation_TypesTableAdapter = new Tawanda_System.DBTawandaDataSet3TableAdapters.Donation_TypesTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.Donation_TypesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet3)).BeginInit();
            this.SuspendLayout();
            // 
            // Donation_TypesBindingSource
            // 
            this.Donation_TypesBindingSource.DataMember = "Donation_Types";
            this.Donation_TypesBindingSource.DataSource = this.DBTawandaDataSet3;
            // 
            // DBTawandaDataSet3
            // 
            this.DBTawandaDataSet3.DataSetName = "DBTawandaDataSet3";
            this.DBTawandaDataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rwDonationType
            // 
            this.rwDonationType.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DonationTypeDataSet";
            reportDataSource1.Value = this.Donation_TypesBindingSource;
            this.rwDonationType.LocalReport.DataSources.Add(reportDataSource1);
            this.rwDonationType.LocalReport.ReportEmbeddedResource = "Tawanda_System.DonationTypeReport.rdlc";
            this.rwDonationType.Location = new System.Drawing.Point(0, 0);
            this.rwDonationType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rwDonationType.Name = "rwDonationType";
            this.rwDonationType.ServerReport.BearerToken = null;
            this.rwDonationType.Size = new System.Drawing.Size(1067, 554);
            this.rwDonationType.TabIndex = 0;
            // 
            // Donation_TypesTableAdapter
            // 
            this.Donation_TypesTableAdapter.ClearBeforeFill = true;
            // 
            // DonationTypeReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.rwDonationType);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "DonationTypeReportForm";
            this.Text = "DonationTypeReportForm";
            this.Load += new System.EventHandler(this.DonationTypeReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Donation_TypesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rwDonationType;
        private System.Windows.Forms.BindingSource Donation_TypesBindingSource;
        private DBTawandaDataSet3 DBTawandaDataSet3;
        private DBTawandaDataSet3TableAdapters.Donation_TypesTableAdapter Donation_TypesTableAdapter;
    }
}