public interface ITipsAttributeItemData
{
	int Id { get; set; }

	bool IsMainAttribute { get; set; }

	string Name { get; set; }

	string IconPath { get; set; }

	double Value { get; set; }

	bool IsRatio { get; set; }
}
