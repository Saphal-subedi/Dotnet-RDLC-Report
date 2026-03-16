using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace RDLC_Test
{
    public partial class LandingPageForm : Form
    {
        public LandingPageForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReportPage reportPage = new ReportPage();
            reportPage.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Dictionary<string, DataTable> datasets = new Dictionary<string, DataTable>();

            // 1. dsProductBatchHeaderBasicInfo_DataTable1
            DataTable dtHeader = new DataTable();
            dtHeader.Columns.Add("BatchNo", typeof(string));
            dtHeader.Columns.Add("BatchSize", typeof(string));
            dtHeader.Columns.Add("BMRNo", typeof(string));
            dtHeader.Columns.Add("SupersedesMFRNo", typeof(string));
            dtHeader.Columns.Add("Date", typeof(string));
            dtHeader.Columns.Add("EffectiveDate", typeof(string));
            dtHeader.Columns.Add("MfgDate", typeof(string));
            dtHeader.Columns.Add("ExpDate", typeof(string));
            dtHeader.Columns.Add("GenericName", typeof(string));
            dtHeader.Columns.Add("ProductName", typeof(string));
            dtHeader.Rows.Add("BATCH-" + numericUpDown1.Value, "1000 Units", "BMR-001", "MFR-REV-0", DateTime.Now.ToShortDateString(), "01/01/2026", "03/2026", "03/2028", "Generic Medicine", "Sample Product Name");
            datasets.Add("dsProductBatchHeaderBasicInfo_DataTable1", dtHeader);

            // 2. dsReportParameter_DataTable1
            DataTable dtParams = new DataTable();
            dtParams.Columns.Add("Address", typeof(string));
            dtParams.Columns.Add("Company_Name", typeof(string));
            dtParams.Rows.Add("Kathmandu, Nepal", "Sample Pharma Company");
            datasets.Add("dsReportParameter_DataTable1", dtParams);

            // 3. dsLineClearanceActors
            DataTable dtActors = new DataTable();
            dtActors.Columns.Add("LineClearanceRequestedDate", typeof(string));
            dtActors.Columns.Add("LineClearanceIssuedDate", typeof(string));
            dtActors.Columns.Add("LineClearanceRequestedBy", typeof(string));
            dtActors.Columns.Add("LineClearanceIssuedBy", typeof(string));
            dtActors.Columns.Add("LineClearanceRequestedByDesignation", typeof(string));
            dtActors.Columns.Add("LineClearanceIssuedByDesignation", typeof(string));
            dtActors.Rows.Add(DateTime.Now.ToString("dd/MM/yyyy HH:mm"), DateTime.Now.ToString("dd/MM/yyyy HH:mm"), "John Doe", "Jane Smith", "Officer", "Manager");
            datasets.Add("dsLineClearanceActors", dtActors);

            // 4. dsLineClearanceDispensingAreaCheckList
            DataTable dtAreaCheck = new DataTable();
            dtAreaCheck.Columns.Add("Area_CheckList", typeof(string));
            dtAreaCheck.Columns.Add("Production", typeof(string));
            dtAreaCheck.Columns.Add("YesNoNA", typeof(string));
            dtAreaCheck.Rows.Add("Area is clean?", "Pass", "Yes");
            dtAreaCheck.Rows.Add("Previous batch removed?", "Pass", "Yes");
            dtAreaCheck.Rows.Add("Spillage cleared?", "Pass", "N/A");
            datasets.Add("dsLineClearanceDispensingAreaCheckList", dtAreaCheck);

            // 5. dsLineClearanceDispensingEquipmentCheckList
            DataTable dtEquipCheck = new DataTable();
            dtEquipCheck.Columns.Add("Equipment_CheckList", typeof(string));
            dtEquipCheck.Columns.Add("Production", typeof(string));
            dtEquipCheck.Columns.Add("YesNoNA", typeof(string));
            dtEquipCheck.Rows.Add("Equipment Clean?", "Pass", "Yes");
            datasets.Add("dsLineClearanceDispensingEquipmentCheckList", dtEquipCheck);

            // 6. dsEquipmentLineClearanceDispensing_DataTable1
            DataTable dtEquipInfo = new DataTable();
            dtEquipInfo.Columns.Add("Equipment", typeof(string));
            dtEquipInfo.Columns.Add("location", typeof(string));
            dtEquipInfo.Columns.Add("cleaning_started_date", typeof(string));
            dtEquipInfo.Columns.Add("cleaning_end_date", typeof(string));
            dtEquipInfo.Columns.Add("previous_batch_number", typeof(string));
            dtEquipInfo.Columns.Add("cleaned_by", typeof(string));
            dtEquipInfo.Columns.Add("valid_till", typeof(string));
            dtEquipInfo.Columns.Add("PreviousProductName", typeof(string));
            dtEquipInfo.Rows.Add("Mixer A1", "Section 1", "01/03/2026 08:00", "01/03/2026 09:00", "BATCH-001", "Ram Bahadur", "31/03/2026", "Previous Sample Product");
            datasets.Add("dsEquipmentLineClearanceDispensing_DataTable1", dtEquipInfo);

            SecondForm secondForm = new SecondForm(datasets);
            secondForm.ShowDialog();
        }

        private void LandingPageForm_Load(object sender, EventArgs e)
        {

        }
    }
}
