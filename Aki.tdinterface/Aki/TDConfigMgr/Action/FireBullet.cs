using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FireBullet : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FireBullet? FbInstance;

	protected FireBullet_SetValue? PocoInterface;

	public virtual IFireBulletType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			return PocoInterface?.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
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

	private FireBullet_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new FireBullet_SetValue());
	}

	public static FireBullet Create(Aki.TDConfigMgr.Action.Fb.FireBullet? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FireBullet
		{
			FbInstance = instance
		};
	}

	public static FireBullet CreateFromSetValue(FireBullet_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FireBullet
		{
			PocoInterface = value
		};
	}

	public FireBullet_SetValue ToSetValue()
	{
		return new FireBullet_SetValue
		{
			Type = Type,
			Launcher = Launcher
		};
	}
}
