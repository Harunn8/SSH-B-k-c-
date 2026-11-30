namespace SSH_Bükücü
{
    partial class ConnectionPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtIpAddress = new TextBox();
            txtPort = new TextBox();
            label2 = new Label();
            txtUserName = new TextBox();
            label3 = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            txtSshKeyPath = new TextBox();
            label5 = new Label();
            cbxSshKey = new CheckBox();
            openFileDialog1 = new OpenFileDialog();
            openFileDialog2 = new OpenFileDialog();
            btnBrowse = new Button();
            opnFile = new OpenFileDialog();
            rchStatus = new RichTextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 35);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "IP Address";
            // 
            // txtIpAddress
            // 
            txtIpAddress.Location = new Point(12, 53);
            txtIpAddress.Name = "txtIpAddress";
            txtIpAddress.Size = new Size(141, 23);
            txtIpAddress.TabIndex = 1;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(185, 53);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(54, 23);
            txtPort.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(196, 35);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 2;
            label2.Text = "Port";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(12, 123);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(141, 23);
            txtUserName.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(49, 105);
            label3.Name = "label3";
            label3.Size = new Size(65, 15);
            label3.TabIndex = 4;
            label3.Text = "User Name";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 176);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(141, 23);
            txtPassword.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 158);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 6;
            label4.Text = "Password";
            // 
            // txtSshKeyPath
            // 
            txtSshKeyPath.Location = new Point(12, 234);
            txtSshKeyPath.Name = "txtSshKeyPath";
            txtSshKeyPath.Size = new Size(141, 23);
            txtSshKeyPath.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(42, 216);
            label5.Name = "label5";
            label5.Size = new Size(77, 15);
            label5.TabIndex = 8;
            label5.Text = "SSH Key Path";
            // 
            // cbxSshKey
            // 
            cbxSshKey.AutoSize = true;
            cbxSshKey.Location = new Point(185, 178);
            cbxSshKey.Name = "cbxSshKey";
            cbxSshKey.Size = new Size(69, 19);
            cbxSshKey.TabIndex = 10;
            cbxSshKey.Text = "SSH Key";
            cbxSshKey.UseVisualStyleBackColor = true;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // openFileDialog2
            // 
            openFileDialog2.FileName = "openFileDialog2";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(174, 234);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(80, 27);
            btnBrowse.TabIndex = 12;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            // 
            // opnFile
            // 
            opnFile.FileName = "sshKeyFile";
            // 
            // rchStatus
            // 
            rchStatus.Location = new Point(-6, 321);
            rchStatus.Name = "rchStatus";
            rchStatus.Size = new Size(579, 133);
            rchStatus.TabIndex = 13;
            rchStatus.Text = "";
            rchStatus.TextChanged += rchStatus_TextChanged;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.ForestGreen;
            btnConnect.Location = new Point(429, 147);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(113, 37);
            btnConnect.TabIndex = 14;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.Red;
            btnDisconnect.Location = new Point(429, 205);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(113, 37);
            btnDisconnect.TabIndex = 15;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = false;
            // 
            // ConnectionPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(572, 452);
            Controls.Add(btnDisconnect);
            Controls.Add(btnConnect);
            Controls.Add(rchStatus);
            Controls.Add(btnBrowse);
            Controls.Add(cbxSshKey);
            Controls.Add(txtSshKeyPath);
            Controls.Add(label5);
            Controls.Add(txtPassword);
            Controls.Add(label4);
            Controls.Add(txtUserName);
            Controls.Add(label3);
            Controls.Add(txtPort);
            Controls.Add(label2);
            Controls.Add(txtIpAddress);
            Controls.Add(label1);
            Name = "ConnectionPage";
            Text = "v";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtIpAddress;
        private TextBox txtPort;
        private Label label2;
        private TextBox txtUserName;
        private Label label3;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtSshKeyPath;
        private Label label5;
        private CheckBox cbxSshKey;
        private OpenFileDialog openFileDialog1;
        private OpenFileDialog openFileDialog2;
        private Button btnBrowse;
        private OpenFileDialog opnFile;
        private RichTextBox rchStatus;
        private Button btnConnect;
        private Button btnDisconnect;
    }
}
