using SimpleRedis;
using System.Formats.Tar;

namespace SimpleConsole
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                RedisClient redisClient = new RedisClient("127.0.0.1", 6379, "", "");
                await redisClient.CreateClientAsync("127.0.0.1", 6379, "", "");

                //_ = Task.Run(async () =>
                //{
                //    Console.WriteLine(await redisClient.ExecuteCommandAsync("get a"));
                //});

                _ = Task.Run(async () =>
                {
                    Console.WriteLine("set g " + await redisClient.ExecuteCommandAsync("set g gg"));
                });
                _ = Task.Run(async () =>
                {
                    Console.WriteLine("set h " + await redisClient.ExecuteCommandAsync("set h hh"));
                });
                _ = Task.Run(async () =>
                {
                    Console.WriteLine("PING " + await redisClient.ExecuteCommandAsync("PING"));
                });


                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetType().FullName);
            }
        }
    }
}
