using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDungeonSubTypeCondition : IDungeonCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDungeonSubTypeCondition Instance;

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

	public virtual EDungeonSubType DungeonSubType => (EDungeonSubType)Instance.DungeonSubType;

	public static IDungeonSubTypeCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDungeonSubTypeCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDungeonSubTypeCondition
		{
			Instance = instance.Value
		};
	}
}
