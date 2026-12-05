using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestFailedConditionEntityState
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestFailedConditionEntityState? FbInstance;

	protected IQuestFailedConditionEntityState_SetValue? PocoInterface;

	private List<IEntityStateCondition> _ConditionsCache;

	private bool _ConditionsInited;

	public virtual List<IEntityStateCondition> Conditions
	{
		get
		{
			if (_ConditionsInited)
			{
				return _ConditionsCache;
			}
			_ConditionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IEntityStateCondition> conditions = FbInstance.Conditions;
				if (conditions != null)
				{
					_ConditionsCache = new List<IEntityStateCondition>(conditions.Count);
					for (int i = 0; i < conditions.Count; i++)
					{
						_ConditionsCache.Add(IEntityStateCondition.Create(conditions[i]));
					}
				}
			}
			else
			{
				_ConditionsCache = PocoInterface?.Conditions;
			}
			return _ConditionsCache;
		}
		set
		{
			GetOrCreatePoco().Conditions = value;
			_ConditionsInited = false;
		}
	}

	private IQuestFailedConditionEntityState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestFailedConditionEntityState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestFailedConditionEntityState_SetValue());
	}

	public static IQuestFailedConditionEntityState Create(Aki.TDConfigMgr.Quest.Fb.IQuestFailedConditionEntityState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestFailedConditionEntityState
		{
			FbInstance = instance
		};
	}

	public static IQuestFailedConditionEntityState CreateFromSetValue(IQuestFailedConditionEntityState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestFailedConditionEntityState
		{
			PocoInterface = value
		};
	}

	public IQuestFailedConditionEntityState_SetValue ToSetValue()
	{
		return new IQuestFailedConditionEntityState_SetValue
		{
			Conditions = Conditions
		};
	}
}
