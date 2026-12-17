using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Protocol
{
    /// <summary>
    /// RESP协议响应数据类型
    /// </summary>
    public enum RespType
    {
        SimpleString = 1,
        Error = 2,
        Integer = 3,
        BulkString = 4,
        Array = 5
    }
}