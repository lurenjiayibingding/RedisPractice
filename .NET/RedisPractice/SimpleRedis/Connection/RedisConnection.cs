using SimpleRedis.Multiplexing;
using SimpleRedis.Transport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Connection
{
    /// <summary>
    /// Redis连接配置
    /// </summary>
    public class RedisConnection
    {
        private readonly string _host;
        private readonly int _port;
        private TcpClient _tcpClient;
        private readonly RedisMultiplexer _redisMultiplexer;

        public RedisConnection(string host, int port)
        {
            _host = host;
            _port = port;
            _redisMultiplexer = new RedisMultiplexer();
        }

        /// <summary>
        /// 实际执行命令的操作
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task<string> ExecuteAsync(string command)
        {
            var pendingRequest = new PendingRequest(command);
            await _redisMultiplexer.WriteInCommandAsync(pendingRequest);
            return await pendingRequest.CompletionSource.Task;
        }
    }
}