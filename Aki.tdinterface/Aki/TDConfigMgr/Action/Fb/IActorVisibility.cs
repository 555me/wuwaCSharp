using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorVisibility
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorVisibility Instance;

	private IActorVisibilityEffectDefault? _EffectCache;

	private bool _EffectInited;

	public virtual int ActorIndex => Instance.ActorIndex;

	public virtual EActorVisibilityPlayMode PlayMode => (EActorVisibilityPlayMode)Instance.PlayMode;

	public virtual IActorVisibilityEffectDefault Effect
	{
		get
		{
			if (_EffectInited)
			{
				return _EffectCache;
			}
			_EffectInited = true;
			_EffectCache = IActorVisibilityEffectDefault.Create(Instance.Effect);
			return _EffectCache;
		}
	}

	public virtual float? FadeDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FadeDuration;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public static IActorVisibility Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorVisibility? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorVisibility
		{
			Instance = instance.Value
		};
	}
}
