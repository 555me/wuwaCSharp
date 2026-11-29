using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBulletCreateCondition
{
	protected Aki.TDConfigMgr.Component.Fb.IBulletCreateCondition? FbInstance;

	protected IBulletCreateCondition_SetValue? PocoInterface;

	public virtual EBulletCreateCondition Type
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

	private IBulletCreateCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBulletCreateCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBulletCreateCondition_SetValue());
	}

	public static IBulletCreateCondition Create(Aki.TDConfigMgr.Component.Fb.IBulletCreateCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBulletCreateCondition
		{
			FbInstance = instance
		};
	}

	public static IBulletCreateCondition CreateFromSetValue(IBulletCreateCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBulletCreateCondition
		{
			PocoInterface = value
		};
	}

	public IBulletCreateCondition_SetValue ToSetValue()
	{
		return new IBulletCreateCondition_SetValue
		{
			Type = Type,
			BulletId = BulletId
		};
	}
}
