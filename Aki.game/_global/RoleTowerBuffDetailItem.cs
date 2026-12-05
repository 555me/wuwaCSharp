using System;
using Aki.Config;
using UnrealEngine;

public class RoleTowerBuffDetailItem : LoopScrollSmallItemGrid<RoleTowerBuffDetailItemData>
{
	private RoleTowerBuffDetailItemData? ItemData;

	private Action<int>? ClickCallback;

	private bool? IsLastSelected;

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRefresh(RoleTowerBuffDetailItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UpdateTokenInfo();
		UpdateSelected();
	}

	private void UpdateTokenInfo()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerBuffDetailItemData itemData = ItemData;
		Nullable tokenCfg = RoleTowerModel.Instance.GetTokenCfg(itemData.TokenId);
		if (tokenCfg.HasValue)
		{
			int tokenCount = RoleTowerModel.Instance.GetTokenCount(itemData.TokenId);
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid();
			RoleTowerToken value = tokenCfg.Value;
			propSmallItemGrid.ItemConfigId = value.ItemId;
			propSmallItemGrid.BottomText = ((tokenCount > 0) ? tokenCount.ToString() : string.Empty);
			propSmallItemGrid.Data = itemData;
			Apply(propSmallItemGrid);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
		IsLastSelected = true;
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
		IsLastSelected = false;
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (ItemData != null && (int)state == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
	}

	protected override void OnExtendToggleClicked()
	{
		if (ItemData != null)
		{
			ClickCallback?.Invoke(ItemData.TokenId);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		return (int)GetItemGridExtendToggle().GetToggleState() != 1;
	}

	private void UpdateSelected()
	{
		bool flag = ItemData?.IsSelected ?? false;
		if (flag != IsLastSelected)
		{
			SetSelected(flag, bForce: true);
			IsLastSelected = flag;
		}
	}

	public override object GetKey(RoleTowerBuffDetailItemData data, int displayIndex)
	{
		return data.TokenId;
	}
}
