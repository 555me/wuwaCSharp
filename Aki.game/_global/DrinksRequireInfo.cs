public class DrinksRequireInfo : IDrinksRequireInfo
{
	public int RequireId { get; set; }

	public EDrinksRequireType Type { get; set; }

	public int? FlavorRangeId { get; set; }

	public bool Completed { get; set; }
}
