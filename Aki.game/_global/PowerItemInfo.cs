public class PowerItemInfo
{
	public string ItemName = "";

	private int InnerItemId;

	public int StackValue;

	public int RenewValue;

	public int CostValue;

	public int ShopId;

	public int GoodsId;

	public bool IsHideWhenZero;

	public int RemainCount;

	public int ItemId
	{
		get
		{
			return InnerItemId;
		}
		set
		{
			InnerItemId = value;
			if (InnerItemId <= 2000)
			{
				ShopId = 6;
			}
			else
			{
				ShopId = 7;
			}
		}
	}

	public PowerItemInfo(int itemId)
	{
		ItemId = itemId;
	}
}
