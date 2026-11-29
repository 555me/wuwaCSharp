public class GachaTagInfo
{
	public EGachaTagKind Kind;

	public string? Text;

	public int? DiscountPct;

	public GachaTagInfo(EGachaTagKind kind, string? text = null, int? discountPct = null)
	{
		Kind = kind;
		Text = text;
		DiscountPct = discountPct;
	}
}
