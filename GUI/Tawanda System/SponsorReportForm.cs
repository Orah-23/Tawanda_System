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
    public partial class SponsorReportForm : Form
    {
        public SponsorReportForm()
        {
            InitializeComponent();
        }

        private void SponsorReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DBTawandaDataSet1.Sponsors' table. You can move, or remove it, as needed.
            this.SponsorsTableAdapter.Fill(this.DBTawandaDataSet1.Sponsors);

            rwSponsor.LocalReport.ReportEmbeddedResource = "Tawanda_System.SponsorReport.rdlc";
            rwSponsor.LocalReport.DataSources.Add(new ReportDataSource("SponsorDataSet", DBTawandaDataSet1.Tables[0]));

            this.rwSponsor.RefreshReport();
        }
    }
}
