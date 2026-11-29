using System.Collections.Generic;

public class HostDefaultScheduleCacheEntry
{
	public required int Generation { get; set; }

	public required List<IScheduledEntry> Schedule { get; set; }
}
