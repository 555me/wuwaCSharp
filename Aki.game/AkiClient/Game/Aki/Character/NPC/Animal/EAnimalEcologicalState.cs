using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.NPC.Animal;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/NPC/Animal/EAnimalEcologicalState.EAnimalEcologicalState")]
public enum EAnimalEcologicalState : byte
{
	None,
	空闲,
	警觉,
	受击,
	起飞,
	交互,
	系统UI,
	EAnimalEcologicalState_MAX
}
