namespace GarageBook.App.Pages
{
    partial class HelpPage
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
            tabs = new TabControl();
            tabHelp = new TabPage();
            txtHelp = new TextBox();
            tabAbout = new TabPage();
            txtAbout = new TextBox();
            tabs.SuspendLayout();
            tabHelp.SuspendLayout();
            tabAbout.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 18F);
            lblTitle.Location = new Point(22, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Help and about";
            // 
            // tabs
            // 
            tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabs.Controls.Add(tabHelp);
            tabs.Controls.Add(tabAbout);
            tabs.Location = new Point(24, 64);
            tabs.Name = "tabs";
            tabs.Size = new Size(942, 592);
            tabs.TabIndex = 0;
            // 
            // tabHelp
            // 
            tabHelp.Controls.Add(txtHelp);
            tabHelp.Padding = new Padding(12);
            tabHelp.UseVisualStyleBackColor = true;
            tabHelp.Location = new Point(4, 26);
            tabHelp.Name = "tabHelp";
            tabHelp.Size = new Size(934, 562);
            tabHelp.Text = "How to use";
            // 
            // txtHelp
            // 
            txtHelp.Dock = DockStyle.Fill;
            txtHelp.BackColor = Color.White;
            txtHelp.BorderStyle = BorderStyle.None;
            txtHelp.Multiline = true;
            txtHelp.ReadOnly = true;
            txtHelp.ScrollBars = ScrollBars.Vertical;
            txtHelp.Location = new Point(12, 12);
            txtHelp.Name = "txtHelp";
            txtHelp.Size = new Size(910, 538);
            txtHelp.TabIndex = 1;
            // 
            // tabAbout
            // 
            tabAbout.Controls.Add(txtAbout);
            tabAbout.Padding = new Padding(12);
            tabAbout.UseVisualStyleBackColor = true;
            tabAbout.Location = new Point(4, 26);
            tabAbout.Name = "tabAbout";
            tabAbout.Size = new Size(934, 562);
            tabAbout.Text = "About";
            // 
            // txtAbout
            // 
            txtAbout.Dock = DockStyle.Fill;
            txtAbout.BackColor = Color.White;
            txtAbout.BorderStyle = BorderStyle.None;
            txtAbout.Multiline = true;
            txtAbout.ReadOnly = true;
            txtAbout.Location = new Point(12, 12);
            txtAbout.Name = "txtAbout";
            txtAbout.Size = new Size(910, 538);
            txtAbout.TabIndex = 2;
            // 
            // HelpPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 245, 247);
            Controls.Add(lblTitle);
            Controls.Add(tabs);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(31, 42, 51);
            Name = "HelpPage";
            Size = new Size(990, 680);
            tabs.ResumeLayout(false);
            tabHelp.ResumeLayout(false);
            tabHelp.PerformLayout();
            tabAbout.ResumeLayout(false);
            tabAbout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TabControl tabs;
        private TabPage tabHelp;
        private TextBox txtHelp;
        private TabPage tabAbout;
        private TextBox txtAbout;
    }
}
