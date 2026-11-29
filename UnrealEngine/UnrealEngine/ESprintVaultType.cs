using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.ESprintVaultType")]
public enum ESprintVaultType
{
	None,
	Short,
	Long,
	ESprintVaultType_MAX
}
