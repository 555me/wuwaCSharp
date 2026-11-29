using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletTypePlayerOrThrenodianAttack : IHitBulletType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitBulletTypePlayerOrThrenodianAttack? FbInstance;

	protected new IHitBulletTypePlayerOrThrenodianAttack_SetValue? PocoInterface;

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

	private IHitBulletTypePlayerOrThrenodianAttack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitBulletTypePlayerOrThrenodianAttack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletTypePlayerOrThrenodianAttack_SetValue());
	}

	public static IHitBulletTypePlayerOrThrenodianAttack Create(Aki.TDConfigMgr.Component.Fb.IHitBulletTypePlayerOrThrenodianAttack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletTypePlayerOrThrenodianAttack
		{
			FbInstance = instance
		};
	}

	public static IHitBulletTypePlayerOrThrenodianAttack CreateFromSetValue(IHitBulletTypePlayerOrThrenodianAttack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletTypePlayerOrThrenodianAttack
		{
			PocoInterface = value
		};
	}

	public new IHitBulletTypePlayerOrThrenodianAttack_SetValue ToSetValue()
	{
		return new IHitBulletTypePlayerOrThrenodianAttack_SetValue
		{
			Type = Type
		};
	}
}
