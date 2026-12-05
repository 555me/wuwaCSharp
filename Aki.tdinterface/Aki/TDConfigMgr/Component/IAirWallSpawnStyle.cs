using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallSpawnStyle
{
	protected Aki.TDConfigMgr.Component.Fb.IAirWallSpawnStyle? FbInstance;

	protected IAirWallSpawnStyle_SetValue? PocoInterface;

	public virtual EAirWallSpawnStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAirWallSpawnStyle.AlongSpline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAirWallSpawnStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirWallSpawnStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallSpawnStyle_SetValue());
	}

	public static IAirWallSpawnStyle Create(Aki.TDConfigMgr.Component.Fb.IAirWallSpawnStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallSpawnStyle
		{
			FbInstance = instance
		};
	}

	public static IAirWallSpawnStyle CreateFromSetValue(IAirWallSpawnStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallSpawnStyle
		{
			PocoInterface = value
		};
	}

	public IAirWallSpawnStyle_SetValue ToSetValue()
	{
		return new IAirWallSpawnStyle_SetValue
		{
			Type = Type
		};
	}
}
