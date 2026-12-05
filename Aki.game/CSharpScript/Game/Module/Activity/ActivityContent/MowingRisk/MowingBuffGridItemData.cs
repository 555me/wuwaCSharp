namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffGridItemData : IMowingBuffGridItemData
{
	public int BuffId { get; set; }

	public string QualityPath { get; set; }

	public string IconPath { get; set; }

	public string NameTextId { get; set; }

	public bool IsShowBackground { get; set; }

	public bool IsChosen { get; set; }

	public bool IsUnlock { get; set; }

	public string LevelContent { get; set; }
}
