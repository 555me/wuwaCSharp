using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHoldCfg
{
	protected Aki.TDConfigMgr.Component.Fb.IHoldCfg? FbInstance;

	protected IHoldCfg_SetValue? PocoInterface;

	private IHoldingTrackTarget _TrackTargetCache;

	private bool _TrackTargetInited;

	public virtual IHoldingTrackTarget? TrackTarget
	{
		get
		{
			if (_TrackTargetInited)
			{
				return _TrackTargetCache;
			}
			_TrackTargetInited = true;
			if (FbInstance != null)
			{
				_TrackTargetCache = IHoldingTrackTarget.Create(FbInstance.TrackTarget);
			}
			else
			{
				_TrackTargetCache = PocoInterface?.TrackTarget;
			}
			return _TrackTargetCache;
		}
		set
		{
			GetOrCreatePoco().TrackTarget = value;
			_TrackTargetInited = false;
		}
	}

	private IHoldCfg_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHoldCfg 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHoldCfg_SetValue());
	}

	public static IHoldCfg Create(Aki.TDConfigMgr.Component.Fb.IHoldCfg? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHoldCfg
		{
			FbInstance = instance
		};
	}

	public static IHoldCfg CreateFromSetValue(IHoldCfg_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHoldCfg
		{
			PocoInterface = value
		};
	}

	public IHoldCfg_SetValue ToSetValue()
	{
		return new IHoldCfg_SetValue
		{
			TrackTarget = TrackTarget
		};
	}
}
