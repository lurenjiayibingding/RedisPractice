using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SimpleRedis.Multiplexing
{
    public class RedisMultiplexer
    {
        /// <summary>
        /// 等待发送的请求队列
        /// </summary>
        private readonly Channel<PendingRequest> _responseChannel;

        /// <summary>
        /// 已发送、等待 Redis 响应的请求队列
        /// </summary>
        private readonly ConcurrentQueue<PendingRequest> _responseQueue;

        public RedisMultiplexer()
        {
            _responseChannel = Channel.CreateUnbounded<PendingRequest>();
            _responseQueue = new ConcurrentQueue<PendingRequest>();
        }

        /// <summary>
        /// 获取等待发送的请求队列
        /// </summary>
        /// <returns></returns>
        public async Task<PendingRequest> ReadRequestAsync(CancellationToken cancellationToken = default)
        {
            return await _responseChannel.Reader.ReadAsync(cancellationToken);
        }

        /// <summary>
        /// 将需要发送的命令写入到Channel
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task WriteInCommandAsync(PendingRequest pendingRequest)
        {
            await _responseChannel.Writer.WriteAsync(pendingRequest);
        }
    }
}
