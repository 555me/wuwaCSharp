using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterCombatInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCombatInteractionConfig Instance;

	public virtual EMonsterCombatInteractionType Type => (EMonsterCombatInteractionType)Instance.Type;

	public static IMonsterCombatInteractionConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCombatInteractionConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterCombatInteractionConfig
		{
			Instance = instance.Value
		};
	}
}
