namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ISolarSpeedTabCellPanelData
{
	int LevelId { get; set; }

	string? RomeNumberPath { get; set; }

	string? TitleTextId { get; set; }

	bool IsChosen { get; set; }

	bool IsRedDot { get; set; }
}
