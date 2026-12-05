using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueEndingTaskData
{
	public ActivityTaskState Status;

	public readonly int Id;

	public int Current;

	public int Target = 1;

	public RogueEndingTaskData(int id)
	{
		Id = id;
	}

	public bool IsFinished()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 1;
	}

	public bool IsTaken()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 2;
	}

	public List<TItem> GetRewardList()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		RogueResTask value = ConfigRogueResTaskById.GetConfig(Id, true).Value;
		DropPackage value2 = RewardConfig.Instance.GetDropPackage(value.Award).Value;
		List<TItem> list = new List<TItem>();
		foreach (DicIntInt item in value2.DropPreviewIter())
		{
			DicIntInt current = item;
			list.Add(new TItem(new InventoryDefine.GetItemData(current.Key, 0), current.Value));
		}
		return list;
	}
}
