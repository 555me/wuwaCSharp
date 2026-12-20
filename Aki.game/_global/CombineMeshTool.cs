using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AkiClient.Game.Aki.Character.NPC.Common;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using UnrealEngine;

public class CombineMeshTool
{
	[StaticVariableRuleIgnore]
	private static readonly FName PartMeshComp = new FName("PartMeshComp");

	[StaticVariableRuleIgnore]
	private static readonly FName SkinDyeColor = new FName("5BaseColorTint");

	[StaticVariableRuleIgnore]
	private static readonly FName BaseColorTint1 = new FName("1BaseColorTint");

	[StaticVariableRuleIgnore]
	private static readonly FName BaseColorTint2 = new FName("2BaseColorTint");

	[StaticVariableRuleIgnore]
	private static readonly FName FaceName = new FName("Face");

	[StaticVariableRuleIgnore]
	private static readonly FName HairName = new FName("Hair");

	[StaticVariableRuleIgnore]
	private static readonly FName BodyName = new FName("Body");

	[StaticVariableRuleIgnore]
	private static readonly FName BodyUpName = new FName("BodyUp");

	[StaticVariableRuleIgnore]
	private static readonly FName BodyDownName = new FName("BodyDown");

	[StaticVariableRuleIgnore]
	private static readonly FName ChildPartName = new FName("ChildPart");

