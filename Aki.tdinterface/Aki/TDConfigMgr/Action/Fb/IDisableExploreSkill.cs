using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableExploreSkill
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableExploreSkill Instance;

	private List<EExploreSkillType>? _ExploreSkillListCache;

	private bool _ExploreSkillListInited;

	public virtual bool? PlaceTemporaryTeleport
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.PlaceTemporaryTeleport;
		}
	}

	public virtual bool? IsComplementary
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsComplementary;
		}
	}

	public virtual List<EExploreSkillType>? ExploreSkillList
	{
		get
		{
			if (_ExploreSkillListInited)
			{
				return _ExploreSkillListCache;
			}
			_ExploreSkillListInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int exploreSkillListLength = Instance.ExploreSkillListLength;
			_ExploreSkillListCache = new List<EExploreSkillType>(exploreSkillListLength);
			for (int i = 0; i < exploreSkillListLength; i++)
			{
				_ExploreSkillListCache.Add((EExploreSkillType)Instance.ExploreSkillList(i));
			}
			return _ExploreSkillListCache;
		}
	}

	public static IDisableExploreSkill Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableExploreSkill? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableExploreSkill
		{
			Instance = instance.Value
		};
	}
}
