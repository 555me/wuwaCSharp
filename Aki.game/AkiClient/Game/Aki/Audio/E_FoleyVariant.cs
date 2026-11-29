using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Audio;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Audio/E_FoleyVariant.E_FoleyVariant")]
public enum E_FoleyVariant : byte
{
	bodyfall,
	fly,
	run,
	sprint,
	hard,
	hardfast,
	weak,
	weakfast,
	E_MAX
}
