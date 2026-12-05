using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPathLineMove : ISplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.IPathLineMove? FbInstance;

	protected new IPathLineMove_SetValue? PocoInterface;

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

	public virtual IPathLineFacingType? FacingConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FacingConfig;
			}
			return PocoInterface?.FacingConfig;
		}
		set
		{
			GetOrCreatePoco().FacingConfig = value;
		}
	}

	public virtual string? SplineMoveConfigDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineMoveConfigDaPath;
			}
			return PocoInterface?.SplineMoveConfigDaPath;
		}
		set
		{
			GetOrCreatePoco().SplineMoveConfigDaPath = value;
		}
	}

	public virtual bool? IsAdaptiveClimbInput
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAdaptiveClimbInput;
			}
			return PocoInterface?.IsAdaptiveClimbInput;
		}
		set
		{
			GetOrCreatePoco().IsAdaptiveClimbInput = value;
		}
	}

	public virtual bool? IsDisableStopAnim
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsDisableStopAnim;
			}
			return PocoInterface?.IsDisableStopAnim;
		}
		set
		{
			GetOrCreatePoco().IsDisableStopAnim = value;
		}
	}

	public virtual bool? IsAllowEarlyExitClimb
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsAllowEarlyExitClimb;
			}
			return PocoInterface?.IsAllowEarlyExitClimb;
		}
		set
		{
			GetOrCreatePoco().IsAllowEarlyExitClimb = value;
		}
	}

	private IPathLineMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathLineMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathLineMove_SetValue());
	}

	public static IPathLineMove Create(Aki.TDConfigMgr.Action.Fb.IPathLineMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathLineMove
		{
			FbInstance = instance
		};
	}

	public static IPathLineMove CreateFromSetValue(IPathLineMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathLineMove
		{
			PocoInterface = value
		};
	}

	public new IPathLineMove_SetValue ToSetValue()
	{
		return new IPathLineMove_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance,
			FacingConfig = FacingConfig,
			SplineMoveConfigDaPath = SplineMoveConfigDaPath,
			IsAdaptiveClimbInput = IsAdaptiveClimbInput,
			IsDisableStopAnim = IsDisableStopAnim,
			IsAllowEarlyExitClimb = IsAllowEarlyExitClimb
		};
	}
}
