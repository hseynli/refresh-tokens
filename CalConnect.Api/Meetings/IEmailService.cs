namespace CalConnect.Api.Meetings;

internal interface IEmailService
{
    Task SendMeetingInvitation(Guid userId, Meeting meeting);
}

internal class EmailService : IEmailService
{
    public Task SendMeetingInvitation(Guid userId, Meeting meeting)
    {
        return Task.CompletedTask;
    }
}
