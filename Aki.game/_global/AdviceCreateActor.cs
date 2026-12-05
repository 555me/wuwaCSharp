using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceCreateActor
{
	protected AActor? ActorInternal;

	protected USkeletalMeshComponent? SkeletalMeshInternal;

	private CharRenderingComponent? CharRenderingComponent;

	private int MaterialEffectHandle;

	private bool PlayState;

	private int SceneInteractionLevelHandleId;

	private TimerHandle? RevertTimer;

	private object? CurrentAnimateAsset;

	private bool AnimateAssetState;

	private bool MeshLoadState;

	private bool MatLoadState;

	private const int REVERTIME = 3000;

	public void Init()
	{
		InitInternalActor();
		LoadDefaultModel();
	}

	public void PlayAnimation(int motionId)
	{
		SetInteractionActorActive(state: false);
		Play(motionId);
	}

	private void SetInteractionActorActive(bool state)
	{
		TArray<AActor> sceneInteractionAllActorsInLevel = SceneInteractionManager.Get().GetSceneInteractionAllActorsInLevel(SceneInteractionLevelHandleId);
		if (sceneInteractionAllActorsInLevel == null)
		{
			return;
		}
		int num = sceneInteractionAllActorsInLevel.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val = sceneInteractionAllActorsInLevel.Get(i);
			if (val != null)
			{
				val.SetActorHiddenInGame(!state);
			}
		}
	}

	public void HideAnimation()
	{
		ClearTimer();
		RemoveMat();
		if (SkeletalMeshInternal != null)
		{
			((USceneComponent)SkeletalMeshInternal).SetHiddenInGame(true, false);
			SkeletalMeshInternal.Stop();
		}
		SetInteractionActorActive(state: true);
	}

	private void LoadDefaultModel()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		SModelConfig modelConfig = ModelUtil.GetModelConfig(AdviceConfig.Instance.GetAdviceDefaultModelConfig());
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			return;
		}
		FSoftObjectPath 场景交互物 = modelConfig.场景交互物;
		if ((UnrealScriptStructProxy)(object)场景交互物 == (UnrealScriptStructProxy)null)
		{
			return;
		}
		Vector val = Vector.Create();
		Rotator val2 = Rotator.Create();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter?.CharacterActorComponent != null)
		{
			val.DeepCopy(baseCharacter.CharacterActorComponent.ActorLocationProxy);
			double z = val.Z;
			UCapsuleComponent capsuleComponent = ((ACharacter)baseCharacter.CharacterActorComponent.Actor).CapsuleComponent;
			val.Z = z - (double)((capsuleComponent != null) ? capsuleComponent.GetScaledCapsuleHalfHeight() : 0f);
			val2.DeepCopy(baseCharacter.CharacterActorComponent.ActorRotationProxy);
			AActor currentCameraActor = CameraModel.Instance.MainModel.CurrentCameraActor;
			if (currentCameraActor != null)
			{
				FTransformDouble val3 = currentCameraActor.D_GetTransform();
				val2.Yaw = val3.Rotator().Yaw + 90f;
			}
			SceneInteractionLevelHandleId = SceneInteractionManager.Get().CreateSceneInteractionLevel(((object)场景交互物.AssetPathName/*cast due to constrained. prefix*/).ToString(), (EKuroSceneInteractionState)0, val.ToUeVector(false), val2.ToUeRotator(), null);
		}
	}

	private void InitInternalActor()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (ActorInternal == null)
		{
			ActorInternal = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
			AActor? actorInternal = ActorInternal;
			UActorComponent obj = ((actorInternal != null) ? actorInternal.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) : null);
			SkeletalMeshInternal = (USkeletalMeshComponent?)(object)((obj is USkeletalMeshComponent) ? obj : null);
			AActor? actorInternal2 = ActorInternal;
			CharRenderingComponent = ((actorInternal2 != null) ? actorInternal2.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(global::CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) : null) as CharRenderingComponent;
			if (SkeletalMeshInternal != null)
			{
				((UPrimitiveComponent)SkeletalMeshInternal).SetEnableGravity(false);
				((UPrimitiveComponent)SkeletalMeshInternal).SetCollisionEnabled((ECollisionEnabled)0);
				((UPrimitiveComponent)SkeletalMeshInternal).SetSimulatePhysics(false);
			}
			if (CharRenderingComponent != null)
			{
				CharRenderingComponent.Init(ECharacterRenderingType.LocalPlayer);
			}
		}
		if (SkeletalMeshInternal != null)
		{
			((USceneComponent)SkeletalMeshInternal).SetHiddenInGame(true, false);
			SkeletalMeshInternal.Stop();
		}
		RefreshPosition();
		if (ActorInternal != null)
		{
			ActorInternal.OnDestroyed.Add((Action<AActor>)OnActorDestroy);
		}
	}

	public void RefreshPosition()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		Rotator val2 = Rotator.Create();
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter?.CharacterActorComponent != null)
		{
			val.DeepCopy(baseCharacter.CharacterActorComponent.ActorLocationProxy);
			double z = val.Z;
			UCapsuleComponent capsuleComponent = ((ACharacter)baseCharacter.CharacterActorComponent.Actor).CapsuleComponent;
			val.Z = z - (double)((capsuleComponent != null) ? capsuleComponent.GetScaledCapsuleHalfHeight() : 0f);
			val2.DeepCopy(baseCharacter.CharacterActorComponent.ActorRotationProxy);
			AActor currentCameraActor = CameraModel.Instance.MainModel.CurrentCameraActor;
			if (currentCameraActor != null)
			{
				FTransformDouble val3 = currentCameraActor.D_GetTransform();
				val2.Yaw = val3.Rotator().Yaw + 90f;
			}
			FHitResult val4 = new FHitResult();
			AActor? actorInternal = ActorInternal;
			if (actorInternal != null)
			{
				actorInternal.D_K2_SetActorLocation(val.ToUeVector(false), false, ref val4, true);
			}
			AActor? actorInternal2 = ActorInternal;
			if (actorInternal2 != null)
			{
				actorInternal2.K2_SetActorRotation(val2.ToUeRotator(), false);
			}
		}
	}

	private void Play(int motionId)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected Obj, but got Unknown
		PlayState = true;
		ClearTimer();
		RemoveMat();
		USkeletalMeshComponent meshComponent = SkeletalMeshInternal;
		if (SkeletalMeshInternal != null)
		{
			((USceneComponent)SkeletalMeshInternal).SetHiddenInGame(true, false);
			SkeletalMeshInternal.Stop();
		}
		int? motionRoleId = MotionConfig.Instance.GetMotionRoleId(motionId);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(motionRoleId.GetValueOrDefault());
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleInfo value = roleConfig.Value;
		SModelConfig modelConfig = ModelUtil.GetModelConfig(value.MeshId);
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			return;
		}
		AnimateAssetState = false;
		MeshLoadState = false;
		MatLoadState = false;
		CurrentAnimateAsset = null;
		string memoryTag = UiConfig.Instance.GetMemoryTag(EUiViewName.AdviceCreateView);
		ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? result, string path) =>
		{
			if (meshComponent != null && result != null)
			{
				((USkinnedMeshComponent)meshComponent).SetSkeletalMesh(result, true);
			}
			MeshLoadState = true;
			CheckLoadStateAndShowActor();
		}), 100, memoryTag);
		string motionAnimation = MotionConfig.Instance.GetMotionAnimation(motionId);
		if (motionAnimation != null)
		{
			ResourceSystem.Instance.LoadAsync<UAnimationAsset>(motionAnimation, (Action<UAnimationAsset, string>)((UAnimationAsset? result, string path) =>
			{
				AnimateAssetState = true;
				CurrentAnimateAsset = result;
				CheckLoadStateAndShowActor();
			}), 100, memoryTag);
		}
		if (meshComponent != null)
		{
			meshComponent.SetPlayRate(1f);
			meshComponent.SetPosition(1f, true);
		}
		if (CharRenderingComponent != null && SkeletalMeshInternal != null)
		{
			CharRenderingComponent.AddComponentByCase(ECharacterControllerCaseType.BodyCase0, (UMeshComponent?)(object)SkeletalMeshInternal);
			string adviceModelMat = AdviceConfig.Instance.GetAdviceModelMat();
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(adviceModelMat, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? result, string path) =>
			{
				MatLoadState = true;
				if (PlayState && CharRenderingComponent != null && result != null)
				{
					MaterialEffectHandle = CharRenderingComponent.AddMaterialControllerData((UObject?)(object)result);
				}
				CheckLoadStateAndShowActor();
			}), 100, memoryTag);
		}
		RevertTimer = TimerSystem.Instance.Delay((TTimerAction)RevertToNormalModel, 3000f, (Stat)null, (string)null, true, 1f);
	}

	private void CheckLoadStateAndShowActor()
	{
		if (MatLoadState && MeshLoadState && AnimateAssetState && PlayState && SkeletalMeshInternal != null)
		{
			((USceneComponent)SkeletalMeshInternal).SetHiddenInGame(false, false);
			SkeletalMeshInternal.Play(true);
			if (CurrentAnimateAsset != null)
			{
				USkeletalMeshComponent? skeletalMeshInternal = SkeletalMeshInternal;
				object? currentAnimateAsset = CurrentAnimateAsset;
				skeletalMeshInternal.PlayAnimation((UAnimationAsset)((currentAnimateAsset is UAnimationAsset) ? currentAnimateAsset : null), false);
			}
		}
	}

	private void RevertToNormalModel(float deltaTime)
	{
		RemoveMat();
		if (SkeletalMeshInternal != null)
		{
			((USceneComponent)SkeletalMeshInternal).SetHiddenInGame(true, false);
			SkeletalMeshInternal.Stop();
		}
		ClearTimer();
		SetInteractionActorActive(state: true);
	}

	private void RemoveMat()
	{
		if (CharRenderingComponent != null && MaterialEffectHandle > 0)
		{
			CharRenderingComponent.RemoveMaterialControllerDataWithEnding(MaterialEffectHandle);
			MaterialEffectHandle = 0;
		}
	}

	public void Destroy()
	{
		ClearTimer();
		SceneInteractionManager.Get().DestroySceneInteraction(SceneInteractionLevelHandleId);
		if (ActorInternal != null)
		{
			ActorSystem.Instance.Put("AdviceCreateActor.Destroy", ActorInternal, (TClearFunction)null);
			ActorInternal = null;
		}
		AdviceModel.Instance.OnAdviceCreateActorDestroy();
	}

	private void ClearTimer()
	{
		if (RevertTimer != null)
		{
			TimerSystem.Instance.Remove(RevertTimer);
			RevertTimer = null;
		}
	}

	private void OnActorDestroy(AActor? actor)
	{
		ClearTimer();
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			ActorSystem.Instance.Put("AdviceCreateActor.OnActorDestroy", ActorInternal, (TClearFunction)null);
			ActorInternal = null;
		}
		AdviceModel.Instance.OnAdviceCreateActorDestroy();
	}
}
