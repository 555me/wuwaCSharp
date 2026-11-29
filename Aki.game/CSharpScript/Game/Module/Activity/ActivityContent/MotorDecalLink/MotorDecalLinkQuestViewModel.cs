using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public class MotorDecalLinkQuestViewModel
{
	public int TaskId;

	public int IpId;

	public int ActivityId;

	public int Current;

	public int Target = 1;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public string TaskName = "";

	public Dictionary<int, int> RewardInfo = new Dictionary<int, int>();

	public int AccessId;
}
