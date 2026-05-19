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
    public partial class DonationReportForm : Form
    {
        public DonationReportForm()
        {
            InitializeComponent();
        }

        private void DonationReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DBTawandaDataSet2.Donations' table. You can move, or remove it, as needed.
            this.DonationsTableAdapter.Fill(this.DBTawandaDataSet2.Donations);

            rwDonation.LocalReport.ReportEmbeddedResource = "Tawanda_System.DonationReport.rdlc";
            rwDonation.LocalReport.DataSources.Add(new ReportDataSource("DonationDataSet", DBTawandaDataSet2.Tables[0]));

            this.rwDonation.RefreshReport();
        }
    }
}
