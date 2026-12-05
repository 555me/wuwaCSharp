using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechaAirPassageMove : ISplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechaAirPassageMove Instance;

	public override ESplineMovePattern Type => (ESplineMovePattern)Instance.Type;

	public override float? MaxOffsetDistance
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.MaxOffsetDistance;
		}
	}

	public override bool? IsOneWay
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsOneWay;
		}
	}

	public override float? LayerVerticalLimit
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.LayerVerticalLimit;
		}
	}

	public override bool? DynamicGravity
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.DynamicGravity;
		}
	}

	public override float? GravitySwitchAngularVelocity
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.GravitySwitchAngularVelocity;
		}
	}

	public override int? AutoExitDistance
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.AutoExitDistance;
		}
	}

	public virtual float ForwardAngleLimit => Instance.ForwardAngleLimit;

	public virtual string? ForwardAngleLimitCurve => Instance.ForwardAngleLimitCurve;

	public virtual string InputCorrectionCurve => Instance.InputCorrectionCurve;

	public virtual float? InputCorrectionBaseAngle
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.InputCorrectionBaseAngle;
		}
	}

	public virtual float? CorrectionPredictionDistance
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.CorrectionPredictionDistance;
		}
	}

	public static IMechaAirPassageMove Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechaAirPassageMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechaAirPassageMove
		{
			Instance = instance.Value
		};
	}
}
