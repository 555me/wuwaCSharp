using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnHitCondition : IBulletCreateCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IOnHitCondition? FbInstance;

	protected new IOnHitCondition_SetValue? PocoInterface;

	public override EBulletCreateCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBulletCreateCondition.OnHit;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override long BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			if (PocoInterface == null)
			{
				return 0L;
			}
			return PocoInterface.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
		}
	}

	private IOnHitCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnHitCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnHitCondition_SetValue());
	}

	public static IOnHitCondition Create(Aki.TDConfigMgr.Component.Fb.IOnHitCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnHitCondition
		{
			FbInstance = instance
		};
	}

	public static IOnHitCondition CreateFromSetValue(IOnHitCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnHitCondition
		{
			PocoInterface = value
		};
	}

	public new IOnHitCondition_SetValue ToSetValue()
	{
		return new IOnHitCondition_SetValue
		{
			Type = Type,
			BulletId = BulletId
		};
	}
}
