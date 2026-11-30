using Renci.SshNet;
using SSH_Bükücü.Services;

namespace SSH_Bükücü
{
    public partial class ProcessPage : Form
    {
        private SshClient _sshClient;
        private readonly ConnectionService _connectionService;

        private Dictionary<string, string> serviceDict = new Dictionary<string, string>()
        {
            {"Agent","kestrel-agentapi.service"},
            {"Builder","kestrel-builderapi.service"},
            {"CodeBuilder","kestrel-codebuilderapi.service"},
            {"DataInUse","kestrel-datainuseapi.service"},
            {"Device","kestrel-devicepi.service"},
            {"Gateway","kestrel-gateway.service"},
            {"Login", "kestrel-loginapi.service"},
            {"Maintenance","kestrel-maintenanceapi.service"},
            {"Monitor", "kestrel-monitorapi.service"},
            {"Notification","kestrel-notificationapi.service"}
        };

        public ProcessPage(ConnectionService connectionService)
        {
            InitializeComponent();
            _connectionService = connectionService;
        }

        private async Task<string> SendCommandAsync(string command)
        {
            var serviceCommand = _sshClient.CreateCommand($"sudo systemctl {command}");

            await serviceCommand.ExecuteAsync();

            var serviceResponse = serviceCommand.Result.Trim().ToLower();

            return serviceResponse;
        }

        private void txtServerStatus_TextChanged(object sender, EventArgs e)
        {
            txtServerStatus.Text = ConnectionService.Instance.IsConnected == true ? "Connected" : "Disconnected";
        }

        private bool CheckServerStatus()
        {
            if (!_connectionService.IsConnected)
            {
                WriteToRichTextBox($"{DateTime.Now} || {_connectionService.serverConfiguration.UserName} could not connect to {_connectionService.serverConfiguration.IpAddress}");

                return false;
            }

            return true;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var serverStatus = CheckServerStatus();

            if (!serverStatus) return;

            var selectedService = cmbService.SelectedItem?.ToString();

            selectedService = serviceDict[selectedService];

            if (string.IsNullOrEmpty(selectedService)) return;

            var command = $"start {selectedService}";

            WriteToRichTextBox($"{DateTime.Now} || {_connectionService.serverConfiguration.UserName} send start command {_connectionService.serverConfiguration.IpAddress}");

            var response = SendCommandAsync(command);

            WriteToRichTextBox($"{DateTime.Now} || {response} ");
        }

        public bool WriteToRichTextBox(string message)
        {
            if (rchTerminalResult.InvokeRequired)
            {
                rchTerminalResult.BeginInvoke(new Action(() => WriteToRichTextBox(message)));
                return true;
            }

            rchTerminalResult.AppendText(message + Environment.NewLine);
            rchTerminalResult.SelectionStart = rchTerminalResult.TextLength;
            rchTerminalResult.ScrollToCaret();

            return true;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            var serverStatus = CheckServerStatus();

            if (!serverStatus) return;

            var selectedService = cmbService.SelectedItem?.ToString();

            selectedService = serviceDict[selectedService];

            if (string.IsNullOrEmpty(selectedService)) return;

            var command = $"stop {selectedService}";

            WriteToRichTextBox($"{DateTime.Now} || {_connectionService.serverConfiguration.UserName} send stop command {_connectionService.serverConfiguration.IpAddress}");

            var response = SendCommandAsync(command);

            WriteToRichTextBox($"{DateTime.Now} || {response} ");
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            var serviceStatus = CheckServerStatus();

            if (!serviceStatus) return;

            var selectedService = cmbService.SelectedItem?.ToString();

            selectedService = serviceDict[selectedService];

            if (string.IsNullOrEmpty(selectedService)) return;

            var command = $"restart {selectedService}";

            WriteToRichTextBox($"{DateTime.Now} || {_connectionService.serverConfiguration.UserName} send restart command {_connectionService.serverConfiguration.IpAddress}");

            var response = SendCommandAsync(command);

            WriteToRichTextBox($"{DateTime.Now} || {response} ");
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            var serverStatus = CheckServerStatus();

            if (!serverStatus) return;

            var selectedService = cmbService.SelectedItem?.ToString();

            selectedService = serviceDict[selectedService];

            if (string.IsNullOrEmpty(selectedService)) return;

            var command = $"status {selectedService}";

            WriteToRichTextBox($"{DateTime.Now} || {_connectionService.serverConfiguration.UserName} send status command {_connectionService.serverConfiguration.IpAddress}");

            var response = SendCommandAsync(command);

            WriteToRichTextBox($"{DateTime.Now} || {response} ");
        }

        private void btnCommandSend_Click(object sender, EventArgs e)
        {
            var serverStatus = CheckServerStatus();

            if (!serverStatus) return;

            var selectedService = cmbService.SelectedItem?.ToString();

            selectedService = serviceDict[selectedService];

            if (string.IsNullOrEmpty(selectedService)) return;

            var command = $"{txtCommandPlace.Text} {selectedService}";

            WriteToRichTextBox($"{DateTime.Now} || {_connectionService.serverConfiguration.UserName} send {txtCommandPlace.Text} command {_connectionService.serverConfiguration.IpAddress}");

            var response = SendCommandAsync(command);

            WriteToRichTextBox($"{DateTime.Now} || {response} ");
        }
    }
}
