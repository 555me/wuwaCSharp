using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAirPassageMove : ISplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.IAirPassageMove? FbInstance;

	protected new IAirPassageMove_SetValue? PocoInterface;

	private IAirPassageMoveLimit _LimitCache;

	private bool _LimitInited;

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

	public virtual IAirPassageMoveLimit? Limit
	{
		get
		{
			if (_LimitInited)
			{
				return _LimitCache;
			}
			_LimitInited = true;
			if (FbInstance != null)
			{
				_LimitCache = IAirPassageMoveLimit.Create(FbInstance.Limit);
			}
			else
			{
				_LimitCache = PocoInterface?.Limit;
			}
			return _LimitCache;
		}
		set
		{
			GetOrCreatePoco().Limit = value;
			_LimitInited = false;
		}
	}

	private IAirPassageMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirPassageMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirPassageMove_SetValue());
	}

	public static IAirPassageMove Create(Aki.TDConfigMgr.Action.Fb.IAirPassageMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirPassageMove
		{
			FbInstance = instance
		};
	}

	public static IAirPassageMove CreateFromSetValue(IAirPassageMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirPassageMove
		{
			PocoInterface = value
		};
	}

	public new IAirPassageMove_SetValue ToSetValue()
	{
		return new IAirPassageMove_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance,
			Limit = Limit
		};
	}
}
