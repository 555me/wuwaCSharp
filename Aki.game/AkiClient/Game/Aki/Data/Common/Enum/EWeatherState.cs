using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Common.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Common/Enum/EWeatherState.EWeatherState")]
public enum EWeatherState : byte
{
	晴天,
	下雨,
	打雷,
	多云,
	下雪,
	EWeatherState_MAX
}
