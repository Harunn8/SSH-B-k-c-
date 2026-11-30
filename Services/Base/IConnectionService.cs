using Renci.SshNet;
using SSH_Bükücü.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSH_Bükücü.Services.Base
{
    public interface IConnectionService : IDisposable
    {
        /// <summary>
        /// ConnectModel kullanılarak ilgili sunucuya SSH ile bağlanmayı hedefleyen servis interface'i.
        /// </summary>

        public Task<bool> ConnectAsync(ConnectModel connectModel);
        public void SetForm(ConnectionPage form);
        public Task<bool> DisconnectAsync();

    }
}