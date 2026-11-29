using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;

public class WeaponReplaceMediumItemGrid : LoopScrollMediumItemGrid<SelectablePropData>
{
	public ERoleViewSource Source;

	public int RoleId;

	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SetSelected(bSelected: true, bForce: true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(SelectablePropData data, bool isSelected, int gridIndex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int incId = data.IncId;
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		Nullable weaponConfig = weaponDataByIncId.GetWeaponConfig();
		MediumWarningPanelInfo warningPanelInfo = GetWarningPanelInfo(data);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
		propMediumItemGrid.Data = data;
		propMediumItemGrid.ItemConfigId = data.ItemId;
		propMediumItemGrid.IsLockVisible = data.GetIsLock();
		WeaponConf value = weaponConfig.Value;
		propMediumItemGrid.StarLevel = value.QualityId;
		propMediumItemGrid.Level = weaponDataByIncId.GetResonanceLevel();
		propMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		propMediumItemGrid.BottomTextParameter = new object[1] { weaponDataByIncId.GetLevel() };
		propMediumItemGrid.RoleHeadInfo = new RoleHeadInfo
		{
			RoleConfigId = data.RoleId
		};
		propMediumItemGrid.WarningPanelInfo = warningPanelInfo;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
		SetSelected(isSelected, bForce: true);
	}

	private MediumWarningPanelInfo? GetWarningPanelInfo(SelectablePropData data)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (Source == ERoleViewSource.WheelTower)
		{
			int incId = data.IncId;
			EnergyInfo selectedEnergyInfo = WheelTowerModel.Instance.SelectedEnergyInfo;
			if (selectedEnergyInfo == null)
			{
				return null;
			}
			if (!selectedEnergyInfo.GetWeaponCanUse(incId, RoleId))
			{
				int weaponOccupyRoleId = selectedEnergyInfo.GetWeaponOccupyRoleId(incId, RoleId);
				Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(weaponOccupyRoleId);
				if (roleConfig.HasValue)
				{
					string multiText = TextConfig.Instance.GetMultiText("WheelTower_Occupy_Tip");
					MediumWarningPanelInfo mediumWarningPanelInfo = new MediumWarningPanelInfo
					{
						TipText = multiText
					};
					RoleInfo value = roleConfig.Value;
					mediumWarningPanelInfo.IconPath = value.Card;
					return mediumWarningPanelInfo;
				}
			}
		}
		return null;
	}
}
