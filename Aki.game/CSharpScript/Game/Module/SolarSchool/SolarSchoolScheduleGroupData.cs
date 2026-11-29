using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleGroupData
{
	public ESolarSchoolTimeSlot Slot;

	public int BehaviorId;

	public ESolarSchoolBehaviorType? BehaviorType;

	public int FirstWeekday;

	public bool CanDelete;

	public bool IsEmptyClickable;

	public List<SolarSchoolScheduleCellData> Cells = new List<SolarSchoolScheduleCellData>();
}
