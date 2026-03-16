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

namespace RDLC_Test
{
    public partial class SecondForm : Form
    {
        private Dictionary<string, DataTable> _reportDataSets;

        public SecondForm(Dictionary<string, DataTable> reportDataSets)
        {
            InitializeComponent();
            _reportDataSets = reportDataSets;
        }

        private void SecondForm_Load(object sender, EventArgs e)
        {
            this.reportViewer1.LocalReport.DataSources.Clear();
            
            foreach (var dataset in _reportDataSets)
            {
                ReportDataSource source = new ReportDataSource(dataset.Key, dataset.Value);
                this.reportViewer1.LocalReport.DataSources.Add(source);
            }

            // Set parameters
            ReportParameter[] parameters = new ReportParameter[2];
            parameters[0] = new ReportParameter("StartPageNumber", "1");
            parameters[1] = new ReportParameter("TotalPages", "1");
            parameters[0]= new ReportParameter("Saphal", "Subedi");
            this.reportViewer1.LocalReport.SetParameters(parameters);

            this.reportViewer1.RefreshReport();
        }
    }
}
