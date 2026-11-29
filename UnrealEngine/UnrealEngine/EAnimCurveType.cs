using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EAnimCurveType")]
public enum EAnimCurveType : byte
{
	AttributeCurve,
	MaterialCurve,
	MorphTargetCurve,
	MaxAnimCurveType,
	EAnimCurveType_MAX
}
