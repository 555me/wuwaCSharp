using UnrealEngine.Service;

namespace AkiClient.Game.Aki.GamePlay.TriggerItems;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/GamePlay/TriggerItems/ETriggerType.ETriggerType")]
public enum ETriggerType : byte
{
	Wall,
	NotOpened,
	Hurt,
	Plot,
	Events,
	ControlObject,
	EffectArea,
	ETriggerType_MAX
}
