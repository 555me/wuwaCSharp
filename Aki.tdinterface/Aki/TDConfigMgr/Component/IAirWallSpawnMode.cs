using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallSpawnMode
{
	protected Aki.TDConfigMgr.Component.Fb.IAirWallSpawnMode? FbInstance;

	protected IAirWallSpawnMode_SetValue? PocoInterface;

	public virtual EAirWallSpawnMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAirWallSpawnMode.Whole;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAirWallSpawnMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirWallSpawnMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallSpawnMode_SetValue());
	}

	public static IAirWallSpawnMode Create(Aki.TDConfigMgr.Component.Fb.IAirWallSpawnMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallSpawnMode
		{
			FbInstance = instance
		};
	}

	public static IAirWallSpawnMode CreateFromSetValue(IAirWallSpawnMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallSpawnMode
		{
			PocoInterface = value
		};
	}

	public IAirWallSpawnMode_SetValue ToSetValue()
	{
		return new IAirWallSpawnMode_SetValue
		{
			Type = Type
		};
	}
}
