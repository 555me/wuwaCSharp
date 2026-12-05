namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IFishingTechNode
{
	int ConfigId { get; set; }

	EFishingTechNodeType NodeType { get; set; }

	int Area { get; set; }

	int PreNode { get; set; }
}
