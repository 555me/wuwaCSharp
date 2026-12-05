using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IConditions
{
	protected Aki.TDConfigMgr.Action.Fb.IConditions? FbInstance;

	protected IConditions_SetValue? PocoInterface;

	private List<ICondition> _ConditionsCache;

	private bool _ConditionsInited;

	public virtual string LogicOpType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LogicOpType;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.LogicOpType;
		}
		set
		{
			GetOrCreatePoco().LogicOpType = value;
		}
	}

	public virtual List<ICondition> Conditions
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
				List<Aki.TDConfigMgr.Action.Fb.ICondition> conditions = FbInstance.Conditions;
				if (conditions != null)
				{
					_ConditionsCache = new List<ICondition>(conditions.Count);
					for (int i = 0; i < conditions.Count; i++)
					{
						_ConditionsCache.Add(ICondition.Create(conditions[i]));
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

	private IConditions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConditions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConditions_SetValue());
	}

	public static IConditions Create(Aki.TDConfigMgr.Action.Fb.IConditions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConditions
		{
			FbInstance = instance
		};
	}

	public static IConditions CreateFromSetValue(IConditions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConditions
		{
			PocoInterface = value
		};
	}

	public IConditions_SetValue ToSetValue()
	{
		return new IConditions_SetValue
		{
			LogicOpType = LogicOpType,
			Conditions = Conditions
		};
	}
}
