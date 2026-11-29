using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletTypeOnlyDropAttack : IHitBulletType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitBulletTypeOnlyDropAttack? FbInstance;

	protected new IHitBulletTypeOnlyDropAttack_SetValue? PocoInterface;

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

	private IHitBulletTypeOnlyDropAttack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitBulletTypeOnlyDropAttack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletTypeOnlyDropAttack_SetValue());
	}

	public static IHitBulletTypeOnlyDropAttack Create(Aki.TDConfigMgr.Component.Fb.IHitBulletTypeOnlyDropAttack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletTypeOnlyDropAttack
		{
			FbInstance = instance
		};
	}

	public static IHitBulletTypeOnlyDropAttack CreateFromSetValue(IHitBulletTypeOnlyDropAttack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletTypeOnlyDropAttack
		{
			PocoInterface = value
		};
	}

	public new IHitBulletTypeOnlyDropAttack_SetValue ToSetValue()
	{
		return new IHitBulletTypeOnlyDropAttack_SetValue
		{
			Type = Type
		};
	}
}
