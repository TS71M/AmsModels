namespace AmsModels;

public sealed class AssistantHistoryConversation
{
    public int OwnerId { get; set; }
    public Guid Id { get; set; }
    public Guid SupportId { get; set; }
    public DateTimeOffset CreatedUtc { get; set; }
    public DateTimeOffset UpdatedUtc { get; set; }
    public int MessageCount { get; set; }
    public int Revision { get; set; }
    public int SharedMessageCount { get; set; }
    public DateTimeOffset? SharedUtc { get; set; }
    public DateTimeOffset? RevokedUtc { get; set; }
    public DateTimeOffset? DeletedUtc { get; set; }
    public ICollection<AssistantHistoryEntry> Messages { get; set; } = [];
}

public sealed class AssistantHistoryEntry
{
    public int OwnerId { get; set; }
    public Guid ConversationId { get; set; }
    public int Position { get; set; }
    public required string ProtectedMessage { get; set; }
}
