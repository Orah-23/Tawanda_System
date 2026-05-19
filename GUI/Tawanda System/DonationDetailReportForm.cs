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
    public partial class DonationDetailReportForm : Form
    {
        public DonationDetailReportForm()
        {
            InitializeComponent();
        }

        private void DonationDetailReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DBTawandaDataSet4.Donation_Details' table. You can move, or remove it, as needed.
            this.Donation_DetailsTableAdapter.Fill(this.DBTawandaDataSet4.Donation_Details);

            rwDonationDetail.LocalReport.ReportEmbeddedResource = "Tawanda_System.DonationDetailReport.rdlc";
            rwDonationDetail.LocalReport.DataSources.Add(new ReportDataSource("DonationDetailDataSet", DBTawandaDataSet4.Tables[0]));

            this.rwDonationDetail.RefreshReport();
        }
    }
}
