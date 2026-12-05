namespace CSharpScript.Game.Module.PayShop;

public interface IItemData
{
	int Quality { get; set; }

	int ItemId { get; set; }

	string Name { get; set; }

	EItemQualityType QualityType { get; set; }
}
