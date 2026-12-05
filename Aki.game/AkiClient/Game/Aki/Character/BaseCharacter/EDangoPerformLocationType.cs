using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EDangoPerformLocationType.EDangoPerformLocationType")]
public enum EDangoPerformLocationType : byte
{
	跟随团子骨骼,
	当前底座位置,
	当前团子位置,
	EDangoPerformLocationType_MAX
}
