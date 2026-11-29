using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECharViewDirectionState.ECharViewDirectionState")]
public enum ECharViewDirectionState : byte
{
	注视方向,
	瞄准方向,
	面朝方向,
	ECharViewDirectionState_MAX
}
