using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

public class RoleTowerSettleTokenItem : LoopScrollMediumItemGrid<RoleTowerBuffDetailItemData>
{
	private RoleTowerBuffDetailItemData? ItemData;

	private Action<int>? ClickCallback;

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRefresh(RoleTowerBuffDetailItemData data, bool isSelected, int gridIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(data.TokenId);
		if (tokenCfg.HasValue)
		{
			RoleTowerModel instance = RoleTowerModel.Instance;
			RoleTowerToken value = tokenCfg.Value;
			Nullable tokenTypeCfg = instance.GetTokenTypeCfg(value.TypeId);
			InventoryConfig instance2 = InventoryConfig.Instance;
			value = tokenCfg.Value;
			string bottomTextId = instance2.GetItemConfigData(value.ItemId)?.Name;
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
			value = tokenCfg.Value;
			propMediumItemGrid.ItemConfigId = value.ItemId;
			object leftUpperIconPath;
			if (!tokenTypeCfg.HasValue)
			{
				leftUpperIconPath = null;
			}
			else
			{
				RoleTowerTokenType valueOrDefault = tokenTypeCfg.GetValueOrDefault();
				leftUpperIconPath = valueOrDefault.TagTexture;
			}
			propMediumItemGrid.LeftUpperIconPath = (string?)leftUpperIconPath;
			propMediumItemGrid.BottomTextId = bottomTextId;
			propMediumItemGrid.RightTopValue = ((data.Count > 1) ? $"×{data.Count}" : null);
			propMediumItemGrid.Data = data;
			Apply(propMediumItemGrid);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		if (ItemData != null)
		{
			ClickCallback?.Invoke(ItemData.TokenId);
		}
	}

	public override object GetKey(RoleTowerBuffDetailItemData data, int displayIndex)
	{
		return data.TokenId;
	}
}
