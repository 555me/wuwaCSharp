using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEnterDungeonIdCondition : IEnterDungeon
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEnterDungeonIdCondition Instance;

	public override EDungeonConditionType Type => (EDungeonConditionType)Instance.Type;

	public virtual int DungeonId => Instance.DungeonId;

	public static IEnterDungeonIdCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEnterDungeonIdCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterDungeonIdCondition
		{
			Instance = instance.Value
		};
	}
}
