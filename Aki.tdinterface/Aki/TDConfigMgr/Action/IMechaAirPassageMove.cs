using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMechaAirPassageMove : ISplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.IMechaAirPassageMove? FbInstance;

	protected new IMechaAirPassageMove_SetValue? PocoInterface;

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

	public virtual float ForwardAngleLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForwardAngleLimit;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ForwardAngleLimit;
		}
		set
		{
			GetOrCreatePoco().ForwardAngleLimit = value;
		}
	}

	public virtual string? ForwardAngleLimitCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForwardAngleLimitCurve;
			}
			return PocoInterface?.ForwardAngleLimitCurve;
		}
		set
		{
			GetOrCreatePoco().ForwardAngleLimitCurve = value;
		}
	}

	public virtual string InputCorrectionCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InputCorrectionCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.InputCorrectionCurve;
		}
		set
		{
			GetOrCreatePoco().InputCorrectionCurve = value;
		}
	}

	public virtual float? InputCorrectionBaseAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InputCorrectionBaseAngle;
			}
			return PocoInterface?.InputCorrectionBaseAngle;
		}
		set
		{
			GetOrCreatePoco().InputCorrectionBaseAngle = value;
		}
	}

	public virtual float? CorrectionPredictionDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CorrectionPredictionDistance;
			}
			return PocoInterface?.CorrectionPredictionDistance;
		}
		set
		{
			GetOrCreatePoco().CorrectionPredictionDistance = value;
		}
	}

	private IMechaAirPassageMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechaAirPassageMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechaAirPassageMove_SetValue());
	}

	public static IMechaAirPassageMove Create(Aki.TDConfigMgr.Action.Fb.IMechaAirPassageMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechaAirPassageMove
		{
			FbInstance = instance
		};
	}

	public static IMechaAirPassageMove CreateFromSetValue(IMechaAirPassageMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechaAirPassageMove
		{
			PocoInterface = value
		};
	}

	public new IMechaAirPassageMove_SetValue ToSetValue()
	{
		return new IMechaAirPassageMove_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance,
			ForwardAngleLimit = ForwardAngleLimit,
			ForwardAngleLimitCurve = ForwardAngleLimitCurve,
			InputCorrectionCurve = InputCorrectionCurve,
			InputCorrectionBaseAngle = InputCorrectionBaseAngle,
			CorrectionPredictionDistance = CorrectionPredictionDistance
		};
	}
}
