using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleType
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestScheduleType? FbInstance;

	protected IQuestScheduleType_SetValue? PocoInterface;

	public virtual EQuestScheduleType Type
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

	private IQuestScheduleType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleType_SetValue());
	}

	public static IQuestScheduleType Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleType
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleType CreateFromSetValue(IQuestScheduleType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleType
		{
			PocoInterface = value
		};
	}

	public IQuestScheduleType_SetValue ToSetValue()
	{
		return new IQuestScheduleType_SetValue
		{
			Type = Type
		};
	}
}
