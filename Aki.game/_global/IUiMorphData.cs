using System.Collections.Generic;
using UnrealEngine;

public interface IUiMorphData
{
	USkeletalMesh? MainSkeletalMesh { get; set; }

	List<USkeletalMesh>? ChildSkeletalMesh { get; set; }

	List<UiModelDecorationParam> DecorationParamList { get; set; }

	UClass? AnimClass { get; set; }

	string? RoleBody { get; set; }
}
