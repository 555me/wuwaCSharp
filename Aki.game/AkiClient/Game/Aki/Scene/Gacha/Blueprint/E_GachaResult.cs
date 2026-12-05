using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Scene.Gacha.Blueprint;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Scene/Gacha/Blueprint/E_GachaResult.E_GachaResult")]
public enum E_GachaResult : byte
{
	OneShotNormal,
	OneShotPurple,
	OneShotGolden,
	TenShotsPurple,
	TenShotsGolden,
	E_MAX
}
