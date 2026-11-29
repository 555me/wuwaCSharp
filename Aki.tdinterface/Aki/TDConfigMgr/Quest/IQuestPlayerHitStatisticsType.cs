using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestPlayerHitStatisticsType
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestPlayerHitStatisticsType? FbInstance;

	protected IQuestPlayerHitStatisticsType_SetValue? PocoInterface;

	public virtual EPlayerHitStatisticsType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerHitStatisticsType.HitCount;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IQuestPlayerHitStatisticsType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestPlayerHitStatisticsType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestPlayerHitStatisticsType_SetValue());
	}

	public static IQuestPlayerHitStatisticsType Create(Aki.TDConfigMgr.Quest.Fb.IQuestPlayerHitStatisticsType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestPlayerHitStatisticsType
		{
			FbInstance = instance
		};
	}

	public static IQuestPlayerHitStatisticsType CreateFromSetValue(IQuestPlayerHitStatisticsType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestPlayerHitStatisticsType
		{
			PocoInterface = value
		};
	}

	public IQuestPlayerHitStatisticsType_SetValue ToSetValue()
	{
		return new IQuestPlayerHitStatisticsType_SetValue
		{
			Type = Type
		};
	}
}
