using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Manager/ECharacterRenderingType.ECharacterRenderingType")]
public enum ECharacterRenderingType : byte
{
	LocalPlayer,
	RemotePlayer,
	Monster,
	Npc,
	Pet,
	UI,
	Sequence,
	Default,
	Effect,
	Error,
	ECharacterRenderingType_MAX
}
