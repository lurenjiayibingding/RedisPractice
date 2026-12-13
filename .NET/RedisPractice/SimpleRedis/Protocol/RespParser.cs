using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public void AnalysisRequest(byte[] responseBody)
        {
            if (responseBody == null || responseBody.Length == 0)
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

        private void ParseUntilCRLF(byte[] responseBody, ref int index)
        {
            while (index < responseBody.Length)
            {
                if (prevIsCR)
                {
                    if (responseBody[index] == (byte)'\n')
                    {
                        var respValue = new RespSimpleString
                        {
                            Data = cacheContent.ToArray()
                        };


                        parseState = RespParseState.ReadingTerminator;
                        index++;
                        prevIsCR = false;
                        return;
                    }
                    else
                    {
                        cacheContent.Add((byte)'\r');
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
                    cacheContent.Add(responseBody[index]);
                    index++;
                }
            }
        }
    }
}
