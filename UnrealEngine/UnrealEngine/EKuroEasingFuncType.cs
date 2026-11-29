using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameplay.EKuroEasingFuncType")]
public enum EKuroEasingFuncType : byte
{
	KEF_Linear,
	KEF_EaseIn,
	KEF_EaseOut,
	KEF_EaseInOut,
	KEF_SinIn,
	KEF_SinOut,
	KEF_SinInOut,
	KEF_ExpoIn,
	KEF_ExpoOut,
	KEF_ExpoInOut,
	KEF_CircularIn,
	KEF_CircularOut,
	KEF_CircularInOut,
	KEF_FloatCurve,
	KEF_CustomFunc,
	KEF_MAX
}
