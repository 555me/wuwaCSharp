using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;
using Google.Protobuf.Collections;

[Model(0)]
public class FlySkinModel : ModelBase
{
	private readonly HashSet<int> UnlockSkinIdSet = new HashSet<int>();

	private readonly Dictionary<int, List<int>> SkinIdToRoleIds = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, RoleFlySkinEquipData> RoleIdToRoleEquipData = new Dictionary<int, RoleFlySkinEquipData>();

	private readonly Dictionary<int, FlySkinData> FlySkinMap = new Dictionary<int, FlySkinData>();

	private static FlySkinModel? _Instance;

	public static FlySkinModel Instance => _Instance;

	protected override bool OnClear()
	{
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.FlySkinRedDot);
		return true;
	}

	public void UpdateFlySkinEquipDataList(IReadOnlyList<FlyEquipData> dataList)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SkinIdToRoleIds.Clear();
		RoleIdToRoleEquipData.Clear();
		UnlockSkinIdSet.Clear();
		foreach (FlyEquipData data in dataList)
		{
			int skinId = data.SkinId;
			RepeatedField<int> roleIds = data.RoleIds;
			AddUnlockSkinIdInternal(skinId);
			FlySkinConfig value = SkinConfig.Instance.GetFlySkinConfig(skinId).Value;
			int skinType = value.SkinType;
			foreach (int item in roleIds)
			{
				AddRoleFlySkinEquipData(item, skinId, (EFlySkinType)skinType);
			}
		}
	}

	public void AddUnlockSkinId(int skinId)
	{
		if (skinId > 0)
		{
			AddUnlockSkinIdInternal(skinId);
			TryAddFlySkinRedDot(skinId);
		}
	}

	private void AddUnlockSkinIdInternal(int skinId)
	{
		if (skinId > 0)
		{
			UnlockSkinIdSet.Add(skinId);
		}
	}

	public bool CheckSkinIsUnlock(int skinId)
	{
		if (skinId == 0)
		{
			return true;
		}
		return UnlockSkinIdSet.Contains(skinId);
	}

	public int GetFlySkinItemCount(int skinItemId)
	{
		if (CheckSkinIsUnlock(skinItemId))
		{
			return 1;
		}
		return 0;
	}

	public void EquipFlySkin(int roleDataId, int skinId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (skinId > 0)
		{
			FlySkinConfig value = SkinConfig.Instance.GetFlySkinConfig(skinId).Value;
			int skinType = value.SkinType;
			int roleEquipFlySkinId = GetRoleEquipFlySkinId(roleDataId, (EFlySkinType)skinType);
			if (roleEquipFlySkinId != skinId)
			{
				DeleteRoleFlySkinEquipData(roleDataId, roleEquipFlySkinId, (EFlySkinType)skinType);
				AddRoleFlySkinEquipData(roleDataId, skinId, (EFlySkinType)skinType);
				EventSystem.Instance.Emit(EEventName.OnRoleFlySkinChange, roleDataId, (EFlySkinType)skinType, roleEquipFlySkinId, skinId);
			}
		}
	}

	public void UnLoadRoleFlySkinBySkinId(int roleDataId, int skinId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FlySkinConfig value = SkinConfig.Instance.GetFlySkinConfig(skinId).Value;
		int skinType = value.SkinType;
		if (DeleteRoleFlySkinEquipData(roleDataId, skinId, (EFlySkinType)skinType))
		{
			EventSystem.Instance.Emit(EEventName.OnRoleFlySkinChange, roleDataId, (EFlySkinType)skinType, skinId, 0);
		}
	}

	public void UnLoadRoleFlySkinBySkinType(int roleDataId, EFlySkinType skinType)
	{
		if (RoleIdToRoleEquipData.TryGetValue(roleDataId, out RoleFlySkinEquipData value) && value.SkinEquipMap.TryGetValue(skinType, out var value2) && DeleteRoleFlySkinEquipData(roleDataId, value2, skinType))
		{
			EventSystem.Instance.Emit(EEventName.OnRoleFlySkinChange, roleDataId, skinType, value2, 0);
		}
	}

	private void AddRoleFlySkinEquipData(int roleDataId, int skinId, EFlySkinType skinType)
	{
		if (!SkinIdToRoleIds.TryGetValue(skinId, out List<int> value))
		{
			value = new List<int> { roleDataId };
			SkinIdToRoleIds.Add(skinId, value);
		}
		else
		{
			value.Add(roleDataId);
		}
		if (!RoleIdToRoleEquipData.TryGetValue(roleDataId, out RoleFlySkinEquipData value2))
		{
			value2 = new RoleFlySkinEquipData
			{
				RoleDataId = roleDataId
			};
			RoleIdToRoleEquipData.Add(roleDataId, value2);
		}
		value2.SkinEquipMap[skinType] = skinId;
		value2.SkinEquipSet.Add(skinId);
	}

	private bool DeleteRoleFlySkinEquipData(int roleDataId, int skinId, EFlySkinType skinType)
	{
		if (!SkinIdToRoleIds.TryGetValue(skinId, out List<int> value))
		{
			return false;
		}
		int num = value.FindIndex((int roleId) => roleId == roleDataId);
		if (num == -1)
		{
			return false;
		}
		if (!RoleIdToRoleEquipData.TryGetValue(roleDataId, out RoleFlySkinEquipData value2))
		{
			return false;
		}
		value.RemoveAt(num);
		value2.SkinEquipMap.Remove(skinType);
		value2.SkinEquipSet.Remove(skinId);
		return true;
	}

	public int GetRoleEquipFlySkinId(int roleDataId, EFlySkinType skinType)
	{
		if (!RoleIdToRoleEquipData.TryGetValue(roleDataId, out RoleFlySkinEquipData value))
		{
			return 0;
		}
		if (value.SkinEquipMap.TryGetValue(skinType, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public bool CheckAllRoleEquipFlySkin(int skinId, EFlySkinType skinType)
	{
		RoleInstance[] officialRoleList = RoleModel.Instance.GetOfficialRoleList();
		foreach (RoleInstance roleInstance in officialRoleList)
		{
			int roleEquipFlySkinId = GetRoleEquipFlySkinId(roleInstance.GetDataId(), skinType);
			if (skinId != roleEquipFlySkinId)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckRoleEquipFlySkin(int roleDataId, int skinId, EFlySkinType skinType)
	{
		return GetRoleEquipFlySkinId(roleDataId, skinType) == skinId;
	}

	public int GetRoleEquipParaglidingSkinId(int roleDataId)
	{
		return GetRoleEquipFlySkinId(roleDataId, EFlySkinType.Paragliding);
	}

	public int GetRoleEquipSoarWingSkinId(int roleDataId)
	{
		return GetRoleEquipFlySkinId(roleDataId, EFlySkinType.SoarWing);
	}

	private bool TryAddFlySkinRedDot(int skinId)
	{
		if (skinId == 0)
		{
			return false;
		}
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.FlySkinRedDot, skinId))
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.FlySkinRedDot, skinId);
		return true;
	}

	public bool CheckFlySkinHasRedDotBySkinType(EFlySkinType skinType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (FlySkinConfig item in SkinConfig.Instance.GetFlySkinConfigListByType(skinType))
		{
			FlySkinConfig current = item;
			if (CheckSkinIsUnlock(current.Id) && NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.FlySkinRedDot, current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckFlySkinHasRedDot()
	{
		if (!CheckFlySkinHasRedDotBySkinType(EFlySkinType.Paragliding))
		{
			return CheckFlySkinHasRedDotBySkinType(EFlySkinType.SoarWing);
		}
		return true;
	}

	public FlySkinData GetFlySkinData(int itemId)
	{
		if (FlySkinMap.TryGetValue(itemId, out FlySkinData value))
		{
			return value;
		}
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) != InventoryDefine.EItemDataType.FlySkinItem)
		{
			Log.Instance.Error((ELogModule)255, (ELogAuthor)72, "无效的飞行皮肤道具id", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			return null;
		}
		FlySkinData flySkinData = new FlySkinData(itemId);
		FlySkinMap.Add(itemId, flySkinData);
		return flySkinData;
	}

	public static FlySkinModel GetOrCreateInstance()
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
		_Instance = new FlySkinModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlySkinModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
