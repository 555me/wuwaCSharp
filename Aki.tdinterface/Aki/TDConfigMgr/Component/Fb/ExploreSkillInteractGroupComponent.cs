using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ExploreSkillInteractGroupComponent : IComponentBase
{
	private IExploreSkillInteractGroupComponent Instance;

	private List<IExploreSkillInteract> _ExploreSkillInteractListCache;

	private bool _ExploreSkillInteractListInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<IExploreSkillInteract> ExploreSkillInteractList
	{
		get
		{
			if (_ExploreSkillInteractListInited)
			{
				return _ExploreSkillInteractListCache;
			}
			_ExploreSkillInteractListInited = true;
			int exploreSkillInteractListLength = Instance.ExploreSkillInteractListLength;
			_ExploreSkillInteractListCache = new List<IExploreSkillInteract>(exploreSkillInteractListLength);
			for (int i = 0; i < exploreSkillInteractListLength; i++)
			{
				_ExploreSkillInteractListCache.Add(IExploreSkillInteract.Create(Instance.ExploreSkillInteractList(i)));
			}
			return _ExploreSkillInteractListCache;
		}
	}

	public static ExploreSkillInteractGroupComponent Create(IExploreSkillInteractGroupComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExploreSkillInteractGroupComponent
		{
			Instance = instance.Value
		};
	}
}
