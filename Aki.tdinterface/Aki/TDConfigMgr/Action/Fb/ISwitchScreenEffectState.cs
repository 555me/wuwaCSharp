using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchScreenEffectState : ISwitchEffectStateEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchScreenEffectState Instance;

	public override ESwitchEffectStateEffectType Type => (ESwitchEffectStateEffectType)Instance.Type;

	public virtual string Path => Instance.Path;

	public static ISwitchScreenEffectState Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchScreenEffectState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchScreenEffectState
		{
			Instance = instance.Value
		};
	}
}
