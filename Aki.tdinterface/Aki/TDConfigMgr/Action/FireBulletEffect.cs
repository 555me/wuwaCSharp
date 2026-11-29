using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FireBulletEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FireBulletEffect? FbInstance;

	protected FireBulletEffect_SetValue? PocoInterface;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual int X
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.X;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.X;
		}
		set
		{
			GetOrCreatePoco().X = value;
		}
	}

	public virtual int Y
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Y;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Y;
		}
		set
		{
			GetOrCreatePoco().Y = value;
		}
	}

	public virtual int Z
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Z;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Z;
		}
		set
		{
			GetOrCreatePoco().Z = value;
		}
	}

	public virtual EBulletLauncher? Launcher
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Launcher;
			}
			return PocoInterface?.Launcher;
		}
		set
		{
			GetOrCreatePoco().Launcher = value;
		}
	}

	private FireBulletEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FireBulletEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FireBulletEffect_SetValue());
	}

	public static FireBulletEffect Create(Aki.TDConfigMgr.Action.Fb.FireBulletEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FireBulletEffect
		{
			FbInstance = instance
		};
	}

	public static FireBulletEffect CreateFromSetValue(FireBulletEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FireBulletEffect
		{
			PocoInterface = value
		};
	}

	public FireBulletEffect_SetValue ToSetValue()
	{
		return new FireBulletEffect_SetValue
		{
			Id = Id,
			X = X,
			Y = Y,
			Z = Z,
			Launcher = Launcher
		};
	}
}
