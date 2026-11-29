using CSharpScript.Game.Module.Util;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabSmallItemGrid : SmallItemGrid, IGridProxy<IGrabItemData>
{
	public IScrollViewDelegate<IGridProxy<IGrabItemData>, IGrabItemData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Refresh(IGrabItemData data, bool isSelected, int gridIndex)
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.ItemId,
			BottomText = data.Count.ToString()
		};
		Apply(parameters);
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(IGrabItemData data, int gridIndex)
	{
		return GridIndex;
	}
}
