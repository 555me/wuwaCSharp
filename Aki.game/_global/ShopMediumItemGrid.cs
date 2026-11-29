using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class ShopMediumItemGrid : LoopScrollMediumItemGrid<ShopItemFullInfo>
{
	public ShopItemFullInfo? ItemInfo;

	protected override void OnRefresh(ShopItemFullInfo data, bool isSelected, int gridIndex)
	{
		if (data != null)
		{
			SetSelected(isSelected);
			ItemInfo = data;
			PropMediumItemGrid parameters = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = data.ItemId,
				IsProhibit = data.IsLocked,
				StarLevel = data.ItemInfo.QualityId,
				BottomTextId = data.ItemInfo.Name,
				IsDisable = data.IsSoldOut(),
				IsOmitBottomText = true
			};
			Apply(parameters);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		ShopModel.Instance.OpenItemInfo = ItemInfo;
		EventSystem.Instance.Emit(EEventName.OpenItemInfo);
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
