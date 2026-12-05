using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;

public class ShipTowerMediumItem : LoopScrollMediumItemGrid<ShipTowerMediumItemData>
{
	public Action<ShipTowerMediumItemData>? RefreshCallBack;

	public Func<int?>? GetStageIdCallback;

	protected override void OnStart()
	{
		SetToggleInteractive(state: false);
	}

	protected override void OnRefresh(ShipTowerMediumItemData data, bool isSelected, int gridIndex)
	{
		RefreshCallBack?.Invoke(data);
	}

	private bool IsRoleItem(ShipTowerMediumItemData data)
	{
		return data.IsBuff != true;
	}

	public void RefreshRecommend(ShipTowerMediumItemData data)
	{
		if (IsRoleItem(data))
		{
			RefreshRecommendRole(data);
		}
		else
		{
			RefreshRecommendBuff(data);
		}
	}

	public void RefreshRecommendRole(ShipTowerMediumItemData data)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance? roleInstanceById = RoleModel.Instance.GetRoleInstanceById(data.Id);
		RoleInfo value = ((roleInstanceById != null) ? new Nullable(roleInstanceById.GetRoleConfig()) : RoleConfig.Instance.GetRoleConfig(data.Id)).Value;
		bool flag = roleInstanceById != null;
		int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(data.Id, data.SkillBranchId);
		CharacterMediumItemGrid parameters = new CharacterMediumItemGrid
		{
			ItemConfigId = data.Id,
			SkinId = value.SkinId,
			BottomTextId = value.Name,
			IsDisable = !flag,
			ElementId = value.ElementId,
			SkillBranchIndex = ((roleBranchIndexById >= 0) ? new int?(roleBranchIndexById) : ((int?)null))
		};
		Apply(parameters);
	}

	public void RefreshRecommendBuff(ShipTowerMediumItemData data)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		ShipTowerBuffData shipTowerBuffData = ShipTowerModel.Instance?.GetBuffDataByBuffId(data.Id);
		Nullable val = ShipTowerConfig.Instance?.GetBuffCfgById(data.Id);
		InventoryConfig instance = InventoryConfig.Instance;
		int itemConfigId;
		if (!val.HasValue)
		{
			itemConfigId = 1;
		}
		else
		{
			SlashBuffToItem valueOrDefault = val.GetValueOrDefault();
			itemConfigId = valueOrDefault.ItemId;
		}
		Nullable itemConfig = instance.GetItemConfig(itemConfigId);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data
		};
		ItemInfo value = itemConfig.Value;
		propMediumItemGrid.ItemConfigId = value.Id;
		value = itemConfig.Value;
		propMediumItemGrid.BottomTextId = value.Name;
		propMediumItemGrid.IsDisable = !(shipTowerBuffData?.IsCanUse(GetStageIdCallback()) ?? false);
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
	}

	public void RefreshRecord(ShipTowerMediumItemData data)
	{
		if (IsRoleItem(data))
		{
			RefreshRecordRole(data);
		}
		else
		{
			RefreshRecordBuff(data);
		}
	}

	public void RefreshRecordRole(ShipTowerMediumItemData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(data.Id).Value;
		int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(data.Id, data.SkillBranchId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = data.Id;
		characterMediumItemGrid.SkinId = value.SkinId;
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { data.Count };
		characterMediumItemGrid.ElementId = value.ElementId;
		characterMediumItemGrid.SkillBranchIndex = ((roleBranchIndexById >= 0) ? new int?(roleBranchIndexById) : ((int?)null));
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		Apply(parameters);
	}

	public void RefreshRecordBuff(ShipTowerMediumItemData data)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ShipTowerConfig.Instance?.GetBuffCfgById(data.Id);
		InventoryConfig instance = InventoryConfig.Instance;
		int itemConfigId;
		if (!val.HasValue)
		{
			itemConfigId = 1;
		}
		else
		{
			SlashBuffToItem valueOrDefault = val.GetValueOrDefault();
			itemConfigId = valueOrDefault.ItemId;
		}
		Nullable itemConfig = instance.GetItemConfig(itemConfigId);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data
		};
		ItemInfo value = itemConfig.Value;
		propMediumItemGrid.ItemConfigId = value.Id;
		value = itemConfig.Value;
		propMediumItemGrid.BottomTextId = value.Name;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
	}

	public void OnForceSelected()
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
