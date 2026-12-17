using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Protocol
{
    /// <summary>
    /// RESP协议响应数据的批量字符串类型
    /// </summary>
    public sealed class RespBulkString : RespValue
    {
        public byte[]? Data { get; init; }

        public override string ToString()
        {
            return System.Text.Encoding.UTF8.GetString(Data ?? Array.Empty<byte>());
        }
    }
}