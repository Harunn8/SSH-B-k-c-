using Renci.SshNet;
using SSH_Bükücü.Models;
using SSH_Bükücü.Services.Base;
using System.Net;

namespace SSH_Bükücü.Services
{
    public class ConnectionService : IConnectionService
    {
        public Guid Id { get; } = Guid.NewGuid();
        private SshClient _client;
        private static readonly ConnectionService _instance = new ConnectionService();
        private ConnectionPage _connectForm;
        public ConnectModel serverConfiguration;
        public bool IsConnected = false;

        public ConnectionService()
        {
            Console.WriteLine($"[DIAGNOSTIC] ConnectionService Instance Olusturuldu! ID: {Id}");
        }

        public static ConnectionService Instance
        {
            get
            {
                return _instance;
            }
        }

        public void SetForm(ConnectionPage form)
        {
            _connectForm = form;
        }

        

        public async Task<bool> ConnectAsync(ConnectModel connectModel)
        {
            if (IsConnected) return false;

            if (!IPAddress.TryParse(connectModel.IpAddress, out IPAddress? ipAddress) || ipAddress == null)
            {
                _connectForm.WriteToRichTextBox("IP Address is invalid. Please try again...");

                return false;
            }


                var connectionInfo = new ConnectionInfo(Convert.ToString(ipAddress), connectModel.Port, connectModel.UserName, new PasswordAuthenticationMethod(connectModel.UserName, connectModel.Password));

                try
                {
                    // Eski bağlantı kalıntısı varsa temizle
                    if (_client != null)
                    {
                        if (_client.IsConnected) _client.Disconnect();
                        _client.Dispose();
                    }

                    if (!connectModel.UseSSHKey)
                    {
                        connectionInfo = new ConnectionInfo(
                            ipAddress.ToString(),
                            connectModel.Port,
                            connectModel.UserName,
                            new PasswordAuthenticationMethod(connectModel.UserName, connectModel.Password)
                        );
                    }
                    else
                    {
                        var sshKeyPath = new PrivateKeyFile(connectModel.SSHKeyPath);
                        var methods = new AuthenticationMethod[] { new PrivateKeyAuthenticationMethod(connectModel.UserName, sshKeyPath) };
                        connectionInfo = new ConnectionInfo(ipAddress.ToString(), connectModel.Port, connectModel.UserName, methods);
                    }

                    // Nesneyi sınıf seviyesindeki _sshClient değişkenine bağlanır bağlantı açık kalsın.
                    _client = new SshClient(connectionInfo);

                    await Task.Run(() => _client.Connect());

                    IsConnected = _client.IsConnected;

                    if (IsConnected)
                    {
                        // Model verilerini belleğe kaydet
                        serverConfiguration = connectModel;
                        Console.WriteLine($"{DateTime.Now} || {connectModel.UserName} connected to {connectModel.IpAddress}");
                    }

                    return IsConnected;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error while connecting to {connectModel.IpAddress}: {ex.Message}");
                    IsConnected = false;
                    return false;
                }
        }

        public async Task<bool> DisconnectAsync()
        {
            if (IsConnected) _client.Disconnect();

            Dispose();

            return true;
        }

        public void Dispose()
        {
            if (!IsConnected) return;

            IsConnected = false;

            _client.Dispose();
        }
    }
}