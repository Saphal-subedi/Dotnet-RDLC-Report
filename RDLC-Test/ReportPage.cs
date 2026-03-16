using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RDLC_Test
{
    public partial class ReportPage : Form
    {
        private int? _studentId;

        public ReportPage(int? studentId = null)
        {
            InitializeComponent();
            _studentId = studentId;
        }

        private void ReportPage_Load(object sender, EventArgs e)
        {
            this.getStudentsTableAdapter.Fill(this.aneeshFata.GetStudents);
            _studentId = 1;

            if (_studentId.HasValue)
            {
                
                this.getStudentMarksheetTableAdapter.Fill(this.rdlcDataSet1.GetStudentMarksheet, _studentId.Value);
            }

            this.reportViewer1.RefreshReport();
           
        }
    }
}
