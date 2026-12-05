using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICameraOffsetInMovementDirection
{
	protected Aki.TDConfigMgr.Action.Fb.ICameraOffsetInMovementDirection? FbInstance;

	protected ICameraOffsetInMovementDirection_SetValue? PocoInterface;

	private IBaseCurve _OffsetCurveCache;

	private bool _OffsetCurveInited;

	public virtual float MinInterpolationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinInterpolationSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinInterpolationSpeed;
		}
		set
		{
			GetOrCreatePoco().MinInterpolationSpeed = value;
		}
	}

	public virtual float MaxInterpolationSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxInterpolationSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxInterpolationSpeed;
		}
		set
		{
			GetOrCreatePoco().MaxInterpolationSpeed = value;
		}
	}

	public virtual float OffsetDistance1
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OffsetDistance1;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.OffsetDistance1;
		}
		set
		{
			GetOrCreatePoco().OffsetDistance1 = value;
		}
	}

	public virtual float OffsetDistance2
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OffsetDistance2;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.OffsetDistance2;
		}
		set
		{
			GetOrCreatePoco().OffsetDistance2 = value;
		}
	}

	public virtual IBaseCurve? OffsetCurve
	{
		get
		{
			if (_OffsetCurveInited)
			{
				return _OffsetCurveCache;
			}
			_OffsetCurveInited = true;
			if (FbInstance != null)
			{
				_OffsetCurveCache = IBaseCurve.Create(FbInstance.OffsetCurve);
			}
			else
			{
				_OffsetCurveCache = PocoInterface?.OffsetCurve;
			}
			return _OffsetCurveCache;
		}
		set
		{
			GetOrCreatePoco().OffsetCurve = value;
			_OffsetCurveInited = false;
		}
	}

	public virtual int? CenteringWaitTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CenteringWaitTime;
			}
			return PocoInterface?.CenteringWaitTime;
		}
		set
		{
			GetOrCreatePoco().CenteringWaitTime = value;
		}
	}

	public virtual int? StartupWaitTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartupWaitTime;
			}
			return PocoInterface?.StartupWaitTime;
		}
		set
		{
			GetOrCreatePoco().StartupWaitTime = value;
		}
	}

	private ICameraOffsetInMovementDirection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICameraOffsetInMovementDirection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICameraOffsetInMovementDirection_SetValue());
	}

	public static ICameraOffsetInMovementDirection Create(Aki.TDConfigMgr.Action.Fb.ICameraOffsetInMovementDirection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICameraOffsetInMovementDirection
		{
			FbInstance = instance
		};
	}

	public static ICameraOffsetInMovementDirection CreateFromSetValue(ICameraOffsetInMovementDirection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICameraOffsetInMovementDirection
		{
			PocoInterface = value
		};
	}

	public ICameraOffsetInMovementDirection_SetValue ToSetValue()
	{
		return new ICameraOffsetInMovementDirection_SetValue
		{
			MinInterpolationSpeed = MinInterpolationSpeed,
			MaxInterpolationSpeed = MaxInterpolationSpeed,
			OffsetDistance1 = OffsetDistance1,
			OffsetDistance2 = OffsetDistance2,
			OffsetCurve = OffsetCurve,
			CenteringWaitTime = CenteringWaitTime,
			StartupWaitTime = StartupWaitTime
		};
	}
}
