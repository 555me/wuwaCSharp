using System.Collections.Generic;

public interface IDangoMonopolyTaskTabData
{
	EDangoMonopolyTaskType TaskType { get; }

	string TaskTypeName { get; }

	IReadOnlyList<DangoMonopolyTaskData> TaskList { get; }

	long EndTime { get; }
}
