using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitBulletTypeFixedBulletId : IHitBulletType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitBulletTypeFixedBulletId? FbInstance;

	protected new IHitBulletTypeFixedBulletId_SetValue? PocoInterface;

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

	public virtual List<long> BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			return PocoInterface?.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
		}
	}

	public virtual bool? PlayerAttack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerAttack;
			}
			return PocoInterface?.PlayerAttack;
		}
		set
		{
			GetOrCreatePoco().PlayerAttack = value;
		}
	}

	private IHitBulletTypeFixedBulletId_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitBulletTypeFixedBulletId 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitBulletTypeFixedBulletId_SetValue());
	}

	public static IHitBulletTypeFixedBulletId Create(Aki.TDConfigMgr.Component.Fb.IHitBulletTypeFixedBulletId? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitBulletTypeFixedBulletId
		{
			FbInstance = instance
		};
	}

	public static IHitBulletTypeFixedBulletId CreateFromSetValue(IHitBulletTypeFixedBulletId_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitBulletTypeFixedBulletId
		{
			PocoInterface = value
		};
	}

	public new IHitBulletTypeFixedBulletId_SetValue ToSetValue()
	{
		return new IHitBulletTypeFixedBulletId_SetValue
		{
			Type = Type,
			BulletId = BulletId,
			PlayerAttack = PlayerAttack
		};
	}
}
