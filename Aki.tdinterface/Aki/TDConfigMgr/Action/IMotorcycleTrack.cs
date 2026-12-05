using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMotorcycleTrack : ISplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.IMotorcycleTrack? FbInstance;

	protected new IMotorcycleTrack_SetValue? PocoInterface;

	private IAutomaticDrive _AutomaticDriveCache;

	private bool _AutomaticDriveInited;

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

	public virtual bool? DisableAutoForward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableAutoForward;
			}
			return PocoInterface?.DisableAutoForward;
		}
		set
		{
			GetOrCreatePoco().DisableAutoForward = value;
		}
	}

	public virtual float? LongitudinalAngleLimit
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LongitudinalAngleLimit;
			}
			return PocoInterface?.LongitudinalAngleLimit;
		}
		set
		{
			GetOrCreatePoco().LongitudinalAngleLimit = value;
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

	public virtual string AccelerationCorrectionCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AccelerationCorrectionCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.AccelerationCorrectionCurve;
		}
		set
		{
			GetOrCreatePoco().AccelerationCorrectionCurve = value;
		}
	}

	public virtual IAutomaticDrive? AutomaticDrive
	{
		get
		{
			if (_AutomaticDriveInited)
			{
				return _AutomaticDriveCache;
			}
			_AutomaticDriveInited = true;
			if (FbInstance != null)
			{
				_AutomaticDriveCache = IAutomaticDrive.Create(FbInstance.AutomaticDrive);
			}
			else
			{
				_AutomaticDriveCache = PocoInterface?.AutomaticDrive;
			}
			return _AutomaticDriveCache;
		}
		set
		{
			GetOrCreatePoco().AutomaticDrive = value;
			_AutomaticDriveInited = false;
		}
	}

	private IMotorcycleTrack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorcycleTrack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorcycleTrack_SetValue());
	}

	public static IMotorcycleTrack Create(Aki.TDConfigMgr.Action.Fb.IMotorcycleTrack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorcycleTrack
		{
			FbInstance = instance
		};
	}

	public static IMotorcycleTrack CreateFromSetValue(IMotorcycleTrack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorcycleTrack
		{
			PocoInterface = value
		};
	}

	public new IMotorcycleTrack_SetValue ToSetValue()
	{
		return new IMotorcycleTrack_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance,
			DisableAutoForward = DisableAutoForward,
			LongitudinalAngleLimit = LongitudinalAngleLimit,
			ForwardAngleLimit = ForwardAngleLimit,
			ForwardAngleLimitCurve = ForwardAngleLimitCurve,
			InputCorrectionCurve = InputCorrectionCurve,
			InputCorrectionBaseAngle = InputCorrectionBaseAngle,
			CorrectionPredictionDistance = CorrectionPredictionDistance,
			AccelerationCorrectionCurve = AccelerationCorrectionCurve,
			AutomaticDrive = AutomaticDrive
		};
	}
}
