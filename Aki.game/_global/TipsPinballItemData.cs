using CSharpScript.Game.Module.Item;

public class TipsPinballItemData : TipsMaterialData
{
	public TipsPinballItemData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.PinballItem;
	}
}
