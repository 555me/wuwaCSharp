using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPetalGrabMove : ISplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.IPetalGrabMove? FbInstance;

	protected new IPetalGrabMove_SetValue? PocoInterface;

	private IPetalGrabMoveLinear _ControlTypeCache;

	private bool _ControlTypeInited;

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

	public virtual IPetalGrabMoveLinear ControlType
	{
		get
		{
			if (_ControlTypeInited)
			{
				return _ControlTypeCache;
			}
			_ControlTypeInited = true;
			if (FbInstance != null)
			{
				_ControlTypeCache = IPetalGrabMoveLinear.Create(FbInstance.ControlType);
			}
			else
			{
				_ControlTypeCache = PocoInterface?.ControlType;
			}
			return _ControlTypeCache;
		}
		set
		{
			GetOrCreatePoco().ControlType = value;
			_ControlTypeInited = false;
		}
	}

	private IPetalGrabMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPetalGrabMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPetalGrabMove_SetValue());
	}

	public static IPetalGrabMove Create(Aki.TDConfigMgr.Action.Fb.IPetalGrabMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPetalGrabMove
		{
			FbInstance = instance
		};
	}

	public static IPetalGrabMove CreateFromSetValue(IPetalGrabMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPetalGrabMove
		{
			PocoInterface = value
		};
	}

	public new IPetalGrabMove_SetValue ToSetValue()
	{
		return new IPetalGrabMove_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance,
			ControlType = ControlType
		};
	}
}
