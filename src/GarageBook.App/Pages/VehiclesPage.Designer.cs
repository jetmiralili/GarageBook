namespace GarageBook.App.Pages
{
    partial class VehiclesPage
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
            chkServiceDue = new CheckBox();
            btnDelete = new Button();
            btnEdit = new Button();
            btnNew = new Button();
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
            lblTitle.Text = "Vehicles";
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
            txtSearch.Size = new Size(220, 25);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += Filter_Changed;
            // 
            // chkServiceDue
            // 
            chkServiceDue.AutoSize = true;
            chkServiceDue.Location = new Point(262, 86);
            chkServiceDue.Name = "chkServiceDue";
            chkServiceDue.TabIndex = 1;
            chkServiceDue.Text = "Only cars due for service";
            chkServiceDue.CheckedChanged += Filter_Changed;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.BackColor = Color.White;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Location = new Point(870, 82);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 32);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.BackColor = Color.White;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Location = new Point(766, 82);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(96, 32);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNew.BackColor = Color.FromArgb(14, 124, 134);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.ForeColor = Color.White;
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Location = new Point(662, 82);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(96, 32);
            btnNew.TabIndex = 4;
            btnNew.Text = "New";
            btnNew.Click += btnNew_Click;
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
            grid.TabIndex = 5;
            grid.CellDoubleClick += grid_CellDoubleClick;
            // 
            // VehiclesPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(chkServiceDue);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnNew);
            Controls.Add(grid);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "VehiclesPage";
            Size = new Size(990, 680);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private CheckBox chkServiceDue;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnNew;
        private DataGridView grid;
    }
}
