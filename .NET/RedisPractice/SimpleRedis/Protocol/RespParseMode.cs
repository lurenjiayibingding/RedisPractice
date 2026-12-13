using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Protocol
{
    public enum RespParseMode
    {
        /// <summary>
        /// 遇到CRLF作为结尾
        /// </summary>
        ReadUntilCRLF=1,

        /// <summary>
        /// 读取指定长度
        /// </summary>
        ReadByLength=2,

        /// <summary>
        /// 先获取元素数量
        /// </summary>
        ReadByCount = 3,
    }
}
