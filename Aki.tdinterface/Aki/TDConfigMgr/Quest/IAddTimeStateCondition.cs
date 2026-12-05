using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAddTimeStateCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.IAddTimeStateCondition? FbInstance;

	protected IAddTimeStateCondition_SetValue? PocoInterface;

	private IEntityStateCondition _ConditionCache;

	private bool _ConditionInited;

	public virtual IEntityStateCondition Condition
	{
		get
		{
			if (_ConditionInited)
			{
				return _ConditionCache;
			}
			_ConditionInited = true;
			if (FbInstance != null)
			{
				_ConditionCache = IEntityStateCondition.Create(FbInstance.Condition);
			}
			else
			{
				_ConditionCache = PocoInterface?.Condition;
			}
			return _ConditionCache;
		}
		set
		{
			GetOrCreatePoco().Condition = value;
			_ConditionInited = false;
		}
	}

	public virtual int AddTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AddTime;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AddTime;
		}
		set
		{
			GetOrCreatePoco().AddTime = value;
		}
	}

	private IAddTimeStateCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAddTimeStateCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAddTimeStateCondition_SetValue());
	}

	public static IAddTimeStateCondition Create(Aki.TDConfigMgr.Quest.Fb.IAddTimeStateCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAddTimeStateCondition
		{
			FbInstance = instance
		};
	}

	public static IAddTimeStateCondition CreateFromSetValue(IAddTimeStateCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAddTimeStateCondition
		{
			PocoInterface = value
		};
	}

	public IAddTimeStateCondition_SetValue ToSetValue()
	{
		return new IAddTimeStateCondition_SetValue
		{
			Condition = Condition,
			AddTime = AddTime
		};
	}
}
