namespace CSharpScript.Game.Module.RoleDev;

public class DisplayableItem : IDisplayableItem
{
	public string DisplayName { get; set; }

	public string DisplayIcon { get; set; }

	public int? DisplayCount { get; set; }

	public bool IsUnlocked { get; set; }

	public bool IsEquipped { get; set; }

	public int? QualityLevel { get; set; }

	public bool? IsFinished { get; set; }

	public EClickActionType ClickAction { get; set; }

	public int? ClickParam { get; set; }
}
