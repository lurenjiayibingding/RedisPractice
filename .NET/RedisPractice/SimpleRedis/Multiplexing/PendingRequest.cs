using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRedis.Multiplexing
{
    /// <summary>
    /// 等待响应的请求
    /// </summary>
    public class PendingRequest
    {
        public string Command { get; }
        public TaskCompletionSource<string> CompletionSource { get; }
        public PendingRequest(string command)
        {
            Command = command;
            CompletionSource = new TaskCompletionSource<string>();
        }
    }
}
