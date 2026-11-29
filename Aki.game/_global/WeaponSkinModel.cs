using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Skin;

[Model(0)]
public class WeaponSkinModel : ModelBase
{
	private readonly Dictionary<int, int> UnLockSkinDataMap;

	private readonly Dictionary<int, int> RoleWeaponSkinDataMap;

	private static WeaponSkinModel? _Instance;

	public static WeaponSkinModel Instance => _Instance;

	public WeaponSkinModel()
	{
		UnLockSkinDataMap = new Dictionary<int, int>();
		RoleWeaponSkinDataMap = new Dictionary<int, int>();
	}

	protected override bool OnClear()
	{
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.WeaponSkinRedDot);
		return true;
	}

	private bool TryAddWeaponSkinRedDot(int configId)
	{
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.WeaponSkinRedDot, configId))
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.WeaponSkinRedDot, configId);
		return true;
	}

	private void NotifyFightWeaponSkinChange(int roleId, int skinId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (skinId == -1)
		{
			WeaponConf itemConfig = WeaponModel.Instance.GetWeaponDataByRoleDataId(roleId).GetItemConfig();
			int modelId = itemConfig.ModelId;
			EventSystem.Instance.Emit(EEventName.FightWeaponSkinChange, roleId, modelId);
		}
		else
		{
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(skinId);
			int modelId2 = weaponSkinConfig.ModelId;
			EventSystem.Instance.Emit(EEventName.FightWeaponSkinChange, roleId, modelId2);
		}
	}

	private void SetWeaponSkinData(IList<RoleSkinEquipData> skinEquipDataList)
	{
		foreach (RoleSkinEquipData skinEquipData in skinEquipDataList)
		{
			RoleWeaponSkinDataMap[skinEquipData.RoleID] = skinEquipData.SkinItemId;
			NotifyFightWeaponSkinChange(skinEquipData.RoleID, skinEquipData.SkinItemId);
		}
	}

	public void UpdateWeaponSkinData(int roleId, int weaponSkinId)
	{
		RoleWeaponSkinDataMap[roleId] = weaponSkinId;
		NotifyFightWeaponSkinChange(roleId, weaponSkinId);
	}

	public void NotifyWeaponSkinData(IList<RoleSkinEquipData>? skinEquipDataList)
	{
		if (skinEquipDataList != null)
		{
			SetWeaponSkinData(skinEquipDataList);
		}
	}

	public void EquipWeaponSkinData(IList<RoleSkinEquipData>? skinEquipDataList)
	{
		if (skinEquipDataList != null)
		{
			SetWeaponSkinData(skinEquipDataList);
			RoleSkinEquipData val = skinEquipDataList[0];
			EventSystem.Instance.Emit(EEventName.EquipWeaponSkin, val.RoleID, val.SkinItemId);
		}
	}

	public void DeleteWeaponSkinData(int roleId)
	{
		RoleWeaponSkinDataMap.Remove(roleId);
		EventSystem.Instance.Emit(EEventName.UninstallWeaponSkin, roleId);
		NotifyFightWeaponSkinChange(roleId, -1);
		Log.Instance.Info((ELogModule)254, (ELogAuthor)10, "武器皮肤卸载", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
	}

	public int GetSkinIdByRoleId(int roleId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById != null && roleDataById.IsTrialRole())
		{
			return (roleDataById as RoleRobotData).GetWeaponData()?.GetSkinId() ?? (-1);
		}
		if (RoleWeaponSkinDataMap.TryGetValue(roleId, out var value))
		{
			return value;
		}
		return -1;
	}

	public int? GetRoleIdBySkinId(int skinId)
	{
		foreach (KeyValuePair<int, int> item in RoleWeaponSkinDataMap)
		{
			if (item.Value == skinId)
			{
				return item.Key;
			}
		}
		return null;
	}

	public void NotifyAllUnlockSkinData(IList<int> skinIdList)
	{
		foreach (int skinId in skinIdList)
		{
			UnLockSkinDataMap[skinId] = 1;
		}
		Log.Instance.Info((ELogModule)254, (ELogAuthor)10, "武器皮肤登录推送", new ReadOnlySpan<(string, object)>(("skinIdList", (object)skinIdList)));
	}

	public void SetUnlockSkinData(IList<int> skinIdList)
	{
		foreach (int skinId in skinIdList)
		{
			UnLockSkinDataMap[skinId] = 1;
			TryAddWeaponSkinRedDot(skinId);
		}
		Log.Instance.Info((ELogModule)254, (ELogAuthor)10, "武器皮肤添加", new ReadOnlySpan<(string, object)>(("skinIdList", (object)skinIdList)));
	}

	public void RefreshUnlockSkinData(IList<int> skinIdList)
	{
		UnLockSkinDataMap.Clear();
		foreach (int skinId in skinIdList)
		{
			UnLockSkinDataMap[skinId] = 1;
		}
	}

	public int GetSkinCountById(int skinId)
	{
		if (UnLockSkinDataMap.TryGetValue(skinId, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool HasWeaponSkinRedDot(int skinType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (WeaponSkin item in SkinConfig.Instance.GetWeaponSkinConfigListByType(skinType))
		{
			WeaponSkin current = item;
			if (UnLockSkinDataMap.ContainsKey(current.Id) && !current.HideInSkinView && NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.WeaponSkinRedDot, current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotWeaponSkinCondition(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(roleId);
		if (weaponInstanceByRoleId == null)
		{
			return false;
		}
		WeaponConf value = weaponInstanceByRoleId.GetWeaponConfig().Value;
		int weaponType = value.WeaponType;
		return HasWeaponSkinRedDot(weaponType);
	}

	public static WeaponSkinModel GetOrCreateInstance()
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
		_Instance = new WeaponSkinModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeaponSkinModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
