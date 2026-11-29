using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;

public class WheelTowerEnhanceRoleGridItem : LoopScrollMediumItemGrid<int>
{
	private int RoleId;

	private Action<int>? ToggleClickCallback;

	protected override void OnStart()
	{
		GetItemGridExtendToggle().bLockStateOnSelect = true;
		BindOnExtendToggleStateChanged(OnExtendToggleStateChangedInternal);
		BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnExtendToggleClickedInternal();
		});
	}

	protected override void OnRefresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		if (roleId == 0)
		{
			Apply(new OnlyEmptyItemGrid
			{
				IsClickable = false
			});
			SetSelected(bSelected: false, bForce: true);
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			SetUseFixedAsync(bUseFixedAsync: true);
			CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
			{
				ItemConfigId = roleId
			};
			RoleInfo value = roleConfig.Value;
			characterMediumItemGrid.SkinId = value.SkinId;
			value = roleConfig.Value;
			characterMediumItemGrid.BottomTextId = value.Name;
			value = roleConfig.Value;
			characterMediumItemGrid.ElementId = value.ElementId;
			CharacterMediumItemGrid characterMediumItemGrid2 = characterMediumItemGrid;
			int specialUpRoleAddEnergy = WheelTowerModel.Instance.GetSpecialUpRoleAddEnergy(roleId);
			if (specialUpRoleAddEnergy > 0)
			{
				characterMediumItemGrid2.ShowCostData = new MediumItemGridCostComponentData
				{
					Text = $"+{specialUpRoleAddEnergy}",
					Cost = 0,
					Color = TowerData.highColor.Value
				};
			}
			Apply(characterMediumItemGrid2);
			SetSelected(isSelected, bForce: true);
		}
	}

	public void SetToggleClickCallback(Action<int> callback)
	{
		ToggleClickCallback = callback;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	private void OnExtendToggleStateChangedInternal(MediumItemGridExtendCallback callback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callback.State == 1)
		{
			ToggleClickCallback?.Invoke(RoleId);
		}
	}

	private void OnExtendToggleClickedInternal()
	{
		if (!IsSelected)
		{
			ToggleClickCallback?.Invoke(RoleId);
		}
	}
}
