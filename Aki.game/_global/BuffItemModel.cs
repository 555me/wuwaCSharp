using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

[Model(0)]
public class BuffItemModel : ModelBase
{
	private readonly Dictionary<int, UseBuffItemRoleData> UseBuffItemRoleMap = new Dictionary<int, UseBuffItemRoleData>();

	private readonly Dictionary<int, BuffItemData> BuffItemMap = new Dictionary<int, BuffItemData>();

	private readonly Dictionary<int, bool> BuffEquipItemMap = new Dictionary<int, bool>();

	private readonly Dictionary<EBuffItemEquipCategory, int> BuffEquipCategoryMap = new Dictionary<EBuffItemEquipCategory, int>();

	private int CurrentUseBuffItemId;

	private TimerHandle? BuffCdRefreshTimerId;

	private Action? BuffCdRefreshEndCallback;

	private int BuffCdRefreshItemId;

	private List<long> PreviewBuffIdList = new List<long>();

	private static BuffItemModel? _Instance;

	public static BuffItemModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		ClearAllUseBuffItemRoleData();
		ClearAllBuffItemData();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearAllUseBuffItemRoleData();
		return true;
	}

	public void NewBuffItemData(int itemConfigId, long endCdTimeStamp, int totalCdTime)
	{
		BuffItemData value = new BuffItemData(itemConfigId, endCdTimeStamp, totalCdTime);
		BuffItemMap[itemConfigId] = value;
	}

	public BuffItemData? GetBuffItemData(int itemConfigId)
	{
		if (!BuffItemMap.ContainsKey(itemConfigId))
		{
			return null;
		}
		return BuffItemMap[itemConfigId];
	}

	public IReadOnlyDictionary<int, BuffItemData> GetBuffItemMap()
	{
		return BuffItemMap;
	}

	public void GetInCdBuffItemMap(Dictionary<int, BuffItemData> buffItemDataMap)
	{
		foreach (BuffItemData value in BuffItemMap.Values)
		{
			if (!(value.GetBuffItemRemainCdTime() <= 0.0))
			{
				int itemConfigId = value.ItemConfigId;
				buffItemDataMap[itemConfigId] = value;
			}
		}
	}

	public void ClearAllBuffItemData()
	{
		UseBuffItemRoleMap.Clear();
		BuffItemMap.Clear();
	}

	public void NewUseBuffItemRoleData(string roleName, int position, int roleConfigId, int roleLevel, int currentAttribute, int maxAttribute, int useItemConfigId, Entity entity)
	{
		UseBuffItemRoleData value = new UseBuffItemRoleData(roleName, position, roleConfigId, roleLevel, currentAttribute, maxAttribute, useItemConfigId, entity);
		UseBuffItemRoleMap[position] = value;
	}

	public void SetCurrentUseBuffItemId(int itemConfigId)
	{
		CurrentUseBuffItemId = itemConfigId;
	}

	public int GetCurrentUseBuffItemId()
	{
		return CurrentUseBuffItemId;
	}

	public IReadOnlyDictionary<int, UseBuffItemRoleData> GetAllUseBuffItemRole()
	{
		return UseBuffItemRoleMap;
	}

	public UseBuffItemRoleData? GetUseBuffItemRole(int position)
	{
		if (!UseBuffItemRoleMap.ContainsKey(position))
		{
			return null;
		}
		return UseBuffItemRoleMap[position];
	}

	public UseBuffItemRoleData? GetUseItemRoleByRoleConfigId(int roleConfigId)
	{
		foreach (UseBuffItemRoleData value in UseBuffItemRoleMap.Values)
		{
			if (value.RoleConfigId == roleConfigId)
			{
				return value;
			}
		}
		return null;
	}

	public void ClearAllUseBuffItemRoleData()
	{
		UseBuffItemRoleMap.Clear();
	}

	public double GetBuffItemRemainCdTime(int itemConfigId)
	{
		return GetBuffItemData(itemConfigId)?.GetBuffItemRemainCdTime() ?? 0.0;
	}

	public double GetBuffItemTotalCdTime(int itemConfigId)
	{
		return GetBuffItemData(itemConfigId)?.GetBuffItemTotalCdTime() ?? 0.0;
	}

	public void SetBuffItemCdTimeStamp(int itemConfigId, long endCdTimeStamp, int totalCdTime)
	{
		BuffItemData buffItemData = GetBuffItemData(itemConfigId);
		if (buffItemData != null)
		{
			buffItemData.SetEndCdTimeStamp(endCdTimeStamp);
			buffItemData.SetTotalCdTime(totalCdTime);
		}
		else
		{
			NewBuffItemData(itemConfigId, endCdTimeStamp, totalCdTime);
		}
	}

	public void SetBuffItemCdEndCallback(int itemConfigId, Action callback)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		if (GetBuffItemData(itemConfigId) != null)
		{
			BuffCdRefreshItemId = itemConfigId;
			BuffCdRefreshEndCallback = callback;
			BuffCdRefreshTimerId = TimerSystem.Instance.Forever((TTimerAction)OnBuffCdRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnBuffCdRefresh(float delta)
	{
		if (GetBuffItemRemainCdTime(BuffCdRefreshItemId) <= 0.0)
		{
			BuffCdRefreshEndCallback?.Invoke();
			ResetBuffCdTimer();
		}
	}

	private void ResetBuffCdTimer()
	{
		if (BuffCdRefreshTimerId != null && TimerSystem.Instance.Has(BuffCdRefreshTimerId))
		{
			TimerSystem.Instance.Remove(BuffCdRefreshTimerId);
		}
		BuffCdRefreshItemId = 0;
		BuffCdRefreshEndCallback = null;
		BuffCdRefreshTimerId = null;
	}

	public void SetBuffEquipItem(int itemConfigId, bool isEquipped)
	{
		BuffEquipItemMap[itemConfigId] = isEquipped;
		int buffEquipItemCategory = BuffItemConfig.Instance.GetBuffEquipItemCategory(itemConfigId);
		if (buffEquipItemCategory != 0)
		{
			if (isEquipped)
			{
				BuffEquipCategoryMap.TryAdd((EBuffItemEquipCategory)buffEquipItemCategory, itemConfigId);
			}
			else
			{
				BuffEquipCategoryMap.Remove((EBuffItemEquipCategory)buffEquipItemCategory);
			}
		}
	}

	public bool IsEquippedBuffCategory(EBuffItemEquipCategory equipCategory)
	{
		return BuffEquipCategoryMap.ContainsKey(equipCategory);
	}

	public int? GetEquippedBuffItemId(EBuffItemEquipCategory equipCategory)
	{
		if (BuffEquipCategoryMap.TryGetValue(equipCategory, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsEquippedBuffItem(int itemConfigId)
	{
		if (BuffEquipItemMap.ContainsKey(itemConfigId))
		{
			return BuffEquipItemMap[itemConfigId];
		}
		return false;
	}

	public List<long> GetEquippedBuffsByRoleId(int roleId, bool checkEnableInUi = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<long> list = new List<long>();
		foreach (BuffEquipItem item in BuffItemConfig.Instance.GetBuffEquipItemByRoleId(roleId))
		{
			BuffEquipItem current = item;
			if (IsEquippedBuffItem(current.ItemId) && (!checkEnableInUi || current.EnableInUI))
			{
				for (int i = 0; i < current.BuffsLength; i++)
				{
					list.AddRange(current.Buffs(i));
				}
			}
		}
		return list;
	}

	public BuffEquipItem[] GetEquippedBuffItemConfigByRoleId(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<BuffEquipItem> list = new List<BuffEquipItem>();
		foreach (BuffEquipItem item in BuffItemConfig.Instance.GetBuffEquipItemByRoleId(roleId))
		{
			BuffEquipItem current = item;
			if (IsEquippedBuffItem(current.ItemId))
			{
				list.Add(current);
			}
		}
		return list.ToArray();
	}

	public void SetCurrentPreviewItemData(int itemId, int roleId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		PreviewBuffIdList = new List<long>();
		IReadOnlyList<BuffEquipItem> buffEquipItemByItemId = BuffItemConfig.Instance.GetBuffEquipItemByItemId(itemId);
		if (buffEquipItemByItemId == null || buffEquipItemByItemId.Count == 0)
		{
			return;
		}
		foreach (BuffEquipItem item in buffEquipItemByItemId)
		{
			BuffEquipItem current = item;
			if (current.RoleId == roleId)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("RoleId", current.RoleId);
				buffer[1] = ("Buffs", current.GetBuffsArray());
				TotalTopUpUtil.Debug("填充Buff", buffer);
				PreviewBuffIdList = new List<long>();
				for (int i = 0; i < current.BuffsLength; i++)
				{
					PreviewBuffIdList.Add(current.Buffs(i));
				}
				break;
			}
		}
	}

	public List<long> GetCurrentPreviewItemBuffList()
	{
		return PreviewBuffIdList;
	}

	public static BuffItemModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BuffItemModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuffItemModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
