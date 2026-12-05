using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleRoleTowerChallengeTitle : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleRoleTowerChallengeTitle? FbInstance;

	protected new IQuestScheduleRoleTowerChallengeTitle_SetValue? PocoInterface;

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

	public virtual IRoleTowerChallengeTitleTypeBase TitleType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TitleType;
			}
			return PocoInterface?.TitleType;
		}
		set
		{
			GetOrCreatePoco().TitleType = value;
		}
	}

	private IQuestScheduleRoleTowerChallengeTitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleRoleTowerChallengeTitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleRoleTowerChallengeTitle_SetValue());
	}

	public static IQuestScheduleRoleTowerChallengeTitle Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleRoleTowerChallengeTitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleRoleTowerChallengeTitle
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleRoleTowerChallengeTitle CreateFromSetValue(IQuestScheduleRoleTowerChallengeTitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleRoleTowerChallengeTitle
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleRoleTowerChallengeTitle_SetValue ToSetValue()
	{
		return new IQuestScheduleRoleTowerChallengeTitle_SetValue
		{
			Type = Type,
			TitleType = TitleType
		};
	}
}
