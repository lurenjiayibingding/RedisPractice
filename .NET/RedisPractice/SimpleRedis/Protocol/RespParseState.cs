using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Protocol
{
    /// <summary>
    /// RESP协议的解析状态
    /// </summary>
    public enum RespParseState
    {
        /// <summary>
        /// 读取类型
        /// </summary>
        ReadingType = 1,

        /// <summary>
        /// 读取长度
        /// </summary>
        ReadingLength = 2,

        /// <summary>
        /// 读取数量
        /// </summary>
        ReadingCount = 3,

        /// <summary>
        /// 读取数据
        /// </summary>
        ReadingValue = 4,

        /// <summary>
        /// 读取结束
        /// </summary>
        ReadingTerminator = 5
    }
}