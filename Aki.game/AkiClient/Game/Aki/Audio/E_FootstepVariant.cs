using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Audio;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Audio/E_FootstepVariant.E_FootstepVariant")]
public enum E_FootstepVariant : byte
{
	land,
	run,
	runstop,
	sprint,
	sprintstop,
	walk,
	walkstop,
	turnback,
	E_MAX
}
