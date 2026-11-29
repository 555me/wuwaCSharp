public interface IKingShipAttributeItemData
{
	int AttributeId { get; set; }

	int MaxCount { get; set; }

	int MinCount { get; set; }

	int Current { get; set; }

	bool IsDefaultEnable { get; set; }
}
