namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingBuffGridItemData
{
	int BuffId { get; set; }

	string QualityPath { get; set; }

	string IconPath { get; set; }

	string NameTextId { get; set; }

	bool IsShowBackground { get; set; }

	bool IsChosen { get; set; }

	bool IsUnlock { get; set; }

	string LevelContent { get; set; }
}
