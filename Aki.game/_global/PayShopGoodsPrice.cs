using System;
using Aki.Protocol;

public class PayShopGoodsPrice
{
	public int Id;

	public int Count;

	public int PromotionCount;

	public void Phrase(PayShopPrice data)
	{
		Id = data.Id;
		Count = data.Count;
		PromotionCount = data.PromotionCount;
	}

	public int GetDiscount()
	{
		return (int)Math.Ceiling((double)((Count - PromotionCount) * 100) / (double)Count);
	}

	public int GetDiscountNew()
	{
		return (int)Math.Floor((double)((Count - PromotionCount) * 100) / (double)PromotionCount);
	}
}
