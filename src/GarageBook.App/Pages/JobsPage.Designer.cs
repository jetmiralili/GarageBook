namespace GarageBook.App.Pages
{
    partial class JobsPage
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
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblStatusFilter = new Label();
            cmbStatus = new ComboBox();
            chkOverdue = new CheckBox();
            btnInvoice = new Button();
            btnNext = new Button();
            btnNew = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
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
            lblTitle.Text = "Repair jobs";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.FromArgb(91, 104, 115);
            lblSearch.Location = new Point(22, 62);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.MaxLength = 100;
            txtSearch.Location = new Point(24, 84);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(190, 25);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += Filter_Changed;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.ForeColor = Color.FromArgb(91, 104, 115);
            lblStatusFilter.Location = new Point(226, 62);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(228, 84);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(120, 25);
            cmbStatus.TabIndex = 1;
            cmbStatus.SelectedIndexChanged += Filter_Changed;
            // 
            // chkOverdue
            // 
            chkOverdue.AutoSize = true;
            chkOverdue.Location = new Point(362, 86);
            chkOverdue.Name = "chkOverdue";
            chkOverdue.TabIndex = 2;
            chkOverdue.Text = "Only overdue";
            chkOverdue.CheckedChanged += Filter_Changed;
            // 
            // btnInvoice
            // 
            btnInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnInvoice.BackColor = Color.White;
            btnInvoice.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnInvoice.FlatStyle = FlatStyle.Flat;
            btnInvoice.UseVisualStyleBackColor = false;
            btnInvoice.Location = new Point(474, 82);
            btnInvoice.Name = "btnInvoice";
            btnInvoice.Size = new Size(112, 32);
            btnInvoice.TabIndex = 3;
            btnInvoice.Text = "Issue invoice";
            btnInvoice.Click += btnInvoice_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNext.BackColor = Color.White;
            btnNext.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Location = new Point(592, 82);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(90, 32);
            btnNext.TabIndex = 4;
            btnNext.Text = "Next step";
            btnNext.Click += btnNext_Click;
            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNew.BackColor = Color.FromArgb(14, 124, 134);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.ForeColor = Color.White;
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Location = new Point(688, 82);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(88, 32);
            btnNew.TabIndex = 5;
            btnNew.Text = "New";
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.BackColor = Color.White;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Location = new Point(782, 82);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(88, 32);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.White;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Location = new Point(876, 82);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 32);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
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
            grid.Location = new Point(24, 130);
            grid.Name = "grid";
            grid.Size = new Size(942, 526);
            grid.TabIndex = 8;
            grid.CellDoubleClick += grid_CellDoubleClick;
            grid.CellFormatting += grid_CellFormatting;
            // 
            // JobsPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblStatusFilter);
            Controls.Add(cmbStatus);
            Controls.Add(chkOverdue);
            Controls.Add(btnInvoice);
            Controls.Add(btnNext);
            Controls.Add(btnNew);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(grid);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "JobsPage";
            Size = new Size(990, 680);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblStatusFilter;
        private ComboBox cmbStatus;
        private CheckBox chkOverdue;
        private Button btnInvoice;
        private Button btnNext;
        private Button btnNew;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView grid;
    }
}
