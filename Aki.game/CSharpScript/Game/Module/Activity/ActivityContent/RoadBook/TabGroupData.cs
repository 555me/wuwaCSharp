using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class TabGroupData : ITabGroupData
{
	public List<MotorChallengePlayData> TabDataList { get; set; } = new List<MotorChallengePlayData>();

	public string? GroupTitleId { get; set; }
}
