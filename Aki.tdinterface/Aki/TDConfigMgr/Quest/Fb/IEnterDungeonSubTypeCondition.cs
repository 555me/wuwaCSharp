using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEnterDungeonSubTypeCondition : IEnterDungeon
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEnterDungeonSubTypeCondition Instance;

	public override EDungeonConditionType Type => (EDungeonConditionType)Instance.Type;

	public virtual EDungeonSubType DungeonSubType => (EDungeonSubType)Instance.DungeonSubType;

	public static IEnterDungeonSubTypeCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEnterDungeonSubTypeCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterDungeonSubTypeCondition
		{
			Instance = instance.Value
		};
	}
}
