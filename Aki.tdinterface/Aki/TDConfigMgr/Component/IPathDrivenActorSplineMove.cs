using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPathDrivenActorSplineMove : IPathDrivenActorMoveBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPathDrivenActorSplineMove? FbInstance;

	protected new IPathDrivenActorSplineMove_SetValue? PocoInterface;

	public override EPathDrivenActorMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPathDrivenActorMoveType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> SplineEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityIds;
			}
			return PocoInterface?.SplineEntityIds;
		}
		set
		{
			GetOrCreatePoco().SplineEntityIds = value;
		}
	}

	public virtual bool? IsRandomSpline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsRandomSpline;
			}
			return PocoInterface?.IsRandomSpline;
		}
		set
		{
			GetOrCreatePoco().IsRandomSpline = value;
		}
	}

	public virtual bool? IsChainedSpline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsChainedSpline;
			}
			return PocoInterface?.IsChainedSpline;
		}
		set
		{
			GetOrCreatePoco().IsChainedSpline = value;
		}
	}

	public virtual bool? IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			return PocoInterface?.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	public virtual bool? IsFollowSplineDir
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFollowSplineDir;
			}
			return PocoInterface?.IsFollowSplineDir;
		}
		set
		{
			GetOrCreatePoco().IsFollowSplineDir = value;
		}
	}

	private IPathDrivenActorSplineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathDrivenActorSplineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathDrivenActorSplineMove_SetValue());
	}

	public static IPathDrivenActorSplineMove Create(Aki.TDConfigMgr.Component.Fb.IPathDrivenActorSplineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathDrivenActorSplineMove
		{
			FbInstance = instance
		};
	}

	public static IPathDrivenActorSplineMove CreateFromSetValue(IPathDrivenActorSplineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathDrivenActorSplineMove
		{
			PocoInterface = value
		};
	}

	public new IPathDrivenActorSplineMove_SetValue ToSetValue()
	{
		return new IPathDrivenActorSplineMove_SetValue
		{
			Type = Type,
			SplineEntityIds = SplineEntityIds,
			IsRandomSpline = IsRandomSpline,
			IsChainedSpline = IsChainedSpline,
			IsLoop = IsLoop,
			IsFollowSplineDir = IsFollowSplineDir
		};
	}
}
