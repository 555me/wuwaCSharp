using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.WuWaGo;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Gameplay/WuWaGo/EWuWaGoClimbMontage.EWuWaGoClimbMontage")]
public enum EWuWaGoClimbMontage : byte
{
	Idle,
	Ground2Wall_Up,
	Ground2Wall_Down,
	Wall2Ground_Up,
	Wall2Ground_Down,
	Up,
	Down,
	Left,
	Right,
	EWuWaGoClimbMontage_MAX
}
