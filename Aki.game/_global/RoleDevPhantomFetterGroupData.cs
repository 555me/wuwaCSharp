using System;
using System.Collections.Generic;
using Aki.Config;

public class RoleDevPhantomFetterGroupData : RoleDevPhantomVisionSuitItemData
{
	public void InitByFetterGroup(int fetterGroupId, int roleId, List<int>? recommendGroupIds = null)
	{
		if (recommendGroupIds == null)
		{
			recommendGroupIds = new List<int>();
		}
		int num = 4;
		int[] fetterGroupMonsterIdArray = PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(fetterGroupId);
		if (fetterGroupMonsterIdArray == null || fetterGroupMonsterIdArray.Length == 0)
		{
			return;
		}
		List<IPhantomMonsterItemData> list = new List<IPhantomMonsterItemData>();
		int[] array = fetterGroupMonsterIdArray;
		foreach (int monsterId in array)
		{
			if (IsMonsterCost4(monsterId, num))
			{
				list.Add(CreateMonsterData(monsterId));
			}
		}
		if (list.Count > 0)
		{
			string buttonName = "RoleProject_Button02";
			InitByBaseData(1, EVisionSuitItemType.Phantom, $"Cost{num}", num, buttonName, "");
			SetMonsterDataList(list);
			SetFetterGroupInfo(fetterGroupId, roleId, recommendGroupIds);
		}
	}

	private bool IsMonsterCost4(int monsterId, int targetCost)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId);
		if (phantomItemByMonsterId == null || phantomItemByMonsterId.Count == 0)
		{
			return false;
		}
		PhantomItem val = phantomItemByMonsterId[0];
		int rarity = val.Rarity;
		Nullable phantomRareConfig = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity);
		if (!phantomRareConfig.HasValue)
		{
			return false;
		}
		PhantomRarity value = phantomRareConfig.Value;
		return value.Cost == targetCost;
	}

	private IPhantomMonsterItemData CreateMonsterData(int monsterId)
	{
		return new PhantomMonsterItemData
		{
			MonsterId = monsterId,
			QualityId = 0,
			RoleId = 0
		};
	}
}
