using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Protocol
{
    /// <summary>
    /// RESP协议响应数据的整数类型
    /// </summary>
    public sealed class RespInt : RespValue
    {
        public long Value { get; }

        public RespInt(Int64 value)
        {
            Value = value;
        }
    }
}
