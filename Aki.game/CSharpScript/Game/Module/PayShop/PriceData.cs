using System;

namespace CSharpScript.Game.Module.PayShop;

public class PriceData : IPriceData
{
	public Func<int> OwnNumber { get; set; }

	public int NowPrice { get; set; }

	public int? OriginalPrice { get; set; }

	public int CurrencyId { get; set; }

	public bool Enough { get; set; }

	public bool InDiscountTime { get; set; }
}
