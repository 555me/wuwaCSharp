using CSharpScript.Game.Module.Item;

public class TipsHeadData : ItemTipsData
{
	public TipsHeadData(ItemTipsParam data)
		: base(data)
	{
		ItemType = EItemTipsType.Head;
	}
}
