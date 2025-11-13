namespace Website_Mirroring
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.urlTextBox = new System.Windows.Forms.TextBox();
            this.mirrorButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.workingDirTextBox = new System.Windows.Forms.TextBox();
            this.browseButton = new System.Windows.Forms.Button();
            this.outputTextBox = new System.Windows.Forms.TextBox();
            this.cancelButton = new System.Windows.Forms.Button();
            this.clearOutputButton = new System.Windows.Forms.Button();
            this.saveLogButton = new System.Windows.Forms.Button();
            this.showNotificationsCheckBox = new System.Windows.Forms.CheckBox();
            this.noCheckCertificateCheckBox = new System.Windows.Forms.CheckBox();
            this.urlLabel = new System.Windows.Forms.Label();
            this.workingDirLabel = new System.Windows.Forms.Label();
            this.outputLabel = new System.Windows.Forms.Label();
            this.optionsGroupBox = new System.Windows.Forms.GroupBox();
            this.limitRateTextBox = new System.Windows.Forms.TextBox();
            this.limitRateLabel = new System.Windows.Forms.Label();
            this.userAgentTextBox = new System.Windows.Forms.TextBox();
            this.userAgentLabel = new System.Windows.Forms.Label();
            this.optionsGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // urlLabel
            // 
            this.urlLabel.AutoSize = true;
            this.urlLabel.Location = new System.Drawing.Point(20, 20);
            this.urlLabel.Name = "urlLabel";
            this.urlLabel.Size = new System.Drawing.Size(82, 16);
            this.urlLabel.TabIndex = 0;
            this.urlLabel.Text = "Website URL:";
            // 
            // urlTextBox
            // 
            this.urlTextBox.Location = new System.Drawing.Point(23, 40);
            this.urlTextBox.Name = "urlTextBox";
            this.urlTextBox.Size = new System.Drawing.Size(600, 22);
            this.urlTextBox.TabIndex = 1;
            this.urlTextBox.Text = "";
            // 
            // mirrorButton
            // 
            this.mirrorButton.Location = new System.Drawing.Point(629, 38);
            this.mirrorButton.Name = "mirrorButton";
            this.mirrorButton.Size = new System.Drawing.Size(90, 26);
            this.mirrorButton.TabIndex = 2;
            this.mirrorButton.Text = "Start Mirror";
            this.mirrorButton.UseVisualStyleBackColor = true;
            this.mirrorButton.Click += new System.EventHandler(this.mirrorButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Enabled = false;
            this.cancelButton.Location = new System.Drawing.Point(725, 38);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 26);
            this.cancelButton.TabIndex = 3;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // workingDirLabel
            // 
            this.workingDirLabel.AutoSize = true;
            this.workingDirLabel.Location = new System.Drawing.Point(20, 75);
            this.workingDirLabel.Name = "workingDirLabel";
            this.workingDirLabel.Size = new System.Drawing.Size(106, 16);
            this.workingDirLabel.TabIndex = 4;
            this.workingDirLabel.Text = "Output Directory:";
            // 
            // workingDirTextBox
            // 
            this.workingDirTextBox.Location = new System.Drawing.Point(23, 95);
            this.workingDirTextBox.Name = "workingDirTextBox";
            this.workingDirTextBox.Size = new System.Drawing.Size(600, 22);
            this.workingDirTextBox.TabIndex = 5;
            // 
            // browseButton
            // 
            this.browseButton.Location = new System.Drawing.Point(629, 93);
            this.browseButton.Name = "browseButton";
            this.browseButton.Size = new System.Drawing.Size(90, 26);
            this.browseButton.TabIndex = 6;
            this.browseButton.Text = "Browse...";
            this.browseButton.UseVisualStyleBackColor = true;
            this.browseButton.Click += new System.EventHandler(this.browseButton_Click);
            // 
            // optionsGroupBox
            // 
            this.optionsGroupBox.Controls.Add(this.noCheckCertificateCheckBox);
            this.optionsGroupBox.Controls.Add(this.showNotificationsCheckBox);
            this.optionsGroupBox.Controls.Add(this.limitRateLabel);
            this.optionsGroupBox.Controls.Add(this.limitRateTextBox);
            this.optionsGroupBox.Controls.Add(this.userAgentLabel);
            this.optionsGroupBox.Controls.Add(this.userAgentTextBox);
            this.optionsGroupBox.Location = new System.Drawing.Point(23, 130);
            this.optionsGroupBox.Name = "optionsGroupBox";
            this.optionsGroupBox.Size = new System.Drawing.Size(777, 95);
            this.optionsGroupBox.TabIndex = 7;
            this.optionsGroupBox.TabStop = false;
            this.optionsGroupBox.Text = "Options";
            // 
            // userAgentLabel
            // 
            this.userAgentLabel.AutoSize = true;
            this.userAgentLabel.Location = new System.Drawing.Point(15, 25);
            this.userAgentLabel.Name = "userAgentLabel";
            this.userAgentLabel.Size = new System.Drawing.Size(77, 16);
            this.userAgentLabel.TabIndex = 0;
            this.userAgentLabel.Text = "User Agent:";
            // 
            // userAgentTextBox
            // 
            this.userAgentTextBox.Location = new System.Drawing.Point(100, 22);
            this.userAgentTextBox.Name = "userAgentTextBox";
            this.userAgentTextBox.Size = new System.Drawing.Size(280, 22);
            this.userAgentTextBox.TabIndex = 1;
            this.userAgentTextBox.Text = "Optional"; // Original --> PlaceholderText
            // 
            // limitRateLabel
            // 
            this.limitRateLabel.AutoSize = true;
            this.limitRateLabel.Location = new System.Drawing.Point(400, 25);
            this.limitRateLabel.Name = "limitRateLabel";
            this.limitRateLabel.Size = new System.Drawing.Size(73, 16);
            this.limitRateLabel.TabIndex = 2;
            this.limitRateLabel.Text = "Limit Rate:";
            // 
            // limitRateTextBox
            // 
            this.limitRateTextBox.Location = new System.Drawing.Point(480, 22);
            this.limitRateTextBox.Name = "limitRateTextBox";
            this.limitRateTextBox.Size = new System.Drawing.Size(120, 22);
            this.limitRateTextBox.TabIndex = 3;
            this.limitRateTextBox.Text = "200k";  // Original --> PlaceholderText
            // 
            // noCheckCertificateCheckBox
            // 
            this.noCheckCertificateCheckBox.AutoSize = true;
            this.noCheckCertificateCheckBox.Location = new System.Drawing.Point(18, 58);
            this.noCheckCertificateCheckBox.Name = "noCheckCertificateCheckBox";
            this.noCheckCertificateCheckBox.Size = new System.Drawing.Size(193, 20);
            this.noCheckCertificateCheckBox.TabIndex = 4;
            this.noCheckCertificateCheckBox.Text = "Skip SSL Certificate Check";
            this.noCheckCertificateCheckBox.UseVisualStyleBackColor = true;
            // 
            // showNotificationsCheckBox
            // 
            this.showNotificationsCheckBox.AutoSize = true;
            this.showNotificationsCheckBox.Checked = true;
            this.showNotificationsCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showNotificationsCheckBox.Location = new System.Drawing.Point(250, 58);
            this.showNotificationsCheckBox.Name = "showNotificationsCheckBox";
            this.showNotificationsCheckBox.Size = new System.Drawing.Size(137, 20);
            this.showNotificationsCheckBox.TabIndex = 5;
            this.showNotificationsCheckBox.Text = "Show Notifications";
            this.showNotificationsCheckBox.UseVisualStyleBackColor = true;
            // 
            // outputLabel
            // 
            this.outputLabel.AutoSize = true;
            this.outputLabel.Location = new System.Drawing.Point(20, 235);
            this.outputLabel.Name = "outputLabel";
            this.outputLabel.Size = new System.Drawing.Size(51, 16);
            this.outputLabel.TabIndex = 8;
            this.outputLabel.Text = "Output:";
            // 
            // outputTextBox
            // 
            this.outputTextBox.BackColor = System.Drawing.Color.Black;
            this.outputTextBox.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.outputTextBox.ForeColor = System.Drawing.Color.LimeGreen;
            this.outputTextBox.Location = new System.Drawing.Point(23, 255);
            this.outputTextBox.Multiline = true;
            this.outputTextBox.Name = "outputTextBox";
            this.outputTextBox.ReadOnly = true;
            this.outputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.outputTextBox.Size = new System.Drawing.Size(777, 220);
            this.outputTextBox.TabIndex = 9;
            // 
            // clearOutputButton
            // 
            this.clearOutputButton.Location = new System.Drawing.Point(23, 485);
            this.clearOutputButton.Name = "clearOutputButton";
            this.clearOutputButton.Size = new System.Drawing.Size(100, 28);
            this.clearOutputButton.TabIndex = 10;
            this.clearOutputButton.Text = "Clear Output";
            this.clearOutputButton.UseVisualStyleBackColor = true;
            this.clearOutputButton.Click += new System.EventHandler(this.clearOutputButton_Click);
            // 
            // saveLogButton
            // 
            this.saveLogButton.Location = new System.Drawing.Point(130, 485);
            this.saveLogButton.Name = "saveLogButton";
            this.saveLogButton.Size = new System.Drawing.Size(100, 28);
            this.saveLogButton.TabIndex = 11;
            this.saveLogButton.Text = "Save Log...";
            this.saveLogButton.UseVisualStyleBackColor = true;
            this.saveLogButton.Click += new System.EventHandler(this.saveLogButton_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statusLabel.Location = new System.Drawing.Point(240, 485);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.statusLabel.Size = new System.Drawing.Size(560, 28);
            this.statusLabel.TabIndex = 12;
            this.statusLabel.Text = "Ready";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 530);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.saveLogButton);
            this.Controls.Add(this.clearOutputButton);
            this.Controls.Add(this.outputTextBox);
            this.Controls.Add(this.outputLabel);
            this.Controls.Add(this.optionsGroupBox);
            this.Controls.Add(this.browseButton);
            this.Controls.Add(this.workingDirTextBox);
            this.Controls.Add(this.workingDirLabel);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.mirrorButton);
            this.Controls.Add(this.urlTextBox);
            this.Controls.Add(this.urlLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Website Mirroring Tool - Enhanced";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.optionsGroupBox.ResumeLayout(false);
            this.optionsGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label urlLabel;
        private System.Windows.Forms.TextBox urlTextBox;
        private System.Windows.Forms.Button mirrorButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Label workingDirLabel;
        private System.Windows.Forms.TextBox workingDirTextBox;
        private System.Windows.Forms.Button browseButton;
        private System.Windows.Forms.GroupBox optionsGroupBox;
        private System.Windows.Forms.Label userAgentLabel;
        private System.Windows.Forms.TextBox userAgentTextBox;
        private System.Windows.Forms.Label limitRateLabel;
        private System.Windows.Forms.TextBox limitRateTextBox;
        private System.Windows.Forms.CheckBox noCheckCertificateCheckBox;
        private System.Windows.Forms.CheckBox showNotificationsCheckBox;
        private System.Windows.Forms.Label outputLabel;
        private System.Windows.Forms.TextBox outputTextBox;
        private System.Windows.Forms.Button clearOutputButton;
        private System.Windows.Forms.Button saveLogButton;
        private System.Windows.Forms.Label statusLabel;
    }
}