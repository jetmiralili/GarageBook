using GarageBook.App.Controls;

namespace GarageBook.App.Pages
{
    partial class DashboardPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            pnlOpen = new Panel();
            lblOpenText = new Label();
            lblOpen = new Label();
            pnlOverdue = new Panel();
            lblOverdueText = new Label();
            lblOverdue = new Label();
            pnlMonth = new Panel();
            lblMonthText = new Label();
            lblMonth = new Label();
            pnlUnpaid = new Panel();
            lblUnpaidText = new Label();
            lblUnpaid = new Label();
            lblChart = new Label();
            chart = new BarChart();
            lblNext = new Label();
            gridNext = new DataGridView();
            lblService = new Label();
            gridService = new DataGridView();
            pnlOpen.SuspendLayout();
            pnlOverdue.SuspendLayout();
            pnlMonth.SuspendLayout();
            pnlUnpaid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridNext).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridService).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F);
            lblTitle.Location = new Point(22, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Dashboard";
            // 
            // pnlOpen
            // 
            pnlOpen.Controls.Add(lblOpenText);
            pnlOpen.Controls.Add(lblOpen);
            pnlOpen.BackColor = Color.White;
            pnlOpen.Location = new Point(24, 70);
            pnlOpen.Name = "pnlOpen";
            pnlOpen.Size = new Size(222, 92);
            pnlOpen.TabIndex = 0;
            // 
            // lblOpenText
            // 
            lblOpenText.AutoSize = true;
            lblOpenText.ForeColor = Color.FromArgb(91, 104, 115);
            lblOpenText.Location = new Point(14, 12);
            lblOpenText.Name = "lblOpenText";
            lblOpenText.Text = "Open jobs";
            // 
            // lblOpen
            // 
            lblOpen.AutoSize = true;
            lblOpen.Font = new Font("Segoe UI Semibold", 20F);
            lblOpen.Location = new Point(12, 38);
            lblOpen.Name = "lblOpen";
            lblOpen.Text = "0";
            // 
            // pnlOverdue
            // 
            pnlOverdue.Controls.Add(lblOverdueText);
            pnlOverdue.Controls.Add(lblOverdue);
            pnlOverdue.BackColor = Color.White;
            pnlOverdue.Location = new Point(264, 70);
            pnlOverdue.Name = "pnlOverdue";
            pnlOverdue.Size = new Size(222, 92);
            pnlOverdue.TabIndex = 1;
            // 
            // lblOverdueText
            // 
            lblOverdueText.AutoSize = true;
            lblOverdueText.ForeColor = Color.FromArgb(91, 104, 115);
            lblOverdueText.Location = new Point(14, 12);
            lblOverdueText.Name = "lblOverdueText";
            lblOverdueText.Text = "Overdue jobs";
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.Font = new Font("Segoe UI Semibold", 20F);
            lblOverdue.Location = new Point(12, 38);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Text = "0";
            // 
            // pnlMonth
            // 
            pnlMonth.Controls.Add(lblMonthText);
            pnlMonth.Controls.Add(lblMonth);
            pnlMonth.BackColor = Color.White;
            pnlMonth.Location = new Point(504, 70);
            pnlMonth.Name = "pnlMonth";
            pnlMonth.Size = new Size(222, 92);
            pnlMonth.TabIndex = 2;
            // 
            // lblMonthText
            // 
            lblMonthText.AutoSize = true;
            lblMonthText.ForeColor = Color.FromArgb(91, 104, 115);
            lblMonthText.Location = new Point(14, 12);
            lblMonthText.Name = "lblMonthText";
            lblMonthText.Text = "Invoiced this month (MKD)";
            // 
            // lblMonth
            // 
            lblMonth.AutoSize = true;
            lblMonth.Font = new Font("Segoe UI Semibold", 20F);
            lblMonth.Location = new Point(12, 38);
            lblMonth.Name = "lblMonth";
            lblMonth.Text = "0";
            // 
            // pnlUnpaid
            // 
            pnlUnpaid.Controls.Add(lblUnpaidText);
            pnlUnpaid.Controls.Add(lblUnpaid);
            pnlUnpaid.BackColor = Color.White;
            pnlUnpaid.Location = new Point(744, 70);
            pnlUnpaid.Name = "pnlUnpaid";
            pnlUnpaid.Size = new Size(222, 92);
            pnlUnpaid.TabIndex = 3;
            // 
            // lblUnpaidText
            // 
            lblUnpaidText.AutoSize = true;
            lblUnpaidText.ForeColor = Color.FromArgb(91, 104, 115);
            lblUnpaidText.Location = new Point(14, 12);
            lblUnpaidText.Name = "lblUnpaidText";
            lblUnpaidText.Text = "Not paid yet (MKD)";
            // 
            // lblUnpaid
            // 
            lblUnpaid.AutoSize = true;
            lblUnpaid.Font = new Font("Segoe UI Semibold", 20F);
            lblUnpaid.Location = new Point(12, 38);
            lblUnpaid.Name = "lblUnpaid";
            lblUnpaid.Text = "0";
            // 
            // lblChart
            // 
            lblChart.AutoSize = true;
            lblChart.Font = new Font("Segoe UI Semibold", 11F);
            lblChart.Location = new Point(22, 182);
            lblChart.Name = "lblChart";
            lblChart.Text = "Invoiced in the last 6 months, with VAT (MKD)";
            // 
            // chart
            // 
            chart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chart.BackColor = Color.White;
            chart.Location = new Point(24, 210);
            chart.Name = "chart";
            chart.Size = new Size(942, 200);
            chart.TabIndex = 4;
            // 
            // lblNext
            // 
            lblNext.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblNext.AutoSize = true;
            lblNext.Font = new Font("Segoe UI Semibold", 11F);
            lblNext.Location = new Point(22, 428);
            lblNext.Name = "lblNext";
            lblNext.Text = "Next jobs by due date";
            // 
            // gridNext
            // 
            gridNext.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridNext.AllowUserToAddRows = false;
            gridNext.AllowUserToDeleteRows = false;
            gridNext.BackgroundColor = Color.White;
            gridNext.MultiSelect = false;
            gridNext.ReadOnly = true;
            gridNext.RowHeadersVisible = false;
            gridNext.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridNext.Location = new Point(24, 456);
            gridNext.Name = "gridNext";
            gridNext.Size = new Size(560, 200);
            gridNext.TabIndex = 5;
            // 
            // lblService
            // 
            lblService.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblService.AutoSize = true;
            lblService.Font = new Font("Segoe UI Semibold", 11F);
            lblService.Location = new Point(604, 428);
            lblService.Name = "lblService";
            lblService.Text = "Service reminders";
            // 
            // gridService
            // 
            gridService.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            gridService.AllowUserToAddRows = false;
            gridService.AllowUserToDeleteRows = false;
            gridService.BackgroundColor = Color.White;
            gridService.MultiSelect = false;
            gridService.ReadOnly = true;
            gridService.RowHeadersVisible = false;
            gridService.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridService.Location = new Point(606, 456);
            gridService.Name = "gridService";
            gridService.Size = new Size(360, 200);
            gridService.TabIndex = 6;
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(pnlOpen);
            Controls.Add(pnlOverdue);
            Controls.Add(pnlMonth);
            Controls.Add(pnlUnpaid);
            Controls.Add(lblChart);
            Controls.Add(chart);
            Controls.Add(lblNext);
            Controls.Add(gridNext);
            Controls.Add(lblService);
            Controls.Add(gridService);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "DashboardPage";
            Size = new Size(990, 680);
            pnlOpen.ResumeLayout(false);
            pnlOpen.PerformLayout();
            pnlOverdue.ResumeLayout(false);
            pnlOverdue.PerformLayout();
            pnlMonth.ResumeLayout(false);
            pnlMonth.PerformLayout();
            pnlUnpaid.ResumeLayout(false);
            pnlUnpaid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridNext).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridService).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Panel pnlOpen;
        private Label lblOpenText;
        private Label lblOpen;
        private Panel pnlOverdue;
        private Label lblOverdueText;
        private Label lblOverdue;
        private Panel pnlMonth;
        private Label lblMonthText;
        private Label lblMonth;
        private Panel pnlUnpaid;
        private Label lblUnpaidText;
        private Label lblUnpaid;
        private Label lblChart;
        private BarChart chart;
        private Label lblNext;
        private DataGridView gridNext;
        private Label lblService;
        private DataGridView gridService;
    }
}
