using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using AkiClient.Game.Aki.Character.NPC.Tuanzi;
using AkiClient.Game.Aki.Character.Role.Common;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Render;
using UnrealEngine;

public class UiModelActorComponent : UiModelComponentBase, IUiModelVisible, IUiModelSetDitherEffect, IUiModelSetPlanarReflectionRenderOffset
{
	public AActor? Actor;

	public USkeletalMeshComponent? MainMeshComponent;

	public List<USkeletalMeshComponent>? ChildMeshComponentList;

	public List<USkeletalMeshComponent>? DecorationMeshComponentList;

	private Dictionary<string, USkeletalMeshComponent>? ChildMeshComponentMap;

	private Dictionary<string, string>? ChildMeshRenderingKeyMap;

	public CharRenderingComponent? CharRenderingComponent;

	private UiModelDataComponent? ModelDataComponent;

	private UiModelEffectComponent? EffectComponent;

	private UClass? BaseInstance;

	protected override void OnInit()
	{
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		EffectComponent = Owner.GetComponent<UiModelEffectComponent>();
		EUiModelActorType? modelActorType = ModelDataComponent.ModelActorType;
		if (modelActorType.HasValue)
		{
			switch (modelActorType.GetValueOrDefault())
			{
			case EUiModelActorType.TsUiSceneRoleActor:
			case EUiModelActorType.TsSkeletalObserver:
				CharRenderingComponent = CreateUiModelCharRenderingComponent(ECharacterRenderingType.UI);
				break;
			case EUiModelActorType.TsUiSceneDangoActor:
				CharRenderingComponent = CreateUiModelCharRenderingComponent(ECharacterRenderingType.Default);
				break;
			}
		}
	}

	protected override void OnStart()
	{
	}

	protected override void OnEnd()
	{
	}

	public void OnModelVisibleChange(bool visible)
	{
		if (MainMeshComponent != null)
		{
			SetMeshComponentEnable(MainMeshComponent, visible);
			if (!visible)
			{
				UKuroAnimLibrary.EndAnimNotifyStates(MainMeshComponent.GetAnimInstance());
			}
		}
		if (ChildMeshComponentList != null && ChildMeshComponentList.Count > 0)
		{
			foreach (USkeletalMeshComponent childMeshComponent in ChildMeshComponentList)
			{
				SetMeshComponentEnable(childMeshComponent, visible);
			}
		}
		if (DecorationMeshComponentList == null || DecorationMeshComponentList.Count <= 0)
		{
			return;
		}
		foreach (USkeletalMeshComponent decorationMeshComponent in DecorationMeshComponentList)
		{
			SetMeshComponentEnable(decorationMeshComponent, visible);
		}
	}

	public void OnModelDitherEffectChange(float value)
	{
		CharRenderingComponent?.SetDitherEffect(value, ECharacterDitherType.UnDefined);
	}

