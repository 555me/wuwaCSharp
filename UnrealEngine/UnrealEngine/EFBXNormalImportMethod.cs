using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/UnrealEd.EFBXNormalImportMethod")]
public enum EFBXNormalImportMethod
{
	FBXNIM_ComputeNormals,
	FBXNIM_ImportNormals,
	FBXNIM_ImportNormalsAndTangents,
	FBXNIM_MAX
}
