using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISplineMovePattern
{
	protected Aki.TDConfigMgr.Action.Fb.ISplineMovePattern? FbInstance;

	protected ISplineMovePattern_SetValue? PocoInterface;

	public virtual ESplineMovePattern Type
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

	public virtual float? MaxOffsetDistance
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

	public virtual bool? IsOneWay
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

	public virtual float? LayerVerticalLimit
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

	public virtual bool? DynamicGravity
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

	public virtual float? GravitySwitchAngularVelocity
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

	public virtual int? AutoExitDistance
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

	private ISplineMovePattern_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISplineMovePattern 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISplineMovePattern_SetValue());
	}

	public static ISplineMovePattern Create(Aki.TDConfigMgr.Action.Fb.ISplineMovePattern? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISplineMovePattern
		{
			FbInstance = instance
		};
	}

	public static ISplineMovePattern CreateFromSetValue(ISplineMovePattern_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISplineMovePattern
		{
			PocoInterface = value
		};
	}

	public ISplineMovePattern_SetValue ToSetValue()
	{
		return new ISplineMovePattern_SetValue
		{
			Type = Type,
			MaxOffsetDistance = MaxOffsetDistance,
			IsOneWay = IsOneWay,
			LayerVerticalLimit = LayerVerticalLimit,
			DynamicGravity = DynamicGravity,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity,
			AutoExitDistance = AutoExitDistance
		};
	}
}
