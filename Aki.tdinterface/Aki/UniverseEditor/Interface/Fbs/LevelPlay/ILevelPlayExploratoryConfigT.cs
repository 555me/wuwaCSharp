using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayExploratoryConfigT
{
	public ELevelPlayExploratoryCheckTiming When { get; set; }

	public IConditionGroupT Condition { get; set; }

	public int AddType { get; set; }

	public int AreaId { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayExploratoryConfigT()
	{
		When = ELevelPlayExploratoryCheckTiming.OnCompletion;
		Condition = null;
		AddType = 0;
		AreaId = 0;
		NullMask = 0;
	}
}
