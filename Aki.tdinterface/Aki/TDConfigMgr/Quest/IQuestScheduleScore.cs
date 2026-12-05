using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleScore : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleScore? FbInstance;

	protected new IQuestScheduleScore_SetValue? PocoInterface;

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

	private IQuestScheduleScore_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleScore 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleScore_SetValue());
	}

	public static IQuestScheduleScore Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleScore? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleScore
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleScore CreateFromSetValue(IQuestScheduleScore_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleScore
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleScore_SetValue ToSetValue()
	{
		return new IQuestScheduleScore_SetValue
		{
			Type = Type
		};
	}
}
