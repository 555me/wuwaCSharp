using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnMatchingCondition : IBulletCreateCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IOnMatchingCondition? FbInstance;

	protected new IOnMatchingCondition_SetValue? PocoInterface;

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

	private IOnMatchingCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnMatchingCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnMatchingCondition_SetValue());
	}

	public static IOnMatchingCondition Create(Aki.TDConfigMgr.Component.Fb.IOnMatchingCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnMatchingCondition
		{
			FbInstance = instance
		};
	}

	public static IOnMatchingCondition CreateFromSetValue(IOnMatchingCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnMatchingCondition
		{
			PocoInterface = value
		};
	}

	public new IOnMatchingCondition_SetValue ToSetValue()
	{
		return new IOnMatchingCondition_SetValue
		{
			Type = Type,
			BulletId = BulletId
		};
	}
}
