using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class PhantomInteractGridData : IPhantomInteractGridData
{
	public int MonsterId { get; set; }

	public int MonsterInfoId { get; set; }

	public List<int> SkinIds { get; set; } = new List<int>();

	public int EquippedSkin { get; set; }

	public bool IsSpecial { get; set; }

	public int Cost { get; set; }

	public string? Name { get; set; }

	public bool IsUnlocked { get; set; }

	public List<int> InteractAreaList { get; set; } = new List<int>();

	public int InSlotIndex { get; set; } = -1;

	public string? IconPath { get; set; }

	public bool HasSkin { get; set; }

	public int GetWayConfigId { get; set; }

	public int SortId { get; set; }

	public void LoadSkinId(int skinId)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		EquippedSkin = skinId;
		int monsterId = MonsterId;
		bool flag = false;
		if (skinId != 0)
		{
			Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(skinId);
			if (phantomItemById.HasValue)
			{
				PhantomItem value = phantomItemById.Value;
				monsterId = value.MonsterId;
				value = phantomItemById.Value;
				IconPath = value.IconMiddle;
				flag = true;
			}
			else
			{
				monsterId = -1;
			}
		}
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(monsterId);
		int num;
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			num = 0;
		}
		else
		{
			CalabashDevelopReward value2 = calabashDevelopRewardByMonsterId.Value;
			num = value2.MonsterInfoId;
		}
		int num2 = num;
		Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(num2);
		if (monsterInfoConfig.HasValue)
		{
			MonsterInfo value3 = monsterInfoConfig.Value;
			Name = value3.Name;
		}
		MonsterInfoId = num2;
		if (!flag)
		{
			IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(MonsterId);
			if (phantomItemByMonsterId != null && phantomItemByMonsterId.Count > 0)
			{
				PhantomItem val = phantomItemByMonsterId[0];
				IconPath = val.IconMiddle;
			}
		}
	}

	public void LoadData(UnlockIllustratedPhantom proto)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		int monsterId = proto.MonsterId;
		int monsterId2 = monsterId;
		if (proto.EqupiedSkin > 0)
		{
			monsterId2 = proto.EqupiedSkin;
		}
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(monsterId2);
		IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId);
		if (phantomItemByMonsterId == null || phantomItemByMonsterId.Count <= 0)
		{
			return;
		}
		PhantomItem val = phantomItemByMonsterId[0];
		IsUnlocked = true;
		HasSkin = CheckHasSkin(proto.MonsterId);
		MonsterId = monsterId;
		SkinIds = new List<int> { 0 };
		foreach (int skinId in proto.SkinIds)
		{
			SkinIds.Add(skinId);
		}
		int getWayConfigId;
		CalabashDevelopReward value;
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			getWayConfigId = 0;
		}
		else
		{
			value = calabashDevelopRewardByMonsterId.Value;
			getWayConfigId = value.ItemAccess;
		}
		GetWayConfigId = getWayConfigId;
		int sortId;
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			sortId = 0;
		}
		else
		{
			value = calabashDevelopRewardByMonsterId.Value;
			sortId = value.SortId;
		}
		SortId = sortId;
		LoadSkinId(proto.EqupiedSkin);
		int isSpecial;
		if (calabashDevelopRewardByMonsterId.HasValue)
		{
			value = calabashDevelopRewardByMonsterId.Value;
			isSpecial = (value.IsWorldInteractable ? 1 : 0);
		}
		else
		{
			isSpecial = 0;
		}
		IsSpecial = (byte)isSpecial != 0;
		InteractAreaList = new List<int>();
		if (calabashDevelopRewardByMonsterId.HasValue)
		{
			value = calabashDevelopRewardByMonsterId.Value;
			int[] interactAreaListArray = value.GetInteractAreaListArray();
			if (interactAreaListArray != null)
			{
				int[] array = interactAreaListArray;
				foreach (int item in array)
				{
					InteractAreaList.Add(item);
				}
			}
		}
		int rarity = val.Rarity;
		Nullable phantomRareConfig = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity);
		if (phantomRareConfig.HasValue)
		{
			PhantomRarity value2 = phantomRareConfig.Value;
			Cost = value2.Cost;
		}
	}

	public void LoadLockData(int monsterId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(monsterId);
		CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
		int monsterInfoId = value.MonsterInfoId;
		Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(monsterInfoId);
		IReadOnlyList<PhantomItem> phantomItemByMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId);
		if (phantomItemByMonsterId == null || phantomItemByMonsterId.Count <= 0)
		{
			return;
		}
		PhantomItem val = phantomItemByMonsterId[0];
		IsUnlocked = false;
		MonsterInfoId = monsterInfoId;
		MonsterId = monsterId;
		SkinIds = new List<int>();
		LoadSkinId(0);
		EquippedSkin = 0;
		value = calabashDevelopRewardByMonsterId.Value;
		IsSpecial = value.IsWorldInteractable;
		value = calabashDevelopRewardByMonsterId.Value;
		GetWayConfigId = value.ItemAccess;
		value = calabashDevelopRewardByMonsterId.Value;
		SortId = value.SortId;
		MonsterInfo value2 = monsterInfoConfig.Value;
		Name = value2.Name;
		int rarity = val.Rarity;
		Nullable phantomRareConfig = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity);
		PhantomRarity value3 = phantomRareConfig.Value;
		Cost = value3.Cost;
		InteractAreaList = new List<int>();
		value = calabashDevelopRewardByMonsterId.Value;
		int[] interactAreaListArray = value.GetInteractAreaListArray();
		if (interactAreaListArray != null)
		{
			int[] array = interactAreaListArray;
			foreach (int item in array)
			{
				InteractAreaList.Add(item);
			}
		}
		HasSkin = false;
	}

	private static bool CheckHasSkin(int monsterId)
	{
		IReadOnlyList<PhantomItem> phantomItemByParentMonsterId = PhantomBattleConfig.Instance.GetPhantomItemByParentMonsterId(monsterId);
		if (phantomItemByParentMonsterId == null || phantomItemByParentMonsterId.Count <= 0)
		{
			return false;
		}
		return true;
	}
}
