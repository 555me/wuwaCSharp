using System;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskDiceGameMap : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		int valueOrDefault = ParseInt(data, 0).GetValueOrDefault();
		int valueOrDefault2 = ParseInt(data, 1).GetValueOrDefault();
		Nullable challengeType = (Nullable)ParseInt(data, 2);
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(valueOrDefault);
		if (activityData == null || !activityData.CheckIfInOpenTime() || !activityData.IsUnLock())
		{
			Log.Instance.Info((ELogModule)222, (ELogAuthor)38, "骰子地图跳转失败,活动未开启", new ReadOnlySpan<(string, object)>(("ActivityId", (object)valueOrDefault)));
			ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
			Finish();
		}
		else
		{
			DiceGameEntryController.OpenNpcMap(valueOrDefault, valueOrDefault2, EDiceGameMapOpenSource.Skip, challengeType);
			Finish();
		}
	}

	private static int? ParseInt(object?[] data, int index)
	{
		if (data.Length <= index)
		{
			return null;
		}
		object obj = data[index];
		if (!(obj is int value))
		{
			if (obj is string s && int.TryParse(s, out var result))
			{
				return result;
			}
			return null;
		}
		return value;
	}
}
