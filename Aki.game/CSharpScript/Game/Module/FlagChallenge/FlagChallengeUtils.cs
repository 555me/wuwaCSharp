using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Battle;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeUtils
{
	public static string GetDynamicRes(EFlagChallengeUiStyleType style, string baseKey, int index)
	{
		string text = $"{baseKey}{index}";
		if (!FlagChallengeDefine.Instance.flagChallengeStyleRes.TryGetValue(style, out Dictionary<string, string> value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("style", style);
			buffer[1] = ("key", text);
			instance.Error((ELogModule)333, (ELogAuthor)98, "未定义的资源", (ReadOnlySpan<(string, object)>)buffer);
			return "";
		}
		if (!value.TryGetValue(text, out var value2) || string.IsNullOrEmpty(value2))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("style", style);
			buffer2[1] = ("key", text);
			instance2.Error((ELogModule)333, (ELogAuthor)98, "未定义的资源", (ReadOnlySpan<(string, object)>)buffer2);
			return "";
		}
		return value2;
	}

	public static bool IsInFlagChallengeDungeon()
	{
		return FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon;
	}

	public static int GetStrongholdActivityId(int strongholdId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable strongholdConfig = FlagChallengeConfig.Instance.GetStrongholdConfig(strongholdId);
		FlagChallengeConfig instance = FlagChallengeConfig.Instance;
		FlagStronghold value = strongholdConfig.Value;
		FlagChallengeLevel value2 = instance.GetLevelConfig(value.ChallengeLevelId).Value;
		return value2.ActivityId;
	}

	public static int GetAreaActivityId(int areaId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaConfig = FlagChallengeConfig.Instance.GetAreaConfig(areaId);
		FlagChallengeConfig instance = FlagChallengeConfig.Instance;
		FlagChallengeArea value = areaConfig.Value;
		FlagChallengeLevel value2 = instance.GetLevelConfig(value.LevelId).Value;
		return value2.ActivityId;
	}

	public static int GetLevelActivityId(int levelId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeLevel value = FlagChallengeConfig.Instance.GetLevelConfig(levelId).Value;
		return value.ActivityId;
	}

	public static int GetBuffActivityId(int buffId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeRoleBuff value = FlagChallengeConfig.Instance.GetRoleBuffConfig(buffId).Value;
		return value.ActivityId;
	}
}
