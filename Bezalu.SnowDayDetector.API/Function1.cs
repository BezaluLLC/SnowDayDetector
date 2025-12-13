using System;
using System.Net;
using System.Net.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Timer;
using Microsoft.Extensions.Logging;

namespace Bezalu.SnowDayDetector.API;

public class CheckForSnowDay(ILogger<CheckForSnowDay> logger)
{
    [Function("CheckForSnowDay")]
    public async Task Run([TimerTrigger("0 */1 * * * *")] TimerInfo myTimer)
    {
        logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        using var client = new HttpClient
        {
            BaseAddress = new Uri("https://media.foxtv.com/wjbk/closings/closings.html")
        };
        
        logger.LogInformation("Checking for snow day updates at: {url}", client.BaseAddress);

        var response = await client.GetAsync(client.BaseAddress);
        var html = await response.Content.ReadAsStringAsync();

        if (html.Contains("Farmington Hills") | html.Contains("Redford"))
        {
            logger.LogInformation("REMOTE DAY!");
        } 
        else
        {
            logger.LogInformation("No remote day 🙁");
        }

        if (myTimer.ScheduleStatus is not null)
        {
            logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }
}