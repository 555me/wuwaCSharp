using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.EExitClimbType")]
public enum EExitClimbType : byte
{
	Leave,
	Water,
	Top,
	Bottom,
	Jump,
	Unknown,
	Sprint,
	Vault,
	SprintVaultFar,
	SprintVaultNear,
	BlockUp,
	EExitClimbType_MAX
}
