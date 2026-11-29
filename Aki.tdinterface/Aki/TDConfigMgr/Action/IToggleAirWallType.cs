using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IToggleAirWallType
{
	protected Aki.TDConfigMgr.Action.Fb.IToggleAirWallType? FbInstance;

	protected IToggleAirWallType_SetValue? PocoInterface;

	public virtual EToggleAirWall Type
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

	private IToggleAirWallType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IToggleAirWallType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IToggleAirWallType_SetValue());
	}

	public static IToggleAirWallType Create(Aki.TDConfigMgr.Action.Fb.IToggleAirWallType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IToggleAirWallType
		{
			FbInstance = instance
		};
	}

	public static IToggleAirWallType CreateFromSetValue(IToggleAirWallType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IToggleAirWallType
		{
			PocoInterface = value
		};
	}

	public IToggleAirWallType_SetValue ToSetValue()
	{
		return new IToggleAirWallType_SetValue
		{
			Type = Type
		};
	}
}
