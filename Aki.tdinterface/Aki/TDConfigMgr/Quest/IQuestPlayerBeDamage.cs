using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestPlayerBeDamage : IQuestPlayerHitStatisticsType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestPlayerBeDamage? FbInstance;

	protected new IQuestPlayerBeDamage_SetValue? PocoInterface;

	public override EPlayerHitStatisticsType Type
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

	public virtual EPlayerDamageInfoType StatisticsType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StatisticsType;
			}
			if (PocoInterface == null)
			{
				return EPlayerDamageInfoType.DamagePoint;
			}
			return PocoInterface.StatisticsType;
		}
		set
		{
			GetOrCreatePoco().StatisticsType = value;
		}
	}

	private IQuestPlayerBeDamage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestPlayerBeDamage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestPlayerBeDamage_SetValue());
	}

	public static IQuestPlayerBeDamage Create(Aki.TDConfigMgr.Quest.Fb.IQuestPlayerBeDamage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestPlayerBeDamage
		{
			FbInstance = instance
		};
	}

	public static IQuestPlayerBeDamage CreateFromSetValue(IQuestPlayerBeDamage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestPlayerBeDamage
		{
			PocoInterface = value
		};
	}

	public new IQuestPlayerBeDamage_SetValue ToSetValue()
	{
		return new IQuestPlayerBeDamage_SetValue
		{
			Type = Type,
			StatisticsType = StatisticsType
		};
	}
}