	public static void LoadDaConfig(AActor? actor, FTransform defaultTransform, USkeletalMeshComponent? mainMeshComp, PD_NpcSetupData_C? config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null || mainMeshComp == null || config == null)
		{
			return;
		}
		UKuroMaterialControllerComponent val = UKuroMaterialControllerComponent.AddOrGetMaterialControllerComponentFromActor(actor);
		if (val != null)
		{
			ResetMesh(mainMeshComp, config);
			LoadHair(actor, defaultTransform, mainMeshComp, config.Skel_Hair, config, val);
			LoadFace(actor, defaultTransform, mainMeshComp, config.Skel_Face, config, val);
			if (TEnumAsByte<ENpcSetupType>.op_Implicit(config.NpcSetupType) == ENpcSetupType.NpcSetupType2)
			{
				LoadBodyUp(actor, defaultTransform, mainMeshComp, config.Skel_BodyUp, config, val);
				LoadBodyDown(actor, defaultTransform, mainMeshComp, config.Skel_BodyDown, config, val);
			}
			else
			{
				LoadBody(actor, defaultTransform, mainMeshComp, config.Skel_Body, config, val);
			}
			SetupSocket(actor, mainMeshComp, config.Hook_Arm, config.Hook_Arm_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Arm_L, config.Hook_Arm_L_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Back, config.Hook_Back_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Calf, config.Hook_Calf_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Calf_L, config.Hook_Calf_L_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Fore, config.Hook_Fore_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Fore_L, config.Hook_Fore_L_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Leg, config.Hook_Leg_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Leg_L, config.Hook_Leg_L_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Waist, config.Hook_Waist_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Weapon, config.Hook_Weapon_Socket, config, val);
			SetupSocket(actor, mainMeshComp, config.Hook_Head, config.Hook_Head_Socket, config, val);
			SetupChildPart(actor, mainMeshComp, defaultTransform, config.ChildParts, config, val);
			SetupHideBones(mainMeshComp, config.HideParentBoneNames);
			val.UpdateEffects();
		}
	}

	private static void ResetMesh(USkeletalMeshComponent mainMeshComp, PD_NpcSetupData_C config)
	{
		((USkinnedMeshComponent)mainMeshComp).SetSkeletalMesh((USkeletalMesh)null, true);
		((USceneComponent)mainMeshComp).SetVisibility(true, false);
		((UPrimitiveComponent)mainMeshComp).bRenderInMainPass = false;
		((UPrimitiveComponent)mainMeshComp).CastShadow = true;
		if (ObjectUtils.IsValid((UObject)(object)config.Skel_Main))
		{
			((USkinnedMeshComponent)mainMeshComp).SetSkeletalMesh(config.Skel_Main, true);
		}
	}

	private static USkeletalMeshComponent? SetupPartSkeletalMesh(PD_NpcSetupData_C npcData, AActor actor, FTransform transform, USkeletalMeshComponent mainMeshComp, USkeletalMesh? partMesh, FName partMeshName, bool isSocket = false, int index = 0)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (partMesh == null || !ObjectUtils.IsValid((UObject)(object)partMesh))
		{
			return null;
		}
		if (!ObjectUtils.IsValid((UObject)(object)actor))
		{
			return null;
		}
		UActorComponent val = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), true, ref transform, false, GetPartMeshName(partMeshName, index));
		USkeletalMeshComponent val2 = (USkeletalMeshComponent)(object)((val is USkeletalMeshComponent) ? val : null);
		if (!ObjectUtils.IsValid((UObject)(object)val2))
		{
			return null;
		}
		((USceneComponent)val2).bUseAttachParentBound = true;
		((USkinnedMeshComponent)val2).bUseBoundsFromMasterPoseComponent = true;
		((USkinnedMeshComponent)val2).SetSkeletalMesh(partMesh, true);
		if (!isSocket)
		{
			((USkinnedMeshComponent)val2).SetMasterPoseComponent((USkinnedMeshComponent)(object)mainMeshComp, false);
		}
		((UPrimitiveComponent)val2).CastShadow = false;
		((UPrimitiveComponent)val2).bForceCastRaytracingShadow = true;
		if (!((USceneComponent)val2).K2_AttachToComponent((USceneComponent)(object)mainMeshComp, isSocket ? partMeshName : FName.NAME_None, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)0, true, true))
		{
			((UActorComponent)val2).K2_DestroyComponent((UObject)(object)actor);
			return null;
		}
		if (isSocket)
		{
			((USceneComponent)val2).K2_SetRelativeTransform(ref transform, false, ref WorldGlobal.SweepHitResult, false);
		}
		((UActorComponent)val2).ComponentTags.Add(PartMeshComp);
		return val2;
	}

	private static void LoadHair(AActor actor, FTransform defaultTransform, USkeletalMeshComponent mainMeshComp, USkeletalMesh hairMesh, PD_NpcSetupData_C config, UKuroMaterialControllerComponent controllerComp)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = SetupPartSkeletalMesh(config, actor, defaultTransform, mainMeshComp, hairMesh, HairName);
		if (val == null)
		{
			return;
		}
		FMorphTargetPreviewItem morphTarget = config.MorphTarget;
		if (!string.IsNullOrWhiteSpace(morphTarget.MorphName))
		{
			val.SetMorphTarget(new FName(morphTarget.MorphName), morphTarget.PreviewValue, true);
		}
		val.bRunPostUpdateTick = false;
		controllerComp.AddSkeletalMeshComponent(val, HairName, false);
		if (config.bDyeColor)
		{
			FColor skel_Hair_Color = config.Skel_Hair_Color;
			FLinearColor value = new FLinearColor(ref skel_Hair_Color);
			value.A = 1f;
			SetupMaterialColor(controllerComp, HairName, config.SkinDyeColor, value);
			UMaterialInstance hair_Mat = config.Hair_Mat;
			TArray<UMaterialInstance> hair_Mat_Extra = config.Hair_Mat_Extra;
			int num = hair_Mat_Extra.Num() + 1;
			TArray<UMaterialInterface> referencedOulineMaterials = config.ReferencedOulineMaterials;
			SetupCustomMaterial(controllerComp, HairName, hair_Mat, 0, num, referencedOulineMaterials);
			for (int i = 1; i < num; i++)
			{
				SetupCustomMaterial(controllerComp, HairName, hair_Mat_Extra.Get(i - 1), i, num, referencedOulineMaterials);
			}
		}
	}

	private static void LoadFace(AActor actor, FTransform defaultTransform, USkeletalMeshComponent mainMeshComp, USkeletalMesh faceMesh, PD_NpcSetupData_C config, UKuroMaterialControllerComponent controllerComp)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = SetupPartSkeletalMesh(config, actor, defaultTransform, mainMeshComp, faceMesh, FaceName);
		if (val == null)
		{
			return;
		}
		controllerComp.AddSkeletalMeshComponent(val, FaceName, false);
		if (actor is BP_BaseNPC_C bP_BaseNPC_C)
		{
			bP_BaseNPC_C.CombineFaceMesh = val;
		}
		if (config.bDyeColor)
		{
			SetupMaterialColor(controllerComp, FaceName, config.SkinDyeColor);
			UMaterialInstance face_Mat = config.Face_Mat;
			TArray<UMaterialInstance> face_Mat_Extra = config.Face_Mat_Extra;
			int num = face_Mat_Extra.Num() + 1;
			TArray<UMaterialInterface> referencedOulineMaterials = config.ReferencedOulineMaterials;
			SetupCustomMaterial(controllerComp, FaceName, face_Mat, 0, num, referencedOulineMaterials);
			for (int i = 1; i < num; i++)
			{
				SetupCustomMaterial(controllerComp, FaceName, face_Mat_Extra.Get(i - 1), i, num, referencedOulineMaterials);
			}
		}
	}

	private static void LoadBodyUp(AActor actor, FTransform defaultTransform, USkeletalMeshComponent mainMeshComp, USkeletalMesh bodyUpMesh, PD_NpcSetupData_C config, UKuroMaterialControllerComponent controllerComp)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = SetupPartSkeletalMesh(config, actor, defaultTransform, mainMeshComp, bodyUpMesh, BodyUpName);
		if (val == null)
		{
			return;
		}
		val.bRunPostUpdateTick = false;
		controllerComp.AddSkeletalMeshComponent(val, BodyUpName, false);
		if (config.bDyeColor)
		{
			FColor skel_BodyUp_Color = config.Skel_BodyUp_Color;
			FLinearColor value = new FLinearColor(ref skel_BodyUp_Color);
			value.A = 1f;
			SetupMaterialColor(controllerComp, BodyUpName, config.SkinDyeColor, value);
			UMaterialInstance skel_BodyUp_Mat = config.Skel_BodyUp_Mat;
			TArray<UMaterialInstance> skel_BodyUp_Mat_Extra = config.Skel_BodyUp_Mat_Extra;
			int num = skel_BodyUp_Mat_Extra.Num() + 1;
			TArray<UMaterialInterface> referencedOulineMaterials = config.ReferencedOulineMaterials;
			SetupCustomMaterial(controllerComp, BodyUpName, skel_BodyUp_Mat, 0, num, referencedOulineMaterials);
			for (int i = 1; i < num; i++)
			{
				SetupCustomMaterial(controllerComp, BodyUpName, skel_BodyUp_Mat_Extra.Get(i - 1), i, num, referencedOulineMaterials);
			}
		}
	}

	private static void LoadBodyDown(AActor actor, FTransform defaultTransform, USkeletalMeshComponent mainMeshComp, USkeletalMesh bodyDownMesh, PD_NpcSetupData_C config, UKuroMaterialControllerComponent controllerComp)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = SetupPartSkeletalMesh(config, actor, defaultTransform, mainMeshComp, bodyDownMesh, BodyDownName);
		if (val == null)
		{
			return;
		}
		val.bRunPostUpdateTick = false;
		controllerComp.AddSkeletalMeshComponent(val, BodyDownName, false);
		if (config.bDyeColor)
		{
			FColor skel_BodyDown_Color = config.Skel_BodyDown_Color;
			FLinearColor value = new FLinearColor(ref skel_BodyDown_Color);
			value.A = 1f;
			SetupMaterialColor(controllerComp, BodyDownName, config.SkinDyeColor, value);
			UMaterialInstance skel_BodyDown_Mat = config.Skel_BodyDown_Mat;
			TArray<UMaterialInstance> skel_BodyDown_Mat_Extra = config.Skel_BodyDown_Mat_Extra;
			int num = skel_BodyDown_Mat_Extra.Num() + 1;
			TArray<UMaterialInterface> referencedOulineMaterials = config.ReferencedOulineMaterials;
			SetupCustomMaterial(controllerComp, BodyDownName, skel_BodyDown_Mat, 0, num, referencedOulineMaterials);
			for (int i = 1; i < num; i++)
			{
				SetupCustomMaterial(controllerComp, BodyDownName, skel_BodyDown_Mat_Extra.Get(i - 1), i, num, referencedOulineMaterials);
			}
		}
	}

	private static void LoadBody(AActor actor, FTransform defaultTransform, USkeletalMeshComponent mainMeshComp, USkeletalMesh bodyMesh, PD_NpcSetupData_C config, UKuroMaterialControllerComponent controllerComp)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = SetupPartSkeletalMesh(config, actor, defaultTransform, mainMeshComp, bodyMesh, BodyName);
		if (val == null)
		{
			return;
		}
		val.bRunPostUpdateTick = false;
		controllerComp.AddSkeletalMeshComponent(val, BodyName, false);
		if (config.bDyeColor)
		{
			FColor body_Dyecolor = config.Body_Dyecolor01;
			FLinearColor value = new FLinearColor(ref body_Dyecolor);
			value.A = 1f;
			body_Dyecolor = config.Body_Dyecolor02;
			FLinearColor value2 = new FLinearColor(ref body_Dyecolor);
			value2.A = 1f;
			SetupMaterialColor(controllerComp, BodyName, config.SkinDyeColor, value, value2);
			UMaterialInstance skel_Body_Mat = config.Skel_Body_Mat;
			TArray<UMaterialInstance> skel_Body_Mat_Extra = config.Skel_Body_Mat_Extra;
			int num = skel_Body_Mat_Extra.Num() + 1;
			TArray<UMaterialInterface> referencedOulineMaterials = config.ReferencedOulineMaterials;
			SetupCustomMaterial(controllerComp, BodyName, skel_Body_Mat, 0, num, referencedOulineMaterials);
			for (int i = 1; i < num; i++)
			{
				SetupCustomMaterial(controllerComp, BodyName, skel_Body_Mat_Extra.Get(i - 1), i, num, referencedOulineMaterials);
			}
		}
	}

	private static void SetupMaterialColor(UKuroMaterialControllerComponent controllerComp, FName bodyName, FLinearColor skinColor, Nullable color1 = null, Nullable color2 = null)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (controllerComp != null)
		{
			controllerComp.AddColorUpdateParamPermanentCustom(SkinDyeColor, skinColor, bodyName, (EKuroCharSlotSpecifiedType)0, "");
		}
		if (color1.HasValue && controllerComp != null)
		{
			controllerComp.AddColorUpdateParamPermanentCustom(BaseColorTint1, color1.Value, bodyName, (EKuroCharSlotSpecifiedType)0, "");
		}
		if (color2.HasValue && controllerComp != null)
		{
			controllerComp.AddColorUpdateParamPermanentCustom(BaseColorTint2, color2.Value, bodyName, (EKuroCharSlotSpecifiedType)0, "");
		}
	}

	private static void SetupCustomMaterial(UKuroMaterialControllerComponent controllerComp, FName bodyName, UMaterialInstance? mat, int index = 0, int numBodySlots = 1, TArray<UMaterialInterface>? outlineRefs = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (mat != null && ((UnrealObject)mat).IsValid())
		{
			controllerComp.SetBaseMaterialByIndex((UMaterialInterface)(object)mat, bodyName, index);
			List<string> candidates = BuildOutlineCandidates(UKismetSystemLibrary.GetPathName((UObject)(object)mat));
			SetupOutlineFromRefs(controllerComp, bodyName, index + numBodySlots, candidates, outlineRefs);
		}
	}

	private static List<string> BuildOutlineCandidates(string matPath)
	{
		string[] array = matPath.Split('.');
		string text = array[0];
		string text2 = array[1];
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			return new List<string>();
		}
		string dir = text.Substring(0, text.LastIndexOf('/'));
		List<string> list = new List<string>();
		list.Add(Build(text2));
		if (text2.Contains("_Seq"))
		{
			list.Add(Build(text2.Replace("_Seq", "")));
		}
		if (Regex.IsMatch(text2, "_\\d\\d$"))
		{
			list.Add(Build(Regex.Replace(text2, "_\\d\\d$", "").Replace("_Seq", "")));
		}
		if (Regex.IsMatch(text2, "_\\d\\dHair"))
		{
			list.Add(Build(Regex.Replace(text2, "_\\d\\d(?=Hair)", "")));
		}
		return list;
		string Build(string n)
		{
			return dir + "/" + n + "_OL." + n + "_OL";
		}
	}

	private static void SetupOutlineFromRefs(UKuroMaterialControllerComponent controllerComp, FName bodyName, int slotIndex, List<string> candidates, TArray<UMaterialInterface>? outlineRefs)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (outlineRefs == null || outlineRefs.Num() == 0)
		{
			return;
		}
		foreach (string candidate in candidates)
		{
			for (int i = 0; i < outlineRefs.Num(); i++)
			{
				UMaterialInterface val = outlineRefs.Get(i);
				if (val != null && ((UnrealObject)val).IsValid() && UKismetSystemLibrary.GetPathName((UObject)(object)val) == candidate)
				{
					controllerComp.SetBaseMaterialByIndex(val, bodyName, slotIndex);
					return;
				}
			}
		}
		UMaterialInterface val2 = outlineRefs.Get(0);
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			controllerComp.SetBaseMaterialByIndex(val2, bodyName, slotIndex);
		}
	}

	private static bool SetupMorphTargets(USkeletalMeshComponent meshComp, TArray<FMorphTargetPreviewItem> morphTargets)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!ObjectUtils.IsValid((UObject)(object)meshComp))
		{
			return false;
		}
		if (morphTargets == null || morphTargets.Num() <= 0)
		{
			return true;
		}
		for (int i = 0; i < morphTargets.Num(); i++)
		{
			FMorphTargetPreviewItem val = morphTargets.Get(i);
			FName val2 = new FName(val.MorphName);
			meshComp.SetMorphTarget(val2, val.PreviewValue, true);
		}
		return true;
	}

	private static void SetupSocket(AActor actor, USkeletalMeshComponent mainMeshComp, TArray<SNpcHookPart> parts, FName socketName, PD_NpcSetupData_C config, UKuroMaterialControllerComponent controllerComp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (socketName == FName.NAME_None || parts == null || parts.Num() == 0)
		{
			return;
		}
		if (!((USceneComponent)mainMeshComp).DoesSocketExist(socketName))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", actor);
			buffer[1] = ("Socket", socketName);
			instance.Error((ELogModule)33, (ELogAuthor)30, "目标不存在挂点", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		for (int i = 0; i < parts.Num(); i++)
		{
			SNpcHookPart sNpcHookPart = parts.Get(i);
			FTransform transform = sNpcHookPart.Transform;
			USkeletalMesh mesh = sNpcHookPart.Mesh;
			TArray<FMorphTargetPreviewItem> morphTargets = sNpcHookPart.MorphTargets;
			TArray<SNpcHookPartMaterial> materialInfos = sNpcHookPart.MaterialInfos;
			USkeletalMeshComponent val = SetupPartSkeletalMesh(config, actor, transform, mainMeshComp, mesh, socketName, isSocket: true, i);
			if (val == null)
			{
				continue;
			}
			val.bRunPostUpdateTick = false;
			SetupMorphTargets(val, morphTargets);
			controllerComp.AddSkeletalMeshComponent(val, socketName, false);
			if (materialInfos == null || materialInfos.Num() <= 0)
			{
				continue;
			}
			for (int j = 0; j < materialInfos.Num(); j++)
			{
				SNpcHookPartMaterial sNpcHookPartMaterial = materialInfos.Get(j);
				int slotID = sNpcHookPartMaterial.SlotID;
				UMaterialInstance material = sNpcHookPartMaterial.Material;
				if (material != null && ((UnrealObject)material).IsValid())
				{
					controllerComp.SetBaseMaterialByIndex((UMaterialInterface)(object)material, socketName, slotID);
				}
			}
		}
	}

	private static void SetupChildPart(AActor actor, USkeletalMeshComponent mainMeshComp, FTransform defaultTransform, TArray<SNpcChildPart> parts, PD_NpcSetupData_C config, UKuroMaterialControllerComponent controllerComp)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (parts == null || parts.Num() == 0)
		{
			return;
		}
		for (int i = 0; i < parts.Num(); i++)
		{
			SNpcChildPart sNpcChildPart = parts.Get(i);
			USkeletalMesh mesh = sNpcChildPart.Mesh;
			TArray<SNpcHookPartMaterial> materialInfos = sNpcChildPart.MaterialInfos;
			USkeletalMeshComponent val = SetupPartSkeletalMesh(config, actor, defaultTransform, mainMeshComp, mesh, ChildPartName, isSocket: false, i);
			if (val == null)
			{
				continue;
			}
			((USkinnedMeshComponent)val).bAllowBoneVisibilityStatesDifferentWithMaster = true;
			((USkinnedMeshComponent)mainMeshComp).bRequireHiddenBonesCalculation = true;
			controllerComp.AddSkeletalMeshComponent(val, default(FName), false);
			FName skeletalMeshComponentBodyName = controllerComp.GetSkeletalMeshComponentBodyName(val);
			if (materialInfos == null || materialInfos.Num() <= 0)
			{
				continue;
			}
			for (int j = 0; j < materialInfos.Num(); j++)
			{
				SNpcHookPartMaterial sNpcHookPartMaterial = materialInfos.Get(j);
				int slotID = sNpcHookPartMaterial.SlotID;
				UMaterialInstance material = sNpcHookPartMaterial.Material;
				if (material != null && ((UnrealObject)material).IsValid())
				{
					controllerComp.SetBaseMaterialByIndex((UMaterialInterface)(object)material, skeletalMeshComponentBodyName, slotID);
				}
			}
		}
	}

	private static void SetupHideBones(USkeletalMeshComponent mainMeshComp, TArray<FName> bonesToHide)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < bonesToHide.Num(); i++)
		{
			((USkinnedMeshComponent)mainMeshComp).HideBoneByName(bonesToHide.Get(i), (EPhysBodyOp)0);
		}
	}

	public static void SetFace(TsBaseCharacter actor, USkeletalMesh face)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UKuroMaterialControllerComponent val = UKuroMaterialControllerComponent.AddOrGetMaterialControllerComponentFromActor((AActor)(object)actor);
		if (val == null)
		{
			return;
		}
		USkeletalMeshComponent registeredSkeletalMeshComponent = val.GetRegisteredSkeletalMeshComponent(FaceName);
		if (registeredSkeletalMeshComponent != null && ((UnrealObject)registeredSkeletalMeshComponent).IsValid())
		{
			actor.CharRenderingComponent?.TempRemoveDither();
			((USkinnedMeshComponent)registeredSkeletalMeshComponent).SetSkeletalMesh(face, true);
			if (!UKuroNpcLoader.RefreshNpcPartMaterials((AActor)(object)actor, FaceName))
			{
				actor.CharRenderingComponent?.UpdateMaterialEffectsOnly();
			}
			actor.CharRenderingComponent?.TempRecoverDither();
		}
	}

	public static FName GetPartMeshName(FName prefix, int index)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (index == 0)
		{
			return prefix;
		}
		string text = ((object)prefix/*cast due to constrained. prefix*/).ToString();
		if (index < 10)
		{
			text += "0";
		}
		return new FName(text + index);
	}

	static CombineMeshTool()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
	}
}
