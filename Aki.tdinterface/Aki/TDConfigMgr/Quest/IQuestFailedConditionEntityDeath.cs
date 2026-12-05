using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestFailedConditionEntityDeath
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestFailedConditionEntityDeath? FbInstance;

	protected IQuestFailedConditionEntityDeath_SetValue? PocoInterface;

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private IQuestFailedConditionEntityDeath_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestFailedConditionEntityDeath 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestFailedConditionEntityDeath_SetValue());
	}

	public static IQuestFailedConditionEntityDeath Create(Aki.TDConfigMgr.Quest.Fb.IQuestFailedConditionEntityDeath? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestFailedConditionEntityDeath
		{
			FbInstance = instance
		};
	}

	public static IQuestFailedConditionEntityDeath CreateFromSetValue(IQuestFailedConditionEntityDeath_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestFailedConditionEntityDeath
		{
			PocoInterface = value
		};
	}

	public IQuestFailedConditionEntityDeath_SetValue ToSetValue()
	{
		return new IQuestFailedConditionEntityDeath_SetValue
		{
			EntityIds = EntityIds
		};
	}
}
