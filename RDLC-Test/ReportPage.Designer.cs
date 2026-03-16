namespace RDLC_Test
{
    partial class ReportPage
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.aneeshFata = new RDLC_Test.AneeshFata();
            this.rdlcDataSet1 = new RDLC_Test.RDLCDataSet1();
            this.getStudentByIdBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.aneeshFataBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.GetStudentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.aneeshFataBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.getStudentsTableAdapter = new RDLC_Test.AneeshFataTableAdapters.GetStudentsTableAdapter();
            this.getStudentMarksheetTableAdapter = new RDLC_Test.RDLCDataSet1TableAdapters.GetStudentMarksheetTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.aneeshFata)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdlcDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.getStudentByIdBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aneeshFataBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GetStudentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aneeshFataBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "GetStudents";
            reportDataSource1.Value = this.GetStudentsBindingSource;
            reportDataSource2.Name = "GetStudentById";
            reportDataSource2.Value = this.getStudentByIdBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "RDLC_Test.StudentReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 28);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(663, 350);
            this.reportViewer1.TabIndex = 0;
            // 
            // aneeshFata
            // 
            this.aneeshFata.DataSetName = "AneeshFata";
            this.aneeshFata.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // aneeshFataBindingSource
            // 
            this.aneeshFataBindingSource.DataSource = this.aneeshFata;
            this.aneeshFataBindingSource.Position = 0;
            // 
            // GetStudentsBindingSource
            // 
            this.GetStudentsBindingSource.DataMember = "GetStudents";
            this.GetStudentsBindingSource.DataSource = this.aneeshFata;
            // 
            // getStudentByIdBindingSource
            // 
            this.getStudentByIdBindingSource.DataMember = "GetStudentMarksheet";
            this.getStudentByIdBindingSource.DataSource = this.rdlcDataSet1;
            // 
            // ReportPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(686, 390);
            this.Controls.Add(this.reportViewer1);
            this.Name = "ReportPage";
            this.Text = "Report Page";
            this.Load += new System.EventHandler(this.ReportPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.aneeshFata)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rdlcDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.getStudentByIdBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aneeshFataBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GetStudentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aneeshFataBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private BindingSource aneeshFataBindingSource;
        private AneeshFata aneeshFata;
        private RDLCDataSet1 rdlcDataSet1;
        private BindingSource GetStudentsBindingSource;
        private BindingSource aneeshFataBindingSource1;
        private BindingSource getStudentByIdBindingSource;
        private RDLC_Test.AneeshFataTableAdapters.GetStudentsTableAdapter getStudentsTableAdapter;
        private RDLC_Test.RDLCDataSet1TableAdapters.GetStudentMarksheetTableAdapter getStudentMarksheetTableAdapter;
    }
}