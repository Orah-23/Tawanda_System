
namespace Tawanda_System
{
    partial class ChildrenReportForm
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
            this.ChildrenBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DBTawandaDataSet = new Tawanda_System.DBTawandaDataSet();
            this.rwChildren = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ChildrenTableAdapter = new Tawanda_System.DBTawandaDataSetTableAdapters.ChildrenTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.ChildrenBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // ChildrenBindingSource
            // 
            this.ChildrenBindingSource.DataMember = "Children";
            this.ChildrenBindingSource.DataSource = this.DBTawandaDataSet;
            // 
            // DBTawandaDataSet
            // 
            this.DBTawandaDataSet.DataSetName = "DBTawandaDataSet";
            this.DBTawandaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rwChildren
            // 
            this.rwChildren.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "ChildrenDataSet";
            reportDataSource1.Value = this.ChildrenBindingSource;
            this.rwChildren.LocalReport.DataSources.Add(reportDataSource1);
            this.rwChildren.LocalReport.ReportEmbeddedResource = "Tawanda_System.ChildrenReport.rdlc";
            this.rwChildren.Location = new System.Drawing.Point(0, 0);
            this.rwChildren.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rwChildren.Name = "rwChildren";
            this.rwChildren.ServerReport.BearerToken = null;
            this.rwChildren.Size = new System.Drawing.Size(1067, 554);
            this.rwChildren.TabIndex = 0;
            // 
            // ChildrenTableAdapter
            // 
            this.ChildrenTableAdapter.ClearBeforeFill = true;
            // 
            // ChildrenReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.rwChildren);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ChildrenReportForm";
            this.Text = "ChildrenReportForm";
            this.Load += new System.EventHandler(this.ChildrenReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ChildrenBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rwChildren;
        private System.Windows.Forms.BindingSource ChildrenBindingSource;
        private DBTawandaDataSet DBTawandaDataSet;
        private DBTawandaDataSetTableAdapters.ChildrenTableAdapter ChildrenTableAdapter;
    }
}