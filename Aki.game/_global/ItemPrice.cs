public class ItemPrice
{
	public readonly int CoinId;

	public readonly int CoinPrice;

	public readonly int OriginalPrice;

	public ItemPrice(int id, int price, int originPrice)
	{
		CoinId = id;
		CoinPrice = price;
		OriginalPrice = originPrice;
	}
}
