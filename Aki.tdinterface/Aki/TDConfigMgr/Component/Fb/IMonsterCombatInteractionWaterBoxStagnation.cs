using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterCombatInteractionWaterBoxStagnation : IMonsterCombatInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCombatInteractionWaterBoxStagnation Instance;

	public override EMonsterCombatInteractionType Type => (EMonsterCombatInteractionType)Instance.Type;

	public static IMonsterCombatInteractionWaterBoxStagnation Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCombatInteractionWaterBoxStagnation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterCombatInteractionWaterBoxStagnation
		{
			Instance = instance.Value
		};
	}
}
