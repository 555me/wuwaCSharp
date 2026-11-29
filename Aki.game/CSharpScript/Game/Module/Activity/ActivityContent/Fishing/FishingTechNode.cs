namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTechNode : IFishingTechNode
{
	public int ConfigId { get; set; }

	public EFishingTechNodeType NodeType { get; set; }

	public int Area { get; set; }

	public int PreNode { get; set; }
}
