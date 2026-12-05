using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseMotorcycleTrackMove : ICloseSplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseMotorcycleTrackMove? FbInstance;

	protected new ICloseMotorcycleTrackMove_SetValue? PocoInterface;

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

	private ICloseMotorcycleTrackMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseMotorcycleTrackMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseMotorcycleTrackMove_SetValue());
	}

	public static ICloseMotorcycleTrackMove Create(Aki.TDConfigMgr.Action.Fb.ICloseMotorcycleTrackMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseMotorcycleTrackMove
		{
			FbInstance = instance
		};
	}

	public static ICloseMotorcycleTrackMove CreateFromSetValue(ICloseMotorcycleTrackMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseMotorcycleTrackMove
		{
			PocoInterface = value
		};
	}

	public new ICloseMotorcycleTrackMove_SetValue ToSetValue()
	{
		return new ICloseMotorcycleTrackMove_SetValue
		{
			Type = Type,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity
		};
	}
}
