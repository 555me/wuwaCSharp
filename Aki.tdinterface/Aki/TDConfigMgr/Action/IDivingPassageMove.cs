using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDivingPassageMove : ISplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.IDivingPassageMove? FbInstance;

	protected new IDivingPassageMove_SetValue? PocoInterface;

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

	public virtual float Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual bool AutoForward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoForward;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.AutoForward;
		}
		set
		{
			GetOrCreatePoco().AutoForward = value;
		}
	}

	public virtual string CorrectionCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CorrectionCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CorrectionCurve;
		}
		set
		{
			GetOrCreatePoco().CorrectionCurve = value;
		}
	}

	private IDivingPassageMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IDivingPassageMove_SetValue());
	}

	public static IDivingPassageMove Create(Aki.TDConfigMgr.Action.Fb.IDivingPassageMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDivingPassageMove
		{
			FbInstance = instance
		};
	}

	public static IDivingPassageMove CreateFromSetValue(IDivingPassageMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDivingPassageMove
		{
			PocoInterface = value
		};
	}

	public new IDivingPassageMove_SetValue ToSetValue()
	{
		return new IDivingPassageMove_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance,
			Radius = Radius,
			AutoForward = AutoForward,
			CorrectionCurve = CorrectionCurve
		};
	}
}
