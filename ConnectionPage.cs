using Org.BouncyCastle.Asn1.Crmf;
using Renci.SshNet;
using SSH_Bükücü.Models;
using SSH_Bükücü.Services;
using SSH_Bükücü.Services.Base;
using System.Net.Http.Headers;

namespace SSH_Bükücü
{
    public partial class ConnectionPage : Form
    {
        private readonly ConnectionService _connectionService;

        public ConnectionPage(ConnectionService connectionService)
        {
            InitializeComponent();
            _connectionService = connectionService;
        }

        public bool WriteToRichTextBox(string message)
        {
            if (rchStatus.InvokeRequired)
            {
                rchStatus.BeginInvoke(new Action(() => WriteToRichTextBox(message)));
                return true;
            }

            rchStatus.AppendText(message + Environment.NewLine);
            rchStatus.SelectionStart = rchStatus.TextLength;
            rchStatus.ScrollToCaret();

            return true;
        }

        public string SendSSHKeyPath()
        {
            if (cbxSshKey.Checked) return txtSshKeyPath.Text;
            return null;
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            var connectionModel = new ConnectModel
            {
                IpAddress = txtIpAddress.Text,
                Port = Convert.ToInt32(txtPort.Text),
                UserName = txtUserName.Text,
                Password = txtPassword.Text,
                UseSSHKey = cbxSshKey.Checked,
                SSHKeyPath = txtSshKeyPath.Text,
            };

            var connectionStatus = await _connectionService.ConnectAsync(connectionModel);

            if (connectionStatus)
            {
                WriteToRichTextBox($"{DateTime.Now} || {connectionModel.UserName} connected to {connectionModel.IpAddress}");

                ProcessPage processPage = new ProcessPage(_connectionService);

                processPage.Show();
            }

            else WriteToRichTextBox($"{DateTime.Now} || {connectionModel.UserName} could not connect to {connectionModel.IpAddress}");

            // Retry (max limit koyulabilir)
            while(connectionStatus)
            {
                connectionStatus = await _connectionService.ConnectAsync(connectionModel);
            }
        }

        private void rchStatus_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
