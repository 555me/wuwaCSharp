using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICloseAirWall : IToggleAirWallType
{
	protected new Aki.TDConfigMgr.Action.Fb.ICloseAirWall? FbInstance;

	protected new ICloseAirWall_SetValue? PocoInterface;

	public override EToggleAirWall Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EToggleAirWall.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICloseAirWall_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICloseAirWall 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICloseAirWall_SetValue());
	}

	public static ICloseAirWall Create(Aki.TDConfigMgr.Action.Fb.ICloseAirWall? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICloseAirWall
		{
			FbInstance = instance
		};
	}

	public static ICloseAirWall CreateFromSetValue(ICloseAirWall_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICloseAirWall
		{
			PocoInterface = value
		};
	}

	public new ICloseAirWall_SetValue ToSetValue()
	{
		return new ICloseAirWall_SetValue
		{
			Type = Type
		};
	}
}
