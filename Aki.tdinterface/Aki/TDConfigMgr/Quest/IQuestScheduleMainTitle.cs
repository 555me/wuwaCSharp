using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleMainTitle
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestScheduleMainTitle? FbInstance;

	protected IQuestScheduleMainTitle_SetValue? PocoInterface;

	public virtual string TidTitle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTitle;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidTitle;
		}
		set
		{
			GetOrCreatePoco().TidTitle = value;
		}
	}

	public virtual IQuestScheduleType? QuestScheduleType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QuestScheduleType;
			}
			return PocoInterface?.QuestScheduleType;
		}
		set
		{
			GetOrCreatePoco().QuestScheduleType = value;
		}
	}

	public virtual int? CustomIcon
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CustomIcon;
			}
			return PocoInterface?.CustomIcon;
		}
		set
		{
			GetOrCreatePoco().CustomIcon = value;
		}
	}

	public virtual string? EdTidTitle
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTitle;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTitle = value;
		}
	}

	private IQuestScheduleMainTitle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleMainTitle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleMainTitle_SetValue());
	}

	public static IQuestScheduleMainTitle Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleMainTitle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleMainTitle
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleMainTitle CreateFromSetValue(IQuestScheduleMainTitle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleMainTitle
		{
			PocoInterface = value
		};
	}

	public IQuestScheduleMainTitle_SetValue ToSetValue()
	{
		return new IQuestScheduleMainTitle_SetValue
		{
			TidTitle = TidTitle,
			QuestScheduleType = QuestScheduleType,
			CustomIcon = CustomIcon,
			EdTidTitle = EdTidTitle
		};
	}
}
