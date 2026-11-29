using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFrontAxleTrackingSplineMove : INewSplineMoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFrontAxleTrackingSplineMove? FbInstance;

	protected new IFrontAxleTrackingSplineMove_SetValue? PocoInterface;

	public override ENewSplineMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewSplineMoveType.FrontAxleTracking;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float EntityAxisLength
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityAxisLength;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.EntityAxisLength;
		}
		set
		{
			GetOrCreatePoco().EntityAxisLength = value;
		}
	}

	private IFrontAxleTrackingSplineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrontAxleTrackingSplineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrontAxleTrackingSplineMove_SetValue());
	}

	public static IFrontAxleTrackingSplineMove Create(Aki.TDConfigMgr.Action.Fb.IFrontAxleTrackingSplineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrontAxleTrackingSplineMove
		{
			FbInstance = instance
		};
	}

	public static IFrontAxleTrackingSplineMove CreateFromSetValue(IFrontAxleTrackingSplineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrontAxleTrackingSplineMove
		{
			PocoInterface = value
		};
	}

	public new IFrontAxleTrackingSplineMove_SetValue ToSetValue()
	{
		return new IFrontAxleTrackingSplineMove_SetValue
		{
			Type = Type,
			EntityAxisLength = EntityAxisLength
		};
	}
}
