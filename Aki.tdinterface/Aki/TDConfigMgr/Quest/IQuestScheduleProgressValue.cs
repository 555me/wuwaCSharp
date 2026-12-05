using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleProgressValue : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleProgressValue? FbInstance;

	protected new IQuestScheduleProgressValue_SetValue? PocoInterface;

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

	public virtual int TargetProgressEntity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetProgressEntity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetProgressEntity;
		}
		set
		{
			GetOrCreatePoco().TargetProgressEntity = value;
		}
	}

	private IQuestScheduleProgressValue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleProgressValue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleProgressValue_SetValue());
	}

	public static IQuestScheduleProgressValue Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleProgressValue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleProgressValue
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleProgressValue CreateFromSetValue(IQuestScheduleProgressValue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleProgressValue
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleProgressValue_SetValue ToSetValue()
	{
		return new IQuestScheduleProgressValue_SetValue
		{
			Type = Type,
			TargetProgressEntity = TargetProgressEntity
		};
	}
}
