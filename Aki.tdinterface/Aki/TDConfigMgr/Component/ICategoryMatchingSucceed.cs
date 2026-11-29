using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICategoryMatchingSucceed : ICategoryMatchingSucceedBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICategoryMatchingSucceed? FbInstance;

	protected new ICategoryMatchingSucceed_SetValue? PocoInterface;

	private IEntityState _ChangeItemStateCache;

	private bool _ChangeItemStateInited;

	private IEntityState _ChangeItemStateAfterDischargedCache;

	private bool _ChangeItemStateAfterDischargedInited;

	private IItemChangeAdsorbateState _ChangeAdsorbateStateCache;

	private bool _ChangeAdsorbateStateInited;

	public override bool? IsSilent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSilent;
			}
			return PocoInterface?.IsSilent;
		}
		set
		{
			GetOrCreatePoco().IsSilent = value;
		}
	}

	public override bool? IsDestroy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDestroy;
			}
			return PocoInterface?.IsDestroy;
		}
		set
		{
			GetOrCreatePoco().IsDestroy = value;
		}
	}

	public override bool? SyncAdsorbatePerformance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SyncAdsorbatePerformance;
			}
			return PocoInterface?.SyncAdsorbatePerformance;
		}
		set
		{
			GetOrCreatePoco().SyncAdsorbatePerformance = value;
		}
	}

	public override string? ChangeSelfState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeSelfState;
			}
			return PocoInterface?.ChangeSelfState;
		}
		set
		{
			GetOrCreatePoco().ChangeSelfState = value;
		}
	}

	public override IEntityState? ChangeItemState
	{
		get
		{
			if (_ChangeItemStateInited)
			{
				return _ChangeItemStateCache;
			}
			_ChangeItemStateInited = true;
			if (FbInstance != null)
			{
				_ChangeItemStateCache = IEntityState.Create(FbInstance.ChangeItemState);
			}
			else
			{
				_ChangeItemStateCache = PocoInterface?.ChangeItemState;
			}
			return _ChangeItemStateCache;
		}
		set
		{
			GetOrCreatePoco().ChangeItemState = value;
			_ChangeItemStateInited = false;
		}
	}

	public override int? DelayDischarge
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayDischarge;
			}
			return PocoInterface?.DelayDischarge;
		}
		set
		{
			GetOrCreatePoco().DelayDischarge = value;
		}
	}

	public override IEntityState? ChangeItemStateAfterDischarged
	{
		get
		{
			if (_ChangeItemStateAfterDischargedInited)
			{
				return _ChangeItemStateAfterDischargedCache;
			}
			_ChangeItemStateAfterDischargedInited = true;
			if (FbInstance != null)
			{
				_ChangeItemStateAfterDischargedCache = IEntityState.Create(FbInstance.ChangeItemStateAfterDischarged);
			}
			else
			{
				_ChangeItemStateAfterDischargedCache = PocoInterface?.ChangeItemStateAfterDischarged;
			}
			return _ChangeItemStateAfterDischargedCache;
		}
		set
		{
			GetOrCreatePoco().ChangeItemStateAfterDischarged = value;
			_ChangeItemStateAfterDischargedInited = false;
		}
	}

	public override string? ChangeSelfStateAfterDischarged
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeSelfStateAfterDischarged;
			}
			return PocoInterface?.ChangeSelfStateAfterDischarged;
		}
		set
		{
			GetOrCreatePoco().ChangeSelfStateAfterDischarged = value;
		}
	}

	public virtual IItemChangeAdsorbateState? ChangeAdsorbateState
	{
		get
		{
			if (_ChangeAdsorbateStateInited)
			{
				return _ChangeAdsorbateStateCache;
			}
			_ChangeAdsorbateStateInited = true;
			if (FbInstance != null)
			{
				_ChangeAdsorbateStateCache = IItemChangeAdsorbateState.Create(FbInstance.ChangeAdsorbateState);
			}
			else
			{
				_ChangeAdsorbateStateCache = PocoInterface?.ChangeAdsorbateState;
			}
			return _ChangeAdsorbateStateCache;
		}
		set
		{
			GetOrCreatePoco().ChangeAdsorbateState = value;
			_ChangeAdsorbateStateInited = false;
		}
	}

	public virtual string? DischargeSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DischargeSequence;
			}
			return PocoInterface?.DischargeSequence;
		}
		set
		{
			GetOrCreatePoco().DischargeSequence = value;
		}
	}

	private ICategoryMatchingSucceed_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICategoryMatchingSucceed 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICategoryMatchingSucceed_SetValue());
	}

	public static ICategoryMatchingSucceed Create(Aki.TDConfigMgr.Component.Fb.ICategoryMatchingSucceed? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICategoryMatchingSucceed
		{
			FbInstance = instance
		};
	}

	public static ICategoryMatchingSucceed CreateFromSetValue(ICategoryMatchingSucceed_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICategoryMatchingSucceed
		{
			PocoInterface = value
		};
	}

	public new ICategoryMatchingSucceed_SetValue ToSetValue()
	{
		return new ICategoryMatchingSucceed_SetValue
		{
			IsSilent = IsSilent,
			IsDestroy = IsDestroy,
			SyncAdsorbatePerformance = SyncAdsorbatePerformance,
			ChangeSelfState = ChangeSelfState,
			ChangeItemState = ChangeItemState,
			DelayDischarge = DelayDischarge,
			ChangeItemStateAfterDischarged = ChangeItemStateAfterDischarged,
			ChangeSelfStateAfterDischarged = ChangeSelfStateAfterDischarged,
			ChangeAdsorbateState = ChangeAdsorbateState,
			DischargeSequence = DischargeSequence
		};
	}
}
