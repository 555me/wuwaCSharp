using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityRunConfig : ConfigBase
{
	private static ActivityRunConfig? _Instance;

	public static ActivityRunConfig Instance => _Instance;

	public ParkourChallenge GetActivityRunChallengeConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigParkourChallengeById.GetConfig(id, true).Value;
	}

	public string GetActivityRunTitle(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ParkourChallenge activityRunChallengeConfig = GetActivityRunChallengeConfig(id);
		return ConfigMultiTextLang.GetLocalTextNew(activityRunChallengeConfig.Title, (string)null) ?? "";
	}

	public Dictionary<int, (int, int)> GetActivityRunScoreMap(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ParkourChallenge activityRunChallengeConfig = GetActivityRunChallengeConfig(id);
		Dictionary<int, (int, int)> dictionary = new Dictionary<int, (int, int)>();
		int num = 0;
		if (activityRunChallengeConfig.RewardListLength != 0)
		{
			for (int i = 0; i < activityRunChallengeConfig.RewardListLength; i++)
			{
				IntPair value = activityRunChallengeConfig.RewardList(i).Value;
				int item = value.Item1;
				int item2 = value.Item2;
				dictionary.Add(num, (item, item2));
				num++;
			}
		}
		return dictionary;
	}

	public int GetActivityRunMarkId(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ParkourChallenge activityRunChallengeConfig = GetActivityRunChallengeConfig(id);
		return activityRunChallengeConfig.MarkId;
	}

	public string GetActivityRunTexture(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ParkourChallenge activityRunChallengeConfig = GetActivityRunChallengeConfig(id);
		return activityRunChallengeConfig.BackGroundTexture;
	}

	public static ActivityRunConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityRunConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRunConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
