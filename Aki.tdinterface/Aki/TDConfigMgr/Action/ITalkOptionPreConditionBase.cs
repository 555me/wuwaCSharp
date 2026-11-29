using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionPreConditionBase
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkOptionPreConditionBase? FbInstance;

	protected ITalkOptionPreConditionBase_SetValue? PocoInterface;

	public virtual ETalkOptionPreConditionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkOptionPreConditionType.PreOption;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkOptionPreConditionBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionPreConditionBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionPreConditionBase_SetValue());
	}

	public static ITalkOptionPreConditionBase Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionPreConditionBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionPreConditionBase
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionPreConditionBase CreateFromSetValue(ITalkOptionPreConditionBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionPreConditionBase
		{
			PocoInterface = value
		};
	}

	public ITalkOptionPreConditionBase_SetValue ToSetValue()
	{
		return new ITalkOptionPreConditionBase_SetValue
		{
			Type = Type
		};
	}
}
