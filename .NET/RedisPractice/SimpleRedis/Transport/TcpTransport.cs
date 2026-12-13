using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Transport
{
    /// <summary>
    /// 数据收发
    /// </summary>
    public class TcpTransport
    {
        public async Task SendAsync(TcpClient tcpClient, byte[] data)
        {
            var stream = tcpClient.GetStream();
            await stream.WriteAsync(data, 0, data.Length);
        }
    }
}