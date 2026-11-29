using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDungeonIdCondition : IDungeonCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDungeonIdCondition Instance;

	public override EDungeonConditionType Type => (EDungeonConditionType)Instance.Type;

	public override int Count => Instance.Count;

	public override bool? IsExitDungeon
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsExitDungeon;
		}
	}

	public virtual int DungeonId => Instance.DungeonId;

	public static IDungeonIdCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDungeonIdCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDungeonIdCondition
		{
			Instance = instance.Value
		};
	}
}
