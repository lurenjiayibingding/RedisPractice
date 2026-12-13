using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Transport
{
    /// <summary>
    /// 连接工厂
    /// </summary>
    public class ConnectionFactory
    {
        public static async Task<TcpClient> CreateClient(string host, int port)
        {
            var _tcpClient = new TcpClient();
            await _tcpClient.ConnectAsync(host, port);
            return _tcpClient;
        }
    }
}