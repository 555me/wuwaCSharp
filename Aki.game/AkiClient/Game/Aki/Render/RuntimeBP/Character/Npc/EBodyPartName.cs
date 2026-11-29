using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Npc/EBodyPartName.EBodyPartName")]
public enum EBodyPartName : byte
{
	Skel_Hair,
	Skel_Face,
	Skel_Body_Up,
	Skel_Body_Down,
	Skel_Body,
	ChildPart,
	EBodyPartName_MAX
}
