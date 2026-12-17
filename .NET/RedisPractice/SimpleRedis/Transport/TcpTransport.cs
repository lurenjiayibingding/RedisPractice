using System.Net.Sockets;

namespace SimpleRedis.Transport
{
    /// <summary>
    /// 数据收发
    /// </summary>
    public class TcpTransport
    {
        private readonly TcpClient _tcpClient;
        private readonly NetworkStream _stream;
        public TcpTransport(TcpClient tcpClient)
        {
            _tcpClient = tcpClient;
            _stream = _tcpClient.GetStream();
        }

        /// <summary>
        /// 具体的发送数据的操作
        /// </summary>
        /// <param name="data">需要发送的数据</param>
        /// <returns></returns>
        public async Task SendAsync(byte[] data)
        {
            await _stream.WriteAsync(data, 0, data.Length);
        }

        /// <summary>
        /// 接收相应数据并写入缓冲区
        /// </summary>
        /// <param name="buffer">缓冲区字节数组</param>
        /// <returns></returns>
        public async Task<int> ReceiveAsync(byte[] buffer)
        {
            return await _stream.ReadAsync(buffer);
        }
    }
}