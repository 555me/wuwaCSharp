using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;

[Model(0)]
public class RoleSkinModel : ModelBase
{
	private readonly Dictionary<int, RoleSkinData> RoleSkinMap = new Dictionary<int, RoleSkinData>();

	private bool HasOverrideServerStorage;

	private static RoleSkinModel? _Instance;

	public static RoleSkinModel Instance => _Instance;

	public void UpdateUnlockRoleSkin(IEnumerable<int> itemIdList)
	{
		foreach (int itemId in itemIdList)
		{
			GetRoleSkinData(itemId)?.UnlockSkin();
		}
	}

	public void UpdateUnlockRoleSkinDataFull(IEnumerable<int> itemIdList)
	{
		foreach (RoleSkinData value in RoleSkinMap.Values)
		{
			value.LockSkin();
		}
		foreach (int itemId in itemIdList)
		{
			GetRoleSkinData(itemId)?.UnlockSkin();
		}
	}

	public void UpdateWeaponSkinFirstWearRecord(IEnumerable<int> itemIdList)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (int itemId in itemIdList)
		{
			RoleSkinData roleSkinData = GetRoleSkinData(itemId);
			if (roleSkinData != null)
			{
				RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
				int suitWeaponSkinId = roleSkinConfig.SuitWeaponSkinId;
				if (suitWeaponSkinId > 0)
				{
					RecordSuitWeaponFirstWear(suitWeaponSkinId, isFirstWear: true);
				}
			}
		}
	}

	public void AddRoleSkinNewFlag(IEnumerable<int> itemIdList)
	{
		foreach (int itemId in itemIdList)
		{
			RoleSkinData roleSkinData = GetRoleSkinData(itemId);
			if (roleSkinData != null && !roleSkinData.IsOriginalSkin())
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.RoleSkinRedDot, itemId);
				NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.RoleSkinRedDot);
				EventSystem.Instance.Emit(EEventName.RoleSkinRedDotRefresh, roleSkinData.GetRoleId());
				EventSystem.Instance.Emit(EEventName.MainViewRoleButtonRefreshByRoleSkin);
			}
		}
	}

	public RoleSkinData? GetRoleSkinData(int itemId)
	{
		if (RoleSkinMap.TryGetValue(itemId, out RoleSkinData value))
		{
			return value;
		}
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId);
		if (itemDataTypeByConfigId != InventoryDefine.EItemDataType.RoleSkinItem)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("itemId", itemId);
			buffer[1] = ("itemType", itemDataTypeByConfigId);
			instance.Error((ELogModule)250, (ELogAuthor)59, "无效的皮肤道具id", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		RoleSkinData roleSkinData = new RoleSkinData(itemId);
		RoleSkinMap[itemId] = roleSkinData;
		return roleSkinData;
	}

	public RoleSkinData? GetRoleSkinDataByRoleId(int roleId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById == null)
		{
			return null;
		}
		int roleSkinId = roleDataById.GetRoleSkinId();
		return GetRoleSkinData(roleSkinId);
	}

	public RoleSkinData? GetRoleOriginalSkinData(int roleId, bool ifSelf = true)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId, ifSelf);
		if (roleDataById == null)
		{
			return null;
		}
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		int skinId = roleConfig.SkinId;
		return GetRoleSkinData(skinId);
	}

	public int GetRoleSkinIdByRoleId(int roleId)
	{
		return RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId() ?? (-1);
	}

	public bool CheckHasRoleSkin(int itemId)
	{
		return GetRoleSkinData(itemId)?.IsLocked() ?? false;
	}

	public void UnlockSkin(int itemId)
	{
		GetRoleSkinData(itemId)?.UnlockSkin();
	}

	public int GetSkinCountById(int itemId)
	{
		return GetRoleSkinData(itemId)?.GetItemCount() ?? (-1);
	}

	public List<UiDynamicTab> GetSkinTabList(bool isMainRole, int roleId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.SkinRootView);
		int count = viewTabList.Count;
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		for (int i = 0; i < count; i++)
		{
			UiDynamicTab item = viewTabList[i];
			if (FunctionModel.Instance.IsOpen(item.FunctionId) && (!(item.ChildViewName == EUiTabViewName.CalabashSkinTabView) || isMainRole) && (!(item.ChildViewName == EUiTabViewName.RoleOrnamentTabView) || CanShowOrnamentTab(roleId)))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private bool CanShowOrnamentTab(int roleId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleSkin> roleSkinConfigList = SkinConfig.Instance.GetRoleSkinConfigList(roleId);
		if (roleSkinConfigList == null)
		{
			return false;
		}
		foreach (RoleSkin item in roleSkinConfigList)
		{
			RoleSkin current = item;
			if (RoleOrnamentModel.Instance.GetSkinAllOrnaments(current.Id).Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public List<RoleSkinData> GetRoleSkinDataList(int roleId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleSkin> roleSkinConfigList = SkinConfig.Instance.GetRoleSkinConfigList(roleId);
		if (roleSkinConfigList == null)
		{
			return new List<RoleSkinData>();
		}
		List<RoleSkinData> list = new List<RoleSkinData>();
		foreach (RoleSkin item in roleSkinConfigList)
		{
			RoleSkin current = item;
			RoleSkinData roleSkinData = GetRoleSkinData(current.Id);
			if (roleSkinData != null)
			{
				list.Add(roleSkinData);
			}
		}
		list.Sort((RoleSkinData a, RoleSkinData b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			RoleSkin roleSkinConfig = a.GetRoleSkinConfig();
			int sortIndex = roleSkinConfig.SortIndex;
			roleSkinConfig = b.GetRoleSkinConfig();
			int sortIndex2 = roleSkinConfig.SortIndex;
			return sortIndex - sortIndex2;
		});
		return list;
	}

	public bool HasRoleSkinRedDotByRoleId(int roleId)
	{
		foreach (RoleSkinData roleSkinData2 in GetRoleSkinDataList(roleId))
		{
			RoleSkinData roleSkinData = GetRoleSkinData(roleSkinData2.GetItemId());
			if (roleSkinData != null && !roleSkinData.IsLocked() && NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoleSkinRedDot, roleSkinData2.GetItemId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckSuitWeaponFirstWear(int weaponSkinId)
	{
		TryLocalOverrideToServerStorage();
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)11) as ServerStorageSet).Has(weaponSkinId);
	}

	private void TryLocalOverrideToServerStorage()
	{
		if (HasOverrideServerStorage)
		{
			return;
		}
		HasOverrideServerStorage = true;
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.SuitWeaponFirstWearRecord);
		if (player == null)
		{
			return;
		}
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)11) as ServerStorageSet;
		foreach (var (value, flag2) in player)
		{
			if (flag2)
			{
				serverStorageSet.Add(value);
			}
		}
	}

	public void RecordSuitWeaponFirstWear(int weaponSkinId, bool isFirstWear)
	{
		TryLocalOverrideToServerStorage();
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)11) as ServerStorageSet;
		if (isFirstWear)
		{
			serverStorageSet.Add(weaponSkinId);
		}
		else
		{
			serverStorageSet.Remove(weaponSkinId);
		}
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.SuitWeaponFirstWearRecord) ?? new Dictionary<int, bool>();
		dictionary[weaponSkinId] = isFirstWear;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SuitWeaponFirstWearRecord, dictionary);
	}

	public static RoleSkinModel GetOrCreateInstance()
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
		_Instance = new RoleSkinModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleSkinModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
