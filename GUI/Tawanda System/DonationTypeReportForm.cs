using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Tawanda_System
{
    public partial class DonationTypeReportForm : Form
    {
        public DonationTypeReportForm()
        {
            InitializeComponent();
        }

        private void DonationTypeReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DBTawandaDataSet3.Donation_Types' table. You can move, or remove it, as needed.
            this.Donation_TypesTableAdapter.Fill(this.DBTawandaDataSet3.Donation_Types);

            rwDonationType.LocalReport.ReportEmbeddedResource = "Tawanda_System.DonationTypeReport.rdlc";
            rwDonationType.LocalReport.DataSources.Add(new ReportDataSource("DonationTypeDataSet", DBTawandaDataSet3.Tables[0]));

            this.rwDonationType.RefreshReport();
        }
    }
}
