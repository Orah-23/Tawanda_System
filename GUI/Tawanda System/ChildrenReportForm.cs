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
    public partial class ChildrenReportForm : Form
    {
        public ChildrenReportForm()
        {
            InitializeComponent();
        }

        private void ChildrenReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DBTawandaDataSet.Children' table. You can move, or remove it, as needed.
            this.ChildrenTableAdapter.Fill(this.DBTawandaDataSet.Children);

            rwChildren.LocalReport.ReportEmbeddedResource = "Tawanda_System.ChildrenReport.rdlc";
            rwChildren.LocalReport.DataSources.Add(new ReportDataSource("ChildrenDataSet", DBTawandaDataSet.Tables[0]));

            this.rwChildren.RefreshReport();
        }
    }
}
