using Aki.Protocol;

public class GiftItemData
{
	public readonly int ItemId;

	public readonly int ItemCount;

	public readonly int IncId;

	public PhantomItem? PhantomItemData;

	public GiftItemData(int itemId, int itemCount, int incId)
	{
		ItemId = itemId;
		ItemCount = itemCount;
		IncId = incId;
	}

	public void SetPhantomItemData(PhantomItem data)
	{
		PhantomItemData = data;
	}
}
