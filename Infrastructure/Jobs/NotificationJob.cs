using Domain.interfaces;
using Quartz;

namespace Infrastructure.Jobs;

public class NotificationJob(IEmailSender emailSender) : IJob
{
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        await emailSender.SendEmailAsync(
            "ismoilsharifzoda37@gmail.com",
            "Clinic",
            "Салом! Это сообщение от Clinic.");
    }
}
