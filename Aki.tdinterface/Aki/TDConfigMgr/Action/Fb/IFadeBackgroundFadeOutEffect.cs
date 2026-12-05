using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundFadeOutEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffect Instance;

	private Aki.TDConfigMgr.Action.IFadeBackgroundFadeOutEffectTypeBase _FadeOutEffectCache;

	private bool _FadeOutEffectInited;

	public virtual Aki.TDConfigMgr.Action.IFadeBackgroundFadeOutEffectTypeBase FadeOutEffect
	{
		get
		{
			if (_FadeOutEffectInited)
			{
				return _FadeOutEffectCache;
			}
			_FadeOutEffectInited = true;
			_FadeOutEffectCache = ActionReadHelper.ReadIFadeBackgroundFadeOutEffect_FadeOutEffect(Instance);
			return _FadeOutEffectCache;
		}
	}

	public static IFadeBackgroundFadeOutEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundFadeOutEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffect
		{
			Instance = instance.Value
		};
	}
}
