namespace CalConnect.Api.Meetings;

internal class Participant
{
    public Guid UserId { get; set; }
    public ParticipantRole Role { get; set; }
    public ParticipantResponse Response { get; set; }
}
