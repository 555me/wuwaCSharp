using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseRacingTrackMove : ICloseSplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseRacingTrackMove? FbInstance;

	protected new ICloseRacingTrackMove_SetValue? PocoInterface;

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

	private ICloseRacingTrackMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseRacingTrackMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseRacingTrackMove_SetValue());
	}

	public static ICloseRacingTrackMove Create(Aki.TDConfigMgr.Action.Fb.ICloseRacingTrackMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseRacingTrackMove
		{
			FbInstance = instance
		};
	}

	public static ICloseRacingTrackMove CreateFromSetValue(ICloseRacingTrackMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseRacingTrackMove
		{
			PocoInterface = value
		};
	}

	public new ICloseRacingTrackMove_SetValue ToSetValue()
	{
		return new ICloseRacingTrackMove_SetValue
		{
			Type = Type,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity
		};
	}
}
