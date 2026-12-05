using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractOnDollGrabDelivery : INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnDollGrabDelivery Instance;

	private IOnDollGrabDeliveryPerform? _OnFirstAchievementPerformCache;

	private bool _OnFirstAchievementPerformInited;

	private IOnDollGrabDeliveryPerform? _OnSubsequentAchievementPerformCache;

	private bool _OnSubsequentAchievementPerformInited;

	private IOnDollGrabDeliveryPerform? _OnNeverAchievementPerformCache;

	private bool _OnNeverAchievementPerformInited;

	private IOnDollGrabDeliveryPerform? _OnAlreadyAchievementPerformCache;

	private bool _OnAlreadyAchievementPerformInited;

	public override ENpcUiInteractType Type => (ENpcUiInteractType)Instance.Type;

	public virtual IOnDollGrabDeliveryPerform OnFirstAchievementPerform
	{
		get
		{
			if (_OnFirstAchievementPerformInited)
			{
				return _OnFirstAchievementPerformCache;
			}
			_OnFirstAchievementPerformInited = true;
			_OnFirstAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(Instance.OnFirstAchievementPerform);
			return _OnFirstAchievementPerformCache;
		}
	}

	public virtual IOnDollGrabDeliveryPerform OnSubsequentAchievementPerform
	{
		get
		{
			if (_OnSubsequentAchievementPerformInited)
			{
				return _OnSubsequentAchievementPerformCache;
			}
			_OnSubsequentAchievementPerformInited = true;
			_OnSubsequentAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(Instance.OnSubsequentAchievementPerform);
			return _OnSubsequentAchievementPerformCache;
		}
	}

	public virtual IOnDollGrabDeliveryPerform OnNeverAchievementPerform
	{
		get
		{
			if (_OnNeverAchievementPerformInited)
			{
				return _OnNeverAchievementPerformCache;
			}
			_OnNeverAchievementPerformInited = true;
			_OnNeverAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(Instance.OnNeverAchievementPerform);
			return _OnNeverAchievementPerformCache;
		}
	}

	public virtual IOnDollGrabDeliveryPerform OnAlreadyAchievementPerform
	{
		get
		{
			if (_OnAlreadyAchievementPerformInited)
			{
				return _OnAlreadyAchievementPerformCache;
			}
			_OnAlreadyAchievementPerformInited = true;
			_OnAlreadyAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(Instance.OnAlreadyAchievementPerform);
			return _OnAlreadyAchievementPerformCache;
		}
	}

	public static INpcUiInteractOnDollGrabDelivery Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractOnDollGrabDelivery? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractOnDollGrabDelivery
		{
			Instance = instance.Value
		};
	}
}
