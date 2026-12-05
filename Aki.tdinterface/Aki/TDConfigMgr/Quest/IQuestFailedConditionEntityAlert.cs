using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestFailedConditionEntityAlert
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestFailedConditionEntityAlert? FbInstance;

	protected IQuestFailedConditionEntityAlert_SetValue? PocoInterface;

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

	private IQuestFailedConditionEntityAlert_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestFailedConditionEntityAlert 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestFailedConditionEntityAlert_SetValue());
	}

	public static IQuestFailedConditionEntityAlert Create(Aki.TDConfigMgr.Quest.Fb.IQuestFailedConditionEntityAlert? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestFailedConditionEntityAlert
		{
			FbInstance = instance
		};
	}

	public static IQuestFailedConditionEntityAlert CreateFromSetValue(IQuestFailedConditionEntityAlert_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestFailedConditionEntityAlert
		{
			PocoInterface = value
		};
	}

	public IQuestFailedConditionEntityAlert_SetValue ToSetValue()
	{
		return new IQuestFailedConditionEntityAlert_SetValue
		{
			EntityIds = EntityIds
		};
	}
}
