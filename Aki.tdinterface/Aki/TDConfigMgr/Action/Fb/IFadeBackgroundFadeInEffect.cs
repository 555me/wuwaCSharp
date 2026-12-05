using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeInEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffect Instance;

	private Aki.TDConfigMgr.Action.IFadeBackgroundFadeInEffectTypeBase _FadeInEffectCache;

	private bool _FadeInEffectInited;

	public virtual Aki.TDConfigMgr.Action.IFadeBackgroundFadeInEffectTypeBase FadeInEffect
	{
		get
		{
			if (_FadeInEffectInited)
			{
				return _FadeInEffectCache;
			}
			_FadeInEffectInited = true;
			_FadeInEffectCache = ActionReadHelper.ReadIFadeBackgroundFadeInEffect_FadeInEffect(Instance);
			return _FadeInEffectCache;
		}
	}

	public static IFadeBackgroundFadeInEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeInEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffect
		{
			Instance = instance.Value
		};
	}
}
