using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseAirPassageMove : ICloseSplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseAirPassageMove? FbInstance;

	protected new ICloseAirPassageMove_SetValue? PocoInterface;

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

	private ICloseAirPassageMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseAirPassageMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseAirPassageMove_SetValue());
	}

	public static ICloseAirPassageMove Create(Aki.TDConfigMgr.Action.Fb.ICloseAirPassageMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseAirPassageMove
		{
			FbInstance = instance
		};
	}

	public static ICloseAirPassageMove CreateFromSetValue(ICloseAirPassageMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseAirPassageMove
		{
			PocoInterface = value
		};
	}

	public new ICloseAirPassageMove_SetValue ToSetValue()
	{
		return new ICloseAirPassageMove_SetValue
		{
			Type = Type,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity
		};
	}
}
