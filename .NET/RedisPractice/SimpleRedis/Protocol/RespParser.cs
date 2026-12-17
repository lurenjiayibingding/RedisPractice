using System.Text;

namespace SimpleRedis.Protocol
{
    /// <summary>
    /// RESP协议解析器
    /// </summary>
    public class RespParser
    {
        /// <summary>
        /// 当前的解析状态
        /// </summary>
        private RespParseState parseState;

        /// <summary>
        /// 本次解析第一个字节
        /// </summary>
        private byte startByte;

        /// <summary>
        /// 已经解析好的字节集合
        /// </summary>
        private List<byte> cacheContent;

        /// <summary>
        /// 上一个字符是否为'\r'
        /// </summary>
        private bool prevIsCR = false;

        /// <summary>
        /// 解析完成之后的事件
        /// </summary>
        public event Action<RespValue>? ResponseParsed;

        /// <summary>
        /// 构造函数
        /// </summary>
        public RespParser()
        {
            parseState = RespParseState.ReadingTerminator;
        }

        /// <summary>
        /// 将输入的命令转换为redis协议
        /// </summary>
        /// <param name="command">输入的命令</param>
        /// <returns>转换为符合Redis协议的命令</returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static string TransitionCommand(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                throw new ArgumentNullException("command", "参数为空");
            }

            int orderCount = 0;
            var sbCommand = new StringBuilder();
            var commandArray = command.Split(' ');
            foreach (var item in commandArray)
            {
                if (string.IsNullOrWhiteSpace(item))
                {
                    continue;
                }
                orderCount++;
                sbCommand.Append($"${item.Length}\r\n{item}\r\n");
            }
            sbCommand.Insert(0, $"*{orderCount}\r\n");
            return sbCommand.ToString();
        }

        /// <summary>
        /// 解析TCP中的字节流
        /// </summary>
        /// <param name="responseBody"></param>
        /// <exception cref="NotSupportedException"></exception>
        public void AnalysisRequest(Span<byte> responseBody)
        {
            if (responseBody.IsEmpty)
            {
                return;
            }

            var bodyLength = responseBody.Length;
            int currentIndex = 0;

            while (currentIndex < bodyLength)
            {
                if (parseState == RespParseState.ReadingTerminator)
                {
                    startByte = responseBody[currentIndex];
                    parseState = RespParseState.ReadingType;
                    cacheContent = new List<byte>();
                    currentIndex++;
                }

                if (parseState == RespParseState.ReadingType)
                {
                    var readModel = GetRespParseMode(startByte);
                    parseState = readModel switch
                    {
                        RespParseMode.ReadUntilCRLF => RespParseState.ReadingValue,
                        RespParseMode.ReadByLength => RespParseState.ReadingLength,
                        RespParseMode.ReadByCount => RespParseState.ReadingCount,
                        _ => throw new NotSupportedException($"不支持的RESP协议类型: {startByte}")
                    };
                }

                switch (parseState)
                {
                    case RespParseState.ReadingValue:
                        ParseUntilCRLF(responseBody, ref currentIndex);
                        break;
                    case RespParseState.ReadingLength:
                        ParseByLength(responseBody, ref currentIndex);
                        break;
                    case RespParseState.ReadingCount:
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// 根据开始字符判断需要解析的模式
        /// </summary>
        /// <param name="startChar"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        private RespParseMode GetRespParseMode(byte startChar)
        {
            switch (startChar)
            {
                case (byte)'+':
                case (byte)'-':
                case (byte)':':
                    return RespParseMode.ReadUntilCRLF;
                case (byte)'$':
                    return RespParseMode.ReadByLength;
                case (byte)'*':
                    return RespParseMode.ReadByCount;
                default:
                    throw new NotSupportedException($"不支持的RESP协议类型: {startChar}");
            }
        }

        private void ParseUntilCRLF(Span<byte> responseBody, ref int index)
        {
            //while (index < responseBody.Length)
            //{
            //    if (prevIsCR)
            //    {
            //        if (responseBody[index] == (byte)'\n')
            //        {
            //            var respValue = new RespSimpleString
            //            {
            //                Type = RespType.SimpleString,
            //                Data = cacheContent.ToArray()
            //            };
            //            ResponseParsed?.Invoke(respValue);

            //            parseState = RespParseState.ReadingTerminator;
            //            index++;
            //            prevIsCR = false;
            //            return;
            //        }
            //        else
            //        {
            //            cacheContent.Add((byte)'\r');
            //            prevIsCR = false;
            //        }
            //    }
            //    if (responseBody[index] == (byte)'\r')
            //    {
            //        prevIsCR = true;
            //        index++;
            //    }
            //    else
            //    {
            //        cacheContent.Add(responseBody[index]);
            //        index++;
            //    }
            //}


            cacheContent.AddRange(ReadEndWithCRLF(responseBody, ref index));

            if (index < responseBody.Length)
            {
                var respValue = new RespSimpleString
                {
                    Type = RespType.SimpleString,
                    Data = cacheContent.ToArray()
                };
                ResponseParsed?.Invoke(respValue);
                parseState = RespParseState.ReadingTerminator;
            }
        }


        private void ParseByLength(Span<byte> responseBody, ref int index)
        {
            if (parseState == RespParseState.ReadingLength)
            {
                cacheContent.AddRange(ReadEndWithCRLF(responseBody, ref index));
                while (!(index < responseBody.Length))
                {
                    return;
                }


            }

            Int32.TryParse(Encoding.UTF8.GetString(cacheContent.ToArray()), out int length);
            parseState = RespParseState.ReadingValue;
            if (!(index + length < responseBody.Length))
            {
                return;
            }

            cacheContent = new List<byte>(responseBody.Slice(index, length).ToArray());
            var respValue = new RespBulkString
            {
                Type = RespType.BulkString,
                Data = cacheContent.ToArray()
            };
            index += length;
            ResponseParsed?.Invoke(respValue);
            parseState = RespParseState.ReadingTerminator;

            //后续再读取一个CRLF
        }

        private void ParseByCount(Span<byte> responseBody, ref int index)
        {
            // Implementation for parsing by count
        }


        private byte[] ReadEndWithCRLF(Span<byte> responseBody, ref int index)
        {
            var cache = new List<byte>();
            while (index < responseBody.Length)
            {
                if (prevIsCR)
                {
                    if (responseBody[index] == (byte)'\n')
                    {
                        index++;
                        prevIsCR = false;
                        return cache.ToArray();
                    }
                    else
                    {
                        cache.Add((byte)'\r');
                        prevIsCR = false;
                    }
                }
                if (responseBody[index] == (byte)'\r')
                {
                    prevIsCR = true;
                    index++;
                }
                else
                {
                    cache.Add(responseBody[index]);
                    index++;
                }
            }
            return cache.ToArray();
        }
    }
}
