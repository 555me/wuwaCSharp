using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithCustomScreen : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCustomScreen Instance;

	private Aki.TDConfigMgr.Action.ICustomScreenTypeBase _ScreenTypeCache;

	private bool _ScreenTypeInited;

	private IFadeBackgroundFadeInEffect? _FadeInEffectCache;

	private bool _FadeInEffectInited;

	private IFadeBackgroundFadeOutEffect? _FadeOutEffectCache;

	private bool _FadeOutEffectInited;

	private ICustomShowUi? _CustomShowUiCache;

	private bool _CustomShowUiInited;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ICustomScreenTypeBase ScreenType
	{
		get
		{
			if (_ScreenTypeInited)
			{
				return _ScreenTypeCache;
			}
			_ScreenTypeInited = true;
			_ScreenTypeCache = ActionReadHelper.ReadITeleportTransitionWithCustomScreen_ScreenType(Instance);
			return _ScreenTypeCache;
		}
	}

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

	public virtual float? KeepTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.KeepTime;
		}
	}

	public virtual ICustomShowUi? CustomShowUi
	{
		get
		{
			if (_CustomShowUiInited)
			{
				return _CustomShowUiCache;
			}
			_CustomShowUiInited = true;
			_CustomShowUiCache = ICustomShowUi.Create(Instance.CustomShowUi);
			return _CustomShowUiCache;
		}
	}

	public virtual string? StartAkEvent => Instance.StartAkEvent;

	public static ITeleportTransitionWithCustomScreen Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithCustomScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithCustomScreen
		{
			Instance = instance.Value
		};
	}
}
