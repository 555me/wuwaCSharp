using System;
using System.Collections.Generic;

public class DangoMonopolyTaskTabData : IDangoMonopolyTaskTabData
{
	public EDangoMonopolyTaskType TaskType { get; set; }

	public string TaskTypeName { get; set; } = "";

	public IReadOnlyList<DangoMonopolyTaskData> TaskList { get; set; } = Array.Empty<DangoMonopolyTaskData>();

	public long EndTime { get; set; }
}
