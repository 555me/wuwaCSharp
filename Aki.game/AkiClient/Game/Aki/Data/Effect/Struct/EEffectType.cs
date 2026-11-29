using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Effect.Struct;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Effect/Struct/EEffectType.EEffectType")]
public enum EEffectType : byte
{
	Fight,
	UiScene3D,
	UI,
	Scene,
	EEffectType_MAX
}
