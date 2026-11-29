using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Birthday.View;

public class BirthdayRewardItem : CommonItemSmallItemGrid
{
	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		ConfigId = itemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			BottomText = ((count > 0) ? $"{count}" : ""),
			IsReceivedVisible = ShowReceivedCallBack?.Invoke(data),
			IsBirthdayEffectVisible = (GridIndex == 0)
		};
		Apply(parameters);
	}
}
