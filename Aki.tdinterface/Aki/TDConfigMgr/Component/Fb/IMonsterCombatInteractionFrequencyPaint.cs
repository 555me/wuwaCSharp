using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMonsterCombatInteractionFrequencyPaint : IMonsterCombatInteractionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCombatInteractionFrequencyPaint Instance;

	public override EMonsterCombatInteractionType Type => (EMonsterCombatInteractionType)Instance.Type;

	public virtual int FrequencyPaintTableId => Instance.FrequencyPaintTableId;

	public static IMonsterCombatInteractionFrequencyPaint Create(Aki.UniverseEditor.Interface.Fbs.Component.IMonsterCombatInteractionFrequencyPaint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterCombatInteractionFrequencyPaint
		{
			Instance = instance.Value
		};
	}
}
