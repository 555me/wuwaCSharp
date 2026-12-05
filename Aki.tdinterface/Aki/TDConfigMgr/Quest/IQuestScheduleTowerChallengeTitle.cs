using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleTowerChallengeTitle : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleTowerChallengeTitle? FbInstance;

	protected new IQuestScheduleTowerChallengeTitle_SetValue? PocoInterface;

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

	private IQuestScheduleTowerChallengeTitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleTowerChallengeTitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleTowerChallengeTitle_SetValue());
	}

	public static IQuestScheduleTowerChallengeTitle Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleTowerChallengeTitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleTowerChallengeTitle
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleTowerChallengeTitle CreateFromSetValue(IQuestScheduleTowerChallengeTitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleTowerChallengeTitle
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleTowerChallengeTitle_SetValue ToSetValue()
	{
		return new IQuestScheduleTowerChallengeTitle_SetValue
		{
			Type = Type
		};
	}
}
