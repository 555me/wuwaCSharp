using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseSlideTrackMove : ICloseSplineMovePattern
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseSlideTrackMove? FbInstance;

	protected new ICloseSlideTrackMove_SetValue? PocoInterface;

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

	private ICloseSlideTrackMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseSlideTrackMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseSlideTrackMove_SetValue());
	}

	public static ICloseSlideTrackMove Create(Aki.TDConfigMgr.Action.Fb.ICloseSlideTrackMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseSlideTrackMove
		{
			FbInstance = instance
		};
	}

	public static ICloseSlideTrackMove CreateFromSetValue(ICloseSlideTrackMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseSlideTrackMove
		{
			PocoInterface = value
		};
	}

	public new ICloseSlideTrackMove_SetValue ToSetValue()
	{
		return new ICloseSlideTrackMove_SetValue
		{
			Type = Type,
			GravitySwitchAngularVelocity = GravitySwitchAngularVelocity
		};
	}
}
