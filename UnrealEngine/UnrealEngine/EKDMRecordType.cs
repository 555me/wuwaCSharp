using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EKDMRecordType")]
public enum EKDMRecordType
{
	KDM_NONE = 0,
	KDM_LOCATION = 1,
	KDM_MOVEMENTMODE = 2,
	KDM_CUSTOM_VECTOR_01 = 4,
	KDM_CUSTOM_VECTOR_02 = 8,
	KDM_ALL = 15,
	KDM_MAX = 16
}
