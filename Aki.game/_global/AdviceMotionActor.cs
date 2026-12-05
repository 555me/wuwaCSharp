using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdviceMotionActor
{
	private TimerHandle? RevertTimer;

	protected AActor? ActorInternal;

	protected USkeletalMeshComponent? SkeletalMeshInternal;

	private CharRenderingComponent? CharRenderingComponent;

	private int MaterialEffectHandle;

	private int CurrentEntity;

	private bool PlayState;

	private const int REVERTIME = 3000;

	public void PlayMotion(int entityId)
	{
		CurrentEntity = entityId;
		InitInternalActor(entityId, () =>
		{
			PlayInteractAnimation(entityId);
		});
	}

	private void InitInternalActor(int entityId, Action loadMeshCompleteCall)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return;
		}
		SceneItemActorComponent component = val.GetComponent<SceneItemActorComponent>();
		CreatureDataComponent component2 = val.GetComponent<CreatureDataComponent>();
		if (component == null || component2?.GetAdviceInfo()?.GetAdviceData() == null)
		{
			return;
		}
		long adviceMotionId = component2.GetAdviceInfo().GetAdviceData().GetAdviceMotionId();
		if (adviceMotionId == 0L)
		{
			return;
		}
		if (ActorInternal == null)
		{
			ActorInternal = ActorSystem.Instance.Get(AActor.StaticClass(), component.ActorTransform, (AActor)null, true);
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
		FHitResult val2 = new FHitResult();
		AActor? actorInternal3 = ActorInternal;
		if (actorInternal3 != null)
		{
			actorInternal3.D_K2_SetActorRelativeLocation(component.ActorLocationProxy.ToUeVector(false), false, ref val2, true);
		}
		AActor? actorInternal4 = ActorInternal;
		if (actorInternal4 != null)
		{
			actorInternal4.K2_SetActorRotation(component.ActorRotationProxy.ToUeRotator(), false);
		}
		int? motionRoleId = MotionConfig.Instance.GetMotionRoleId((int)adviceMotionId);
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
		string memoryTag = UiConfig.Instance.GetMemoryTag(EUiViewName.AdviceInfoView);
		ResourceSystem.Instance.LoadAsync<USkeletalMesh>(((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName(), (Action<USkeletalMesh, string>)((USkeletalMesh? result, string path) =>
		{
			if (SkeletalMeshInternal != null && result != null)
			{
				((USkinnedMeshComponent)SkeletalMeshInternal).SetSkeletalMesh(result, true);
				((USceneComponent)SkeletalMeshInternal).SetHiddenInGame(true, false);
			}
			loadMeshCompleteCall();
		}), 100, memoryTag);
		if (ActorInternal != null)
		{
			ActorInternal.OnDestroyed.Add((Action<AActor>)OnActorDestroy);
		}
	}

	private void PlayInteractAnimation(int entityId)
	{
		ClearTimer();
		PlayState = true;
		RemoveMat();
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return;
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		if (component?.GetAdviceInfo()?.GetAdviceData() == null)
		{
			return;
		}
		long adviceMotionId = component.GetAdviceInfo().GetAdviceData().GetAdviceMotionId();
		if (adviceMotionId == 0L)
		{
			return;
		}
		RemoveMat();
		USkeletalMeshComponent meshComponent = SkeletalMeshInternal;
		string motionAnimation = MotionConfig.Instance.GetMotionAnimation((int)adviceMotionId);
		string memoryTag = UiConfig.Instance.GetMemoryTag(EUiViewName.AdviceInfoView);
		if (motionAnimation != null)
		{
			ResourceSystem.Instance.LoadAsync<UAnimationAsset>(motionAnimation, (Action<UAnimationAsset, string>)((UAnimationAsset? result, string path) =>
			{
				if (PlayState && meshComponent != null && result != null)
				{
					meshComponent.PlayAnimation(result, false);
				}
				OnLoadCompleteCheckForShow();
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
		}
		if (CharRenderingComponent != null)
		{
			string adviceModelMat = AdviceConfig.Instance.GetAdviceModelMat();
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(adviceModelMat, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? result, string path) =>
			{
				if (PlayState && CharRenderingComponent != null && result != null)
				{
					MaterialEffectHandle = CharRenderingComponent.AddMaterialControllerData((UObject?)(object)result);
				}
				OnLoadCompleteCheckForShow();
			}), 100, memoryTag);
		}
		AdviceModel.Instance.AddPlayingMotionEntity(CurrentEntity, this);
	}

	private void OnLoadCompleteCheckForShow()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		USkeletalMeshComponent meshComponent = SkeletalMeshInternal;
		if (meshComponent == null || !PlayState || MaterialEffectHandle <= 0)
		{
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected Obj, but got Unknown
			if (meshComponent != null && PlayState && MaterialEffectHandle > 0)
			{
				((USceneComponent)meshComponent).SetHiddenInGame(false, false);
				RevertTimer = TimerSystem.Instance.Delay((TTimerAction)RevertToNormalModel, 3000f, (Stat)null, (string)null, true, 1f);
			}
		}), 20f, (Stat)null, (string)null, true, 1f);
	}

	private void RevertToNormalModel(float deltaTime)
	{
		RemoveMat();
		USkeletalMeshComponent skeletalMeshInternal = SkeletalMeshInternal;
		if (skeletalMeshInternal != null)
		{
			((USceneComponent)skeletalMeshInternal).SetHiddenInGame(true, false);
		}
		RevertTimer = null;
		AdviceModel.Instance.RecycleMotionActor(this);
		AdviceModel.Instance.RemovePlayingMotionEntity(CurrentEntity);
	}

	private void ClearTimer()
	{
		PlayState = false;
		if (RevertTimer != null)
		{
			TimerSystem.Instance.Remove(RevertTimer);
			RevertTimer = null;
		}
	}

	private void RemoveMat()
	{
		if (CharRenderingComponent != null && MaterialEffectHandle > 0)
		{
			CharRenderingComponent.RemoveMaterialControllerDataWithEnding(MaterialEffectHandle);
			MaterialEffectHandle = 0;
		}
	}

	public void OnActorDestroy(AActor? actor)
	{
		ClearTimer();
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			ActorSystem.Instance.Put("AdviceMotionActor.OnActorDestroy", ActorInternal, (TClearFunction)null);
			ActorInternal = null;
		}
		AdviceModel.Instance.RemovePlayingMotionEntity(CurrentEntity);
		AdviceModel.Instance.RemoveMotionActor(this);
	}
}
