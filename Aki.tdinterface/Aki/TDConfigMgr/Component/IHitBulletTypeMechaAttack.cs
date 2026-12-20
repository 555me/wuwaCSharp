using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletTypeMechaAttack : IHitBulletType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitBulletTypeMechaAttack? FbInstance;

	protected new IHitBulletTypeMechaAttack_SetValue? PocoInterface;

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

	private IHitBulletTypeMechaAttack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletTypeMechaAttack_SetValue());
	}

	public static IHitBulletTypeMechaAttack Create(Aki.TDConfigMgr.Component.Fb.IHitBulletTypeMechaAttack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletTypeMechaAttack
		{
			FbInstance = instance
		};
	}

	public static IHitBulletTypeMechaAttack CreateFromSetValue(IHitBulletTypeMechaAttack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletTypeMechaAttack
		{
			PocoInterface = value
		};
	}

	public new IHitBulletTypeMechaAttack_SetValue ToSetValue()
	{
		return new IHitBulletTypeMechaAttack_SetValue
		{
			Type = Type
		};
	}
}
