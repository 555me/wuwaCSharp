using Aki.Protocol;

namespace CSharpScript.Game.Module.BossPiling;

public interface IBossPilingTaskInfo
{
	int Id { get; set; }

	int Current { get; set; }

	int Target { get; set; }

	ConditionTaskState Status { get; set; }
}
