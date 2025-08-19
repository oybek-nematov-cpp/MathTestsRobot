using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MathTestsRobot.Controllers.Bacgrounds
{
    public class FirstBacgroundService : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            int counter = 0;
            while (true)
            {
                counter++;
              Console.WriteLine("salom orqa fondan kelgan xabar: "+counter);
                await Task.Delay(1000);
            }
          
        }
    }
}
