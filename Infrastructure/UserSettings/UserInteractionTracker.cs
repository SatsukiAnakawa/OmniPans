using System.Collections.Concurrent;

namespace OmniPans.Infrastructure.UserSettings;

// ユーザーのデバイス操作時刻のインメモリ追跡サービス
public class UserInteractionTracker
{
    private readonly ConcurrentDictionary<string, DateTime> _lastInteractionTimes = [];

    public void RecordUserInteraction(string deviceId) => _lastInteractionTimes[deviceId] = DateTime.UtcNow;

    public DateTime GetLastUserInteractionTime(string deviceId) => _lastInteractionTimes.GetValueOrDefault(deviceId, DateTime.MinValue);
}
