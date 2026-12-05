using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISplineWayPoint
{
	protected Aki.TDConfigMgr.Action.Fb.ISplineWayPoint? FbInstance;

	protected ISplineWayPoint_SetValue? PocoInterface;

	public virtual int Spline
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

	public virtual int PointId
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

	private ISplineWayPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISplineWayPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISplineWayPoint_SetValue());
	}

	public static ISplineWayPoint Create(Aki.TDConfigMgr.Action.Fb.ISplineWayPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineWayPoint
		{
			FbInstance = instance
		};
	}

	public static ISplineWayPoint CreateFromSetValue(ISplineWayPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineWayPoint
		{
			PocoInterface = value
		};
	}

	public ISplineWayPoint_SetValue ToSetValue()
	{
		return new ISplineWayPoint_SetValue
		{
			Spline = Spline,
			PointId = PointId
		};
	}
}
