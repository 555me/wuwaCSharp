using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleTimeLeft : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleTimeLeft? FbInstance;

	protected new IQuestScheduleTimeLeft_SetValue? PocoInterface;

	public override EQuestScheduleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EQuestScheduleType.None;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ETimerType TimerType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimerType;
			}
			if (PocoInterface == null)
			{
				return ETimerType.CountDownChallenge;
			}
			return PocoInterface.TimerType;
		}
		set
		{
			GetOrCreatePoco().TimerType = value;
		}
	}

	public virtual int TimeLeft
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeLeft;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TimeLeft;
		}
		set
		{
			GetOrCreatePoco().TimeLeft = value;
		}
	}

	public virtual ETimeLeftIconType IconType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IconType;
			}
			if (PocoInterface == null)
			{
				return ETimeLeftIconType.AkiWorld;
			}
			return PocoInterface.IconType;
		}
		set
		{
			GetOrCreatePoco().IconType = value;
		}
	}

	public virtual bool? ShowTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowTime;
			}
			return PocoInterface?.ShowTime;
		}
		set
		{
			GetOrCreatePoco().ShowTime = value;
		}
	}

	private IQuestScheduleTimeLeft_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleTimeLeft 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleTimeLeft_SetValue());
	}

	public static IQuestScheduleTimeLeft Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleTimeLeft? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleTimeLeft
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleTimeLeft CreateFromSetValue(IQuestScheduleTimeLeft_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleTimeLeft
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleTimeLeft_SetValue ToSetValue()
	{
		return new IQuestScheduleTimeLeft_SetValue
		{
			Type = Type,
			TimerType = TimerType,
			TimeLeft = TimeLeft,
			IconType = IconType,
			ShowTime = ShowTime
		};
	}
}
