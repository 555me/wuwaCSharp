using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using UnrealEngine;

public class RoleTowerTokenItem : LoopScrollMediumItemGrid<RoleTowerTokenItemData>
{
	private RoleTowerTokenItemData? ItemData;

	public Action<RoleTowerTokenItemData>? OnItemClickCallback;

	private bool? IsLastSelected;

	protected override void OnRefresh(RoleTowerTokenItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UpdateTokenInfo();
		UpdateTokenSelected();
		if (data.IsSelected)
		{
			OnExtendToggleStateChanged((EToggleState)1);
		}
	}

	public void UpdateTokenInfo()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerTokenItemData itemData = ItemData;
		Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(itemData.TokenId);
		if (tokenCfg.HasValue)
		{
			bool flag = itemData.Mode == ERoleTowerTokenViewMode.Codex;
			RoleTowerTokenData tokenState = RoleTowerModel.Instance.GetTokenState(itemData.TokenId);
			int tokenCount = RoleTowerModel.Instance.GetTokenCount(itemData.TokenId);
			bool flag2 = flag;
			RoleTowerModel instance = RoleTowerModel.Instance;
			RoleTowerToken value = tokenCfg.Value;
			Nullable tokenTypeCfg = instance.GetTokenTypeCfg(value.TypeId);
			object obj;
			if (!tokenTypeCfg.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleTowerTokenType valueOrDefault = tokenTypeCfg.GetValueOrDefault();
				obj = valueOrDefault.TagTexture;
			}
			string leftUpperIconPath = (string)obj;
			InventoryConfig instance2 = InventoryConfig.Instance;
			value = tokenCfg.Value;
			string bottomTextId = instance2.GetItemConfigData(value.ItemId)?.Name;
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
			value = tokenCfg.Value;
			propMediumItemGrid.ItemConfigId = value.ItemId;
			propMediumItemGrid.BottomTextId = bottomTextId;
			propMediumItemGrid.Level = (flag2 ? ((int?)null) : new int?(tokenCount));
			propMediumItemGrid.IsDisable = !flag && !RoleTowerModel.Instance.CanEquipToken(itemData.TokenId);
			propMediumItemGrid.IsRecommendVisible = !flag && itemData.IsRecommend;
			propMediumItemGrid.IsNewVisible = !flag && !itemData.IsRecommend && (tokenState?.IsNew ?? false);
			propMediumItemGrid.LeftUpperIconPath = leftUpperIconPath;
			propMediumItemGrid.Data = itemData;
			PropMediumItemGrid parameters = propMediumItemGrid;
			Apply(parameters);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		if (ItemData != null)
		{
			ItemData.IsSelected = true;
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			OnItemClickCallback?.Invoke(ItemData);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		RoleTowerTokenItemData? itemData = ItemData;
		if (itemData == null)
		{
			return true;
		}
		return !itemData.IsSelected;
	}

	public void UpdateTokenSelected()
	{
		bool flag = ItemData?.IsSelected ?? false;
		if (flag != IsLastSelected)
		{
			SetSelected(flag, bForce: true);
			IsLastSelected = flag;
		}
	}
}