	private USkeletalMeshComponent CreateUiModelSkeletalMeshComponent(Nullable transform = null, string? componentName = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		FTransform val = transform ?? MathUtils.Instance.DefaultTransform;
		object obj;
		if (!string.IsNullOrEmpty(componentName))
		{
			UActorComponent val2 = Actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref val, false, FNameUtil.GetDynamicFName(componentName).Value);
			obj = ((val2 is USkeletalMeshComponent) ? val2 : null);
		}
		else
		{
			UActorComponent val3 = Actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref val, false, default(FName));
			obj = ((val3 is USkeletalMeshComponent) ? val3 : null);
		}
		USkeletalMeshComponent val4 = (USkeletalMeshComponent)obj;
		val4.KuroMaterialControllerUpdateGroupMode = (EKuroMaterialControllerUpdateGroupMode)1;
		((UActorComponent)val4).SetTickableWhenPaused(true);
		SetMeshComponentEnable(val4, ModelDataComponent.GetVisible());
		return val4;
	}

	private CharRenderingComponent CreateUiModelCharRenderingComponent(ECharacterRenderingType renderType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		CharRenderingComponent obj = Actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(global::CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
		obj.Init(renderType);
		((UActorComponent)obj).SetTickableWhenPaused(true);
		return obj;
	}

	private void InitCharRenderingComponent()
	{
		EUiModelType? modelType = ModelDataComponent.ModelType;
		if (modelType.HasValue)
		{
			switch (modelType.GetValueOrDefault())
			{
			case EUiModelType.Weapon:
				CharRenderingComponent.AddComponent("WeaponCase0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.Role:
				CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.Vision:
				CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.Hulu:
				CharRenderingComponent.AddComponent("HuluCase", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.Dango:
				CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.Glider:
				CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.OtherCase0, (UMeshComponent?)(object)MainMeshComponent);
				break;
			case EUiModelType.SpecialItemSummon:
				CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.OtherCase0, (UMeshComponent?)(object)MainMeshComponent);
				break;
			case EUiModelType.Motor:
				CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.MotorDecoration:
				CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.MotorSoarWing:
				CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.RoleOrnament:
				CharRenderingComponent.AddComponent("OtherCase0", (UMeshComponent)(object)MainMeshComponent);
				break;
			case EUiModelType.Mecha:
			case EUiModelType.MechaPart:
				CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)MainMeshComponent);
				break;
			}
		}
	}

	public void ChangeMesh(USkeletalMesh newMesh, UClass? newAnimClass = null, List<UiModelChildMeshParam>? childMeshList = null, List<UiModelDecorationParam>? decorationMeshParamList = null, int levelOfDetail = 0)
	{
		EUiModelType? modelType = ModelDataComponent.ModelType;
		if (modelType.HasValue)
		{
			switch (modelType.GetValueOrDefault())
			{
			case EUiModelType.Role:
				ChangeRoleMainMesh(newMesh, newAnimClass, childMeshList, decorationMeshParamList, levelOfDetail);
				break;
			case EUiModelType.Vision:
				ChangeMainMeshCommon(newMesh, newAnimClass, childMeshList, decorationMeshParamList, levelOfDetail);
				break;
			case EUiModelType.Mecha:
				ChangeMainMeshCommon(newMesh, newAnimClass, childMeshList, decorationMeshParamList, levelOfDetail);
				break;
			case EUiModelType.Weapon:
			case EUiModelType.Hulu:
			case EUiModelType.Dango:
			case EUiModelType.Glider:
			case EUiModelType.MotorDecoration:
			case EUiModelType.RoleOrnament:
			case EUiModelType.MotorSoarWing:
			case EUiModelType.SpecialItemSummon:
			case EUiModelType.MechaPart:
				ChangeMainMeshCommon(newMesh, newAnimClass, null, decorationMeshParamList, levelOfDetail);
				break;
			case EUiModelType.Motor:
				ChangeMainMeshCommon(newMesh, null, null, decorationMeshParamList, levelOfDetail);
				break;
			}
		}
	}

	private void ChangeMainMeshCommon(USkeletalMesh newMesh, UClass? newAnimClass = null, List<UiModelChildMeshParam>? childMeshList = null, List<UiModelDecorationParam>? decorationMeshParamList = null, int levelOfDetail = 0)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		CharRenderingComponent?.ResetAllRenderingState();
		DestroyChildMeshComponent();
		DestroyDecorationMeshComponent();
		EffectComponent?.DestroyAllEffect();
		USkeletalMeshComponent mainMeshComponent = MainMeshComponent;
		UAnimInstance val = ((mainMeshComponent != null) ? mainMeshComponent.GetAnimInstance() : null);
		if (val != null)
		{
			UKuroAnimLibrary.EndAnimNotifyStates(val);
		}
		USkeletalMeshComponent val2 = CreateUiModelSkeletalMeshComponent();
		RefreshMeshAndSetLod(val2, newMesh, levelOfDetail);
		if (newAnimClass != null && val2 != null)
		{
			val2.SetAnimClass(newAnimClass.ClassStackOnlyPtr);
		}
		MainMeshComponent = val2;
		if (mainMeshComponent != null)
		{
			ClearAttachedFollowerPose(mainMeshComponent);
			DestroyMeshComponent(mainMeshComponent);
		}
		if (childMeshList != null && childMeshList.Count > 0)
		{
			foreach (UiModelChildMeshParam childMesh in childMeshList)
			{
				AddChildMeshComponent(childMesh);
			}
		}
		if (decorationMeshParamList != null && decorationMeshParamList.Count > 0)
		{
			foreach (UiModelDecorationParam decorationMeshParam in decorationMeshParamList)
			{
				AddDecorationMeshComponent(decorationMeshParam);
			}
		}
		InitCharRenderingComponent();
	}

	public void ChangeRoleMainMeshAnimation(UAnimationAsset animation)
	{
		USkeletalMeshComponent? mainMeshComponent = MainMeshComponent;
		if (mainMeshComponent != null)
		{
			mainMeshComponent.PlayAnimation(animation, true);
		}
		USkeletalMeshComponent? mainMeshComponent2 = MainMeshComponent;
		if (mainMeshComponent2 != null)
		{
			mainMeshComponent2.SetAnimationMode((EAnimationMode)1);
		}
	}

	private void RefreshMeshAndSetLod(USkeletalMeshComponent skeletalComponent, USkeletalMesh mesh, int levelOfDetail = 0)
	{
		((USkinnedMeshComponent)skeletalComponent).SetSkeletalMesh(mesh, true);
		((USkinnedMeshComponent)skeletalComponent).SetForcedLOD(levelOfDetail);
	}

	private void ChangeRoleMainMesh(USkeletalMesh newMesh, UClass? newAnimClass = null, List<UiModelChildMeshParam>? childMeshList = null, List<UiModelDecorationParam>? decorationMeshParamList = null, int levelOfDetail = 0)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null || modelDataComponent.ModelActorType != EUiModelActorType.TsUiSceneRoleActor)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "actor类型必须为TsUiSceneRoleActor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharRenderingComponent.ResetAllRenderingState();
		DestroyChildMeshComponent();
		DestroyDecorationMeshComponent();
		EffectComponent?.DestroyAllEffect();
		USkeletalMeshComponent val = MainMeshComponent;
		if (val != null && Owner.UseWay == EUiModelUseWay.RoleInFormation)
		{
			ClearAttachedFollowerPose(val);
			DestroyMeshComponent(val);
			MainMeshComponent = null;
			val = null;
			Owner.GetComponent<UiModelAnsControllerComponent>()?.ClearAnsContexts(typeof(UiWeaponAnsContext));
			UiRoleWeaponComponent? component = Owner.GetComponent<UiRoleWeaponComponent>();
			component?.HideAllWeapon();
			component?.ResetWeaponStatesOnRole();
		}
		ABP_PerformanceRole_C aBP_PerformanceRole_C = null;
		if (val != null && TEnumAsByte<EAnimationMode>.op_Implicit(val.GetAnimationMode()) == 0)
		{
			aBP_PerformanceRole_C = GetAnimInstanceFromSkeletalMesh(val);
			if (aBP_PerformanceRole_C != null)
			{
				UKuroAnimLibrary.EndAnimNotifyStates((UAnimInstance)(object)aBP_PerformanceRole_C);
			}
		}
		USkeletalMeshComponent val2 = CreateUiModelSkeletalMeshComponent();
		RefreshMeshAndSetLod(val2, newMesh, levelOfDetail);
		if (newAnimClass != null)
		{
			if (val2 != null)
			{
				val2.SetAnimClass(newAnimClass.ClassStackOnlyPtr);
			}
			ABP_PerformanceRole_C animInstanceFromSkeletalMesh = GetAnimInstanceFromSkeletalMesh(val2);
			if (aBP_PerformanceRole_C != null)
			{
				bool flag = false;
				TEnumAsByte<EPerformanceRoleState> stateInternal = aBP_PerformanceRole_C.StateInternal;
				if ((TEnumAsByte<EPerformanceRoleState>.op_Implicit(stateInternal) >= 13 && TEnumAsByte<EPerformanceRoleState>.op_Implicit(stateInternal) <= 15) || TEnumAsByte<EPerformanceRoleState>.op_Implicit(stateInternal) == 7)
				{
					flag = true;
				}
				if (flag)
				{
					animInstanceFromSkeletalMesh?.SyncAnimInstance(aBP_PerformanceRole_C);
				}
			}
		}
		MainMeshComponent = val2;
		if (val != null)
		{
			ClearAttachedFollowerPose(val);
			DestroyMeshComponent(val);
		}
		if (childMeshList != null && childMeshList.Count > 0)
		{
			foreach (UiModelChildMeshParam childMesh in childMeshList)
			{
				AddChildMeshComponent(childMesh);
			}
		}
		if (decorationMeshParamList != null && decorationMeshParamList.Count > 0)
		{
			foreach (UiModelDecorationParam decorationMeshParam in decorationMeshParamList)
			{
				AddDecorationMeshComponent(decorationMeshParam);
			}
		}
		InitCharRenderingComponent();
		ApplyToonCustomStencilAfterSetup();
	}

	private void ApplyToonCustomStencilAfterSetup()
	{
		if (ModelDataComponent == null || ModelDataComponent.ModelConfigId <= 0 || ModelDataComponent.ModelType != EUiModelType.Role)
		{
			return;
		}
		int toonCustomStencilValue = ModelUtil.GetModelConfig(ModelDataComponent.ModelConfigId).ToonCustomStencilValue;
		USkeletalMeshComponent? mainMeshComponent = MainMeshComponent;
		if (mainMeshComponent != null)
		{
			((UPrimitiveComponent)mainMeshComponent).SetToonCustomStencilValue(toonCustomStencilValue);
		}
		if (ChildMeshComponentList == null)
		{
			return;
		}
		foreach (USkeletalMeshComponent childMeshComponent in ChildMeshComponentList)
		{
			((UPrimitiveComponent)childMeshComponent).SetToonCustomStencilValue(toonCustomStencilValue);
		}
	}

	private USkeletalMeshComponent? AddChildMeshComponent(UiModelChildMeshParam param)
	{
		if (param.SkeletalMesh == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "子网格体Mesh为空", new ReadOnlySpan<(string, object)>(("slotKey", (object)param.SlotKey)));
			return null;
		}
		if (ChildMeshComponentList == null)
		{
			ChildMeshComponentList = new List<USkeletalMeshComponent>();
		}
		if (ChildMeshComponentMap == null)
		{
			ChildMeshComponentMap = new Dictionary<string, USkeletalMeshComponent>();
		}
		if (ChildMeshRenderingKeyMap == null)
		{
			ChildMeshRenderingKeyMap = new Dictionary<string, string>();
		}
		string text = ((!string.IsNullOrEmpty(param.SlotKey)) ? param.SlotKey : param.ComponentName);
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "子网格体缺少SlotKey", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (ChildMeshComponentMap.ContainsKey(text))
		{
			RemoveChildMesh(text);
		}
		string componentName = ((!string.IsNullOrEmpty(param.ComponentName)) ? param.ComponentName : null);
		USkeletalMeshComponent val = CreateUiModelSkeletalMeshComponent(null, componentName);
		RefreshMeshAndSetLod(val, param.SkeletalMesh);
		((USkinnedMeshComponent)val).SetMasterPoseComponent((USkinnedMeshComponent)(object)MainMeshComponent, false);
		ChildMeshComponentList.Add(val);
		ChildMeshComponentMap[text] = val;
		string text2 = AcquireChildMeshRenderingKey();
		if (text2 != null)
		{
			ChildMeshRenderingKeyMap[text] = text2;
			CharRenderingComponent.AddComponent(text2, (UMeshComponent)(object)val);
		}
		if (!param.DefaultVisible)
		{
			SetMeshComponentVisibility(val, visible: false);
		}
		return val;
	}

	private string? AcquireChildMeshRenderingKey()
	{
		string[] materialControlOtherCaseArray = RenderConfig.MaterialControlOtherCaseArray;
		string[] array = materialControlOtherCaseArray;
		foreach (string text in array)
		{
			if (!ChildMeshRenderingKeyMap.ContainsValue(text))
			{
				return text;
			}
		}
		Log.Instance.Warn((ELogModule)29, (ELogAuthor)44, "子网格体数量超出OtherCase槽位上限", new ReadOnlySpan<(string, object)>(("limit", (object)materialControlOtherCaseArray.Length)));
		return null;
	}

	public USkeletalMeshComponent? ReplaceChildMesh(UiModelChildMeshParam param)
	{
		if (MainMeshComponent == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "主Mesh未创建，无法挂载子网格体", new ReadOnlySpan<(string, object)>(("slotKey", (object)param.SlotKey)));
			return null;
		}
		return AddChildMeshComponent(param);
	}

	public void RemoveChildMesh(string slotKey)
	{
		if (ChildMeshComponentMap != null && ChildMeshComponentMap.TryGetValue(slotKey, out USkeletalMeshComponent value))
		{
			if (ChildMeshRenderingKeyMap != null && ChildMeshRenderingKeyMap.TryGetValue(slotKey, out string value2))
			{
				CharRenderingComponent?.RemoveComponent(value2);
				ChildMeshRenderingKeyMap.Remove(slotKey);
			}
			ChildMeshComponentMap.Remove(slotKey);
			ChildMeshComponentList?.Remove(value);
			((USkinnedMeshComponent)value).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
			DestroyMeshComponent(value);
		}
	}

	private void AddDecorationMeshComponent(IUiModelDecorationParam decorationMeshParamList)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (DecorationMeshComponentList == null)
		{
			DecorationMeshComponentList = new List<USkeletalMeshComponent>();
		}
		USkeletalMeshComponent val = CreateUiModelSkeletalMeshComponent(decorationMeshParamList.Transform);
		RefreshMeshAndSetLod(val, decorationMeshParamList.SkeletalMesh);
		((USceneComponent)val).K2_AttachToComponent((USceneComponent)(object)MainMeshComponent, FNameUtil.GetDynamicFName(decorationMeshParamList.SocketName).Value, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.OtherCase0, (UMeshComponent?)(object)val);
		DecorationMeshComponentList.Add(val);
	}

	private void DestroyChildMeshComponent()
	{
		if (ChildMeshComponentMap != null)
		{
			foreach (string item in new List<string>(ChildMeshComponentMap.Keys))
			{
				RemoveChildMesh(item);
			}
		}
		ChildMeshComponentList?.Clear();
	}

	private void DestroyDecorationMeshComponent()
	{
		if (DecorationMeshComponentList == null)
		{
			return;
		}
		CharRenderingComponent?.RemoveComponentByCase(ECharacterControllerCaseType.OtherCase0);
		foreach (USkeletalMeshComponent decorationMeshComponent in DecorationMeshComponentList)
		{
			DestroyMeshComponent(decorationMeshComponent);
		}
		DecorationMeshComponentList.Clear();
	}

	private void ClearAttachedFollowerPose(USkeletalMeshComponent leaderComp)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		TWeakObjectPtr<USkinnedMeshComponent> val = new TWeakObjectPtr<USkinnedMeshComponent>((USkinnedMeshComponent)(object)leaderComp);
		TArray<USceneComponent> val2 = new TArray<USceneComponent>();
		((USceneComponent)leaderComp).GetChildrenComponents(true, ref val2);
		for (int i = 0; i < val2.Count; i++)
		{
			USceneComponent val3 = val2[i];
			USkinnedMeshComponent val4 = (USkinnedMeshComponent)(object)((val3 is USkinnedMeshComponent) ? val3 : null);
			if (val4 != null && val4.MasterPoseComponent == val)
			{
				val4.SetMasterPoseComponent((USkinnedMeshComponent)null, false);
			}
		}
	}

	private void DestroyMeshComponent(USkeletalMeshComponent meshComp)
	{
		((UActorComponent)meshComp).K2_DestroyComponent((UObject)(object)Actor);
	}

	public void SetTransformByTag(string tag)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(tag).Value, (ECollectActorType)1);
		if (actorWithTag == null)
		{
			Log.Instance.Error((ELogModule)92, (ELogAuthor)44, "查找不到标签对象", new ReadOnlySpan<(string, object)>(("标签Tag", (object)tag)));
			return;
		}
		FHitResult val = new FHitResult();
		AActor? actor = Actor;
		FTransformDouble val2 = actorWithTag.D_GetTransform();
		actor.D_K2_SetActorTransform(ref val2, false, ref val, false);
	}

	public void SetAllMeshComponentRelativeTransform(FTransform newTransform, bool bSweep, ref FHitResult sweepHitResult, bool bTeleport = false)
	{
		USkeletalMeshComponent? mainMeshComponent = MainMeshComponent;
		if (mainMeshComponent != null)
		{
			((USceneComponent)mainMeshComponent).K2_SetRelativeTransform(ref newTransform, bSweep, ref sweepHitResult, bTeleport);
		}
		if (ChildMeshComponentList == null || ChildMeshComponentList.Count == 0)
		{
			return;
		}
		foreach (USkeletalMeshComponent childMeshComponent in ChildMeshComponentList)
		{
			((USceneComponent)childMeshComponent).K2_SetRelativeTransform(ref newTransform, bSweep, ref sweepHitResult, bTeleport);
		}
	}

	public ABP_PerformanceRole_C? GetAnimInstanceFromSkeletalMesh(USkeletalMeshComponent meshComponent)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance animInstance = meshComponent.GetAnimInstance();
		if (animInstance == null)
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)44, "Ui场景以下网格体AnimInstance获取失败", new ReadOnlySpan<(string, object)>(("Mesh:", (object)((USkinnedMeshComponent)meshComponent).SkeletalMesh)));
			return null;
		}
		UAnimInstance linkedAnimGraphInstanceByTag = animInstance.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE);
		if (linkedAnimGraphInstanceByTag == null)
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)44, "Ui场景以下网格体动画状态机ABP_Performance_{角色}_PC需要重新生成", new ReadOnlySpan<(string, object)>(("Mesh:", (object)((USkinnedMeshComponent)meshComponent).SkeletalMesh)));
			return null;
		}
		if (BaseInstance == null)
		{
			BaseInstance = ResourceSystem.Instance.GetLoadedAsset<UClass>("/Game/Aki/Character/Role/Common/ABP_PerformanceRole.ABP_PerformanceRole_C");
			if (BaseInstance == null)
			{
				Log.Instance.Error((ELogModule)71, (ELogAuthor)44, "Ui场景 基本路径网格体动画蓝图错误", new ReadOnlySpan<(string, object)>(("现错误Path:", (object)"/Game/Aki/Character/Role/Common/ABP_PerformanceRole.ABP_PerformanceRole_C")));
				return null;
			}
		}
		if (((UnrealUObject)linkedAnimGraphInstanceByTag).IsA(BaseInstance.ClassStackOnlyPtr))
		{
			return linkedAnimGraphInstanceByTag as ABP_PerformanceRole_C;
		}
		return null;
	}

	private void SetMeshComponentEnable(USkeletalMeshComponent? meshComp, bool enable)
	{
		((USceneComponent)meshComp).SetHiddenInGame(!enable, false);
		((UActorComponent)meshComp).SetComponentTickEnabled(enable);
	}

	private void SetMeshComponentVisibility(USkeletalMeshComponent? meshComp, bool visible)
	{
		((USceneComponent)meshComp).SetVisibility(visible, false);
	}

	public AActor? GetActor()
	{
		return Actor;
	}

	public ABP_TuanziNPC_C? GetDangoAnimInstanceFromSkeletalMesh(USkeletalMeshComponent meshComponent)
	{
		UAnimInstance animInstance = meshComponent.GetAnimInstance();
		if (animInstance == null)
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)59, "Ui团子获取网格体AnimInstance失败", new ReadOnlySpan<(string, object)>(("Mesh:", (object)((USkinnedMeshComponent)meshComponent).SkeletalMesh)));
			return null;
		}
		return animInstance as ABP_TuanziNPC_C;
	}

	public ABP_Performance_MechaUI_C? GetMechaAnimInstanceFromSkeletalMesh(USkeletalMeshComponent meshComponent)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance animInstance = meshComponent.GetAnimInstance();
		if (animInstance == null)
		{
			Log.Instance.Error((ELogModule)71, (ELogAuthor)98, "Ui机甲获取网格体AnimInstance失败", new ReadOnlySpan<(string, object)>(("Mesh:", (object)((USkinnedMeshComponent)meshComponent).SkeletalMesh)));
			return null;
		}
		return animInstance.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) as ABP_Performance_MechaUI_C;
	}

	public void SetPlanarReflectionRenderOffset(bool enable, Nullable offset)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (Actor == null)
		{
			return;
		}
		FVector val = offset ?? new FVector();
		USkeletalMeshComponent? mainMeshComponent = MainMeshComponent;
		if (mainMeshComponent != null)
		{
			((UPrimitiveComponent)mainMeshComponent).SetPlanarReflectionRenderOffset(enable, val);
		}
		if (ChildMeshComponentList != null && ChildMeshComponentList.Count > 0)
		{
			foreach (USkeletalMeshComponent childMeshComponent in ChildMeshComponentList)
			{
				((UPrimitiveComponent)childMeshComponent).SetPlanarReflectionRenderOffset(enable, val);
			}
		}
		if (DecorationMeshComponentList == null || DecorationMeshComponentList.Count <= 0)
		{
			return;
		}
		foreach (USkeletalMeshComponent decorationMeshComponent in DecorationMeshComponentList)
		{
			((UPrimitiveComponent)decorationMeshComponent).SetPlanarReflectionRenderOffset(enable, val);
		}
	}

	public void OnModelPlanarReflectionRenderOffsetChange(bool enable, Nullable offset)
	{
		SetPlanarReflectionRenderOffset(enable, offset);
	}
}
