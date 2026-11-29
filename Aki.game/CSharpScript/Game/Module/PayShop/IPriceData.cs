using System;

namespace CSharpScript.Game.Module.PayShop;

public interface IPriceData
{
	Func<int> OwnNumber { get; set; }

	int NowPrice { get; set; }

	int? OriginalPrice { get; set; }

	int CurrencyId { get; set; }

	bool Enough { get; set; }

	bool InDiscountTime { get; set; }
}
