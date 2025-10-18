namespace AgentFrameworkDemo.Console.Services.Memory;

public interface IMemoryStore
{
    Task AddMessageAsync(string threadId, string role, string content, DateTimeOffset? timestamp = null, CancellationToken ct = default);
    Task<IReadOnlyList<MemoryMessage>> GetRecentMessagesAsync(string threadId, int maxCount = 10, CancellationToken ct = default);

    Task AddNoteAsync(string topic, string content, DateTimeOffset? timestamp = null, CancellationToken ct = default);
    Task<IReadOnlyList<MemoryNote>> RecallNotesAsync(string topicContains, int maxCount = 5, CancellationToken ct = default);
}

public sealed record MemoryMessage(string ThreadId, string Role, string Content, DateTimeOffset Timestamp);
public sealed record MemoryNote(string Topic, string Content, DateTimeOffset Timestamp);
