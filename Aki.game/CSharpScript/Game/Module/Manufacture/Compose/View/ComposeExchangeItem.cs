using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Manufacture.Common;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeExchangeItem : LoopScrollMediumItemGrid<ISingleItemInfo>
{
	protected override void OnRefresh(ISingleItemInfo data, bool isSelected, int gridIndex)
	{
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(data.Proto_ItemId);
		int currentExchangeConsume = ComposeModel.Instance.CurrentExchangeConsume;
		int num = ((currentExchangeConsume > 0) ? currentExchangeConsume : 2);
		string text = "";
		text = ((itemCountByConfigId >= num) ? StringUtils.Format("<color=#ffffff>{0}</color>", new string[1] { itemCountByConfigId.ToString() }) : StringUtils.Format("<color=#dc0300>{0}</color>", new string[1] { itemCountByConfigId.ToString() }));
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			BottomText = text,
			IsDisable = (itemCountByConfigId < num)
		};
		if (data.Proto_IsUnlock)
		{
			propMediumItemGrid.ItemConfigId = data.Proto_ItemId;
		}
		Apply(propMediumItemGrid);
		SetIsPhantomLock(!data.Proto_IsUnlock);
		SetSelected(bSelected: false);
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
