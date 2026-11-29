using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestPlayerHitCount : IQuestPlayerHitStatisticsType
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestPlayerHitCount? FbInstance;

	protected new IQuestPlayerHitCount_SetValue? PocoInterface;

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

	public virtual float? Cd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Cd;
			}
			return PocoInterface?.Cd;
		}
		set
		{
			GetOrCreatePoco().Cd = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual List<int> SkillIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkillIds;
			}
			return PocoInterface?.SkillIds;
		}
		set
		{
			GetOrCreatePoco().SkillIds = value;
		}
	}

	private IQuestPlayerHitCount_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestPlayerHitCount 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestPlayerHitCount_SetValue());
	}

	public static IQuestPlayerHitCount Create(Aki.TDConfigMgr.Quest.Fb.IQuestPlayerHitCount? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestPlayerHitCount
		{
			FbInstance = instance
		};
	}

	public static IQuestPlayerHitCount CreateFromSetValue(IQuestPlayerHitCount_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestPlayerHitCount
		{
			PocoInterface = value
		};
	}

	public new IQuestPlayerHitCount_SetValue ToSetValue()
	{
		return new IQuestPlayerHitCount_SetValue
		{
			Type = Type,
			Cd = Cd,
			EntityIds = EntityIds,
			SkillIds = SkillIds
		};
	}
}
