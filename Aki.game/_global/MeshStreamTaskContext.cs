using System;
using UnrealEngine;

public class MeshStreamTaskContext
{
	public TArray<USkeletalMesh> SkeletalMeshes = new TArray<USkeletalMesh>();

	public TArray<UStaticMesh> StaticMeshes = new TArray<UStaticMesh>();

	public Action? OnTaskFinish;

	public bool IsFormation3DRequest;

	public Func<int>? PollMipRequest;

	public Action? ReleaseMipRequest;

	public Action? ReleaseFinishCondition;
}
