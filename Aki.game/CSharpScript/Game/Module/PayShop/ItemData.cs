namespace CSharpScript.Game.Module.PayShop;

public class ItemData : IItemData
{
	public int Quality { get; set; }

	public int ItemId { get; set; }

	public string Name { get; set; }

	public EItemQualityType QualityType { get; set; }
}
