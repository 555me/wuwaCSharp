using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class MotorcycleRewardItemGrid : LoopScrollSmallItemGrid<TItem>
{
	private int ConfigId;

	private bool AllowClickBack = true;

	public Func<TItem, bool>? ShowReceivedCallBack;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		ConfigId = itemData.ItemId;
		Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(ConfigId);
		if (motorStickerConfig.HasValue)
		{
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
			{
				Data = data
			};
			MotorSticker value = motorStickerConfig.Value;
			propSmallItemGrid.IconPath = value.Icon;
			value = motorStickerConfig.Value;
			propSmallItemGrid.QualityId = value.QualityId;
			propSmallItemGrid.BottomText = ((count > 0) ? count.ToString() : "");
			propSmallItemGrid.IsReceivedVisible = ShowReceivedCallBack?.Invoke(data) ?? false;
			PropSmallItemGrid parameters = propSmallItemGrid;
			Apply(parameters);
		}
		else
		{
			PropSmallItemGrid parameters2 = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count > 0) ? count.ToString() : ""),
				IsReceivedVisible = (ShowReceivedCallBack?.Invoke(data) ?? false)
			};
			Apply(parameters2);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	public void SetAllowClickBack(bool isAllow)
	{
		AllowClickBack = isAllow;
	}

	protected override void OnExtendToggleClicked()
	{
		if (AllowClickBack)
		{
			ItemController.Instance.OpenItemTipsByItemId(ConfigId);
		}
	}
}
