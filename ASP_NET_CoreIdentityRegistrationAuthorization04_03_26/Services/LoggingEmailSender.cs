using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Services
{
    /// <summary>Logs email bodies (confirmation / password reset links) instead of sending real mail.</summary>
    public class LoggingEmailSender : IEmailSender
    {
        private readonly ILogger<LoggingEmailSender> _logger;
        private readonly IWebHostEnvironment _env;

        public LoggingEmailSender(ILogger<LoggingEmailSender> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            _logger.LogWarning(
                "=== FAKE EMAIL (not sent) ===\nTo: {Email}\nSubject: {Subject}\nBody:\n{Body}",
                email, subject, htmlMessage);

            _logger.LogInformation("FAKE EMAIL plain body for copy/paste:\n{Body}", htmlMessage);

            if (_env.IsDevelopment())
            {
                Console.WriteLine();
                Console.WriteLine(">>>>>>>>>> FAKE EMAIL — copy the https://... link from the line below <<<<<<<<<<");
                Console.WriteLine(htmlMessage);
                Console.WriteLine(">>>>>>>>>> end FAKE EMAIL <<<<<<<<<<");
                Console.WriteLine();
            }

            return Task.CompletedTask;
        }
    }
}
