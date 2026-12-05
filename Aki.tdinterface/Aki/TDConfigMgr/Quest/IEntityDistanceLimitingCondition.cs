using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEntityDistanceLimitingCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.IEntityDistanceLimitingCondition? FbInstance;

	protected IEntityDistanceLimitingCondition_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual float MaxDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxDistance;
		}
		set
		{
			GetOrCreatePoco().MaxDistance = value;
		}
	}

	public virtual float OverMaxCountdown
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OverMaxCountdown;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.OverMaxCountdown;
		}
		set
		{
			GetOrCreatePoco().OverMaxCountdown = value;
		}
	}

	private IEntityDistanceLimitingCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityDistanceLimitingCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityDistanceLimitingCondition_SetValue());
	}

	public static IEntityDistanceLimitingCondition Create(Aki.TDConfigMgr.Quest.Fb.IEntityDistanceLimitingCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityDistanceLimitingCondition
		{
			FbInstance = instance
		};
	}

	public static IEntityDistanceLimitingCondition CreateFromSetValue(IEntityDistanceLimitingCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityDistanceLimitingCondition
		{
			PocoInterface = value
		};
	}

	public IEntityDistanceLimitingCondition_SetValue ToSetValue()
	{
		return new IEntityDistanceLimitingCondition_SetValue
		{
			EntityId = EntityId,
			MaxDistance = MaxDistance,
			OverMaxCountdown = OverMaxCountdown
		};
	}
}
