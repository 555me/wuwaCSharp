using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackTagHighlightManager : QuickHackHighlightManager
{
	private int LockTargetTagId;

	private int OnScreenTargetTagId;

	private readonly HashSet<EntityHandle> LockTargetSet = new HashSet<EntityHandle>();

	private readonly HashSet<EntityHandle> OnScreenTargetSet = new HashSet<EntityHandle>();

	public override void Init(QuickHackDevice config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.Init(config);
		string selectTargetTag = config.SelectTargetTag;
		string onScreenTargetTag = config.OnScreenTargetTag;
		if (!StringUtils.IsBlank(selectTargetTag))
		{
			LockTargetTagId = GameplayTagUtils.GetTagIdByName(selectTargetTag);
		}
		if (!StringUtils.IsBlank(onScreenTargetTag))
		{
			OnScreenTargetTagId = GameplayTagUtils.GetTagIdByName(onScreenTargetTag);
		}
	}

	public override void RefreshTargetsHighlight(IEnumerable<EntityHandle> lockTargets, IEnumerable<EntityHandle> onScreenTargets)
	{
		IQuickHackHighlightPreProcessResult quickHackHighlightPreProcessResult = PreProcessSelectAndOnScreenTargets(lockTargets, onScreenTargets);
		HashSet<EntityHandle> newOnScreenTargetSet = quickHackHighlightPreProcessResult.NewOnScreenTargetSet;
		HashSet<EntityHandle> newLockTargetSet = quickHackHighlightPreProcessResult.NewLockTargetSet;
		if (OnScreenTargetTagId != 0)
		{
			RefreshTargetsTag(OnScreenTargetTagId, newOnScreenTargetSet, OnScreenTargetSet);
		}
		if (LockTargetTagId != 0)
		{
			RefreshTargetsTag(LockTargetTagId, newLockTargetSet, LockTargetSet);
		}
	}

	public override void RemoveAllHighlight()
	{
		if (OnScreenTargetTagId != 0)
		{
			ClearTargetsTag(OnScreenTargetTagId, OnScreenTargetSet);
		}
		if (LockTargetTagId != 0)
		{
			ClearTargetsTag(LockTargetTagId, LockTargetSet);
		}
	}

	private void RefreshTargetsTag(int tagId, HashSet<EntityHandle> newTargetSet, HashSet<EntityHandle> currentTargetSet)
	{
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (EntityHandle item in currentTargetSet)
		{
			if (!newTargetSet.Remove(item))
			{
				list.Add(item);
				if (item != null && item.Valid)
				{
					((Entity)item.Entity).GetComponent<BaseTagComponent>()?.RemoveTag(tagId);
				}
			}
		}
		foreach (EntityHandle item2 in list)
		{
			currentTargetSet.Remove(item2);
		}
		foreach (EntityHandle item3 in newTargetSet)
		{
			if (item3 != null && item3.Valid)
			{
				BaseTagComponent component = ((Entity)item3.Entity).GetComponent<BaseTagComponent>();
				if (component != null)
				{
					component.AddTag(tagId);
					currentTargetSet.Add(item3);
				}
			}
		}
	}

	private void ClearTargetsTag(int tagId, HashSet<EntityHandle> targetSet)
	{
		foreach (EntityHandle item in targetSet)
		{
			if (item != null && item.Valid)
			{
				((Entity)item.Entity).GetComponent<BaseTagComponent>()?.RemoveTag(tagId);
			}
		}
		targetSet.Clear();
	}
}
