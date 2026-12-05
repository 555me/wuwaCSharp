using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAirWallCover
{
	protected Aki.TDConfigMgr.Component.Fb.IAirWallCover? FbInstance;

	protected IAirWallCover_SetValue? PocoInterface;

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

	private IAirWallCover_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAirWallCover 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAirWallCover_SetValue());
	}

	public static IAirWallCover Create(Aki.TDConfigMgr.Component.Fb.IAirWallCover? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAirWallCover
		{
			FbInstance = instance
		};
	}

	public static IAirWallCover CreateFromSetValue(IAirWallCover_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAirWallCover
		{
			PocoInterface = value
		};
	}

	public IAirWallCover_SetValue ToSetValue()
	{
		return new IAirWallCover_SetValue
		{
			Height = Height
		};
	}
}
