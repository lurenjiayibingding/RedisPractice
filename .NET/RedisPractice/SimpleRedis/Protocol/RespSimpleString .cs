namespace SimpleRedis.Protocol
{
    /// <summary>
    /// RESP协议响应数据的简单字符串类型
    /// </summary>
    public sealed class RespSimpleString : RespValue
    {
        public byte[]? Data { get; init; }

        public string Value { get; }

        public override string ToString()
        {
            if (Data == null)
            {
                return string.Empty;
            }
            return System.Text.Encoding.UTF8.GetString(Data);
        }
    }
}