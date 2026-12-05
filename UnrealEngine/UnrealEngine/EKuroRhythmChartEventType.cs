using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRhythmGame.EKuroRhythmChartEventType")]
public enum EKuroRhythmChartEventType : byte
{
	None,
	Road,
	Jump,
	Guide,
	Tunnel,
	KuroFreefly,
	EffectStart,
	EffectEnd,
	BPMChange,
	EKuroRhythmChartEventType_MAX
}
