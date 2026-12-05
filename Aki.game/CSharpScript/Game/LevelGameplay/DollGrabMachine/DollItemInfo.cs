using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollItemInfo
{
	public BP_DollShowCaseActor_C? DollShowCaseActor;

	public string DollIdleAnimPath = string.Empty;

	public HashSet<int> ShowedItemIds = new HashSet<int>();

	public DollViewCameraInfo? ViewCameraInfo;

	public int MainItemId;

	public List<int> PartDollIdList = new List<int>();

	public Dictionary<int, UMaterialInterface[]> OriginalMaterialMap = new Dictionary<int, UMaterialInterface[]>();

	public HashSet<int> BindingItemIdSet = new HashSet<int>();

	public bool IsCollectComplete()
	{
		return ShowedItemIds.Count == PartDollIdList.Count + 1;
	}

	public int GetShowedItemCount()
	{
		return ShowedItemIds.Count;
	}

	public int GetTotalItemCount()
	{
		return PartDollIdList.Count + 1;
	}

	public bool HasShowedItem(int itemId)
	{
		return ShowedItemIds.Contains(itemId);
	}

	public int GetIndexByItemId(int itemId)
	{
		if (itemId == MainItemId)
		{
			return 0;
		}
		int num = PartDollIdList.IndexOf(itemId);
		if (num >= 0)
		{
			return num + 1;
		}
		return -1;
	}
}
