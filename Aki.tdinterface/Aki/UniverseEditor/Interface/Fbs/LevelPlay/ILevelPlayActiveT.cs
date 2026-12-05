using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayActiveT
{
	public ELevelPlayActiveType ActiveType { get; set; }

	public IConditionGroupT ActiveCondition { get; set; }

	public ILevelPlayActiveT()
	{
		ActiveType = ELevelPlayActiveType.Default;
		ActiveCondition = null;
	}
}
