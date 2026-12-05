using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICategoryMatchingSucceedBase
{
	protected Aki.TDConfigMgr.Component.Fb.ICategoryMatchingSucceedBase? FbInstance;

	protected ICategoryMatchingSucceedBase_SetValue? PocoInterface;

	private IEntityState _ChangeItemStateCache;

	private bool _ChangeItemStateInited;

	private IEntityState _ChangeItemStateAfterDischargedCache;

	private bool _ChangeItemStateAfterDischargedInited;

	public virtual bool? IsSilent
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

	public virtual bool? IsDestroy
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

	public virtual bool? SyncAdsorbatePerformance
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

	public virtual string? ChangeSelfState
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

	public virtual IEntityState? ChangeItemState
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

	public virtual int? DelayDischarge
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

	public virtual IEntityState? ChangeItemStateAfterDischarged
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

	public virtual string? ChangeSelfStateAfterDischarged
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

	private ICategoryMatchingSucceedBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICategoryMatchingSucceedBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICategoryMatchingSucceedBase_SetValue());
	}

	public static ICategoryMatchingSucceedBase Create(Aki.TDConfigMgr.Component.Fb.ICategoryMatchingSucceedBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICategoryMatchingSucceedBase
		{
			FbInstance = instance
		};
	}

	public static ICategoryMatchingSucceedBase CreateFromSetValue(ICategoryMatchingSucceedBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICategoryMatchingSucceedBase
		{
			PocoInterface = value
		};
	}

	public ICategoryMatchingSucceedBase_SetValue ToSetValue()
	{
		return new ICategoryMatchingSucceedBase_SetValue
		{
			IsSilent = IsSilent,
			IsDestroy = IsDestroy,
			SyncAdsorbatePerformance = SyncAdsorbatePerformance,
			ChangeSelfState = ChangeSelfState,
			ChangeItemState = ChangeItemState,
			DelayDischarge = DelayDischarge,
			ChangeItemStateAfterDischarged = ChangeItemStateAfterDischarged,
			ChangeSelfStateAfterDischarged = ChangeSelfStateAfterDischarged
		};
	}
}
