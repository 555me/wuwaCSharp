using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EPokerStateType.EPokerStateType")]
public enum EPokerStateType : byte
{
	Idel,
	BeChosenCardStrong,
	BeChosenCardWeak,
	BeDrawnCardHappy,
	BeDrawnCardSad,
	DrawCardNormal,
	DrawCardThinking,
	GetCardHappy,
	GetCardSad,
	Win,
	Lose,
	IdelPerformance,
	EPokerStateType_MAX
}
