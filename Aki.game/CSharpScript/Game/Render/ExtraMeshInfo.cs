using System;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class ExtraMeshInfo
{
	public string Name = string.Empty;

	public USkeletalMeshComponent? SourceComponent;

	public USkeletalMeshComponent? Component;

	public int UsageCount;

	public ExtraMeshInfo(USkeletalMeshComponent sourceMeshComp, USkeletalMeshComponent extraMeshComp, string extraMeshName)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SourceComponent = sourceMeshComp;
		Component = extraMeshComp;
		Name = extraMeshName;
		((USceneComponent)extraMeshComp).K2_AttachToComponent((USceneComponent)(object)sourceMeshComp, FName.op_Implicit((string)null), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		((USkinnedMeshComponent)extraMeshComp).SetSkeletalMesh(((USkinnedMeshComponent)sourceMeshComp).SkeletalMesh, true);
		((USceneComponent)extraMeshComp).SetVisibility(false, false);
		((UActorComponent)extraMeshComp).SetComponentTickEnabled(false);
		((UPrimitiveComponent)extraMeshComp).SetCollisionEnabled((ECollisionEnabled)0);
		int numMaterials = ((UPrimitiveComponent)Component).GetNumMaterials();
		for (int i = 0; i < numMaterials; i++)
		{
			((UPrimitiveComponent)Component).SetMaterial(i, RenderDataManager.Instance.GetEmptyMaterial());
		}
	}

	public void AddUsage()
	{
		if (UsageCount == 0)
		{
			((USceneComponent)Component).SetVisibility(true, false);
			((UActorComponent)Component).SetComponentTickEnabled(true);
			((USkinnedMeshComponent)Component).SetMasterPoseComponent((USkinnedMeshComponent)(object)SourceComponent, false);
		}
		UsageCount++;
	}

	public void RemoveUsage()
	{
		if (UsageCount <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Name", Name);
			buffer[1] = ("UsageCount", UsageCount);
			instance.Error((ELogModule)75, (ELogAuthor)26, "ExtraMeshInfo UsageCount计数错误", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		UsageCount--;
		if (UsageCount == 0)
		{
			((USceneComponent)Component).SetVisibility(false, false);
			((UActorComponent)Component).SetComponentTickEnabled(false);
			((USkinnedMeshComponent)Component).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
		}
	}
}
