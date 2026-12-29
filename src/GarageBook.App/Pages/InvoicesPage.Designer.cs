namespace GarageBook.App.Pages
{
    partial class InvoicesPage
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
            chkUnpaid = new CheckBox();
            btnPaid = new Button();
            btnHtml = new Button();
            btnCancelInvoice = new Button();
            grid = new DataGridView();
            lblLines = new Label();
            gridLines = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridLines).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F);
            lblTitle.Location = new Point(22, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Invoices";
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
            // chkUnpaid
            // 
            chkUnpaid.AutoSize = true;
            chkUnpaid.Location = new Point(262, 86);
            chkUnpaid.Name = "chkUnpaid";
            chkUnpaid.TabIndex = 1;
            chkUnpaid.Text = "Only unpaid";
            chkUnpaid.CheckedChanged += Filter_Changed;
            // 
            // btnPaid
            // 
            btnPaid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPaid.BackColor = Color.FromArgb(14, 124, 134);
            btnPaid.FlatAppearance.BorderSize = 0;
            btnPaid.FlatStyle = FlatStyle.Flat;
            btnPaid.ForeColor = Color.White;
            btnPaid.UseVisualStyleBackColor = false;
            btnPaid.Location = new Point(566, 82);
            btnPaid.Name = "btnPaid";
            btnPaid.Size = new Size(124, 32);
            btnPaid.TabIndex = 2;
            btnPaid.Text = "Mark as paid";
            btnPaid.Click += btnPaid_Click;
            // 
            // btnHtml
            // 
            btnHtml.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHtml.BackColor = Color.White;
            btnHtml.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnHtml.FlatStyle = FlatStyle.Flat;
            btnHtml.UseVisualStyleBackColor = false;
            btnHtml.Location = new Point(698, 82);
            btnHtml.Name = "btnHtml";
            btnHtml.Size = new Size(128, 32);
            btnHtml.TabIndex = 3;
            btnHtml.Text = "Save to print";
            btnHtml.Click += btnHtml_Click;
            // 
            // btnCancelInvoice
            // 
            btnCancelInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelInvoice.BackColor = Color.White;
            btnCancelInvoice.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnCancelInvoice.FlatStyle = FlatStyle.Flat;
            btnCancelInvoice.UseVisualStyleBackColor = false;
            btnCancelInvoice.Location = new Point(834, 82);
            btnCancelInvoice.Name = "btnCancelInvoice";
            btnCancelInvoice.Size = new Size(132, 32);
            btnCancelInvoice.TabIndex = 4;
            btnCancelInvoice.Text = "Cancel invoice";
            btnCancelInvoice.Click += btnCancelInvoice_Click;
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
            grid.Size = new Size(942, 300);
            grid.TabIndex = 5;
            grid.SelectionChanged += grid_SelectionChanged;
            // 
            // lblLines
            // 
            lblLines.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLines.AutoSize = true;
            lblLines.Font = new Font("Segoe UI Semibold", 11F);
            lblLines.Location = new Point(22, 446);
            lblLines.Name = "lblLines";
            lblLines.Text = "Invoice lines";
            // 
            // gridLines
            // 
            gridLines.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridLines.AllowUserToAddRows = false;
            gridLines.AllowUserToDeleteRows = false;
            gridLines.BackgroundColor = Color.White;
            gridLines.MultiSelect = false;
            gridLines.ReadOnly = true;
            gridLines.RowHeadersVisible = false;
            gridLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridLines.Location = new Point(24, 474);
            gridLines.Name = "gridLines";
            gridLines.Size = new Size(942, 182);
            gridLines.TabIndex = 6;
            // 
            // InvoicesPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(chkUnpaid);
            Controls.Add(btnPaid);
            Controls.Add(btnHtml);
            Controls.Add(btnCancelInvoice);
            Controls.Add(grid);
            Controls.Add(lblLines);
            Controls.Add(gridLines);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "InvoicesPage";
            Size = new Size(990, 680);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridLines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSearch;
        private TextBox txtSearch;
        private CheckBox chkUnpaid;
        private Button btnPaid;
        private Button btnHtml;
        private Button btnCancelInvoice;
        private DataGridView grid;
        private Label lblLines;
        private DataGridView gridLines;
    }
}
