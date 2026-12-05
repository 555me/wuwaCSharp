using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

public class AdventureTargetRewardItem : LoopScrollMediumItemGrid<TItem>
{
	public Func<int, int>? GetRolePositionFunc;

	public Func<int, bool>? IsHighlightIndex;

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		SetSelected(isSelected);
		int itemId = data.ItemData.ItemId;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData != null)
		{
			PropMediumItemGrid parameters = new PropMediumItemGrid
			{
				Data = data,
				IsOmitBottomText = true,
				BottomText = data.Count.ToString(),
				ItemConfigId = itemId,
				StarLevel = itemConfigData.QualityId,
				IsReceivedFlagVisible = false
			};
			Apply(parameters);
		}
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
		SetSelected(bSelected: false, bForce: true);
	}
}
