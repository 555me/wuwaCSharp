using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Skin;

public class WeaponSkinGridItem : LoopScrollSmallItemGrid<WeaponSkinData>
{
	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SetSelected(bSelected: true, bForce: true);
		}
		WeaponSkinData weaponSkinData = Data as WeaponSkinData;
		if (weaponSkinData.IsNew)
		{
			NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.WeaponSkinRedDot, weaponSkinData.SkinId);
			SetNewFlagVisible(false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(WeaponSkinData data, bool isSelected, int gridIndex)
	{
		Data = data;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IconPath = (data.IsEmptyData ? SkinConfig.Instance.GetDefaultWeaponSkinIconPath() : null),
			ItemConfigId = (data.IsEmptyData ? ((int?)null) : new int?(data.SkinId)),
			IsNewVisible = data.IsNew
		};
		Apply(parameters);
		SetSelected(isSelected);
		SetLockBlackVisible(data.GetIsLock());
		RefreshVisible();
	}

	public void RefreshVisible()
	{
		WeaponSkinData weaponSkinData = Data as WeaponSkinData;
		SetSelectVisible(weaponSkinData.IsCurrentEquipSkinId());
		if (weaponSkinData.IsCurrentEquipSkinId())
		{
			SetRoleHead(null);
			return;
		}
		int? num = WeaponSkinModel.Instance?.GetRoleIdBySkinId(weaponSkinData.SkinId);
		if (!num.HasValue)
		{
			SetRoleHead(null);
		}
		else
		{
			SetRoleHead((RoleSkinModel.Instance?.GetRoleSkinDataByRoleId(num.Value))?.GetItemId());
		}
	}
}
