using System;

public struct FloroRanchShopTipViewParam
{
	public int ToyPoint;

	public Action<int> SellCallback;

	public Action<bool> ShowToyListCallback;
}
