using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public abstract class QuickHackHighlightManager
{
	private bool UseTargetHighlightCondition;

	public virtual void Init(QuickHackDevice config)
	{
		UseTargetHighlightCondition = config.UseTargetHighlightCondition;
	}

	public void Clear()
	{
		RemoveAllHighlight();
	}

	public abstract void RefreshTargetsHighlight(IEnumerable<EntityHandle> lockTargets, IEnumerable<EntityHandle> onScreenTargets);

	public abstract void RemoveAllHighlight();

	protected IQuickHackHighlightPreProcessResult PreProcessSelectAndOnScreenTargets(IEnumerable<EntityHandle> lockTargets, IEnumerable<EntityHandle> onScreenTargets)
	{
		HashSet<EntityHandle> hashSet = new HashSet<EntityHandle>(onScreenTargets);
		HashSet<EntityHandle> hashSet2 = new HashSet<EntityHandle>(lockTargets);
		QuickHackSkillInstance currentSelectSkill = QuickHackModel.Instance.CurrentSelectSkill;
		foreach (EntityHandle item in hashSet2)
		{
			if (UseTargetHighlightCondition && currentSelectSkill != null && !currentSelectSkill.CheckTargetExtraConditions(item))
			{
				hashSet2.Remove(item);
				hashSet.Add(item);
			}
			else
			{
				hashSet.Remove(item);
			}
		}
		return new QuickHackHighlightPreProcessResult
		{
			NewOnScreenTargetSet = hashSet,
			NewLockTargetSet = hashSet2
		};
	}
}
