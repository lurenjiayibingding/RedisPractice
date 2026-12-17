using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Protocol
{
    /// <summary>
    /// RESP协议响应数据的基类
    /// </summary>
    public abstract class RespValue
    {
        public RespType Type { get; init; }
    }
}