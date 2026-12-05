using Aki.Config;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeAreaData
{
	public readonly int ActivityId;

	public readonly int Id;

	public FlagChallengeArea Config;

	public FlagChallengeAreaData(int id, int activityId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		ActivityId = activityId;
		Config = FlagChallengeConfig.Instance.GetAreaConfig(id).Value;
	}

	public int GetLevelId()
	{
		return Config.LevelId;
	}

	public int[] GetStrongholds()
	{
		return Config.Strongholds();
	}

	public int[] GetRecommendLevel()
	{
		return Config.RecommendLevels();
	}

	public int GetAreaItemPos()
	{
		return Config.UiPos;
	}
}
