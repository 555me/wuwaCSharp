using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnDollGrabDelivery : INpcUiInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnDollGrabDelivery? FbInstance;

	protected new INpcUiInteractOnDollGrabDelivery_SetValue? PocoInterface;

	private IOnDollGrabDeliveryPerform _OnFirstAchievementPerformCache;

	private bool _OnFirstAchievementPerformInited;

	private IOnDollGrabDeliveryPerform _OnSubsequentAchievementPerformCache;

	private bool _OnSubsequentAchievementPerformInited;

	private IOnDollGrabDeliveryPerform _OnNeverAchievementPerformCache;

	private bool _OnNeverAchievementPerformInited;

	private IOnDollGrabDeliveryPerform _OnAlreadyAchievementPerformCache;

	private bool _OnAlreadyAchievementPerformInited;

	public override ENpcUiInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENpcUiInteractType.HandInItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IOnDollGrabDeliveryPerform OnFirstAchievementPerform
	{
		get
		{
			if (_OnFirstAchievementPerformInited)
			{
				return _OnFirstAchievementPerformCache;
			}
			_OnFirstAchievementPerformInited = true;
			if (FbInstance != null)
			{
				_OnFirstAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(FbInstance.OnFirstAchievementPerform);
			}
			else
			{
				_OnFirstAchievementPerformCache = PocoInterface?.OnFirstAchievementPerform;
			}
			return _OnFirstAchievementPerformCache;
		}
		set
		{
			GetOrCreatePoco().OnFirstAchievementPerform = value;
			_OnFirstAchievementPerformInited = false;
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
			if (FbInstance != null)
			{
				_OnSubsequentAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(FbInstance.OnSubsequentAchievementPerform);
			}
			else
			{
				_OnSubsequentAchievementPerformCache = PocoInterface?.OnSubsequentAchievementPerform;
			}
			return _OnSubsequentAchievementPerformCache;
		}
		set
		{
			GetOrCreatePoco().OnSubsequentAchievementPerform = value;
			_OnSubsequentAchievementPerformInited = false;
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
			if (FbInstance != null)
			{
				_OnNeverAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(FbInstance.OnNeverAchievementPerform);
			}
			else
			{
				_OnNeverAchievementPerformCache = PocoInterface?.OnNeverAchievementPerform;
			}
			return _OnNeverAchievementPerformCache;
		}
		set
		{
			GetOrCreatePoco().OnNeverAchievementPerform = value;
			_OnNeverAchievementPerformInited = false;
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
			if (FbInstance != null)
			{
				_OnAlreadyAchievementPerformCache = IOnDollGrabDeliveryPerform.Create(FbInstance.OnAlreadyAchievementPerform);
			}
			else
			{
				_OnAlreadyAchievementPerformCache = PocoInterface?.OnAlreadyAchievementPerform;
			}
			return _OnAlreadyAchievementPerformCache;
		}
		set
		{
			GetOrCreatePoco().OnAlreadyAchievementPerform = value;
			_OnAlreadyAchievementPerformInited = false;
		}
	}

	private INpcUiInteractOnDollGrabDelivery_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcUiInteractOnDollGrabDelivery 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcUiInteractOnDollGrabDelivery_SetValue());
	}

	public static INpcUiInteractOnDollGrabDelivery Create(Aki.TDConfigMgr.Component.Fb.INpcUiInteractOnDollGrabDelivery? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcUiInteractOnDollGrabDelivery
		{
			FbInstance = instance
		};
	}

	public static INpcUiInteractOnDollGrabDelivery CreateFromSetValue(INpcUiInteractOnDollGrabDelivery_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcUiInteractOnDollGrabDelivery
		{
			PocoInterface = value
		};
	}

	public new INpcUiInteractOnDollGrabDelivery_SetValue ToSetValue()
	{
		return new INpcUiInteractOnDollGrabDelivery_SetValue
		{
			Type = Type,
			OnFirstAchievementPerform = OnFirstAchievementPerform,
			OnSubsequentAchievementPerform = OnSubsequentAchievementPerform,
			OnNeverAchievementPerform = OnNeverAchievementPerform,
			OnAlreadyAchievementPerform = OnAlreadyAchievementPerform
		};
	}
}
