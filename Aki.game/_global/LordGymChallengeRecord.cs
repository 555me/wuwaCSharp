using System.Collections.Generic;

public class LordGymChallengeRecord
{
	private readonly Dictionary<int, List<IDifficultyVerifyLordChallengeRecord>> RecordMap = new Dictionary<int, List<IDifficultyVerifyLordChallengeRecord>>();

	public IDifficultyVerifyLordChallengeRecord? GetLordChallengeRecord(int lordId, int difficulty)
	{
		if (!RecordMap.ContainsKey(lordId))
		{
			return null;
		}
		return RecordMap[lordId][difficulty];
	}
}
