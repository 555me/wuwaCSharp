namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffUnitData : IMowingBuffUnitData
{
	public int Index { get; set; }

	public int BuffId { get; set; }

	public bool IsActive { get; set; }

	public bool IsChosen { get; set; }

	public string IconPath { get; set; }

	public string NameTextId { get; set; }

	public int ThresholdCount { get; set; }
}
