using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EKuroBudClimbingHandType")]
public enum EKuroBudClimbingHandType : byte
{
	LeftHand,
	RightHand,
	BothHands,
	EKuroBudClimbingHandType_MAX
}
