using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleChildQuestCompletedCount : IQuestScheduleType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestScheduleChildQuestCompletedCount? FbInstance;

	protected new IQuestScheduleChildQuestCompletedCount_SetValue? PocoInterface;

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

	public virtual List<int> AssociatedChildQuestIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AssociatedChildQuestIds;
			}
			return PocoInterface?.AssociatedChildQuestIds;
		}
		set
		{
			GetOrCreatePoco().AssociatedChildQuestIds = value;
		}
	}

	private IQuestScheduleChildQuestCompletedCount_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleChildQuestCompletedCount 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleChildQuestCompletedCount_SetValue());
	}

	public static IQuestScheduleChildQuestCompletedCount Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleChildQuestCompletedCount? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleChildQuestCompletedCount
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleChildQuestCompletedCount CreateFromSetValue(IQuestScheduleChildQuestCompletedCount_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleChildQuestCompletedCount
		{
			PocoInterface = value
		};
	}

	public new IQuestScheduleChildQuestCompletedCount_SetValue ToSetValue()
	{
		return new IQuestScheduleChildQuestCompletedCount_SetValue
		{
			Type = Type,
			AssociatedChildQuestIds = AssociatedChildQuestIds
		};
	}
}
