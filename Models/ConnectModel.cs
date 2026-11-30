using System;
using System.Collections.Generic;
using System.Text;

namespace SSH_Bükücü.Models
{
    public class ConnectModel
    {
        public string IpAddress { get; set; }
        public int Port { get; set; } = 22;
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool UseSSHKey { get; set; }
        public string SSHKeyPath { get; set; }
    }
}
