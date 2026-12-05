using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICategoryMatchingSucceedBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingSucceedBase Instance;

	private IEntityState? _ChangeItemStateCache;

	private bool _ChangeItemStateInited;

	private IEntityState? _ChangeItemStateAfterDischargedCache;

	private bool _ChangeItemStateAfterDischargedInited;

	public virtual bool? IsSilent
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsSilent;
		}
	}

	public virtual bool? IsDestroy
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsDestroy;
		}
	}

	public virtual bool? SyncAdsorbatePerformance
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.SyncAdsorbatePerformance;
		}
	}

	public virtual string? ChangeSelfState => Instance.ChangeSelfState;

	public virtual IEntityState? ChangeItemState
	{
		get
		{
			if (_ChangeItemStateInited)
			{
				return _ChangeItemStateCache;
			}
			_ChangeItemStateInited = true;
			_ChangeItemStateCache = IEntityState.Create(Instance.ChangeItemState);
			return _ChangeItemStateCache;
		}
	}

	public virtual int? DelayDischarge
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.DelayDischarge;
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
			_ChangeItemStateAfterDischargedCache = IEntityState.Create(Instance.ChangeItemStateAfterDischarged);
			return _ChangeItemStateAfterDischargedCache;
		}
	}

	public virtual string? ChangeSelfStateAfterDischarged => Instance.ChangeSelfStateAfterDischarged;

	public static ICategoryMatchingSucceedBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingSucceedBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICategoryMatchingSucceedBase
		{
			Instance = instance.Value
		};
	}
}
