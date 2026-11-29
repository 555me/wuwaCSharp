using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFanStateEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFanStateEffect Instance;

	private IFanEffectConfig? _EffectConfigCache;

	private bool _EffectConfigInited;

	public virtual string EntityState => Instance.EntityState;

	public virtual IFanEffectConfig EffectConfig
	{
		get
		{
			if (_EffectConfigInited)
			{
				return _EffectConfigCache;
			}
			_EffectConfigInited = true;
			_EffectConfigCache = IFanEffectConfig.Create(Instance.EffectConfig);
			return _EffectConfigCache;
		}
	}

	public static IFanStateEffect Create(Aki.UniverseEditor.Interface.Fbs.Component.IFanStateEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFanStateEffect
		{
			Instance = instance.Value
		};
	}
}
