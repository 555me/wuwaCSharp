using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestUnlockDelayTime
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestUnlockDelayTime? FbInstance;

	protected IQuestUnlockDelayTime_SetValue? PocoInterface;

	public virtual int Day
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Day;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Day;
		}
		set
		{
			GetOrCreatePoco().Day = value;
		}
	}

	public virtual int Hour
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Hour;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Hour;
		}
		set
		{
			GetOrCreatePoco().Hour = value;
		}
	}

	public virtual int Minute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Minute;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Minute;
		}
		set
		{
			GetOrCreatePoco().Minute = value;
		}
	}

	private IQuestUnlockDelayTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestUnlockDelayTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestUnlockDelayTime_SetValue());
	}

	public static IQuestUnlockDelayTime Create(Aki.TDConfigMgr.Quest.Fb.IQuestUnlockDelayTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestUnlockDelayTime
		{
			FbInstance = instance
		};
	}

	public static IQuestUnlockDelayTime CreateFromSetValue(IQuestUnlockDelayTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestUnlockDelayTime
		{
			PocoInterface = value
		};
	}

	public IQuestUnlockDelayTime_SetValue ToSetValue()
	{
		return new IQuestUnlockDelayTime_SetValue
		{
			Day = Day,
			Hour = Hour,
			Minute = Minute
		};
	}
}
