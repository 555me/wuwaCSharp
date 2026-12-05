using System;
using AkiClient.Game.Aki.GamePlay.PathDrivenActor;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class ExplosiveBarrelPathDrivenBehavior : IPathDrivenActorTickBehavior, IPathDrivenActorBehavior
{
	private const float MIN_BARREL_RADIUS = 0.01f;

	private static readonly int EXPLOSIVE_BARREL_HIT_EVENT_TAG_ID = GameplayTagDefine.EGameplayTagId["关卡.事件.无限爆炸桶.爆炸桶命中"];

	private float BarrelRadius;

	private string ExplodeEffectPath = "";

	private string AudioEvent = "";

	private int AudioHandle;

	private UStaticMeshComponent? StaticMeshComponent;

	private float LastSplineDistance;

	private IPathDrivenActorRuntimeData? RuntimeData;

	private readonly int? OwnerPbDataId;

	public ExplosiveBarrelPathDrivenBehavior(int? ownerPbDataId)
	{
		OwnerPbDataId = ownerPbDataId;
	}

	public bool Initialize(IPathDrivenActorRuntimeData runtimeData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		AActor actor = runtimeData.Actor;
		object obj;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			obj = null;
		}
		else
		{
			UObject defaultObject = UKuroStaticLibrary.GetDefaultObject(((UnrealUObject)actor).GetClass());
			obj = ((defaultObject is AActor) ? defaultObject : null);
		}
		AActor val = (AActor)obj;
		UClassStackOnlyPtr val2;
		if (actor == null || !((UnrealObject)actor).IsValid() || val == null || !val.ActorHasTag(FNameUtil.GetDynamicFName("PathDrivenBehavior.ExplosiveBarrel").Value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", OwnerPbDataId);
			ref(string, object) reference = ref buffer[1];
			object item;
			if (actor == null)
			{
				item = null;
			}
			else
			{
				val2 = ((UnrealUObject)actor).GetClass();
				item = val2.GetName();
			}
			reference = ("ActorClass", item);
			instance.Warn((ELogModule)342, (ELogAuthor)101, "[ExplosiveBarrelPathDrivenBehavior] Actor未配置爆炸桶行为Tag", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		RuntimeData = runtimeData;
		BP_ExplosiveBarrel_C bP_ExplosiveBarrel_C = actor as BP_ExplosiveBarrel_C;
		UStaticMeshComponent staticMesh = bP_ExplosiveBarrel_C.StaticMesh;
		float barrelRadius = bP_ExplosiveBarrel_C.BarrelRadius;
		if (staticMesh == null || !((UnrealObject)staticMesh).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", OwnerPbDataId);
			ref(string, object) reference2 = ref buffer2[1];
			val2 = ((UnrealUObject)actor).GetClass();
			reference2 = ("ActorClass", val2.GetName());
			instance2.Warn((ELogModule)342, (ELogAuthor)101, "[ExplosiveBarrelPathDrivenBehavior] 爆炸桶缺少ExplosiveBarrel组件", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (!(barrelRadius > 0.01f))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("PbDataId", OwnerPbDataId);
			ref(string, object) reference3 = ref buffer3[1];
			val2 = ((UnrealUObject)actor).GetClass();
			reference3 = ("ActorClass", val2.GetName());
			buffer3[2] = ("BarrelRadius", barrelRadius);
			instance3.Warn((ELogModule)342, (ELogAuthor)101, "[ExplosiveBarrelPathDrivenBehavior] 爆炸桶BarrelRadius非法", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		BarrelRadius = barrelRadius;
		TSoftObjectPtr<UEffectModelBase> explodeEffectAsset = bP_ExplosiveBarrel_C.ExplodeEffectAsset;
		string text = ((explodeEffectAsset != null) ? ((FSoftObjectPtr)explodeEffectAsset).ToAssetPathName() : null);
		ExplodeEffectPath = ((!string.IsNullOrEmpty(text) && text != "None") ? text : "");
		AudioEvent = bP_ExplosiveBarrel_C.AudioEvent ?? "";
		StaticMeshComponent = staticMesh;
		LastSplineDistance = runtimeData.MoveComponent.GetDistanceAlongSpline();
		actor.OnActorBeginOverlap.Add((Action<AActor, AActor>)HandleActorBeginOverlap);
		StartRollingAudio(actor);
		return true;
	}

	public void PrepareCollisionBeforeSpawn(IPathDrivenActorRuntimeData runtimeData)
	{
		UStaticMeshComponent? staticMeshComponent = StaticMeshComponent;
		if (staticMeshComponent != null)
		{
			((UPrimitiveComponent)staticMeshComponent).SetGenerateOverlapEvents(false);
		}
		UStaticMeshComponent? staticMeshComponent2 = StaticMeshComponent;
		if (staticMeshComponent2 != null)
		{
			((UPrimitiveComponent)staticMeshComponent2).SetCollisionEnabled((ECollisionEnabled)0);
		}
	}

	public void RestoreCollisionAfterSpawn(IPathDrivenActorRuntimeData runtimeData)
	{
		UStaticMeshComponent staticMeshComponent = StaticMeshComponent;
		if (staticMeshComponent != null && ((UnrealObject)staticMeshComponent).IsValid())
		{
			((UPrimitiveComponent)staticMeshComponent).SetCollisionEnabled((ECollisionEnabled)1);
			((UPrimitiveComponent)staticMeshComponent).SetGenerateOverlapEvents(true);
		}
	}

	public void ClearCollisionBeforeRecycle(IPathDrivenActorRuntimeData runtimeData)
	{
		UStaticMeshComponent? staticMeshComponent = StaticMeshComponent;
		if (staticMeshComponent != null)
		{
			((UPrimitiveComponent)staticMeshComponent).SetGenerateOverlapEvents(false);
		}
		UStaticMeshComponent? staticMeshComponent2 = StaticMeshComponent;
		if (staticMeshComponent2 != null)
		{
			((UPrimitiveComponent)staticMeshComponent2).SetCollisionEnabled((ECollisionEnabled)0);
		}
	}

	public void OnStagnationChanged(IPathDrivenActorRuntimeData runtimeData, bool isStagnated)
	{
	}

	public void OnSpawnerStagnationChanged(IPathDrivenActorRuntimeData runtimeData, bool isStagnated)
	{
	}

	public UniTask<bool> OnTrackSwitched(IPathDrivenActorRuntimeData runtimeData, FTransformDouble fromTransform, FTransformDouble toTransform)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActorExtensions.D_K2_SetActorTransform(runtimeData.Actor, ref toTransform, false, (FHitResult)null, true);
		return UniTask.FromResult<bool>(true);
	}

	public void Tick(IPathDrivenActorRuntimeData runtimeData, float deltaSeconds)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (runtimeData.Finished)
		{
			return;
		}
		UKuroSceneItemMoveComponent moveComponent = runtimeData.MoveComponent;
		if (moveComponent == null || !((UnrealObject)moveComponent).IsValid())
		{
			return;
		}
		UStaticMeshComponent staticMeshComponent = StaticMeshComponent;
		if (staticMeshComponent != null && ((UnrealObject)staticMeshComponent).IsValid())
		{
			float distanceAlongSpline = runtimeData.MoveComponent.GetDistanceAlongSpline();
			float num = distanceAlongSpline - LastSplineDistance;
			LastSplineDistance = distanceAlongSpline;
			if (num != 0f)
			{
				double num2 = (double)num / (Math.PI * 2.0 * (double)BarrelRadius) * 360.0;
				FHitResult val = null;
				((USceneComponent)staticMeshComponent).K2_AddLocalRotation(new FRotator(0f, (float)num2, 0f), false, ref val, false);
			}
		}
	}

	public void OnFinishing(IPathDrivenActorRuntimeData runtimeData, EPathDrivenActorFinishReason reason)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		StopRollingAudio();
		AActor actor = runtimeData.Actor;
		Nullable actorTransform = ((actor != null && ((UnrealObject)actor).IsValid()) ? new Nullable(actor.D_GetTransform()) : ((Nullable)null));
		TryPlayExplodeEffect(runtimeData, actorTransform);
		if (reason == EPathDrivenActorFinishReason.Overlap)
		{
			TryEmitOverlapHitEvent();
		}
	}

	public void Cleanup(IPathDrivenActorRuntimeData runtimeData)
	{
		StopRollingAudio();
		AActor actor = runtimeData.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			runtimeData.Actor.OnActorBeginOverlap.Remove((Action<AActor, AActor>)HandleActorBeginOverlap);
		}
		ExplodeEffectPath = "";
		AudioEvent = "";
		StaticMeshComponent = null;
		LastSplineDistance = 0f;
		RuntimeData = null;
	}

	private void StartRollingAudio(AActor actor)
	{
		if (!string.IsNullOrEmpty(AudioEvent) && AudioHandle == 0 && actor != null && ((UnrealObject)actor).IsValid())
		{
			AudioHandle = AudioSystem.Instance.PostEvent(AudioEvent, actor, (Nullable)null);
		}
	}

	private void StopRollingAudio()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 700
			});
			AudioHandle = 0;
		}
	}

	private void TryPlayExplodeEffect(IPathDrivenActorRuntimeData runtimeData, Nullable actorTransform)
	{
		if (actorTransform.HasValue && !string.IsNullOrEmpty(ExplodeEffectPath) && GlobalData.World != null)
		{
			int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, in actorTransform, ExplodeEffectPath, "[ExplosiveBarrelPathDrivenBehavior] PlayExplodeEffect");
			if (!EffectSystem.Instance.IsValid(id))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", OwnerPbDataId);
				buffer[1] = ("EffectPath", ExplodeEffectPath);
				instance.Warn((ELogModule)342, (ELogAuthor)101, "[ExplosiveBarrelPathDrivenBehavior] 爆炸桶爆炸效果播放失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void TryEmitOverlapHitEvent()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(EXPLOSIVE_BARREL_HIT_EVENT_TAG_ID);
		if (!gameplayTagById.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", OwnerPbDataId);
			buffer[1] = ("TagId", EXPLOSIVE_BARREL_HIT_EVENT_TAG_ID);
			instance.Warn((ELogModule)342, (ELogAuthor)101, "[ExplosiveBarrelPathDrivenBehavior] 爆炸桶命中事件Tag无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			EventSystem.Instance.Emit<FGameplayTag>(EEventName.CheckClientEvent, gameplayTagById.Value);
		}
	}

	private void HandleActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		AActor val = Global.BaseCharacter?.CharacterActorComponent?.Owner;
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				if (entity == null)
				{
					obj = null;
				}
				else
				{
					RoleDriveVehicleComponent component = entity.GetComponent<RoleDriveVehicleComponent>();
					if (component == null)
					{
						obj = null;
					}
					else
					{
						Entity? vehicleEntity = component.VehicleEntity;
						obj = ((vehicleEntity == null) ? null : vehicleEntity.GetComponent<VehicleActorComponent>()?.Actor);
					}
				}
			}
		}
		TsBaseVehicle tsBaseVehicle = (TsBaseVehicle)obj;
		if (overlappedActor != null && ((UnrealObject)overlappedActor).IsValid() && otherActor != null && ((UnrealObject)otherActor).IsValid() && otherActor != overlappedActor && (otherActor == val || (object)otherActor == tsBaseVehicle))
		{
			RuntimeData?.RequestFinish(EPathDrivenActorFinishReason.Overlap);
		}
	}
}
