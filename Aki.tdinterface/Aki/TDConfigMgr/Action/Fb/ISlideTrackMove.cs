using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISlideTrackMove : ISplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISlideTrackMove Instance;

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

	public virtual float DirectionAngleLimit => Instance.DirectionAngleLimit;

	public virtual float EdgeLimitCurveFactor => Instance.EdgeLimitCurveFactor;

	public static ISlideTrackMove Create(Aki.UniverseEditor.Interface.Fbs.Action.ISlideTrackMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISlideTrackMove
		{
			Instance = instance.Value
		};
	}
}
