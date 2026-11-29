using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletCameraModifyPlayer.EBulletCameraModifyPlayer")]
public enum EBulletCameraModifyPlayer : byte
{
	Attacker,
	Victim,
	AttackerAndVictim,
	EBulletCameraModifyPlayer_MAX
}
