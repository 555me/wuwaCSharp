using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Skin.Tab.Weapon;

public class WeaponSkinViewModel : ViewModelBase<EWeaponSkinTabViewData>
{
	private ISkinViewData ViewData;

	private int PrevEquipSkinIdInternal = -1;

	public int PrevEquipSkinId => PrevEquipSkinIdInternal;

	public WeaponSkinViewModel()
	{
		List<WeaponSkinData> value = new List<WeaponSkinData>();
		DataMap[EWeaponSkinTabViewData.SkinDataList] = value;
		DataMap[EWeaponSkinTabViewData.IsInShowWeapon] = false;
		DataMap[EWeaponSkinTabViewData.EquipSkinId] = null;
		DataMap[EWeaponSkinTabViewData.SelectedSkinId] = null;
		DataMap[EWeaponSkinTabViewData.WeaponUiVisible] = true;
	}

	public void Init(ISkinViewData viewData)
	{
		ViewData = viewData;
		InitSkinWeaponGridDataList();
		InitSelectedWeaponSkinId();
	}

	public void SetIsInShowWeapon(bool showWeapon, bool notNotify = false)
	{
		SetData(EWeaponSkinTabViewData.IsInShowWeapon, showWeapon, notNotify);
	}

	public bool GetIsInShowWeapon()
	{
		return (bool)GetData(EWeaponSkinTabViewData.IsInShowWeapon);
	}

	public void SetEquipSkinId(int equipSkinId, bool notNotify = false)
	{
		SetData(EWeaponSkinTabViewData.EquipSkinId, equipSkinId, notNotify);
	}

	public int GetEquipSkinId()
	{
		return (int)GetData(EWeaponSkinTabViewData.EquipSkinId);
	}

	public void SetSelectedSkinId(int skinId, bool notNotify = false)
	{
		SetData(EWeaponSkinTabViewData.SelectedSkinId, skinId, notNotify);
	}

	public int GetSelectedSkinId()
	{
		return (int)GetData(EWeaponSkinTabViewData.SelectedSkinId);
	}

	public List<WeaponSkinData> GetSkinDataList()
	{
		return (List<WeaponSkinData>)GetData(EWeaponSkinTabViewData.SkinDataList);
	}

	public void SetWeaponUiVisible(bool visible, bool notNotify = false)
	{
		SetData(EWeaponSkinTabViewData.WeaponUiVisible, visible, notNotify);
	}

	public bool GetWeaponUiVisible()
	{
		return (bool)GetData(EWeaponSkinTabViewData.WeaponUiVisible);
	}

	public void AddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.EquipWeaponSkin, OnEquipWeaponSkin);
		EventSystem.Instance.Add<int>(EEventName.UninstallWeaponSkin, OnUninstallWeaponSkin);
	}

	public void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.EquipWeaponSkin, (Delegate)new Action<int, int>(OnEquipWeaponSkin));
		EventSystem.Instance.Remove(EEventName.UninstallWeaponSkin, (Delegate)new Action<int>(OnUninstallWeaponSkin));
	}

	private void OnEquipWeaponSkin(int roleId, int skinId)
	{
		if (ViewData.RoleId == roleId)
		{
			PrevEquipSkinIdInternal = GetEquipSkinId();
			SetEquipSkinId(skinId);
		}
	}

	private void OnUninstallWeaponSkin(int roleId)
	{
		if (ViewData.RoleId == roleId)
		{
			PrevEquipSkinIdInternal = GetEquipSkinId();
			SetEquipSkinId(-1);
		}
	}

	private void InitSkinWeaponGridDataList()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf value = WeaponModel.Instance.GetWeaponDataByIncId(ViewData.WeaponId).GetWeaponConfig().Value;
		int weaponType = value.WeaponType;
		IReadOnlyList<WeaponSkin> weaponSkinConfigListByType = SkinConfig.Instance.GetWeaponSkinConfigListByType(weaponType);
		int roleId = ViewData.RoleId;
		WeaponSkinData item = CreateWeaponSkinGridData(-1, roleId);
		List<WeaponSkinData> skinDataList = GetSkinDataList();
		skinDataList.Add(item);
		foreach (WeaponSkin item3 in weaponSkinConfigListByType)
		{
			WeaponSkin current = item3;
			if (!current.HideInSkinView)
			{
				WeaponSkinData item2 = CreateWeaponSkinGridData(current.Id, roleId);
				skinDataList.Add(item2);
			}
		}
	}

	private WeaponSkinData CreateWeaponSkinGridData(int skinId, int roleId)
	{
		return new WeaponSkinData(skinId, roleId);
	}

	public void InitSelectedWeaponSkinId()
	{
		int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(ViewData.RoleId);
		SetEquipSkinId(skinIdByRoleId);
		int dataIndexBySkinId = GetDataIndexBySkinId(skinIdByRoleId);
		List<WeaponSkinData> skinDataList = GetSkinDataList();
		SetSelectedSkinId(skinDataList[dataIndexBySkinId].SkinId);
	}

	public void RefreshEquipSkinId()
	{
		int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(ViewData.RoleId);
		if (GetEquipSkinId() != skinIdByRoleId)
		{
			SetEquipSkinId(skinIdByRoleId, notNotify: true);
		}
	}

	public int GetDataIndexBySkinId(int skinId)
	{
		int num = GetSkinDataList().FindIndex((WeaponSkinData data) => data.SkinId == skinId);
		return (num >= 0) ? num : 0;
	}

	public bool GridItemCanExecuteChange(object parameters)
	{
		int skinId = ((WeaponSkinData)parameters).SkinId;
		return GetSelectedSkinId() != skinId;
	}
}
