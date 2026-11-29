using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallWholeSpawnMode : IAirWallSpawnMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IAirWallWholeSpawnMode? FbInstance;

	protected new IAirWallWholeSpawnMode_SetValue? PocoInterface;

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

	public virtual IAirWallSpawnStyle SpawnStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpawnStyle;
			}
			return PocoInterface?.SpawnStyle;
		}
		set
		{
			GetOrCreatePoco().SpawnStyle = value;
		}
	}

	public virtual float Thickness
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Thickness;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Thickness;
		}
		set
		{
			GetOrCreatePoco().Thickness = value;
		}
	}

	public virtual float Height
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Height;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Height;
		}
		set
		{
			GetOrCreatePoco().Height = value;
		}
	}

	public virtual float Depth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Depth;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Depth;
		}
		set
		{
			GetOrCreatePoco().Depth = value;
		}
	}

	private IAirWallWholeSpawnMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirWallWholeSpawnMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallWholeSpawnMode_SetValue());
	}

	public static IAirWallWholeSpawnMode Create(Aki.TDConfigMgr.Component.Fb.IAirWallWholeSpawnMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallWholeSpawnMode
		{
			FbInstance = instance
		};
	}

	public static IAirWallWholeSpawnMode CreateFromSetValue(IAirWallWholeSpawnMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallWholeSpawnMode
		{
			PocoInterface = value
		};
	}

	public new IAirWallWholeSpawnMode_SetValue ToSetValue()
	{
		return new IAirWallWholeSpawnMode_SetValue
		{
			Type = Type,
			SpawnStyle = SpawnStyle,
			Thickness = Thickness,
			Height = Height,
			Depth = Depth
		};
	}
}
