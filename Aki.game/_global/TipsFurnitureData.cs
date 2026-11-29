using CSharpScript.Game.Module.Item;

public class TipsFurnitureData : ItemTipsData
{
	public TipsFurnitureData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.Furniture;
	}
}
