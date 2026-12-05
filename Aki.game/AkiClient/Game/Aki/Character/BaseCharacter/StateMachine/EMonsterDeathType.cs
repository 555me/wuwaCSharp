using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/EMonsterDeathType.EMonsterDeathType")]
public enum EMonsterDeathType : byte
{
	地面死亡,
	水中死亡,
	空中死亡,
	EMonsterDeathType_MAX
}
