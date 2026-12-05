using System.Collections.Generic;
using UnrealEngine;

public class HideMeshParams
{
	public readonly List<AActor> Children = new List<AActor>();

	public int HideKey;

	public UMeshComponent MeshComp;

	public HideMeshParams(UMeshComponent meshComp)
	{
		MeshComp = meshComp;
	}
}
