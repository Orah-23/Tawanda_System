
namespace Tawanda_System
{
    partial class SponsorReportForm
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
            this.SponsorsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DBTawandaDataSet1 = new Tawanda_System.DBTawandaDataSet1();
            this.SponsorsTableAdapter = new Tawanda_System.DBTawandaDataSet1TableAdapters.SponsorsTableAdapter();
            this.tblPanel = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.SponsorsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // SponsorsBindingSource
            // 
            this.SponsorsBindingSource.DataMember = "Sponsors";
            this.SponsorsBindingSource.DataSource = this.DBTawandaDataSet1;
            // 
            // DBTawandaDataSet1
            // 
            this.DBTawandaDataSet1.DataSetName = "DBTawandaDataSet1";
            this.DBTawandaDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // SponsorsTableAdapter
            // 
            this.SponsorsTableAdapter.ClearBeforeFill = true;
            // 
            // tblPanel
            // 
            this.tblPanel.ColumnCount = 2;
            this.tblPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblPanel.Location = new System.Drawing.Point(12, 25);
            this.tblPanel.Name = "tblPanel";
            this.tblPanel.RowCount = 2;
            this.tblPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblPanel.Size = new System.Drawing.Size(952, 488);
            this.tblPanel.TabIndex = 0;
            // 
            // SponsorReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.tblPanel);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "SponsorReportForm";
            this.Text = "SponsorReportForm";
            this.Load += new System.EventHandler(this.SponsorReportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SponsorsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DBTawandaDataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource SponsorsBindingSource;
        private DBTawandaDataSet1 DBTawandaDataSet1;
        private DBTawandaDataSet1TableAdapters.SponsorsTableAdapter SponsorsTableAdapter;
        private System.Windows.Forms.TableLayoutPanel tblPanel;
    }
}