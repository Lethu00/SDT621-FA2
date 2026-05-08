using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private async void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.Text;
            string studentId = txtReportStudentId.Text;

            // Improved validation
            if (string.IsNullOrWhiteSpace(reportType))
            {
                MessageBox.Show("Please select a report type.");
                return;
            }

            if (string.IsNullOrWhiteSpace(studentId))
            {
                MessageBox.Show("Please enter a student ID.");
                return;
            }

            // Simulated processing without freezing UI
            await Task.Run(() => Thread.Sleep(1000));

            StringBuilder report = new StringBuilder();

            report.AppendLine("===== ULMS REPORT =====");
            report.AppendLine("Report Type: " + reportType);
            report.AppendLine("Student ID Filter: " + studentId);
            report.AppendLine("Generated On: " + DateTime.Now);
            report.AppendLine();

            if (reportType == "Student Summary Report")
            {
                report.AppendLine("Student Name: John Doe");
                report.AppendLine("Programme: Software Engineering");
                report.AppendLine("Status: Active");
            }
            else if (reportType == "Marks Report")
            {
                int subject1 = 78;
                int subject2 = 65;
                int subject3 = 80;

                int total = subject1 + subject2 + subject3;
                int average = total / 3;

                report.AppendLine("Subject 1: " + subject1);
                report.AppendLine("Subject 2: " + subject2);
                report.AppendLine("Subject 3: " + subject3);
                report.AppendLine("Average: " + average);
            }
            else if (reportType == "Enrollment Report")
            {
                report.AppendLine("Course 1: Programming 1");
                report.AppendLine("Course 2: Database Systems");
                report.AppendLine("Semester: Semester 1");
            }
            else
            {
                report.AppendLine("Invalid report type selected.");
            }

            txtReportOutput.Text = report.ToString();
        }

        private void btnClearReport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
            txtReportStudentId.Clear();
            txtReportOutput.Clear();
            txtReportStudentId.Focus();
        }

        private void btnBackReport_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}