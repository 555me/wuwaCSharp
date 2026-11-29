using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ISneakPlayCondition
{
	protected Aki.TDConfigMgr.Quest.Fb.ISneakPlayCondition? FbInstance;

	protected ISneakPlayCondition_SetValue? PocoInterface;

	public virtual int Time
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Time;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Time;
		}
		set
		{
			GetOrCreatePoco().Time = value;
		}
	}

	private ISneakPlayCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISneakPlayCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISneakPlayCondition_SetValue());
	}

	public static ISneakPlayCondition Create(Aki.TDConfigMgr.Quest.Fb.ISneakPlayCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISneakPlayCondition
		{
			FbInstance = instance
		};
	}

	public static ISneakPlayCondition CreateFromSetValue(ISneakPlayCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISneakPlayCondition
		{
			PocoInterface = value
		};
	}

	public ISneakPlayCondition_SetValue ToSetValue()
	{
		return new ISneakPlayCondition_SetValue
		{
			Time = Time
		};
	}
}
