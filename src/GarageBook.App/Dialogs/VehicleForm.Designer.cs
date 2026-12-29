namespace GarageBook.App.Dialogs
{
    partial class VehicleForm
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
            lblOwner = new Label();
            cmbOwner = new ComboBox();
            lblPlate = new Label();
            txtPlate = new TextBox();
            lblYear = new Label();
            numYear = new NumericUpDown();
            lblMake = new Label();
            txtMake = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblMileage = new Label();
            numMileage = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMileage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // lblOwner
            // 
            lblOwner.AutoSize = true;
            lblOwner.ForeColor = Color.FromArgb(91, 104, 115);
            lblOwner.Location = new Point(18, 16);
            lblOwner.Name = "lblOwner";
            lblOwner.Text = "Owner";
            // 
            // cmbOwner
            // 
            cmbOwner.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOwner.Location = new Point(20, 38);
            cmbOwner.Name = "cmbOwner";
            cmbOwner.Size = new Size(350, 25);
            cmbOwner.TabIndex = 0;
            // 
            // lblPlate
            // 
            lblPlate.AutoSize = true;
            lblPlate.ForeColor = Color.FromArgb(91, 104, 115);
            lblPlate.Location = new Point(18, 74);
            lblPlate.Name = "lblPlate";
            lblPlate.Text = "Plate";
            // 
            // txtPlate
            // 
            txtPlate.MaxLength = 15;
            txtPlate.Location = new Point(20, 96);
            txtPlate.Name = "txtPlate";
            txtPlate.Size = new Size(160, 25);
            txtPlate.TabIndex = 1;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.ForeColor = Color.FromArgb(91, 104, 115);
            lblYear.Location = new Point(208, 74);
            lblYear.Name = "lblYear";
            lblYear.Text = "Year";
            // 
            // numYear
            // 
            numYear.DecimalPlaces = 0;
            numYear.Maximum = new decimal(2100);
            numYear.Minimum = new decimal(1900);
            numYear.Value = new decimal(2015);
            numYear.Location = new Point(210, 96);
            numYear.Name = "numYear";
            numYear.Size = new Size(160, 25);
            numYear.TabIndex = 2;
            // 
            // lblMake
            // 
            lblMake.AutoSize = true;
            lblMake.ForeColor = Color.FromArgb(91, 104, 115);
            lblMake.Location = new Point(18, 132);
            lblMake.Name = "lblMake";
            lblMake.Text = "Make";
            // 
            // txtMake
            // 
            txtMake.MaxLength = 40;
            txtMake.Location = new Point(20, 154);
            txtMake.Name = "txtMake";
            txtMake.Size = new Size(160, 25);
            txtMake.TabIndex = 3;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.ForeColor = Color.FromArgb(91, 104, 115);
            lblModel.Location = new Point(208, 132);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model";
            // 
            // txtModel
            // 
            txtModel.MaxLength = 40;
            txtModel.Location = new Point(210, 154);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(160, 25);
            txtModel.TabIndex = 4;
            // 
            // lblMileage
            // 
            lblMileage.AutoSize = true;
            lblMileage.ForeColor = Color.FromArgb(91, 104, 115);
            lblMileage.Location = new Point(18, 190);
            lblMileage.Name = "lblMileage";
            lblMileage.Text = "Mileage (km)";
            // 
            // numMileage
            // 
            numMileage.DecimalPlaces = 0;
            numMileage.Maximum = new decimal(3000000);
            numMileage.Minimum = new decimal(0);
            numMileage.ThousandsSeparator = true;
            numMileage.Value = new decimal(0);
            numMileage.Location = new Point(20, 212);
            numMileage.Name = "numMileage";
            numMileage.Size = new Size(160, 25);
            numMileage.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(14, 124, 134);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Location = new Point(178, 262);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 32);
            btnSave.TabIndex = 6;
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
            btnCancel.Location = new Point(284, 262);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 32);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // VehicleForm
            // 
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            ClientSize = new Size(400, 312);
            Controls.Add(lblOwner);
            Controls.Add(cmbOwner);
            Controls.Add(lblPlate);
            Controls.Add(txtPlate);
            Controls.Add(lblYear);
            Controls.Add(numYear);
            Controls.Add(lblMake);
            Controls.Add(txtMake);
            Controls.Add(lblModel);
            Controls.Add(txtModel);
            Controls.Add(lblMileage);
            Controls.Add(numMileage);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "VehicleForm";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Vehicle";
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMileage).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOwner;
        private ComboBox cmbOwner;
        private Label lblPlate;
        private TextBox txtPlate;
        private Label lblYear;
        private NumericUpDown numYear;
        private Label lblMake;
        private TextBox txtMake;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblMileage;
        private NumericUpDown numMileage;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider;
    }
}
