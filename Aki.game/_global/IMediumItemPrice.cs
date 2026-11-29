public interface IMediumItemPrice
{
	int CurPrice { get; set; }

	int? OriginalPrice { get; set; }

	string? TexPath { get; set; }

	bool? CurrencyNotEnough { get; set; }
}
