namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleCellData
{
	public int Weekday;

	public ESolarSchoolTimeSlot Slot;

	public int BehaviorId;

	public ESolarSchoolBehaviorType? BehaviorType;

	public ESolarSchoolCellState State;

	public string Text = string.Empty;

	public string BgPath = string.Empty;

	public string PreviousBgPath = string.Empty;

	public bool CanDelete;

	public bool IsPreviewCovered;

	public bool IsSpecialDay;

	public bool WasPreviewCovered;

	public bool PlayRefreshAnimation;

	public bool PlayCancelAnimation;
}
