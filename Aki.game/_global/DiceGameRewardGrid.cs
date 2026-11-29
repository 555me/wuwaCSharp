using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

internal class DiceGameRewardGrid : LoopScrollSmallItemGrid<TItem>
{
	internal Func<TItem, bool>? ShowReceivedCallBack;

	internal Func<TItem, bool>? ShowReceivableCallBack;

	private int ConfigId;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		RefreshItem(data);
	}

	internal void RefreshItem(TItem data)
	{
		ConfigId = data.ItemData.ItemId;
		string text = InventoryConfig.Instance.GetItemConfigData(ConfigId)?.IconSprite;
		bool flag = !string.IsNullOrEmpty(text);
		string itemSmallGridQualityBg = DiceGameUtil.GetItemSmallGridQualityBg(ConfigId);
		Apply(new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			SpriteIconPath = (flag ? text : null),
			IsIconHide = (flag ? new bool?(true) : ((bool?)null)),
			QualityIcon = (string.IsNullOrEmpty(itemSmallGridQualityBg) ? null : itemSmallGridQualityBg),
			BottomText = ((data.Count > 0) ? $"{data.Count}" : string.Empty),
			IsReceivedVisible = ShowReceivedCallBack?.Invoke(data),
			IsReceivableVisible = ShowReceivableCallBack?.Invoke(data)
		});
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ConfigId);
	}
}
