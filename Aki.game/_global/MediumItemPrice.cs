public class MediumItemPrice : IMediumItemPrice
{
	public int CurPrice { get; set; }

	public int? OriginalPrice { get; set; }

	public string? TexPath { get; set; }

	public bool? CurrencyNotEnough { get; set; }
}
