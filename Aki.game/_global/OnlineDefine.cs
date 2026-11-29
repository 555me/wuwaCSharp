using System.Collections.Generic;

public static class OnlineDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EContinuingChallenge, string> onlineContinuingChallengeIcon = new Dictionary<EContinuingChallenge, string>
	{
		[EContinuingChallenge.Accept] = "ContinuingChallengeAccept",
		[EContinuingChallenge.Leave] = "ContinuingChallengeRefuse",
		[EContinuingChallenge.Pending] = "ContinuingChallengePending"
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, string> onlineDisabledSourceTipsId = new Dictionary<int, string>
	{
		[0] = "OnlineDisabledByNonOnlineQuest",
		[1] = "OnlineDisabledByNonOnlinePlay",
		[2] = "OnlineDisabledByTrialRole",
		[3] = "OnlineDisabledByGravity",
		[4] = "OnlineDisabledByTrialRole"
	};
}
