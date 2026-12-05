using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IActorFxEmotePlay : IActorFxEmoteType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmotePlay Instance;

	private IActorFxEmoteOverrideConfig? _OverrideConfigCache;

	private bool _OverrideConfigInited;

	public override EActorFxEmoteType Type => (EActorFxEmoteType)Instance.Type;

	public virtual long FxEmoteId => Instance.FxEmoteId;

	public virtual IActorFxEmoteOverrideConfig? OverrideConfig
	{
		get
		{
			if (_OverrideConfigInited)
			{
				return _OverrideConfigCache;
			}
			_OverrideConfigInited = true;
			_OverrideConfigCache = IActorFxEmoteOverrideConfig.Create(Instance.OverrideConfig);
			return _OverrideConfigCache;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public virtual bool? LoopPlay
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.LoopPlay;
		}
	}

	public virtual bool? KeepPlay
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.KeepPlay;
		}
	}

	public static IActorFxEmotePlay Create(Aki.UniverseEditor.Interface.Fbs.Action.IActorFxEmotePlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IActorFxEmotePlay
		{
			Instance = instance.Value
		};
	}
}
