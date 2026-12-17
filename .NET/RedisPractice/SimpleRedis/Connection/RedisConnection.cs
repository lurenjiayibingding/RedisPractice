using SimpleRedis.Command;
using SimpleRedis.Multiplexing;
using SimpleRedis.Protocol;
using SimpleRedis.Transport;
using System.Net.Sockets;
using System.Text;

namespace SimpleRedis.Connection
{
    /// <summary>
    /// Redis连接配置
    /// </summary>
    public class RedisConnection
    {
        private readonly string _host;
        private readonly int _port;
        private readonly RedisMultiplexer _redisMultiplexer;
        private readonly RespParser _respParser;
        private TcpClient _tcpClient;
        private TcpTransport _tcpTransport;

        public RedisConnection(string host, int port)
        {
            _host = host;
            _port = port;
            _redisMultiplexer = new RedisMultiplexer();
            _respParser = new RespParser();
            _respParser.ResponseParsed += OnResponseParsed;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task ConnectionAsync()
        {
            _tcpClient = await ConnectionFactory.CreateClient(_host, _port);
            _tcpTransport = new TcpTransport(_tcpClient);

            _ = SendLoopAsync(CancellationToken.None);
            _ = ReceiveLoopAsync(CancellationToken.None);
        }

        /// <summary>
        /// 实际执行命令的操作
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task<string> ExecuteAsync(string command)
        {
            var pendingRequest = new PendingRequest(RedisCommandWriter.EncodeCommand(command));
            await _redisMultiplexer.WriteInCommandAsync(pendingRequest);
            return await pendingRequest.CompletionSource.Task;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task SendLoopAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var pendingRequest = await _redisMultiplexer.ReadRequestAsync(cancellationToken);
                var commandBytes = Encoding.UTF8.GetBytes(pendingRequest.Command);
                _redisMultiplexer.RegisterPendingRequest(pendingRequest);
                await _tcpTransport.SendAsync(commandBytes);
            }
        }

        private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
        {
            var buffer = new byte[1024];
            while (true)
            {
                var length = await _tcpTransport.ReceiveAsync(buffer);
                if (length <= 0)
                {
                    break;
                }

                _respParser.AnalysisRequest(buffer.AsSpan(0, length));
            }
        }

        /// <summary>
        /// 事件回调方法
        /// </summary>
        /// <param name="respValue"></param>
        private void OnResponseParsed(RespValue respValue)
        {
            if (respValue == null)
            {
                return;
            }

            if (respValue.Type == RespType.SimpleString || respValue.Type == RespType.BulkString)
            {
                _redisMultiplexer.TryGetPendingRequest(out var request);
                if (request != null)
                {
                    request.CompletionSource.SetResult(respValue.ToString());
                }
            }
        }
    }
}