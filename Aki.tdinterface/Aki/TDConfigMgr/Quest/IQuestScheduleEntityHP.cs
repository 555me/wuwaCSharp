using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleEntityHP : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleEntityHP? FbInstance;

	protected new IQuestScheduleEntityHP_SetValue? PocoInterface;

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

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	private IQuestScheduleEntityHP_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleEntityHP 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleEntityHP_SetValue());
	}

	public static IQuestScheduleEntityHP Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleEntityHP? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleEntityHP
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleEntityHP CreateFromSetValue(IQuestScheduleEntityHP_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleEntityHP
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleEntityHP_SetValue ToSetValue()
	{
		return new IQuestScheduleEntityHP_SetValue
		{
			Type = Type,
			EntityId = EntityId
		};
	}
}
