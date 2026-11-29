using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestPlayerHitCount : IQuestPlayerHitStatisticsType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestPlayerHitCount Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	private List<int> _SkillIdsCache;

	private bool _SkillIdsInited;

	public override EPlayerHitStatisticsType Type => (EPlayerHitStatisticsType)Instance.Type;

	public virtual float? Cd
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Cd;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual List<int> SkillIds
	{
		get
		{
			if (_SkillIdsInited)
			{
				return _SkillIdsCache;
			}
			_SkillIdsInited = true;
			int skillIdsLength = Instance.SkillIdsLength;
			_SkillIdsCache = new List<int>(skillIdsLength);
			for (int i = 0; i < skillIdsLength; i++)
			{
				_SkillIdsCache.Add(Instance.SkillIds(i));
			}
			return _SkillIdsCache;
		}
	}

	public static IQuestPlayerHitCount Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestPlayerHitCount? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestPlayerHitCount
		{
			Instance = instance.Value
		};
	}
}
