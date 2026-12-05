using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ICustomRefreshT
{
	public ELevelPlayRefreshType Type { get; set; }

	public IConditionGroupT PreCondition { get; set; }

	public int CompletedRefreshTime { get; set; }

	public int ChildDestroyRefreshTime { get; set; }

	public int AwardedRefreshTime { get; set; }

	public byte NullMask { get; set; }

	public ICustomRefreshT()
	{
		Type = ELevelPlayRefreshType.None;
		PreCondition = null;
		CompletedRefreshTime = 0;
		ChildDestroyRefreshTime = 0;
		AwardedRefreshTime = 0;
		NullMask = 0;
	}
}
