using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;

public static class LevelGoalsProvider
{
	public static IReadOnlyList<LevelGoal> GetLevelGoals(int level)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		List<LevelGoal> list = new List<LevelGoal>();
		Nullable gameplayConfig = MatchThreeConfig.Instance.GetGameplayConfig(level);
		if (!gameplayConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)88, "关卡目标缺失: MatchThreeGameplay", new ReadOnlySpan<(string, object)>(("Id", (object)level)));
			return list;
		}
		MatchThreeGameplay value = gameplayConfig.Value;
		for (int i = 0; i < value.GoalLength; i++)
		{
			int num = value.Goal(i);
			Nullable goalConfig = MatchThreeConfig.Instance.GetGoalConfig(num);
			if (!goalConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)346, (ELogAuthor)88, "关卡目标缺失: MatchThreeGoal", new ReadOnlySpan<(string, object)>(("Id", (object)num)));
				continue;
			}
			MatchThreeGoal value2 = goalConfig.Value;
			int[] paramsArray = value2.GetParamsArray();
			EGoalCondType condType = (EGoalCondType)value2.CondType;
			switch (condType)
			{
			case EGoalCondType.Score:
				list.Add(new ReachScoreGoal(paramsArray));
				continue;
			case EGoalCondType.ClearCharger:
				list.Add(new ClearTypeCountGoal(condType, EPieceType.Charger, paramsArray));
				continue;
			case EGoalCondType.ClearHourglass:
				list.Add(new ClearTypeCountGoal(condType, EPieceType.Hourglass, paramsArray));
				continue;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", num);
			buffer[1] = ("CondType", value2.CondType);
			instance.Error((ELogModule)346, (ELogAuthor)88, "未知关卡目标类型 CondType", (ReadOnlySpan<(string, object)>)buffer);
		}
		return list;
	}
}
