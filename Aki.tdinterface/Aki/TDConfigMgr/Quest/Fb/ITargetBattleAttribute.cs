using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITargetBattleAttribute
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITargetBattleAttribute Instance;

	public virtual ETargetBattleAttribute Type => (ETargetBattleAttribute)Instance.Type;

	public static ITargetBattleAttribute Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITargetBattleAttribute? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITargetBattleAttribute
		{
			Instance = instance.Value
		};
	}
}
