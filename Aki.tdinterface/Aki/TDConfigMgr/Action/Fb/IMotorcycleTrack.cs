using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMotorcycleTrack : ISplineMovePattern
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMotorcycleTrack Instance;

	private IAutomaticDrive? _AutomaticDriveCache;

	private bool _AutomaticDriveInited;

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

	public virtual bool? DisableAutoForward
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.DisableAutoForward;
		}
	}

	public virtual float? LongitudinalAngleLimit
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.LongitudinalAngleLimit;
		}
	}

	public virtual float ForwardAngleLimit => Instance.ForwardAngleLimit;

	public virtual string? ForwardAngleLimitCurve => Instance.ForwardAngleLimitCurve;

	public virtual string InputCorrectionCurve => Instance.InputCorrectionCurve;

	public virtual float? InputCorrectionBaseAngle
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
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
			if ((Instance.NullMask & 0x200) == 0)
			{
				return null;
			}
			return Instance.CorrectionPredictionDistance;
		}
	}

	public virtual string AccelerationCorrectionCurve => Instance.AccelerationCorrectionCurve;

	public virtual IAutomaticDrive? AutomaticDrive
	{
		get
		{
			if (_AutomaticDriveInited)
			{
				return _AutomaticDriveCache;
			}
			_AutomaticDriveInited = true;
			_AutomaticDriveCache = IAutomaticDrive.Create(Instance.AutomaticDrive);
			return _AutomaticDriveCache;
		}
	}

	public static IMotorcycleTrack Create(Aki.UniverseEditor.Interface.Fbs.Action.IMotorcycleTrack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorcycleTrack
		{
			Instance = instance.Value
		};
	}
}
