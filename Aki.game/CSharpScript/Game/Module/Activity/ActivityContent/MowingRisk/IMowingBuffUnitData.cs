namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingBuffUnitData
{
	int Index { get; set; }

	int BuffId { get; set; }

	bool IsActive { get; set; }

	bool IsChosen { get; set; }

	string IconPath { get; set; }

	string NameTextId { get; set; }

	int ThresholdCount { get; set; }
}
