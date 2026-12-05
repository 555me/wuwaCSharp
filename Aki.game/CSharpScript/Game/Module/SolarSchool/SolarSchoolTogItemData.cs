namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolTogItemData
{
	public int OptionId;

	public int BehaviorId;

	public string Text = string.Empty;

	public string? IconPath;

	public bool CanClick = true;

	public bool IsExtraEntry;

	public bool ShowRedDot;

	public string LockHint = string.Empty;

	public int Level;

	public ESolarSchoolTimeSlot OccupySlot;
}
