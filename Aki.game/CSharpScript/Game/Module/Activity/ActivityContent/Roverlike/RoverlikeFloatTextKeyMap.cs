using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public static class RoverlikeFloatTextKeyMap
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ERoverlikeFloatTextType, RoverlikeFloatTextKeyPair> Map = new Dictionary<ERoverlikeFloatTextType, RoverlikeFloatTextKeyPair>
	{
		[ERoverlikeFloatTextType.HpMax] = new RoverlikeFloatTextKeyPair
		{
			Increment = "RoverRogue_EffectHintHpMaxGet",
			Decrements = "RoverRogue_EffectHintHpMaxLose"
		},
		[ERoverlikeFloatTextType.Coin] = new RoverlikeFloatTextKeyPair
		{
			Increment = "RoverRogue_EffectHintGoldGet",
			Decrements = "RoverRogue_EffectHintGoldLose"
		},
		[ERoverlikeFloatTextType.TalentPoint] = new RoverlikeFloatTextKeyPair
		{
			Increment = "RoverRogue_EffectHintTalentPointGet",
			Decrements = "RoverRogue_EffectHintTalentPointGet"
		},
		[ERoverlikeFloatTextType.GoldEfficiency] = new RoverlikeFloatTextKeyPair
		{
			Increment = "RoverRogue_EffectHintGoldEfficiencyGet",
			Decrements = "RoverRogue_EffectHintGoldEfficiencyLose"
		},
		[ERoverlikeFloatTextType.ItemRound] = new RoverlikeFloatTextKeyPair
		{
			Increment = "RoverRogue_EffectHintItemDurationGet",
			Decrements = "RoverRogue_EffectHintItemDurationLose"
		},
		[ERoverlikeFloatTextType.Attr] = new RoverlikeFloatTextKeyPair
		{
			Increment = "RoverRogue_EventGetAttribute",
			Decrements = "RoverRogue_EventGetAttribute"
		}
	};
}
