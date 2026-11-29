using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AdsorbComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AdsorbComponent? FbInstance;

	protected new AdsorbComponent_SetValue? PocoInterface;

	private IEntityState _ActiveStateConditionCache;

	private bool _ActiveStateConditionInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual float Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	public virtual float StartVelocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartVelocity;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.StartVelocity;
		}
		set
		{
			GetOrCreatePoco().StartVelocity = value;
		}
	}

	public virtual float Acceleration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Acceleration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Acceleration;
		}
		set
		{
			GetOrCreatePoco().Acceleration = value;
		}
	}

	public virtual IEntityState? ActiveStateCondition
	{
		get
		{
			if (_ActiveStateConditionInited)
			{
				return _ActiveStateConditionCache;
			}
			_ActiveStateConditionInited = true;
			if (FbInstance != null)
			{
				_ActiveStateConditionCache = IEntityState.Create(FbInstance.ActiveStateCondition);
			}
			else
			{
				_ActiveStateConditionCache = PocoInterface?.ActiveStateCondition;
			}
			return _ActiveStateConditionCache;
		}
		set
		{
			GetOrCreatePoco().ActiveStateCondition = value;
			_ActiveStateConditionInited = false;
		}
	}

	public virtual int AdsorbLimitedTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AdsorbLimitedTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AdsorbLimitedTime;
		}
		set
		{
			GetOrCreatePoco().AdsorbLimitedTime = value;
		}
	}

	private AdsorbComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AdsorbComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AdsorbComponent_SetValue());
	}

	public static AdsorbComponent Create(Aki.TDConfigMgr.Component.Fb.AdsorbComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AdsorbComponent
		{
			FbInstance = instance
		};
	}

	public static AdsorbComponent CreateFromSetValue(AdsorbComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AdsorbComponent
		{
			PocoInterface = value
		};
	}

	public new AdsorbComponent_SetValue ToSetValue()
	{
		return new AdsorbComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Range = Range,
			StartVelocity = StartVelocity,
			Acceleration = Acceleration,
			ActiveStateCondition = ActiveStateCondition,
			AdsorbLimitedTime = AdsorbLimitedTime
		};
	}
}
