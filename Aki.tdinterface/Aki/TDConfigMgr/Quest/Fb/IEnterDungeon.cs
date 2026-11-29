using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IEnterDungeon
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IEnterDungeon Instance;

	public virtual EDungeonConditionType Type => (EDungeonConditionType)Instance.Type;

	public static IEnterDungeon Create(Aki.UniverseEditor.Interface.Fbs.Quest.IEnterDungeon? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnterDungeon
		{
			Instance = instance.Value
		};
	}
}
