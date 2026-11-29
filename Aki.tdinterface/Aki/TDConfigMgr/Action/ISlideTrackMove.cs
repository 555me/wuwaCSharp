using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISlideTrackMove : ISplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.ISlideTrackMove? FbInstance;

	protected new ISlideTrackMove_SetValue? PocoInterface;

	public override ESplineMovePattern Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESplineMovePattern.PathLine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override float? MaxOffsetDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxOffsetDistance;
			}
			return PocoInterface?.MaxOffsetDistance;
		}
		set
		{
			GetOrCreatePoco().MaxOffsetDistance = value;
		}
	}

	public override bool? IsOneWay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsOneWay;
			}
			return PocoInterface?.IsOneWay;
		}
		set
		{
			GetOrCreatePoco().IsOneWay = value;
		}
	}

	public override float? LayerVerticalLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LayerVerticalLimit;
			}
			return PocoInterface?.LayerVerticalLimit;
		}
		set
		{
			GetOrCreatePoco().LayerVerticalLimit = value;
		}
	}

	public override bool? DynamicGravity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DynamicGravity;
			}
			return PocoInterface?.DynamicGravity;
		}
		set
		{
			GetOrCreatePoco().DynamicGravity = value;
		}
	}

	public override float? GravitySwitchAngularVelocity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GravitySwitchAngularVelocity;
			}
			return PocoInterface?.GravitySwitchAngularVelocity;
		}
		set
		{
			GetOrCreatePoco().GravitySwitchAngularVelocity = value;
		}
	}

	public override int? AutoExitDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoExitDistance;
			}
			return PocoInterface?.AutoExitDistance;
		}
		set
		{
			GetOrCreatePoco().AutoExitDistance = value;
		}
	}

	public virtual float DirectionAngleLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DirectionAngleLimit;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DirectionAngleLimit;
		}
		set
		{
			GetOrCreatePoco().DirectionAngleLimit = value;
		}
	}

	public virtual float EdgeLimitCurveFactor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EdgeLimitCurveFactor;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.EdgeLimitCurveFactor;
		}
		set
		{
			GetOrCreatePoco().EdgeLimitCurveFactor = value;
		}
	}

	private ISlideTrackMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISlideTrackMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISlideTrackMove_SetValue());
	}

	public static ISlideTrackMove Create(Aki.TDConfigMgr.Action.Fb.ISlideTrackMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISlideTrackMove
		{
			FbInstance = instance
		};
	}

	public static ISlideTrackMove CreateFromSetValue(ISlideTrackMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISlideTrackMove
		{
			PocoInterface = value
		};
	}

	public new ISlideTrackMove_SetValue ToSetValue()
	{
		return new ISlideTrackMove_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance,
			DirectionAngleLimit = DirectionAngleLimit,
			EdgeLimitCurveFactor = EdgeLimitCurveFactor
		};
	}
}
