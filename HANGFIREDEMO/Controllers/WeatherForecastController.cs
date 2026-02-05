using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace HANGFIREDEMO.Controllers
{
    [ApiController]
    [Route("hangfire-demo")]
    public class WeatherForecastController(
        IBackgroundJobClient _backgroundJob,
        IRecurringJobManager _recurringJobManager
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Enqueue()
        {
            //Console.WriteLine($"Hello world from Hangfire => {DateTime.Now}");

            //_backgroundJob.Enqueue(() => Enqueue());
            //_backgroundJob.Schedule(
            //    () => Console.WriteLine("Hello world from Hangfire!"),
            //    TimeSpan.FromMinutes(1)
            //);
            //BackgroundJob.Enqueue<IEmailSender>(x => x.Send("hangfire@example.com"));
            //RecurringJob.AddOrUpdate(
            //    "my-job",
            //    () => Console.WriteLine("Every 1 minutes"),
            //    Cron.MinuteInterval(1)
            //);

            #region use IBackground Job Client executed immediately
            //_backgroundJob.Create(
            //    () => Console.WriteLine("Hello world from Hangfire from Background Job Client!"),
            //    new EnqueuedState()
            //);
            #endregion

            #region use trigger executed when call trigger method
            //_recurringJobManager.AddOrUpdate(
            //    "email-job",
            //    () => Console.WriteLine("Hello world from Hangfire!"),
            //    Cron.Never() // مش هيشتغل تلقائي
            //);

            //_recurringJobManager.Trigger("email-job");
            #endregion
            return Ok();
        }
    }
}
