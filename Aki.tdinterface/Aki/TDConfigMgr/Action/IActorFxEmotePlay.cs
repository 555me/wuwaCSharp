using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IActorFxEmotePlay : IActorFxEmoteType
{
	protected new Aki.TDConfigMgr.Action.Fb.IActorFxEmotePlay? FbInstance;

	protected new IActorFxEmotePlay_SetValue? PocoInterface;

	private IActorFxEmoteOverrideConfig _OverrideConfigCache;

	private bool _OverrideConfigInited;

	public override EActorFxEmoteType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EActorFxEmoteType.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual long FxEmoteId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FxEmoteId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.FxEmoteId;
		}
		set
		{
			GetOrCreatePoco().FxEmoteId = value;
		}
	}

	public virtual IActorFxEmoteOverrideConfig? OverrideConfig
	{
		get
		{
			if (_OverrideConfigInited)
			{
				return _OverrideConfigCache;
			}
			_OverrideConfigInited = true;
			if (FbInstance != null)
			{
				_OverrideConfigCache = IActorFxEmoteOverrideConfig.Create(FbInstance.OverrideConfig);
			}
			else
			{
				_OverrideConfigCache = PocoInterface?.OverrideConfig;
			}
			return _OverrideConfigCache;
		}
		set
		{
			GetOrCreatePoco().OverrideConfig = value;
			_OverrideConfigInited = false;
		}
	}

	public virtual float? DelayTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayTime;
			}
			return PocoInterface?.DelayTime;
		}
		set
		{
			GetOrCreatePoco().DelayTime = value;
		}
	}

	public virtual bool? LoopPlay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LoopPlay;
			}
			return PocoInterface?.LoopPlay;
		}
		set
		{
			GetOrCreatePoco().LoopPlay = value;
		}
	}

	public virtual bool? KeepPlay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepPlay;
			}
			return PocoInterface?.KeepPlay;
		}
		set
		{
			GetOrCreatePoco().KeepPlay = value;
		}
	}

	private IActorFxEmotePlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IActorFxEmotePlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IActorFxEmotePlay_SetValue());
	}

	public static IActorFxEmotePlay Create(Aki.TDConfigMgr.Action.Fb.IActorFxEmotePlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IActorFxEmotePlay
		{
			FbInstance = instance
		};
	}

	public static IActorFxEmotePlay CreateFromSetValue(IActorFxEmotePlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IActorFxEmotePlay
		{
			PocoInterface = value
		};
	}

	public new IActorFxEmotePlay_SetValue ToSetValue()
	{
		return new IActorFxEmotePlay_SetValue
		{
			Type = Type,
			FxEmoteId = FxEmoteId,
			OverrideConfig = OverrideConfig,
			DelayTime = DelayTime,
			LoopPlay = LoopPlay,
			KeepPlay = KeepPlay
		};
	}
}
