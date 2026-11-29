using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RemoveEffect : ActionParams
{
	private IRemoveEffect Instance;

	private IRemoveScreenEffect? _RemoveEffectConfigCache;

	private bool _RemoveEffectConfigInited;

	public virtual IRemoveScreenEffect RemoveEffectConfig
	{
		get
		{
			if (_RemoveEffectConfigInited)
			{
				return _RemoveEffectConfigCache;
			}
			_RemoveEffectConfigInited = true;
			_RemoveEffectConfigCache = IRemoveScreenEffect.Create(Instance.RemoveEffectConfig);
			return _RemoveEffectConfigCache;
		}
	}

	public static RemoveEffect Create(IRemoveEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RemoveEffect
		{
			Instance = instance.Value
		};
	}
}
