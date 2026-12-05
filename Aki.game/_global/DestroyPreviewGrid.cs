using UnrealEngine;

public class DestroyPreviewGrid : LoopScrollSmallItemGrid<TItem>
{
	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			BottomText = data.Count.ToString(),
			ItemConfigId = data.ItemData.ItemId
		};
		Apply(parameters);
		SetSelected(bSelected: false);
	}

	protected override void OnStart()
	{
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
	}

	public override void OnSelected(bool fireEvent)
	{
	}

	public override void OnDeselected(bool fireEvent)
	{
	}
}
