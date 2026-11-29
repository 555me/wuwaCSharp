using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICategoryMatchingSucceed : ICategoryMatchingSucceedBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingSucceed Instance;

	private IEntityState? _ChangeItemStateCache;

	private bool _ChangeItemStateInited;

	private IEntityState? _ChangeItemStateAfterDischargedCache;

	private bool _ChangeItemStateAfterDischargedInited;

	private IItemChangeAdsorbateState? _ChangeAdsorbateStateCache;

	private bool _ChangeAdsorbateStateInited;

	public override bool? IsSilent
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

	public override bool? IsDestroy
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

	public override bool? SyncAdsorbatePerformance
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

	public override string? ChangeSelfState => Instance.ChangeSelfState;

	public override IEntityState? ChangeItemState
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

	public override int? DelayDischarge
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

	public override IEntityState? ChangeItemStateAfterDischarged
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

	public override string? ChangeSelfStateAfterDischarged => Instance.ChangeSelfStateAfterDischarged;

	public virtual IItemChangeAdsorbateState? ChangeAdsorbateState
	{
		get
		{
			if (_ChangeAdsorbateStateInited)
			{
				return _ChangeAdsorbateStateCache;
			}
			_ChangeAdsorbateStateInited = true;
			_ChangeAdsorbateStateCache = IItemChangeAdsorbateState.Create(Instance.ChangeAdsorbateState);
			return _ChangeAdsorbateStateCache;
		}
	}

	public virtual string? DischargeSequence => Instance.DischargeSequence;

	public static ICategoryMatchingSucceed Create(Aki.UniverseEditor.Interface.Fbs.Component.ICategoryMatchingSucceed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICategoryMatchingSucceed
		{
			Instance = instance.Value
		};
	}
}
