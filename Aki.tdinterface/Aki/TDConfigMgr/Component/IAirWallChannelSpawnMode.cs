using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallChannelSpawnMode : IAirWallSpawnMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IAirWallChannelSpawnMode? FbInstance;

	protected new IAirWallChannelSpawnMode_SetValue? PocoInterface;

	private IAirWallCirclePipeStyle _SpawnStyleCache;

	private bool _SpawnStyleInited;

	public override EAirWallSpawnMode Type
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

	public virtual IAirWallCirclePipeStyle SpawnStyle
	{
		get
		{
			if (_SpawnStyleInited)
			{
				return _SpawnStyleCache;
			}
			_SpawnStyleInited = true;
			if (FbInstance != null)
			{
				_SpawnStyleCache = IAirWallCirclePipeStyle.Create(FbInstance.SpawnStyle);
			}
			else
			{
				_SpawnStyleCache = PocoInterface?.SpawnStyle;
			}
			return _SpawnStyleCache;
		}
		set
		{
			GetOrCreatePoco().SpawnStyle = value;
			_SpawnStyleInited = false;
		}
	}

	private IAirWallChannelSpawnMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallChannelSpawnMode_SetValue());
	}

	public static IAirWallChannelSpawnMode Create(Aki.TDConfigMgr.Component.Fb.IAirWallChannelSpawnMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallChannelSpawnMode
		{
			FbInstance = instance
		};
	}

	public static IAirWallChannelSpawnMode CreateFromSetValue(IAirWallChannelSpawnMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallChannelSpawnMode
		{
			PocoInterface = value
		};
	}

	public new IAirWallChannelSpawnMode_SetValue ToSetValue()
	{
		return new IAirWallChannelSpawnMode_SetValue
		{
			Type = Type,
			SpawnStyle = SpawnStyle
		};
	}
}
