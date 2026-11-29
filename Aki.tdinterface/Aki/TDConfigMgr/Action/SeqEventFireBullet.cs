using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SeqEventFireBullet : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SeqEventFireBullet? FbInstance;

	protected SeqEventFireBullet_SetValue? PocoInterface;

	public virtual long BulletId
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

	private SeqEventFireBullet_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SeqEventFireBullet 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SeqEventFireBullet_SetValue());
	}

	public static SeqEventFireBullet Create(Aki.TDConfigMgr.Action.Fb.SeqEventFireBullet? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SeqEventFireBullet
		{
			FbInstance = instance
		};
	}

	public static SeqEventFireBullet CreateFromSetValue(SeqEventFireBullet_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SeqEventFireBullet
		{
			PocoInterface = value
		};
	}

	public SeqEventFireBullet_SetValue ToSetValue()
	{
		return new SeqEventFireBullet_SetValue
		{
			BulletId = BulletId
		};
	}
}
