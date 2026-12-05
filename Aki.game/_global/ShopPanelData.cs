public class ShopPanelData
{
	public int ItemId;

	public object? ParamData;

	public int CurrencyId;

	public int SingleBuyCount;

	public int SingleBuyPrice;

	public int BoughtCount;

	public int BuyLimit;

	public bool IsLock;

	public object? LockText;

	public bool InSellTime;

	public TBuySuccess? BuySuccessFunction;

	public bool IsSoldOut()
	{
		if (BuyLimit > 0)
		{
			return BoughtCount == BuyLimit;
		}
		return false;
	}

	public bool IsInteractive()
	{
		if (!IsSoldOut() && InSellTime)
		{
			return !IsLock;
		}
		return false;
	}
}
