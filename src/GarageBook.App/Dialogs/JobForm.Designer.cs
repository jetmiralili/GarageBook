namespace GarageBook.App.Dialogs
{
    partial class JobForm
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
            components = new System.ComponentModel.Container();
            lblVehicle = new Label();
            cmbVehicle = new ComboBox();
            lblDue = new Label();
            dtpDue = new DateTimePicker();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblHours = new Label();
            numHours = new NumericUpDown();
            lblRate = new Label();
            numRate = new NumericUpDown();
            lblPart = new Label();
            txtPart = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            btnAddPart = new Button();
            gridParts = new DataGridView();
            btnRemovePart = new Button();
            lblTotal = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)numHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridParts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // lblVehicle
            // 
            lblVehicle.AutoSize = true;
            lblVehicle.ForeColor = Color.FromArgb(91, 104, 115);
            lblVehicle.Location = new Point(18, 16);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Text = "Vehicle";
            // 
            // cmbVehicle
            // 
            cmbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehicle.Location = new Point(20, 38);
            cmbVehicle.Name = "cmbVehicle";
            cmbVehicle.Size = new Size(330, 25);
            cmbVehicle.TabIndex = 0;
            // 
            // lblDue
            // 
            lblDue.AutoSize = true;
            lblDue.ForeColor = Color.FromArgb(91, 104, 115);
            lblDue.Location = new Point(378, 16);
            lblDue.Name = "lblDue";
            lblDue.Text = "Due date";
            // 
            // dtpDue
            // 
            dtpDue.Format = DateTimePickerFormat.Short;
            dtpDue.Location = new Point(380, 38);
            dtpDue.Name = "dtpDue";
            dtpDue.Size = new Size(170, 25);
            dtpDue.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.FromArgb(91, 104, 115);
            lblDescription.Location = new Point(18, 74);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Work to do";
            // 
            // txtDescription
            // 
            txtDescription.MaxLength = 300;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Location = new Point(20, 96);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(530, 56);
            txtDescription.TabIndex = 2;
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.ForeColor = Color.FromArgb(91, 104, 115);
            lblHours.Location = new Point(18, 164);
            lblHours.Name = "lblHours";
            lblHours.Text = "Labor hours";
            // 
            // numHours
            // 
            numHours.DecimalPlaces = 2;
            numHours.Maximum = new decimal(500);
            numHours.Minimum = new decimal(0);
            numHours.ThousandsSeparator = true;
            numHours.Value = new decimal(0);
            numHours.Location = new Point(20, 186);
            numHours.Name = "numHours";
            numHours.Size = new Size(120, 25);
            numHours.TabIndex = 3;
            numHours.ValueChanged += Amount_Changed;
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.ForeColor = Color.FromArgb(91, 104, 115);
            lblRate.Location = new Point(158, 164);
            lblRate.Name = "lblRate";
            lblRate.Text = "Hourly rate (MKD)";
            // 
            // numRate
            // 
            numRate.DecimalPlaces = 2;
            numRate.Maximum = new decimal(100000);
            numRate.Minimum = new decimal(0);
            numRate.ThousandsSeparator = true;
            numRate.Value = new decimal(0);
            numRate.Location = new Point(160, 186);
            numRate.Name = "numRate";
            numRate.Size = new Size(140, 25);
            numRate.TabIndex = 4;
            numRate.ValueChanged += Amount_Changed;
            // 
            // lblPart
            // 
            lblPart.AutoSize = true;
            lblPart.ForeColor = Color.FromArgb(91, 104, 115);
            lblPart.Location = new Point(18, 224);
            lblPart.Name = "lblPart";
            lblPart.Text = "Part name";
            // 
            // txtPart
            // 
            txtPart.MaxLength = 100;
            txtPart.Location = new Point(20, 246);
            txtPart.Name = "txtPart";
            txtPart.Size = new Size(220, 25);
            txtPart.TabIndex = 5;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.ForeColor = Color.FromArgb(91, 104, 115);
            lblQuantity.Location = new Point(250, 224);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Quantity";
            // 
            // numQuantity
            // 
            numQuantity.DecimalPlaces = 0;
            numQuantity.Maximum = new decimal(1000);
            numQuantity.Minimum = new decimal(1);
            numQuantity.ThousandsSeparator = true;
            numQuantity.Value = new decimal(1);
            numQuantity.Location = new Point(252, 246);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(70, 25);
            numQuantity.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.ForeColor = Color.FromArgb(91, 104, 115);
            lblPrice.Location = new Point(332, 224);
            lblPrice.Name = "lblPrice";
            lblPrice.Text = "Unit price";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Maximum = new decimal(10000000);
            numPrice.Minimum = new decimal(0);
            numPrice.ThousandsSeparator = true;
            numPrice.Value = new decimal(0);
            numPrice.Location = new Point(334, 246);
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(110, 25);
            numPrice.TabIndex = 7;
            // 
            // btnAddPart
            // 
            btnAddPart.BackColor = Color.White;
            btnAddPart.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnAddPart.FlatStyle = FlatStyle.Flat;
            btnAddPart.UseVisualStyleBackColor = false;
            btnAddPart.Location = new Point(454, 243);
            btnAddPart.Name = "btnAddPart";
            btnAddPart.Size = new Size(96, 32);
            btnAddPart.TabIndex = 8;
            btnAddPart.Text = "Add part";
            btnAddPart.Click += btnAddPart_Click;
            // 
            // gridParts
            // 
            gridParts.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            gridParts.AllowUserToAddRows = false;
            gridParts.AllowUserToDeleteRows = false;
            gridParts.BackgroundColor = Color.White;
            gridParts.MultiSelect = false;
            gridParts.ReadOnly = true;
            gridParts.RowHeadersVisible = false;
            gridParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridParts.Location = new Point(20, 284);
            gridParts.Name = "gridParts";
            gridParts.Size = new Size(530, 150);
            gridParts.TabIndex = 9;
            // 
            // btnRemovePart
            // 
            btnRemovePart.BackColor = Color.White;
            btnRemovePart.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnRemovePart.FlatStyle = FlatStyle.Flat;
            btnRemovePart.UseVisualStyleBackColor = false;
            btnRemovePart.Location = new Point(20, 444);
            btnRemovePart.Name = "btnRemovePart";
            btnRemovePart.Size = new Size(120, 32);
            btnRemovePart.TabIndex = 10;
            btnRemovePart.Text = "Remove part";
            btnRemovePart.Click += btnRemovePart_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI Semibold", 11F);
            lblTotal.Location = new Point(250, 446);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Total without VAT: 0.00 MKD";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(14, 124, 134);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Location = new Point(350, 496);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 32);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(190, 199, 207);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Location = new Point(456, 496);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 32);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // JobForm
            // 
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            ClientSize = new Size(572, 546);
            Controls.Add(lblVehicle);
            Controls.Add(cmbVehicle);
            Controls.Add(lblDue);
            Controls.Add(dtpDue);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblHours);
            Controls.Add(numHours);
            Controls.Add(lblRate);
            Controls.Add(numRate);
            Controls.Add(lblPart);
            Controls.Add(txtPart);
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);
            Controls.Add(lblPrice);
            Controls.Add(numPrice);
            Controls.Add(btnAddPart);
            Controls.Add(gridParts);
            Controls.Add(btnRemovePart);
            Controls.Add(lblTotal);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "JobForm";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Repair job";
            ((System.ComponentModel.ISupportInitialize)numHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridParts).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVehicle;
        private ComboBox cmbVehicle;
        private Label lblDue;
        private DateTimePicker dtpDue;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblHours;
        private NumericUpDown numHours;
        private Label lblRate;
        private NumericUpDown numRate;
        private Label lblPart;
        private TextBox txtPart;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Button btnAddPart;
        private DataGridView gridParts;
        private Button btnRemovePart;
        private Label lblTotal;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}
