using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISplineWayPointWithWeight : ISplineWayPoint
{
	protected new Aki.TDConfigMgr.Component.Fb.ISplineWayPointWithWeight? FbInstance;

	protected new ISplineWayPointWithWeight_SetValue? PocoInterface;

	public override int Spline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Spline;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Spline;
		}
		set
		{
			GetOrCreatePoco().Spline = value;
		}
	}

	public override int PointId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PointId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PointId;
		}
		set
		{
			GetOrCreatePoco().PointId = value;
		}
	}

	public virtual int Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	private ISplineWayPointWithWeight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISplineWayPointWithWeight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISplineWayPointWithWeight_SetValue());
	}

	public static ISplineWayPointWithWeight Create(Aki.TDConfigMgr.Component.Fb.ISplineWayPointWithWeight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineWayPointWithWeight
		{
			FbInstance = instance
		};
	}

	public static ISplineWayPointWithWeight CreateFromSetValue(ISplineWayPointWithWeight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineWayPointWithWeight
		{
			PocoInterface = value
		};
	}

	public new ISplineWayPointWithWeight_SetValue ToSetValue()
	{
		return new ISplineWayPointWithWeight_SetValue
		{
			Spline = Spline,
			PointId = PointId,
			Weight = Weight
		};
	}
}
