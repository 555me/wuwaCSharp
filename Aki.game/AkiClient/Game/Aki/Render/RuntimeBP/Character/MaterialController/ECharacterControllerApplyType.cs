using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialController/ECharacterControllerApplyType.ECharacterControllerApplyType")]
public enum ECharacterControllerApplyType : byte
{
	ModifyProperty,
	ReplaceMaterial,
	ReplaceBaseMaterial,
	ECharacterControllerApplyType_MAX
}
