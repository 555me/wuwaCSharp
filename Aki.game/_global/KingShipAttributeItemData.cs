public class KingShipAttributeItemData : IKingShipAttributeItemData
{
	public int AttributeId { get; set; }

	public int MaxCount { get; set; }

	public int MinCount { get; set; }

	public int Current { get; set; }

	public bool IsDefaultEnable { get; set; }
}
