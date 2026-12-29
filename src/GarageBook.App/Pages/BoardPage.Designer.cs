namespace GarageBook.App.Pages
{
    partial class BoardPage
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
            lblHint = new Label();
            btnBack = new Button();
            btnForward = new Button();
            tblBoard = new TableLayoutPanel();
            lblWaiting = new Label();
            lstWaiting = new ListBox();
            lblInProgress = new Label();
            lstInProgress = new ListBox();
            lblReady = new Label();
            lstReady = new ListBox();
            lblDelivered = new Label();
            lstDelivered = new ListBox();
            tblBoard.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F);
            lblTitle.Location = new Point(22, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Workshop board";
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.ForeColor = Color.FromArgb(91, 104, 115);
            lblHint.Location = new Point(24, 62);
            lblHint.Name = "lblHint";
            lblHint.Text = "Drag a car to the next column, or select it and use the buttons. Double-click opens the job.";
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBack.BackColor = Color.White;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Location = new Point(742, 56);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(108, 32);
            btnBack.TabIndex = 0;
            btnBack.Text = "Move back";
            btnBack.Click += btnBack_Click;
            // 
            // btnForward
            // 
            btnForward.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnForward.BackColor = Color.FromArgb(14, 124, 134);
            btnForward.FlatAppearance.BorderSize = 0;
            btnForward.FlatStyle = FlatStyle.Flat;
            btnForward.ForeColor = Color.White;
            btnForward.UseVisualStyleBackColor = false;
            btnForward.Location = new Point(858, 56);
            btnForward.Name = "btnForward";
            btnForward.Size = new Size(108, 32);
            btnForward.TabIndex = 1;
            btnForward.Text = "Move forward";
            btnForward.Click += btnForward_Click;
            // 
            // tblBoard
            // 
            tblBoard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tblBoard.Controls.Add(lblWaiting, 0, 0);
            tblBoard.Controls.Add(lstWaiting, 0, 1);
            tblBoard.Controls.Add(lblInProgress, 1, 0);
            tblBoard.Controls.Add(lstInProgress, 1, 1);
            tblBoard.Controls.Add(lblReady, 2, 0);
            tblBoard.Controls.Add(lstReady, 2, 1);
            tblBoard.Controls.Add(lblDelivered, 3, 0);
            tblBoard.Controls.Add(lstDelivered, 3, 1);
            tblBoard.ColumnCount = 4;
            tblBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblBoard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblBoard.RowCount = 2;
            tblBoard.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblBoard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBoard.Location = new Point(24, 120);
            tblBoard.Name = "tblBoard";
            tblBoard.Size = new Size(954, 540);
            tblBoard.TabIndex = 2;
            // 
            // lblWaiting
            // 
            lblWaiting.Dock = DockStyle.Fill;
            lblWaiting.Font = new Font("Segoe UI Semibold", 10.5F);
            lblWaiting.TextAlign = ContentAlignment.MiddleLeft;
            lblWaiting.Name = "lblWaiting";
            lblWaiting.Text = "Waiting";
            // 
            // lstWaiting
            // 
            lstWaiting.AllowDrop = true;
            lstWaiting.BackColor = Color.FromArgb(228, 233, 237);
            lstWaiting.BorderStyle = BorderStyle.None;
            lstWaiting.Dock = DockStyle.Fill;
            lstWaiting.DrawMode = DrawMode.OwnerDrawFixed;
            lstWaiting.IntegralHeight = false;
            lstWaiting.ItemHeight = 84;
            lstWaiting.Margin = new Padding(0, 0, 12, 0);
            lstWaiting.Name = "lstWaiting";
            lstWaiting.TabIndex = 3;
            lstWaiting.SelectedIndexChanged += List_SelectedIndexChanged;
            lstWaiting.DrawItem += List_DrawItem;
            lstWaiting.DoubleClick += List_DoubleClick;
            lstWaiting.MouseDown += List_MouseDown;
            lstWaiting.MouseMove += List_MouseMove;
            lstWaiting.DragEnter += List_DragEnter;
            lstWaiting.DragDrop += List_DragDrop;
            // 
            // lblInProgress
            // 
            lblInProgress.Dock = DockStyle.Fill;
            lblInProgress.Font = new Font("Segoe UI Semibold", 10.5F);
            lblInProgress.TextAlign = ContentAlignment.MiddleLeft;
            lblInProgress.Name = "lblInProgress";
            lblInProgress.Text = "In progress";
            // 
            // lstInProgress
            // 
            lstInProgress.AllowDrop = true;
            lstInProgress.BackColor = Color.FromArgb(228, 233, 237);
            lstInProgress.BorderStyle = BorderStyle.None;
            lstInProgress.Dock = DockStyle.Fill;
            lstInProgress.DrawMode = DrawMode.OwnerDrawFixed;
            lstInProgress.IntegralHeight = false;
            lstInProgress.ItemHeight = 84;
            lstInProgress.Margin = new Padding(0, 0, 12, 0);
            lstInProgress.Name = "lstInProgress";
            lstInProgress.TabIndex = 4;
            lstInProgress.SelectedIndexChanged += List_SelectedIndexChanged;
            lstInProgress.DrawItem += List_DrawItem;
            lstInProgress.DoubleClick += List_DoubleClick;
            lstInProgress.MouseDown += List_MouseDown;
            lstInProgress.MouseMove += List_MouseMove;
            lstInProgress.DragEnter += List_DragEnter;
            lstInProgress.DragDrop += List_DragDrop;
            // 
            // lblReady
            // 
            lblReady.Dock = DockStyle.Fill;
            lblReady.Font = new Font("Segoe UI Semibold", 10.5F);
            lblReady.TextAlign = ContentAlignment.MiddleLeft;
            lblReady.Name = "lblReady";
            lblReady.Text = "Ready";
            // 
            // lstReady
            // 
            lstReady.AllowDrop = true;
            lstReady.BackColor = Color.FromArgb(228, 233, 237);
            lstReady.BorderStyle = BorderStyle.None;
            lstReady.Dock = DockStyle.Fill;
            lstReady.DrawMode = DrawMode.OwnerDrawFixed;
            lstReady.IntegralHeight = false;
            lstReady.ItemHeight = 84;
            lstReady.Margin = new Padding(0, 0, 12, 0);
            lstReady.Name = "lstReady";
            lstReady.TabIndex = 5;
            lstReady.SelectedIndexChanged += List_SelectedIndexChanged;
            lstReady.DrawItem += List_DrawItem;
            lstReady.DoubleClick += List_DoubleClick;
            lstReady.MouseDown += List_MouseDown;
            lstReady.MouseMove += List_MouseMove;
            lstReady.DragEnter += List_DragEnter;
            lstReady.DragDrop += List_DragDrop;
            // 
            // lblDelivered
            // 
            lblDelivered.Dock = DockStyle.Fill;
            lblDelivered.Font = new Font("Segoe UI Semibold", 10.5F);
            lblDelivered.TextAlign = ContentAlignment.MiddleLeft;
            lblDelivered.Name = "lblDelivered";
            lblDelivered.Text = "Delivered, last 30 days";
            // 
            // lstDelivered
            // 
            lstDelivered.AllowDrop = true;
            lstDelivered.BackColor = Color.FromArgb(228, 233, 237);
            lstDelivered.BorderStyle = BorderStyle.None;
            lstDelivered.Dock = DockStyle.Fill;
            lstDelivered.DrawMode = DrawMode.OwnerDrawFixed;
            lstDelivered.IntegralHeight = false;
            lstDelivered.ItemHeight = 84;
            lstDelivered.Margin = new Padding(0, 0, 12, 0);
            lstDelivered.Name = "lstDelivered";
            lstDelivered.TabIndex = 6;
            lstDelivered.SelectedIndexChanged += List_SelectedIndexChanged;
            lstDelivered.DrawItem += List_DrawItem;
            lstDelivered.DoubleClick += List_DoubleClick;
            lstDelivered.MouseDown += List_MouseDown;
            lstDelivered.MouseMove += List_MouseMove;
            lstDelivered.DragEnter += List_DragEnter;
            lstDelivered.DragDrop += List_DragDrop;
            // 
            // BoardPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(lblHint);
            Controls.Add(btnBack);
            Controls.Add(btnForward);
            Controls.Add(tblBoard);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "BoardPage";
            Size = new Size(990, 680);
            tblBoard.ResumeLayout(false);
            tblBoard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblHint;
        private Button btnBack;
        private Button btnForward;
        private TableLayoutPanel tblBoard;
        private Label lblWaiting;
        private ListBox lstWaiting;
        private Label lblInProgress;
        private ListBox lstInProgress;
        private Label lblReady;
        private ListBox lstReady;
        private Label lblDelivered;
        private ListBox lstDelivered;
    }
}
