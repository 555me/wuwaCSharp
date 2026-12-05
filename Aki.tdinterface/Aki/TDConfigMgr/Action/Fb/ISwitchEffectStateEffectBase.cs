using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchEffectStateEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchEffectStateEffectBase Instance;

	public virtual ESwitchEffectStateEffectType Type => (ESwitchEffectStateEffectType)Instance.Type;

	public static ISwitchEffectStateEffectBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchEffectStateEffectBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchEffectStateEffectBase
		{
			Instance = instance.Value
		};
	}
}
