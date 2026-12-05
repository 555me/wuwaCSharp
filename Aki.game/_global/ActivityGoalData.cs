using System.Collections.Generic;

public class ActivityGoalData : DailyActivityDefine.IActivityGoalData
{
	public int Id { get; set; }

	public int Goal { get; set; }

	public List<TItem> Rewards { get; set; } = new List<TItem>();

	public bool Achieved { get; set; }

	public EDailyActiveState State { get; set; }
}
