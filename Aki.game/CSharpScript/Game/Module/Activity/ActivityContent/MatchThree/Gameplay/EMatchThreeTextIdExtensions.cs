using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public static class EMatchThreeTextIdExtensions
{
	public static string ToEnumString(this EMatchThreeTextId value)
	{
		return value switch
		{
			EMatchThreeTextId.RemainingTurns => "RemainingTurns", 
			EMatchThreeTextId.RemainingTurnsWarning => "MatchThreeRemainingTurnsWarning", 
			EMatchThreeTextId.FinalScore => "MatchThreeFinalScore", 
			EMatchThreeTextId.GameplayScoreNormal => "MS_Score_Normal", 
			EMatchThreeTextId.GameplayScoreEndless => "MS_Score_Endless", 
			EMatchThreeTextId.TargetScore => "MatchThreeTarget_Score", 
			EMatchThreeTextId.TargetCharger => "MatchThreeTarget_Charger", 
			EMatchThreeTextId.TargetHourglass => "MatchThreeTarget_Hourglass", 
			EMatchThreeTextId.TargetNone => "MatchThreeTarget_None", 
			EMatchThreeTextId.TurnDelta => "MatchThreeTurnDelta", 
			_ => value.ToString(), 
		};
	}

	public static EMatchThreeTextId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMatchThreeTextId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMatchThreeTextId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMatchThreeTextId.RemainingTurns;
			return false;
		}
		switch (name)
		{
		case "RemainingTurns":
			value = EMatchThreeTextId.RemainingTurns;
			return true;
		case "MatchThreeRemainingTurnsWarning":
			value = EMatchThreeTextId.RemainingTurnsWarning;
			return true;
		case "MatchThreeFinalScore":
			value = EMatchThreeTextId.FinalScore;
			return true;
		case "MS_Score_Normal":
			value = EMatchThreeTextId.GameplayScoreNormal;
			return true;
		case "MS_Score_Endless":
			value = EMatchThreeTextId.GameplayScoreEndless;
			return true;
		case "MatchThreeTarget_Score":
			value = EMatchThreeTextId.TargetScore;
			return true;
		case "MatchThreeTarget_Charger":
			value = EMatchThreeTextId.TargetCharger;
			return true;
		case "MatchThreeTarget_Hourglass":
			value = EMatchThreeTextId.TargetHourglass;
			return true;
		case "MatchThreeTarget_None":
			value = EMatchThreeTextId.TargetNone;
			return true;
		case "MatchThreeTurnDelta":
			value = EMatchThreeTextId.TurnDelta;
			return true;
		default:
			value = EMatchThreeTextId.RemainingTurns;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[10] { "RemainingTurns", "MatchThreeRemainingTurnsWarning", "MatchThreeFinalScore", "MS_Score_Normal", "MS_Score_Endless", "MatchThreeTarget_Score", "MatchThreeTarget_Charger", "MatchThreeTarget_Hourglass", "MatchThreeTarget_None", "MatchThreeTurnDelta" };
	}

	public static EMatchThreeTextId[] GetValues()
	{
		return new EMatchThreeTextId[10]
		{
			EMatchThreeTextId.RemainingTurns,
			EMatchThreeTextId.RemainingTurnsWarning,
			EMatchThreeTextId.FinalScore,
			EMatchThreeTextId.GameplayScoreNormal,
			EMatchThreeTextId.GameplayScoreEndless,
			EMatchThreeTextId.TargetScore,
			EMatchThreeTextId.TargetCharger,
			EMatchThreeTextId.TargetHourglass,
			EMatchThreeTextId.TargetNone,
			EMatchThreeTextId.TurnDelta
		};
	}

	public static string[] GetNames()
	{
		return new string[10] { "RemainingTurns", "RemainingTurnsWarning", "FinalScore", "GameplayScoreNormal", "GameplayScoreEndless", "TargetScore", "TargetCharger", "TargetHourglass", "TargetNone", "TurnDelta" };
	}
}
