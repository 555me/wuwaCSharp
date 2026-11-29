using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletTypeAllCharacterAttack : IHitBulletType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitBulletTypeAllCharacterAttack? FbInstance;

	protected new IHitBulletTypeAllCharacterAttack_SetValue? PocoInterface;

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

	private IHitBulletTypeAllCharacterAttack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitBulletTypeAllCharacterAttack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletTypeAllCharacterAttack_SetValue());
	}

	public static IHitBulletTypeAllCharacterAttack Create(Aki.TDConfigMgr.Component.Fb.IHitBulletTypeAllCharacterAttack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletTypeAllCharacterAttack
		{
			FbInstance = instance
		};
	}

	public static IHitBulletTypeAllCharacterAttack CreateFromSetValue(IHitBulletTypeAllCharacterAttack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletTypeAllCharacterAttack
		{
			PocoInterface = value
		};
	}

	public new IHitBulletTypeAllCharacterAttack_SetValue ToSetValue()
	{
		return new IHitBulletTypeAllCharacterAttack_SetValue
		{
			Type = Type
		};
	}
}
