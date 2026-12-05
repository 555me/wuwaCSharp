using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletType
{
	protected Aki.TDConfigMgr.Component.Fb.IHitBulletType? FbInstance;

	protected IHitBulletType_SetValue? PocoInterface;

	public virtual EHitBulletType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHitBulletType.OnlyDropAttack;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHitBulletType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitBulletType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletType_SetValue());
	}

	public static IHitBulletType Create(Aki.TDConfigMgr.Component.Fb.IHitBulletType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletType
		{
			FbInstance = instance
		};
	}

	public static IHitBulletType CreateFromSetValue(IHitBulletType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletType
		{
			PocoInterface = value
		};
	}

	public IHitBulletType_SetValue ToSetValue()
	{
		return new IHitBulletType_SetValue
		{
			Type = Type
		};
	}
}
