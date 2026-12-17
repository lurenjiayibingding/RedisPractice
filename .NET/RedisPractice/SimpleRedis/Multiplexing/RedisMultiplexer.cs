using System.Collections.Concurrent;
using System.Threading.Channels;

namespace SimpleRedis.Multiplexing
{
    public class RedisMultiplexer
    {
        /// <summary>
        /// 等待发送的请求队列
        /// </summary>
        private readonly Channel<PendingRequest> _requestChannel;

        /// <summary>
        /// 已发送、等待 Redis 响应的请求队列
        /// </summary>
        private readonly ConcurrentQueue<PendingRequest> _pendingResponse;

        public RedisMultiplexer()
        {
            _requestChannel = Channel.CreateUnbounded<PendingRequest>();
            _pendingResponse = new ConcurrentQueue<PendingRequest>();
        }

        /// <summary>
        /// 获取等待发送的请求队列
        /// </summary>
        /// <returns></returns>
        public async Task<PendingRequest> ReadRequestAsync(CancellationToken cancellationToken = default)
        {
            return await _requestChannel.Reader.ReadAsync(cancellationToken);
        }

        /// <summary>
        /// 注册等待响应的请求
        /// </summary>
        /// <param name="request"></param>
        public void RegisterPendingRequest(PendingRequest request)
        {
            _pendingResponse.Enqueue(request);
        }

        /// <summary>
        /// 尝试获取已经响应的请求
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public bool TryGetPendingRequest(out PendingRequest request)
        {
            return _pendingResponse.TryDequeue(out request);
        }

        /// <summary>
        /// 将需要发送的命令写入到Channel
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task WriteInCommandAsync(PendingRequest pendingRequest)
        {
            await _requestChannel.Writer.WriteAsync(pendingRequest);
        }
    }
}
