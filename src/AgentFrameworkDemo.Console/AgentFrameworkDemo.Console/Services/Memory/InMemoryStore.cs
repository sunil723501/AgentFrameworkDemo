using System.Collections.Concurrent;

namespace AgentFrameworkDemo.Console.Services.Memory;

public class InMemoryStore : IMemoryStore
{
    private readonly ConcurrentDictionary<string, List<MemoryMessage>> _threads = new();
    private readonly ConcurrentDictionary<string, List<MemoryNote>> _notes = new();

    public Task AddMessageAsync(string threadId, string role, string content, DateTimeOffset? timestamp = null, CancellationToken ct = default)
    {
        var msg = new MemoryMessage(threadId, role, content, timestamp ?? DateTimeOffset.UtcNow);
        var list = _threads.GetOrAdd(threadId, _ => new List<MemoryMessage>());
        lock (list) { list.Add(msg); }
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<MemoryMessage>> GetRecentMessagesAsync(string threadId, int maxCount = 10, CancellationToken ct = default)
    {
        if (_threads.TryGetValue(threadId, out var list))
        {
            lock (list)
            {
                return Task.FromResult<IReadOnlyList<MemoryMessage>>(list.OrderByDescending(m => m.Timestamp).Take(maxCount).ToList());
            }
        }
        return Task.FromResult<IReadOnlyList<MemoryMessage>>(Array.Empty<MemoryMessage>());
    }

    public Task AddNoteAsync(string topic, string content, DateTimeOffset? timestamp = null, CancellationToken ct = default)
    {
        var note = new MemoryNote(topic, content, timestamp ?? DateTimeOffset.UtcNow);
        var list = _notes.GetOrAdd(topic, _ => new List<MemoryNote>());
        lock (list) { list.Add(note); }
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<MemoryNote>> RecallNotesAsync(string topicContains, int maxCount = 5, CancellationToken ct = default)
    {
        var matches = new List<MemoryNote>();
        foreach (var kvp in _notes)
        {
            if (kvp.Key.Contains(topicContains, StringComparison.OrdinalIgnoreCase))
            {
                lock (kvp.Value)
                {
                    matches.AddRange(kvp.Value);
                }
            }
        }
        return Task.FromResult<IReadOnlyList<MemoryNote>>(matches.OrderByDescending(n => n.Timestamp).Take(maxCount).ToList());
    }
}
