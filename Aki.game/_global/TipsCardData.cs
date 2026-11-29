using CSharpScript.Game.Module.Item;

public class TipsCardData : ItemTipsData
{
	public TipsCardData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.Card;
	}
}
