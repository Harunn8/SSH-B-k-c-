namespace SSH_Bükücü
{
    partial class ProcessPage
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
            label1 = new Label();
            cmbService = new ComboBox();
            btnStart = new Button();
            btnStop = new Button();
            btnRestart = new Button();
            btnStatus = new Button();
            label2 = new Label();
            txtServerStatus = new TextBox();
            txtCommandPlace = new TextBox();
            label3 = new Label();
            btnCommandSend = new Button();
            rchTerminalResult = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 52);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 0;
            label1.Text = "Services";
            // 
            // cmbService
            // 
            cmbService.FormattingEnabled = true;
            cmbService.Items.AddRange(new object[] { "Agent", "Builder", "CodeBuilder", "DataInUse", "Device", "Gateway", "Login", "Maintenance", "Monitor", "ParameterLog", "Report", "Rule", "Satops", "User" });
            cmbService.Location = new Point(66, 49);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(147, 23);
            cmbService.TabIndex = 1;
            cmbService.TabStop = false;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.ForestGreen;
            btnStart.Location = new Point(11, 91);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(113, 37);
            btnStart.TabIndex = 15;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Red;
            btnStop.Location = new Point(148, 91);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(113, 37);
            btnStop.TabIndex = 16;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnRestart
            // 
            btnRestart.BackColor = Color.CornflowerBlue;
            btnRestart.Location = new Point(285, 91);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(113, 37);
            btnRestart.TabIndex = 17;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnStatus
            // 
            btnStatus.BackColor = Color.DarkGray;
            btnStatus.Location = new Point(434, 91);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(113, 37);
            btnStatus.TabIndex = 18;
            btnStatus.Text = "Status";
            btnStatus.UseVisualStyleBackColor = false;
            btnStatus.Click += btnStatus_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 18);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 19;
            label2.Text = "Server Status";
            // 
            // txtServerStatus
            // 
            txtServerStatus.Location = new Point(92, 15);
            txtServerStatus.Name = "txtServerStatus";
            txtServerStatus.Size = new Size(121, 23);
            txtServerStatus.TabIndex = 20;
            txtServerStatus.TextChanged += txtServerStatus_TextChanged;
            // 
            // txtCommandPlace
            // 
            txtCommandPlace.Location = new Point(83, 149);
            txtCommandPlace.Name = "txtCommandPlace";
            txtCommandPlace.Size = new Size(333, 23);
            txtCommandPlace.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 152);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 21;
            label3.Text = "Command";
            // 
            // btnCommandSend
            // 
            btnCommandSend.BackColor = Color.ForestGreen;
            btnCommandSend.Location = new Point(434, 141);
            btnCommandSend.Name = "btnCommandSend";
            btnCommandSend.Size = new Size(113, 37);
            btnCommandSend.TabIndex = 23;
            btnCommandSend.Text = "Send";
            btnCommandSend.UseVisualStyleBackColor = false;
            btnCommandSend.Click += btnCommandSend_Click;
            // 
            // rchTerminalResult
            // 
            rchTerminalResult.Location = new Point(-1, 228);
            rchTerminalResult.Name = "rchTerminalResult";
            rchTerminalResult.Size = new Size(581, 158);
            rchTerminalResult.TabIndex = 24;
            rchTerminalResult.Text = "";
            // 
            // ProcessPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(576, 382);
            Controls.Add(rchTerminalResult);
            Controls.Add(btnCommandSend);
            Controls.Add(txtCommandPlace);
            Controls.Add(label3);
            Controls.Add(txtServerStatus);
            Controls.Add(label2);
            Controls.Add(btnStatus);
            Controls.Add(btnRestart);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(cmbService);
            Controls.Add(label1);
            Name = "ProcessPage";
            Text = "ProcessPage";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbService;
        private RichTextBox rchStatus;
        private Button btnStart;
        private Button btnStop;
        private Button btnRestart;
        private Button btnStatus;
        private Label label2;
        private TextBox txtServerStatus;
        private TextBox txtCommandPlace;
        private Label label3;
        private Button btnCommandSend;
        private RichTextBox rchTerminalResult;
    }
}