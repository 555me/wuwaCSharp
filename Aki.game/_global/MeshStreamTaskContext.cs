using System;
using UnrealEngine;

public class MeshStreamTaskContext
{
	public TArray<USkeletalMesh> SkeletalMeshes = new TArray<USkeletalMesh>();

	public TArray<UStaticMesh> StaticMeshes = new TArray<UStaticMesh>();

	public Action? OnTaskFinish;
}
