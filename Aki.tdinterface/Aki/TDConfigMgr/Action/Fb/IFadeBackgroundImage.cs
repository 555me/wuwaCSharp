using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFadeBackgroundImage : IFadeBackgroundType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundImage Instance;

	private IFadeBackgroundFadeInEffect? _FadeInEffectCache;

	private bool _FadeInEffectInited;

	private IFadeBackgroundFadeOutEffect? _FadeOutEffectCache;

	private bool _FadeOutEffectInited;

	public override EFadeBackgroundType Type => (EFadeBackgroundType)Instance.Type;

	public virtual string BackgroundImage => Instance.BackgroundImage;

	public virtual IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			if (_FadeInEffectInited)
			{
				return _FadeInEffectCache;
			}
			_FadeInEffectInited = true;
			_FadeInEffectCache = IFadeBackgroundFadeInEffect.Create(Instance.FadeInEffect);
			return _FadeInEffectCache;
		}
	}

	public virtual IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			if (_FadeOutEffectInited)
			{
				return _FadeOutEffectCache;
			}
			_FadeOutEffectInited = true;
			_FadeOutEffectCache = IFadeBackgroundFadeOutEffect.Create(Instance.FadeOutEffect);
			return _FadeOutEffectCache;
		}
	}

	public static IFadeBackgroundImage Create(Aki.UniverseEditor.Interface.Fbs.Action.IFadeBackgroundImage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFadeBackgroundImage
		{
			Instance = instance.Value
		};
	}
}
