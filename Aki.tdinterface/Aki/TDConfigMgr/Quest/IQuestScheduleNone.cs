using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleNone : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleNone? FbInstance;

	protected new IQuestScheduleNone_SetValue? PocoInterface;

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

	private IQuestScheduleNone_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleNone 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleNone_SetValue());
	}

	public static IQuestScheduleNone Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleNone? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleNone
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleNone CreateFromSetValue(IQuestScheduleNone_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleNone
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleNone_SetValue ToSetValue()
	{
		return new IQuestScheduleNone_SetValue
		{
			Type = Type
		};
	}
}
