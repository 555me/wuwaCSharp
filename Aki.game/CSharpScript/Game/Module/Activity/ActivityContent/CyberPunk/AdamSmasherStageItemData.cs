namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamSmasherStageItemData : IAdamSmasherStageItemData
{
	public int StageId { get; set; }

	public string IndexText { get; set; } = "";

	public string Name { get; set; } = "";

	public bool IsUnlocked { get; set; }

	public bool IsHard { get; set; }
}
