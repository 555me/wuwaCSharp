using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcFollowConfig
{
	protected Aki.TDConfigMgr.Action.Fb.INpcFollowConfig? FbInstance;

	protected INpcFollowConfig_SetValue? PocoInterface;

	private IPerformerRangeBoundaryActionTrigger _PerformerWhenEnterCache;

	private bool _PerformerWhenEnterInited;

	private IPerformerRangeBoundaryActionTrigger _PerformerWhenExitCache;

	private bool _PerformerWhenExitInited;

	public virtual IPerformerRangeBoundaryActionTrigger PerformerWhenEnter
	{
		get
		{
			if (_PerformerWhenEnterInited)
			{
				return _PerformerWhenEnterCache;
			}
			_PerformerWhenEnterInited = true;
			if (FbInstance != null)
			{
				_PerformerWhenEnterCache = IPerformerRangeBoundaryActionTrigger.Create(FbInstance.PerformerWhenEnter);
			}
			else
			{
				_PerformerWhenEnterCache = PocoInterface?.PerformerWhenEnter;
			}
			return _PerformerWhenEnterCache;
		}
		set
		{
			GetOrCreatePoco().PerformerWhenEnter = value;
			_PerformerWhenEnterInited = false;
		}
	}

	public virtual IPerformerRangeBoundaryActionTrigger PerformerWhenExit
	{
		get
		{
			if (_PerformerWhenExitInited)
			{
				return _PerformerWhenExitCache;
			}
			_PerformerWhenExitInited = true;
			if (FbInstance != null)
			{
				_PerformerWhenExitCache = IPerformerRangeBoundaryActionTrigger.Create(FbInstance.PerformerWhenExit);
			}
			else
			{
				_PerformerWhenExitCache = PocoInterface?.PerformerWhenExit;
			}
			return _PerformerWhenExitCache;
		}
		set
		{
			GetOrCreatePoco().PerformerWhenExit = value;
			_PerformerWhenExitInited = false;
		}
	}

	private INpcFollowConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcFollowConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcFollowConfig_SetValue());
	}

	public static INpcFollowConfig Create(Aki.TDConfigMgr.Action.Fb.INpcFollowConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcFollowConfig
		{
			FbInstance = instance
		};
	}

	public static INpcFollowConfig CreateFromSetValue(INpcFollowConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcFollowConfig
		{
			PocoInterface = value
		};
	}

	public INpcFollowConfig_SetValue ToSetValue()
	{
		return new INpcFollowConfig_SetValue
		{
			PerformerWhenEnter = PerformerWhenEnter,
			PerformerWhenExit = PerformerWhenExit
		};
	}
}
