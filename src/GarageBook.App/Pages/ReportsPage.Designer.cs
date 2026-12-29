using GarageBook.App.Controls;

namespace GarageBook.App.Pages
{
    partial class ReportsPage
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
            lblKind = new Label();
            cmbKind = new ComboBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnCsv = new Button();
            lblReport = new Label();
            chart = new BarChart();
            grid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F);
            lblTitle.Location = new Point(22, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Reports";
            // 
            // lblKind
            // 
            lblKind.AutoSize = true;
            lblKind.ForeColor = Color.FromArgb(91, 104, 115);
            lblKind.Location = new Point(22, 62);
            lblKind.Name = "lblKind";
            lblKind.Text = "Report";
            // 
            // cmbKind
            // 
            cmbKind.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKind.Location = new Point(24, 84);
            cmbKind.Name = "cmbKind";
            cmbKind.Size = new Size(220, 25);
            cmbKind.TabIndex = 0;
            cmbKind.SelectedIndexChanged += Filter_Changed;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.ForeColor = Color.FromArgb(91, 104, 115);
            lblFrom.Location = new Point(256, 62);
            lblFrom.Name = "lblFrom";
            lblFrom.Text = "From";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(258, 84);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(120, 25);
            dtpFrom.TabIndex = 1;
            dtpFrom.ValueChanged += Filter_Changed;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.ForeColor = Color.FromArgb(91, 104, 115);
            lblTo.Location = new Point(388, 62);
            lblTo.Name = "lblTo";
            lblTo.Text = "To";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(390, 84);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(120, 25);
            dtpTo.TabIndex = 2;
            dtpTo.ValueChanged += Filter_Changed;
            // 
            // btnCsv
            // 
            btnCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCsv.BackColor = Color.FromArgb(14, 124, 134);
            btnCsv.FlatAppearance.BorderSize = 0;
            btnCsv.FlatStyle = FlatStyle.Flat;
            btnCsv.ForeColor = Color.White;
            btnCsv.UseVisualStyleBackColor = false;
            btnCsv.Location = new Point(826, 82);
            btnCsv.Name = "btnCsv";
            btnCsv.Size = new Size(140, 32);
            btnCsv.TabIndex = 3;
            btnCsv.Text = "Export to CSV";
            btnCsv.Click += btnCsv_Click;
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI Semibold", 11F);
            lblReport.Location = new Point(22, 126);
            lblReport.Name = "lblReport";
            lblReport.Text = "Report";
            // 
            // chart
            // 
            chart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chart.BackColor = Color.White;
            chart.Location = new Point(24, 154);
            chart.Name = "chart";
            chart.Size = new Size(942, 220);
            chart.TabIndex = 4;
            // 
            // grid
            // 
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.BackgroundColor = Color.White;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Location = new Point(24, 390);
            grid.Name = "grid";
            grid.Size = new Size(942, 266);
            grid.TabIndex = 5;
            // 
            // ReportsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(lblKind);
            Controls.Add(cmbKind);
            Controls.Add(lblFrom);
            Controls.Add(dtpFrom);
            Controls.Add(lblTo);
            Controls.Add(dtpTo);
            Controls.Add(btnCsv);
            Controls.Add(lblReport);
            Controls.Add(chart);
            Controls.Add(grid);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "ReportsPage";
            Size = new Size(990, 680);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblKind;
        private ComboBox cmbKind;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnCsv;
        private Label lblReport;
        private BarChart chart;
        private DataGridView grid;
    }
}
