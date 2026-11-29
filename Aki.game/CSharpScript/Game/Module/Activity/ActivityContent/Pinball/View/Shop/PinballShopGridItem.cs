using CSharpScript.Game.Module.Util;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Shop;

public class PinballShopGridItem : PinballShopItem, IGridProxy<PinballShopItemProxy>
{
	public IScrollViewDelegate<IGridProxy<PinballShopItemProxy>, PinballShopItemProxy>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Refresh(PinballShopItemProxy data, bool isSelected, int gridIndex)
	{
		RefreshByData(data);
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

	public object GetKey(PinballShopItemProxy data, int gridIndex)
	{
		return gridIndex;
	}
}
