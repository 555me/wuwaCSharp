using CSharpScript.Game.Module.Util;

public class GameplayShopGridItem : GameplayShopItem, IGridProxy<IGameplayShopItemProxy>
{
	public IScrollViewDelegate<IGridProxy<IGameplayShopItemProxy>, IGameplayShopItemProxy>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Refresh(IGameplayShopItemProxy data, bool isSelected, int gridIndex)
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

	public object GetKey(IGameplayShopItemProxy data, int gridIndex)
	{
		return gridIndex;
	}
}
