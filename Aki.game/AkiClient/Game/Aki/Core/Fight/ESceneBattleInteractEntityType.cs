using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/ESceneBattleInteractEntityType.ESceneBattleInteractEntityType")]
public enum ESceneBattleInteractEntityType : byte
{
	Player,
	Summoned,
	Monster,
	Weapon,
	ESceneBattleInteractEntityType_MAX
}
