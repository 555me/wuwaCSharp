using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.HonamiStory.Data;

public class HonamiStoryPlayerBackpackData
{
	private readonly List<HonamiStoryRoleEquipData> RoleEquipDataList = new List<HonamiStoryRoleEquipData>();

	private readonly Dictionary<int, HonamiStoryEquipItemData?> GridItemMap = new Dictionary<int, HonamiStoryEquipItemData>();

	protected Nullable Config;

	public int BackpackId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryBackPack value = Config.Value;
			return value.Id;
		}
	}

	public void Init(HonamiStoryPlayerBagInfo bagInfo)
	{
		if (bagInfo.EquipRack == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "Proto_EquipRack is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Config = HonamiStoryConfig.Instance.GetHonamiStoryBackPack(bagInfo.EquipRack.BagConfigId);
		InitRoleEquipDataList();
		RefreshEquipInfo((IReadOnlyList<HonamiStoryRackInfo>)bagInfo.HonamiStoryRackInfos);
		RefreshGridItemInfo((IEnumerable<HonamiStoryBagItemInfo>)bagInfo.EquipRack.HonamiStoryBagItemInfos);
	}

	private void InitRoleEquipDataList()
	{
		RoleEquipDataList.Clear();
		for (int i = 0; i < 3; i++)
		{
			RoleEquipDataList.Add(new HonamiStoryRoleEquipData(i));
		}
	}

	public void RefreshEquipInfo(IReadOnlyList<HonamiStoryRackInfo> roleInfo)
	{
		for (int i = 0; i < roleInfo.Count; i++)
		{
			RoleEquipDataList[i].SetEquipData(roleInfo[i]);
		}
		if (roleInfo.Count < RoleEquipDataList.Count)
		{
			for (int j = roleInfo.Count; j < RoleEquipDataList.Count; j++)
			{
				RoleEquipDataList[j].SetEquipData(null);
			}
		}
		UpdateAllRoleSlots();
	}

	public void RefreshRoleInfo(IReadOnlyList<int> roleInfo)
	{
		for (int i = 0; i < roleInfo.Count; i++)
		{
			RefreshRoleInfoByPosition(roleInfo[i], i);
		}
		if (roleInfo.Count < RoleEquipDataList.Count)
		{
			for (int j = roleInfo.Count; j < RoleEquipDataList.Count; j++)
			{
				RefreshRoleInfoByPosition(0, j);
			}
		}
		UpdateAllRoleSlots();
	}

	public void RefreshRoleInfoByPosition(int roleId, int position)
	{
		if (position < 0 || position >= RoleEquipDataList.Count)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "RefreshRoleInfoByPosition 无效position", new ReadOnlySpan<(string, object)>(("position", (object)position)));
			return;
		}
		RoleEquipDataList[position].SetRoleInfo(roleId);
		UpdateAllRoleSlots();
	}

	public void RefreshWeaponInfoByPosition(int weaponId, int position)
	{
		HonamiStoryRoleEquipData roleEquipDataByPosition = GetRoleEquipDataByPosition(position);
		if (roleEquipDataByPosition == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "RefreshWeaponInfoByPosition 无效position", new ReadOnlySpan<(string, object)>(("position", (object)position)));
			return;
		}
		roleEquipDataByPosition.SetWeaponInfo(weaponId);
		UpdateAllRoleSlots();
	}

	public void RefreshGridItemInfo(IEnumerable<HonamiStoryBagItemInfo> itemInfoList)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (HonamiStoryBagItemInfo itemInfo in itemInfoList)
		{
			HonamiStoryEquipItemData honamiStoryEquipItemData = HonamiStoryModel.Instance.CreateHonamiStoryItemData(itemInfo.HonamiStoryItemInfo, itemInfo.HonamiStoryPosInfo) as HonamiStoryEquipItemData;
			if (honamiStoryEquipItemData == null || honamiStoryEquipItemData.GetItemType() == EHonamiStoryItemType.Normal)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("itemId", honamiStoryEquipItemData?.GetItemId() ?? 0);
				buffer[1] = ("itemType", honamiStoryEquipItemData?.GetItemType() ?? EHonamiStoryItemType.Normal);
				instance.Error((ELogModule)287, (ELogAuthor)59, "Invalid EquipItemType", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				hashSet.Add(honamiStoryEquipItemData.GetPosition());
				if (!GridItemMap.TryGetValue(honamiStoryEquipItemData.GetPosition(), out HonamiStoryEquipItemData value) || value == null || value.GetIncId() != honamiStoryEquipItemData.GetIncId())
				{
					SetRoleItemData(honamiStoryEquipItemData);
					GridItemMap[honamiStoryEquipItemData.GetPosition()] = honamiStoryEquipItemData;
				}
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, HonamiStoryEquipItemData> item in GridItemMap)
		{
			if (!hashSet.Contains(item.Key))
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			GridItemMap.Remove(item2);
			RemoveRoleItemData(item2);
		}
		UpdateAllRoleSlots();
	}

	public void UpdateByContext(IEnumerable<HonamiStoryBagUpdateInfo> updateInfoList)
	{
		foreach (HonamiStoryBagUpdateInfo updateInfo in updateInfoList)
		{
			if (updateInfo.Type != 0)
			{
				RemoveItemData(updateInfo);
			}
		}
		foreach (HonamiStoryBagUpdateInfo updateInfo2 in updateInfoList)
		{
			if (updateInfo2.Type != 2)
			{
				AddItemData(updateInfo2);
			}
		}
		UpdateAllRoleSlots();
	}

	private void AddItemData(HonamiStoryBagUpdateInfo updateInfo)
	{
		HonamiStoryEquipItemData honamiStoryEquipItemData = HonamiStoryModel.Instance.GetItemData(updateInfo.ItemIncrId) as HonamiStoryEquipItemData;
		honamiStoryEquipItemData.UpdatePositionInfo(updateInfo.HonamiStoryPosInfo);
		GridItemMap[honamiStoryEquipItemData.GetPosition()] = honamiStoryEquipItemData;
		SetRoleItemData(honamiStoryEquipItemData);
	}

	private void RemoveItemData(HonamiStoryBagUpdateInfo updateInfo)
	{
		int position = updateInfo.OriHonamiStoryPosInfo.Position;
		GridItemMap.Remove(position);
		RemoveRoleItemData(position);
	}

	public void SetRoleItemData(HonamiStoryEquipItemData itemData)
	{
		int position = itemData.GetPosition();
		GetRoleItemDataByPosition(position).SetItemData(position, itemData);
	}

	public void RemoveRoleItemData(int position)
	{
		GetRoleItemDataByPosition(position).RemoveItemData(position);
	}

	public EHonamiStoryBackpackType GetBackpackType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryBackPack value = Config.Value;
		return (EHonamiStoryBackpackType)value.Type;
	}

	public List<HonamiStoryRoleEquipData> GetRoleEquipDataList(bool needUnlock = true)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		List<HonamiStoryRoleEquipData> list = new List<HonamiStoryRoleEquipData>();
		int activityId = HonamiStoryModel.Instance.ActivityId;
		Nullable honamiStoryActivityConfig = HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(activityId);
		FunctionModel instance = FunctionModel.Instance;
		HonamiStoryActivity value = honamiStoryActivityConfig.Value;
		bool flag = instance.IsOpen(value.EquipRoleFuncId);
		if (!needUnlock | flag)
		{
			return RoleEquipDataList;
		}
		foreach (HonamiStoryRoleEquipData roleEquipData in RoleEquipDataList)
		{
			if (roleEquipData.GetRoleId() != 0)
			{
				list.Add(roleEquipData);
			}
		}
		return list;
	}

	public HonamiStoryRoleEquipData? GetRoleItemDataByPosition(int position)
	{
		int num = (int)Math.Floor((double)position / 100.0) - 1;
		if (num < 0 || num >= RoleEquipDataList.Count)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "HonamiStoryPlayerBackpackData Invalid position", new ReadOnlySpan<(string, object)>(("position", (object)position)));
			return null;
		}
		return RoleEquipDataList[num];
	}

	public HonamiStoryRoleEquipData? GetRoleEquipDataByPosition(int position)
	{
		foreach (HonamiStoryRoleEquipData roleEquipData in RoleEquipDataList)
		{
			if (roleEquipData.GetPosition() == position)
			{
				return roleEquipData;
			}
		}
		return null;
	}

	public HonamiStoryRoleEquipData? GetRoleEquipDataByRoleId(int roleId)
	{
		foreach (HonamiStoryRoleEquipData roleEquipData in RoleEquipDataList)
		{
			if (roleEquipData.GetRoleId() == roleId)
			{
				return roleEquipData;
			}
		}
		return null;
	}

	public int GetPowerLevel(bool isForShow)
	{
		int num = 0;
		foreach (HonamiStoryRoleEquipData roleEquipData in RoleEquipDataList)
		{
			num += roleEquipData.GetCurPowerLevel(isForShow);
		}
		return num;
	}

	public void UpdateAllRoleSlots()
	{
		HonamiStoryPlayerData playerData = HonamiStoryModel.Instance.GetPlayerData();
		int powerLevel = playerData.PowerLevel;
		playerData.UpdatePowerLevel();
		if (powerLevel != playerData.PowerLevel)
		{
			EventSystem.Instance.Emit(EEventName.OnHonamiStoryPowerLevelUpdate, powerLevel, playerData.PowerLevel);
		}
	}

	public int GetCellWidth()
	{
		if (HonamiStoryUtil.IsMobileView())
		{
			return 134;
		}
		return 86;
	}

	public int GetCellHeight()
	{
		if (HonamiStoryUtil.IsMobileView())
		{
			return 134;
		}
		return 86;
	}

	public int GetCellHorizontalInterval()
	{
		return 2;
	}

	public int GetCellVerticalInterval()
	{
		return 2;
	}

	public bool CheckItemByIncId(int incId)
	{
		foreach (HonamiStoryRoleEquipData roleEquipData in RoleEquipDataList)
		{
			foreach (HonamiStoryEquipItemData equipItemData in roleEquipData.GetEquipItemDataList())
			{
				if (incId == equipItemData.GetIncId())
				{
					return true;
				}
			}
		}
		return false;
	}
}
