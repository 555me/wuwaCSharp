using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IEntityStateCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.IEntityStateCondition? FbInstance;

	protected IEntityStateCondition_SetValue? PocoInterface;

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

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private IEntityStateCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityStateCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityStateCondition_SetValue());
	}

	public static IEntityStateCondition Create(Aki.TDConfigMgr.Quest.Fb.IEntityStateCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityStateCondition
		{
			FbInstance = instance
		};
	}

	public static IEntityStateCondition CreateFromSetValue(IEntityStateCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityStateCondition
		{
			PocoInterface = value
		};
	}

	public IEntityStateCondition_SetValue ToSetValue()
	{
		return new IEntityStateCondition_SetValue
		{
			EntityId = EntityId,
			State = State
		};
	}
}
