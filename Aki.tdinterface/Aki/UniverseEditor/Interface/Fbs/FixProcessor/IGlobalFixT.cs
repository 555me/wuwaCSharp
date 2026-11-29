using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IGlobalFixT
{
	public int Id { get; set; }

	public int DungeonId { get; set; }

	public int ExecuteCount { get; set; }

	public int ExecuteCycle { get; set; }

	public IConditionGroupT Conditions { get; set; }

	public IGlobalFixActionsT Actions { get; set; }

	public IGlobalFixT()
	{
		Id = 0;
		DungeonId = 0;
		ExecuteCount = 0;
		ExecuteCycle = 0;
		Conditions = null;
		Actions = null;
	}
}
