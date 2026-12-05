using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithPlayFlow : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithPlayFlow Instance;

	private PlayFlow? _FlowCache;

	private bool _FlowInited;

	private IFadeBackgroundFadeInEffect? _FadeInEffectCache;

	private bool _FadeInEffectInited;

	private IFadeBackgroundFadeOutEffect? _FadeOutEffectCache;

	private bool _FadeOutEffectInited;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual PlayFlow Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			_FlowCache = PlayFlow.Create(Instance.Flow);
			return _FlowCache;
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

	public static ITeleportTransitionWithPlayFlow Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithPlayFlow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithPlayFlow
		{
			Instance = instance.Value
		};
	}
}
