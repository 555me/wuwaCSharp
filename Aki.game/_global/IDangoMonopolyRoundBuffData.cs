public interface IDangoMonopolyRoundBuffData
{
	int DangoId { get; }

	int PropertyId { get; }

	int GridId { get; }

	bool IsActive { get; }

	string DangoIcon { get; }

	string DangoName { get; }

	string PropertyDesc { get; }

	string PropertyTitle { get; }
}
