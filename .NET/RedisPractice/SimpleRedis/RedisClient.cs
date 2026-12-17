using SimpleRedis.Connection;
using SimpleRedis.Enum;
using SimpleRedis.Exceptions;
using SimpleRedis.Helper;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text;

namespace SimpleRedis
{
    /// <summary>
    /// 自定义的Redis客户端类，用于与Redis服务器进行通信
    /// </summary>
    public class RedisClient
    {
        private readonly string _host;
        private readonly int _port;
        private readonly string _username;
        private readonly string _password;
        private readonly int _db;
        private readonly RedisConnection _redisConnection;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="dbNum"></param>
        public RedisClient(string host, int port, string userName, string password, int dbNum = 0)
        {
            _host = host;
            _port = port;
            _username = userName;
            _password = password;
            _db = dbNum;
            _redisConnection = new RedisConnection(_host, _port);
        }

        /// <summary>
        /// 异步工厂方法创建RedisClient实例并且连接到Redis服务器
        /// </summary>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="dbNum"></param>
        /// <returns></returns>
        public async Task CreateClientAsync(string host, int port, string userName, string password, int dbNum = 0)
        {
            _ = _redisConnection.ConnectionAsync();
        }

        public async Task<string> ExecuteCommandAsync(string command)
        {
            return await _redisConnection.ExecuteAsync(command);
        }
    }
}