using System.Collections.Generic;
using UnrealEngine;

public class UiMorphData : IUiMorphData
{
	public USkeletalMesh? MainSkeletalMesh { get; set; }

	public List<UiModelChildMeshParam>? ChildSkeletalMesh { get; set; }

	public List<UiModelDecorationParam> DecorationParamList { get; set; } = new List<UiModelDecorationParam>();

	public UClass? AnimClass { get; set; }

	public string? RoleBody { get; set; }
}
