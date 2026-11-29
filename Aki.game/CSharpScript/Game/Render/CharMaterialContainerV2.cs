using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialContainerV2 : CharRenderBase
{
	private UKuroMaterialControllerComponent? ControllerComponent;

	private Stat? StatTick;

	private Stat? StatUpdateEffectOnly;

	public string IdentifyName = string.Empty;

	private CharBodyEffect? BodyEffect;

	public string[] MeshPartHeadNamesArray = new string[5] { "Bangs", "Hair", "Head", "Face", "Eye" };

	private HashSet<Action<int>>? OnEffectFinishCallbackSet;

	public override void Start()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		AActor cachedOwner = GetRenderingComponent().GetCachedOwner();
		ECharacterRenderingType? renderType = GetRenderingComponent().RenderType;
		if (cachedOwner == null)
		{
			return;
		}
		UActorComponent componentByClass = cachedOwner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroMaterialControllerComponent.StaticClass()));
		ControllerComponent = (UKuroMaterialControllerComponent?)(object)((componentByClass is UKuroMaterialControllerComponent) ? componentByClass : null);
		if (ControllerComponent == null)
		{
			TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UKuroMaterialControllerComponent.StaticClass());
			FTransform val2 = new FTransform();
			UActorComponent val3 = cachedOwner.AddComponentByClass(val, false, ref val2, false, default(FName));
			ControllerComponent = (UKuroMaterialControllerComponent?)(object)((val3 is UKuroMaterialControllerComponent) ? val3 : null);
			if (renderType == ECharacterRenderingType.Sequence || renderType == ECharacterRenderingType.Default)
			{
				ControllerComponent.SetInitTakeOver(false);
			}
			else
			{
				ControllerComponent.SetInitTakeOver(true);
			}
			ControllerComponent.InitFromOwner();
		}
		if (renderType == ECharacterRenderingType.LocalPlayer)
		{
			ControllerComponent.SetToonCustomStencilValue(1);
		}
		UClassStackOnlyPtr val4 = ((UnrealUObject)cachedOwner).GetClass();
		IdentifyName = val4.GetName();
		USkeletalMeshComponent registeredSkeletalMeshComponent = ControllerComponent.GetRegisteredSkeletalMeshComponent(new FName("CharacterMesh0"));
		USkeletalMesh val5 = ((registeredSkeletalMeshComponent != null) ? ((USkinnedMeshComponent)registeredSkeletalMeshComponent).SkeletalMesh : null);
		if (val5 != null)
		{
			IdentifyName = IdentifyName + "_" + ((UnrealUObject)val5).GetName();
		}
		BodyEffect = GetRenderingComponent().GetComponent(9) as CharBodyEffect;
		StatTick = Stat.CreateNoFlameGraph("CharMaterialContainerV2_Tick_" + IdentifyName, "", "");
		StatUpdateEffectOnly = Stat.CreateNoFlameGraph("CharMaterialContainerV2_UpdateEffectOnly_" + IdentifyName, "", "");
		OnInitSuccess();
	}

	public override void Update()
	{
		LogicalTimeDilationOut logicalTimeDilationOut = new LogicalTimeDilationOut
		{
			LogicalTimeDilation = 1f
		};
		float timeDilation = RenderComponent.GetTimeDilation(logicalTimeDilationOut);
		ControllerComponent.ManualTick(GetDeltaTime() * timeDilation, false, false, logicalTimeDilationOut.LogicalTimeDilation);
		ControllerComponent.UpdateEffects();
		ControllerComponent.SetUpdateForce(false);
		TArray<int> val = ControllerComponent.RemoveDeadEffects();
		if (OnEffectFinishCallbackSet != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				foreach (Action<int> item in OnEffectFinishCallbackSet)
				{
					item(val.Get(i));
				}
			}
		}
		if (BodyEffect != null)
		{
			float bodyOpacity = ControllerComponent.GetBodyOpacity();
			BodyEffect.SetOpacity(bodyOpacity, ECharBodyEffectOpacityType.Effect);
		}
	}

	public void UpdateEffectsOnly()
	{
		ControllerComponent.MarkForceUpdateAllOnce();
		ControllerComponent.UpdateEffects();
	}

	public void ForceUpdateOnce()
	{
		UKuroMaterialControllerComponent? controllerComponent = ControllerComponent;
		if (controllerComponent != null)
		{
			controllerComponent.MarkForceUpdateAllOnce();
		}
		UKuroMaterialControllerComponent? controllerComponent2 = ControllerComponent;
		if (controllerComponent2 != null)
		{
			controllerComponent2.SetUpdateForce(true);
		}
	}

	public void AddSkeletalComponent(USkeletalMeshComponent skeletalComp, string skelName, bool useEmptyMaterial = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddSkeletalMeshComponent(skeletalComp, new FName(skelName), useEmptyMaterial);
	}

	public USkeletalMeshComponent? GetSkeletalComponent(string skelName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ControllerComponent.GetRegisteredSkeletalMeshComponent(new FName(skelName));
	}

	public FName GetSkeletalMeshComponentBodyName(USkeletalMeshComponent skeletalComp)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ControllerComponent.GetSkeletalMeshComponentBodyName(skeletalComp);
	}

	public void RemoveSkeletalComponent(string bodyName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveSkeletalMeshComponent(new FName(bodyName));
	}

	public int AddEffect(UKuroMaterialControllerDataAsset dataAsset, bool needLoop, bool paused, USkeletalMeshComponent? animObject = null, bool hiddenAfterEffect = false)
	{
		return ControllerComponent.AddEffect_Ex(dataAsset, needLoop, paused, animObject, hiddenAfterEffect, -1);
	}

	public void SetEffectLoop(int handle, bool needLoop)
	{
		ControllerComponent.SetHandleLoop(handle, needLoop, true, -1);
	}

	public void SetEffectPause(int handle, bool paused)
	{
		ControllerComponent.SetHandlePause(handle, paused);
	}

	public void SetEffectProgress(int handle, float progress)
	{
		ControllerComponent.SeekHandleFactor(handle, progress);
	}

	public void RemoveEffect(int handle)
	{
		ControllerComponent.RemoveEffect(handle, -1);
		if (OnEffectFinishCallbackSet == null)
		{
			return;
		}
		foreach (Action<int> item in OnEffectFinishCallbackSet)
		{
			item(handle);
		}
	}

	public void RemoveAllUnloopedEffects()
	{
		TArray<int> val = ControllerComponent.RemoveAllUnloopedEffects();
		if (OnEffectFinishCallbackSet == null)
		{
			return;
		}
		for (int i = 0; i < val.Num(); i++)
		{
			foreach (Action<int> item in OnEffectFinishCallbackSet)
			{
				item(val.Get(i));
			}
		}
	}

	public override void OnResetRenderState()
	{
		ControllerComponent.RemoveAllEffects(-1);
		ControllerComponent.UpdateEffects();
	}

	public void SetFloatUpdateParamPermanent(FName name, float value, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddFloatUpdateParamPermanent(name, value, bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void AddFloatUpdateParamPermanentByIndex(FName name, float value, FName bodyName, int materialIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddFloatUpdateParamPermanentByIndex(name, value, bodyName, materialIndex);
	}

	public void SetColorUpdateParamPermanent(FName name, FLinearColor value, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddColorUpdateParamPermanent(name, value, bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void SetColorUpdateParamPermanentCustom(FName name, FLinearColor value, FName bodyName, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddColorUpdateParamPermanentCustom(name, value, bodyName, slotType, meshPart.ToString() ?? string.Empty);
	}

	public void SetTextureUpdateParamPermanent(FName name, UTexture value, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddTextureUpdateParamPermanent(name, value, bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void RemoveFloatUpdateParamPermanent(FName name, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveFloatUpdateParamPermanent(name, bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void RemoveColorUpdateParamPermanentCustom(FName name, FName bodyName, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveColorUpdateParamPermanentCustom(name, bodyName, slotType, meshPart.ToString() ?? string.Empty);
	}

	public void RemoveColorUpdateParamPermanent(FName name, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveColorUpdateParamPermanent(name, bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void RemoveTextureUpdateParamPermanent(FName name, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveTextureUpdateParamPermanent(name, bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void SetExternalMaterialReplace(UMaterialInterface material, EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.SetExternalMaterialReplace(material, bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void SetExternalMaterialReplaceByIndex(UMaterialInterface material, FName bodyName, int materialIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.SetExternalMaterialReplaceByIndex(material, bodyName, materialIndex);
	}

	public void RemoveExternalMaterialReplace(EKuroCharBodySpecifiedType bodyType, EKuroCharSlotSpecifiedType slotType, Nullable meshPart = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveExternalMaterialReplace(bodyType, slotType, (EKuroCharMeshPart)(((Nullable)meshPart) ?? 17));
	}

	public void RemoveExternalMaterialReplaceByIndex(FName bodyName, int materialIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveExternalMaterialReplaceByIndex(bodyName, materialIndex);
	}

	public void AddAlphaTestCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddExternalAlphaTestRefCount(bodyType);
	}

	public void AddOutlineStencilTestCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddExternalOutlineStencilTestRefCount(bodyType);
	}

	public void AddBattleCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddExternalBattleRefCount(bodyType);
	}

	public void AddBattleMaskCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.AddExternalBattleMaskRefCount(bodyType);
	}

	public void RemoveAlphaTestCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveExternalAlphaTestRefCount(bodyType);
	}

	public void RemoveOutlineStencilTestCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveExternalOutlineStencilTestRefCount(bodyType);
	}

	public void RemoveBattleCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveExternalBattleRefCount(bodyType);
	}

	public void RemoveBattleMaskCount(EKuroCharBodySpecifiedType bodyType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ControllerComponent.RemoveExternalBattleMaskRefCount(bodyType);
	}

	public void SetNoWater(bool value)
	{
		ControllerComponent.SetAllBodyNoWater(value);
	}

	public void AddEffectFinishCallback(Action<int> callback)
	{
		if (OnEffectFinishCallbackSet == null)
		{
			OnEffectFinishCallbackSet = new HashSet<Action<int>>();
		}
		if (!OnEffectFinishCallbackSet.Contains(callback))
		{
			OnEffectFinishCallbackSet.Add(callback);
		}
	}

	public void RemoveEffectFinishCallback(Action<int> callback)
	{
		if (OnEffectFinishCallbackSet != null)
		{
			OnEffectFinishCallbackSet.Remove(callback);
		}
	}

	public bool GetAnyUnloopEffect()
	{
		return ControllerComponent.GetAnyUnloopEffect();
	}

	public void EnableTickGetHeadPosInAllMeshes(bool enable)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		TArray<FName> allRegisteredBodyNames = ControllerComponent.GetAllRegisteredBodyNames();
		int num = allRegisteredBodyNames.Num();
		for (int i = 0; i < num; i++)
		{
			FName val = allRegisteredBodyNames.Get(i);
			USkeletalMeshComponent registeredSkeletalMeshComponent = ControllerComponent.GetRegisteredSkeletalMeshComponent(val);
			string text = ((registeredSkeletalMeshComponent != null) ? ((object)((USceneComponent)registeredSkeletalMeshComponent).GetAttachSocketName()/*cast due to constrained. prefix*/).ToString() : null);
			if (text != null && (text.Contains("Head") || text.Contains("Hair") || text.Contains("Neck")))
			{
				if (enable)
				{
					UKuroMaterialControllerComponent? controllerComponent = ControllerComponent;
					if (controllerComponent != null)
					{
						controllerComponent.AddFloatUpdateParamPermanentCustom(RenderConfig.DitherUseInRayTracing, 0f, val, (EKuroCharSlotSpecifiedType)0, "");
					}
				}
				else
				{
					UKuroMaterialControllerComponent? controllerComponent2 = ControllerComponent;
					if (controllerComponent2 != null)
					{
						controllerComponent2.RemoveFloatUpdateParamPermanentCustom(RenderConfig.DitherUseInRayTracing, val, (EKuroCharSlotSpecifiedType)0, "");
					}
				}
			}
			else if (enable)
			{
				if (registeredSkeletalMeshComponent != null)
				{
					registeredSkeletalMeshComponent.EnableTickGetHeadBonePos(enable);
				}
				UKuroMaterialControllerComponent? controllerComponent3 = ControllerComponent;
				if (controllerComponent3 != null)
				{
					controllerComponent3.AddFloatUpdateParamPermanentCustom(RenderConfig.UseHeadMaskHideEffect, 1f, val, (EKuroCharSlotSpecifiedType)0, "");
				}
				UKuroMaterialControllerComponent? controllerComponent4 = ControllerComponent;
				if (controllerComponent4 != null)
				{
					controllerComponent4.AddFloatUpdateParamPermanentCustom(RenderConfig.DitherUseInRayTracing, 0f, val, (EKuroCharSlotSpecifiedType)0, "");
				}
				string[] meshPartHeadNamesArray = MeshPartHeadNamesArray;
				foreach (string text2 in meshPartHeadNamesArray)
				{
					UKuroMaterialControllerComponent? controllerComponent5 = ControllerComponent;
					if (controllerComponent5 != null)
					{
						controllerComponent5.AddFloatUpdateParamPermanentCustom(RenderConfig.UseHeadMaskHideEffect, 0f, val, (EKuroCharSlotSpecifiedType)0, text2);
					}
				}
			}
			else
			{
				UKuroMaterialControllerComponent? controllerComponent6 = ControllerComponent;
				if (controllerComponent6 != null)
				{
					controllerComponent6.RemoveFloatUpdateParamPermanentCustom(RenderConfig.UseHeadMaskHideEffect, val, (EKuroCharSlotSpecifiedType)0, "");
				}
				UKuroMaterialControllerComponent? controllerComponent7 = ControllerComponent;
				if (controllerComponent7 != null)
				{
					controllerComponent7.RemoveFloatUpdateParamPermanentCustom(RenderConfig.DitherUseInRayTracing, val, (EKuroCharSlotSpecifiedType)0, "");
				}
			}
		}
	}

	public override void Destroy()
	{
	}

	public override string GetStatName()
	{
		return "CharMaterialContainerV2";
	}

	public override int GetComponentId()
	{
		return 13;
	}
}
