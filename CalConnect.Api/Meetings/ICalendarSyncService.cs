namespace CalConnect.Api.Meetings;

internal interface ICalendarSyncService
{
    Task SyncMeetingToExternalCalendars(Meeting meeting);
}

internal class CalendarSyncService : ICalendarSyncService
{
    public Task SyncMeetingToExternalCalendars(Meeting meeting)
    {
        return Task.CompletedTask;
    }
}
