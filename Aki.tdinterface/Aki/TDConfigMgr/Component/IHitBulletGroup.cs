using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletGroup
{
	protected Aki.TDConfigMgr.Component.Fb.IHitBulletGroup? FbInstance;

	protected IHitBulletGroup_SetValue? PocoInterface;

	public virtual bool MatchAny
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MatchAny;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.MatchAny;
		}
		set
		{
			GetOrCreatePoco().MatchAny = value;
		}
	}

	public virtual List<IHitBulletType> HitBullets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitBullets;
			}
			return PocoInterface?.HitBullets;
		}
		set
		{
			GetOrCreatePoco().HitBullets = value;
		}
	}

	private IHitBulletGroup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitBulletGroup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletGroup_SetValue());
	}

	public static IHitBulletGroup Create(Aki.TDConfigMgr.Component.Fb.IHitBulletGroup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletGroup
		{
			FbInstance = instance
		};
	}

	public static IHitBulletGroup CreateFromSetValue(IHitBulletGroup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletGroup
		{
			PocoInterface = value
		};
	}

	public IHitBulletGroup_SetValue ToSetValue()
	{
		return new IHitBulletGroup_SetValue
		{
			MatchAny = MatchAny,
			HitBullets = HitBullets
		};
	}
}
