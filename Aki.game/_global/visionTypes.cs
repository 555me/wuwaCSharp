using System;
using AkiClient.Game.Aki.Character.Vision;

public static class visionTypes
{
	[StaticVariableRuleIgnore]
	public static readonly (EVisionType, Func<CharacterVisionComponent, GameplayAbilityVisionBase>)[] Value = new (EVisionType, Func<CharacterVisionComponent, GameplayAbilityVisionBase>)[7]
	{
		(EVisionType.召唤, (CharacterVisionComponent Comp) => new GameplayAbilityVisionSummon(Comp)),
		(EVisionType.变身, (CharacterVisionComponent Comp) => new GameplayAbilityVisionMorph(Comp)),
		(EVisionType.探索, (CharacterVisionComponent Comp) => new GameplayAbilityVisionShow(Comp)),
		(EVisionType.操控, (CharacterVisionComponent Comp) => new GameplayAbilityVisionControl(Comp)),
		(EVisionType.驻场, (CharacterVisionComponent Comp) => new GameplayAbilityVisionPresent(Comp)),
		(EVisionType.BossRush, (CharacterVisionComponent Comp) => new GameplayAbilityVisionBossRush(Comp)),
		(EVisionType.新探索, (CharacterVisionComponent Comp) => new GameplayAbilityVisionShowNew(Comp))
	};
}
