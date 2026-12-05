using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public interface ITabGroupData
{
	List<MotorChallengePlayData> TabDataList { get; set; }

	string? GroupTitleId { get; set; }
}
