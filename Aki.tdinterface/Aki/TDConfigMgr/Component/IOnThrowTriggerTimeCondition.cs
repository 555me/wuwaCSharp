using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnThrowTriggerTimeCondition : IBulletCreateCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IOnThrowTriggerTimeCondition? FbInstance;

	protected new IOnThrowTriggerTimeCondition_SetValue? PocoInterface;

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

	public virtual float TriggerTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.TriggerTime;
		}
		set
		{
			GetOrCreatePoco().TriggerTime = value;
		}
	}

	private IOnThrowTriggerTimeCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnThrowTriggerTimeCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnThrowTriggerTimeCondition_SetValue());
	}

	public static IOnThrowTriggerTimeCondition Create(Aki.TDConfigMgr.Component.Fb.IOnThrowTriggerTimeCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnThrowTriggerTimeCondition
		{
			FbInstance = instance
		};
	}

	public static IOnThrowTriggerTimeCondition CreateFromSetValue(IOnThrowTriggerTimeCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnThrowTriggerTimeCondition
		{
			PocoInterface = value
		};
	}

	public new IOnThrowTriggerTimeCondition_SetValue ToSetValue()
	{
		return new IOnThrowTriggerTimeCondition_SetValue
		{
			Type = Type,
			BulletId = BulletId,
			TriggerTime = TriggerTime
		};
	}
}
