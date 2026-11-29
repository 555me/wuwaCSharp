public class TipsAttributeItemData : ITipsAttributeItemData
{
	public int Id { get; set; }

	public bool IsMainAttribute { get; set; }

	public string Name { get; set; }

	public string IconPath { get; set; }

	public double Value { get; set; }

	public bool IsRatio { get; set; }
}
