using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.GameplayABP;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/GameplayABP/EGameplayABPType.EGameplayABPType")]
public enum EGameplayABPType : byte
{
	None,
	Motor,
	Poker,
	ThunderBird,
	SlopeSlide,
	SwordRiding,
	AssistedWalk,
	RideHorse,
	Selfie,
	Totter,
	Ecology,
	BudClimbing,
	EGameplayABPType_MAX
}
