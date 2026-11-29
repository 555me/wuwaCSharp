public interface IDrinksRequireInfo
{
	int RequireId { get; set; }

	EDrinksRequireType Type { get; set; }

	int? FlavorRangeId { get; set; }

	bool Completed { get; set; }
}
