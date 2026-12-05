using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IDungeonCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IDungeonCondition Instance;

	public virtual EDungeonConditionType Type => (EDungeonConditionType)Instance.Type;

	public virtual int Count => Instance.Count;

	public virtual bool? IsExitDungeon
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

	public static IDungeonCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IDungeonCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDungeonCondition
		{
			Instance = instance.Value
		};
	}
}
