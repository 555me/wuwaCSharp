using System;
using UnrealEngine;

public class MeshComponentUtils
{
	public static void RelativeAttachComponent(USceneComponent child, USceneComponent parent, string socketName = "")
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		child.K2_AttachToComponent(parent, new FName(socketName), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, true, true);
	}

	public static bool RelativeAttachComponentOnSafe(USceneComponent child, USceneComponent parent, string socketName = "")
	{
		if (parent == child.GetAttachParent())
		{
			return false;
		}
		RelativeAttachComponent(child, parent, socketName);
		return true;
	}

	public static void HideBone(USkeletalMeshComponent meshComp, string boneName, bool hide)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicFName = FNameUtil.GetDynamicFName(boneName);
		if (FNameUtil.IsEmpty((Nullable)((USkinnedMeshComponent)meshComp).GetParentBone(dynamicFName ?? FName.NAME_None)))
		{
			((USceneComponent)meshComp).SetHiddenInGame(hide, false);
		}
		else if (((USkinnedMeshComponent)meshComp).IsBoneHiddenByName(dynamicFName ?? FName.NAME_None) != hide)
		{
			if (hide)
			{
				((USkinnedMeshComponent)meshComp).HideBoneByName(dynamicFName ?? FName.NAME_None, (EPhysBodyOp)0);
			}
			else
			{
				((USkinnedMeshComponent)meshComp).UnHideBoneByName(dynamicFName ?? FName.NAME_None);
			}
		}
	}
}
