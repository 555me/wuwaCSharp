using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

internal class DiceGameRewardGrid : LoopScrollSmallItemGrid<TItem>
{
	private const string TopRightTagTextColor = "#1c4a02";

	private const string TopRightTagBgColor = "#7ec15d";

	internal Func<TItem, bool>? ShowReceivedCallBack;

	internal Func<TItem, bool>? ShowReceivableCallBack;

	private int ConfigId;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		RefreshItem(data);
	}

	internal void RefreshItem(TItem data, string? topRightText = null)
	{
		ConfigId = data.ItemData.ItemId;
		string text = InventoryConfig.Instance.GetItemConfigData(ConfigId)?.IconSprite;
		bool flag = !string.IsNullOrEmpty(text);
		string itemSmallGridQualityBg = DiceGameUtil.GetItemSmallGridQualityBg(ConfigId);
		bool flag2 = !string.IsNullOrEmpty(topRightText);
		Apply(new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			SpriteIconPath = (flag ? text : null),
			IsIconHide = (flag ? new bool?(true) : ((bool?)null)),
			QualityIcon = (string.IsNullOrEmpty(itemSmallGridQualityBg) ? null : itemSmallGridQualityBg),
			BottomText = ((data.Count > 0) ? $"{data.Count}" : string.Empty),
			TopRightText = topRightText,
			TopRightTextColor = (flag2 ? "#1c4a02" : null),
			TopRightTextBgColor = (flag2 ? "#7ec15d" : null),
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
