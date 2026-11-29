using CSharpScript.Game.Module.Item;

public class TipsDiceGameItemData : ItemTipsData
{
	public TipsDiceGameItemData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.DiceGameItem;
	}
}
