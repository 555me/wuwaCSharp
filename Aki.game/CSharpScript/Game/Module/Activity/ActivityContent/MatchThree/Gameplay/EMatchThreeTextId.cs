using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

[EnumExtensions]
public enum EMatchThreeTextId
{
	[EnumStringMember("RemainingTurns")]
	RemainingTurns,
	[EnumStringMember("MatchThreeRemainingTurnsWarning")]
	RemainingTurnsWarning,
	[EnumStringMember("MatchThreeFinalScore")]
	FinalScore,
	[EnumStringMember("MS_Score_Normal")]
	GameplayScoreNormal,
	[EnumStringMember("MS_Score_Endless")]
	GameplayScoreEndless,
	[EnumStringMember("MatchThreeTarget_Score")]
	TargetScore,
	[EnumStringMember("MatchThreeTarget_Charger")]
	TargetCharger,
	[EnumStringMember("MatchThreeTarget_Hourglass")]
	TargetHourglass,
	[EnumStringMember("MatchThreeTarget_None")]
	TargetNone,
	[EnumStringMember("MatchThreeTurnDelta")]
	TurnDelta
}
