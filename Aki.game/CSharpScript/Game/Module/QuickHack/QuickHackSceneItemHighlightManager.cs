using System.Collections.Generic;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSceneItemHighlightManager : QuickHackHighlightManager
{
	private readonly HashSet<int> CheckedEntityIdSet = new HashSet<int>();

	private readonly HashSet<EntityHandle> ShowGuideLineEntitySet = new HashSet<EntityHandle>();

	public override void RefreshTargetsHighlight(IEnumerable<EntityHandle> lockTargets, IEnumerable<EntityHandle> onScreenTargets)
	{
		foreach (EntityHandle lockTarget in lockTargets)
		{
			ShowGuideLine(lockTarget);
		}
		foreach (EntityHandle onScreenTarget in onScreenTargets)
		{
			ShowGuideLine(onScreenTarget);
		}
	}

	public override void RemoveAllHighlight()
	{
		foreach (EntityHandle item in ShowGuideLineEntitySet)
		{
			if (item != null)
			{
				WorldEntity? entity = item.Entity;
				if (entity != null)
				{
					((Entity)entity).GetComponent<SceneItemQuickHackComponent>()?.StopGuideLine();
				}
			}
		}
		ShowGuideLineEntitySet.Clear();
		CheckedEntityIdSet.Clear();
	}

	private void ShowGuideLine(EntityHandle entityHandle)
	{
		int id = entityHandle.Id;
		if (!CheckedEntityIdSet.Contains(id))
		{
			CheckedEntityIdSet.Add(id);
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemQuickHackComponent>() : null);
			}
			SceneItemQuickHackComponent sceneItemQuickHackComponent = (SceneItemQuickHackComponent)obj;
			if (sceneItemQuickHackComponent != null && sceneItemQuickHackComponent.ShowGuideLine())
			{
				ShowGuideLineEntitySet.Add(entityHandle);
			}
		}
	}
}
