using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletTypePlayerAttack : IHitBulletType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitBulletTypePlayerAttack? FbInstance;

	protected new IHitBulletTypePlayerAttack_SetValue? PocoInterface;

	public override EHitBulletType Type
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

	private IHitBulletTypePlayerAttack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitBulletTypePlayerAttack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletTypePlayerAttack_SetValue());
	}

	public static IHitBulletTypePlayerAttack Create(Aki.TDConfigMgr.Component.Fb.IHitBulletTypePlayerAttack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletTypePlayerAttack
		{
			FbInstance = instance
		};
	}

	public static IHitBulletTypePlayerAttack CreateFromSetValue(IHitBulletTypePlayerAttack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletTypePlayerAttack
		{
			PocoInterface = value
		};
	}

	public new IHitBulletTypePlayerAttack_SetValue ToSetValue()
	{
		return new IHitBulletTypePlayerAttack_SetValue
		{
			Type = Type
		};
	}
}
