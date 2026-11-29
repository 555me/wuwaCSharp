using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.GamePlay.PathDrivenActor;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Render;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class WaterBoxTransportBehavior : IPathDrivenActorBehavior, IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public bool listenerRegistered;

		public CharacterActorComponent actorComp;

		public Action<bool> onTeleportStart;

		public bool boxMoved;

		public IPathDrivenActorRuntimeData runtimeData;

		public FTransformDouble toTransform;

		internal void _003COnTrackSwitched_003Eb__1(bool _)
		{
			if ((TeleportModel.Instance?.TeleportContext?.ClientReason != "WaterBoxTransportBehavior.TrackSwitchCarry") | boxMoved)
			{
				return;
			}
			RemoveTeleportStartListener();
			if (!runtimeData.Finished)
			{
				AActor actor = runtimeData.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid())
				{
					ActorExtensions.D_K2_SetActorTransform(runtimeData.Actor, ref toTransform, false, (FHitResult)null, true);
					boxMoved = true;
				}
			}
			void RemoveTeleportStartListener()
			{
				if (listenerRegistered)
				{
					EventSystem.Instance.RemoveWithTarget(((EntityComponent)actorComp).Entity, EEventName.TeleportStartEntity, onTeleportStart);
					listenerRegistered = false;
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnTrackSwitched_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IPathDrivenActorRuntimeData runtimeData;

		public FTransformDouble toTransform;

		public WaterBoxTransportBehavior _003C_003E4__this;

		public FTransformDouble fromTransform;

		private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WaterBoxTransportBehavior waterBoxTransportBehavior = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_026b;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass28_0();
				_003C_003E8__1.runtimeData = runtimeData;
				_003C_003E8__1.toTransform = toTransform;
				TsBaseCharacter baseCharacter = Global.BaseCharacter;
				FVectorDouble val2 = default;
				FRotator val4 = default;
				if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
				{
					ActorExtensions.D_K2_SetActorTransform(_003C_003E8__1.runtimeData.Actor, ref _003C_003E8__1.toTransform, false, (FHitResult)null, true);
					result = true;
				}
				else
				{
					FBasedMovementInfo basedMovement = ((ACharacter)baseCharacter).BasedMovement;
					UPrimitiveComponent val = ((basedMovement != null) ? basedMovement.MovementBase : null);
					if (val == null || !((UnrealObject)val).IsValid())
					{
						ActorExtensions.D_K2_SetActorTransform(_003C_003E8__1.runtimeData.Actor, ref _003C_003E8__1.toTransform, false, (FHitResult)null, true);
						result = true;
					}
					else if (((UActorComponent)val).GetOwner() != _003C_003E8__1.runtimeData.Actor)
					{
						ActorExtensions.D_K2_SetActorTransform(_003C_003E8__1.runtimeData.Actor, ref _003C_003E8__1.toTransform, false, (FHitResult)null, true);
						result = true;
					}
					else
					{
						TeleportModel instance = TeleportModel.Instance;
						if (instance != null && instance.IsTeleport)
						{
							Log.Instance.Error((ELogModule)345, (ELogAuthor)101, "[WaterBoxTransportBehavior] 切轨时已有传送进行中", new ReadOnlySpan<(string, object)>(("PbDataId", (object)waterBoxTransportBehavior.OwnerPbDataId)));
							result = false;
						}
						else
						{
							_003C_003E8__1.actorComp = baseCharacter.CharacterActorComponent;
							if (_003C_003E8__1.actorComp != null)
							{
								_003C_003E8__1.actorComp.ResetLocationCachedTime();
								val2 = UKismetMathLibrary.D_InverseTransformLocation(ref fromTransform, _003C_003E8__1.actorComp.ActorLocationProxy.ToUeVector(false));
								FRotator val3 = UKismetMathLibrary.D_InverseTransformRotation(ref fromTransform, _003C_003E8__1.actorComp.ActorRotationProxy.ToUeRotator());
								val4 = UKismetMathLibrary.D_TransformRotation(ref _003C_003E8__1.toTransform, val3);
								_003C_003E8__1.boxMoved = false;
								_003C_003E8__1.listenerRegistered = false;
								_003C_003E8__1.onTeleportStart = null;
								_003C_003E8__1.onTeleportStart = (bool _) =>
								{
									if (!((TeleportModel.Instance?.TeleportContext?.ClientReason != "WaterBoxTransportBehavior.TrackSwitchCarry") | _003C_003E8__1.boxMoved))
									{
										RemoveTeleportStartListener();
										if (!_003C_003E8__1.runtimeData.Finished)
										{
											AActor actor = _003C_003E8__1.runtimeData.Actor;
											if (actor != null && ((UnrealObject)actor).IsValid())
											{
												ActorExtensions.D_K2_SetActorTransform(_003C_003E8__1.runtimeData.Actor, ref _003C_003E8__1.toTransform, false, (FHitResult)null, true);
												_003C_003E8__1.boxMoved = true;
											}
										}
									}
								};
								_003C_003E8__1.listenerRegistered = EventSystem.Instance.AddWithTarget(((EntityComponent)_003C_003E8__1.actorComp).Entity, EEventName.TeleportStartEntity, _003C_003E8__1.onTeleportStart);
								goto IL_026b;
							}
							result = false;
						}
					}
				}
				goto end_IL_000e;
				IL_026b:
				try
				{
					Awaiter<bool> val5;
					if (num != 0)
					{
						val5 = TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
						{
							ClientReason = "WaterBoxTransportBehavior.TrackSwitchCarry",
							TargetPosition = UKismetMathLibrary.D_TransformLocation(ref _003C_003E8__1.toTransform, val2),
							TargetRotation = (IRotator?)(object)Rotator.Create(val4.Pitch, val4.Yaw, val4.Roll),
							TeleportMode = ETeleportMode.NoLoading,
							KeepCameraRelativeRotation = true,
							KeepSpeedRelativeRotation = true,
							NeedRequestToServer = false
						}).GetAwaiter();
						if (!val5.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val5;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnTrackSwitched_003Ed__28>(ref val5, ref this);
							return;
						}
					}
					else
					{
						val5 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val5.GetResult() & _003C_003E8__1.boxMoved;
				}
				finally
				{
					if (num < 0)
					{
						RemoveTeleportStartListener();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			void RemoveTeleportStartListener()
			{
				if (((_003C_003Ec__DisplayClass28_0)(object)this).listenerRegistered)
				{
					EventSystem.Instance.RemoveWithTarget(((EntityComponent)((_003C_003Ec__DisplayClass28_0)(object)this).actorComp).Entity, EEventName.TeleportStartEntity, ((_003C_003Ec__DisplayClass28_0)(object)this).onTeleportStart);
					((_003C_003Ec__DisplayClass28_0)(object)this).listenerRegistered = false;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string TRACK_SWITCH_TELEPORT_REASON = "WaterBoxTransportBehavior.TrackSwitchCarry";

	private static int StagnatedTrailCount;

	private static Dictionary<string, ItemMaterialControllerActorData>? _stagnationMaterialDataCache;

	private AActor? StagnationMaterialActor;

	private string StagnationMaterialDataPath = "";

	private int? StagnationMaterialHandle;

	private bool StagnationMaterialEnabled;

	private string TrailEffectPath = "";

	private int? TrailEffectHandle;

	private bool TrailStagnated;

	private UBoxComponent? CollisionTriggerComponent;

	private bool GenerateOverlapEventsBeforeSpawn;

	private readonly int? OwnerPbDataId;

	private static Dictionary<string, ItemMaterialControllerActorData> StagnationMaterialDataCache => _stagnationMaterialDataCache;

	static WaterBoxTransportBehavior()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_stagnationMaterialDataCache = new Dictionary<string, ItemMaterialControllerActorData>();
	}

	public static void ResetStaticDefaultValue()
	{
		StagnatedTrailCount = 0;
		_stagnationMaterialDataCache = null;
	}

	public WaterBoxTransportBehavior(int? ownerPbDataId)
	{
		OwnerPbDataId = ownerPbDataId;
	}

	public bool Initialize(IPathDrivenActorRuntimeData runtimeData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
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
		if (actor == null || !((UnrealObject)actor).IsValid() || val == null || !val.ActorHasTag(FNameUtil.GetDynamicFName("PathDrivenBehavior.WaterBoxTransport").Value))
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
				UClassStackOnlyPtr val2 = ((UnrealUObject)actor).GetClass();
				item = val2.GetName();
			}
			reference = ("ActorClass", item);
			instance.Warn((ELogModule)345, (ELogAuthor)101, "[WaterBoxTransportBehavior] Actor未配置水匣运输箱行为Tag", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		BP_WaterBox_PhantomBox_C bP_WaterBox_PhantomBox_C = actor as BP_WaterBox_PhantomBox_C;
		TSoftObjectPtr<ItemMaterialControllerActorData> stagnationMaterialDataAsset = bP_WaterBox_PhantomBox_C.StagnationMaterialDataAsset;
		string text = ((stagnationMaterialDataAsset != null) ? ((FSoftObjectPtr)stagnationMaterialDataAsset).ToAssetPathName() : null);
		StagnationMaterialDataPath = ((!string.IsNullOrEmpty(text) && text != "None") ? text : "");
		TSoftObjectPtr<UEffectModelGroup> trailEffectAsset = bP_WaterBox_PhantomBox_C.TrailEffectAsset;
		string text2 = ((trailEffectAsset != null) ? ((FSoftObjectPtr)trailEffectAsset).ToAssetPathName() : null);
		TrailEffectPath = ((!string.IsNullOrEmpty(text2) && text2 != "None") ? text2 : "");
		CollisionTriggerComponent = bP_WaterBox_PhantomBox_C.Trigger;
		UBoxComponent? collisionTriggerComponent = CollisionTriggerComponent;
		if (collisionTriggerComponent != null && ((UnrealObject)collisionTriggerComponent).IsValid())
		{
			GenerateOverlapEventsBeforeSpawn = ((UPrimitiveComponent)CollisionTriggerComponent).GetGenerateOverlapEvents();
		}
		StagnationMaterialActor = actor;
		AttachOwnerForHit(runtimeData);
		SpawnTrailEffect(runtimeData, bP_WaterBox_PhantomBox_C);
		return true;
	}

	public void PrepareCollisionBeforeSpawn(IPathDrivenActorRuntimeData runtimeData)
	{
		UBoxComponent? collisionTriggerComponent = CollisionTriggerComponent;
		if (collisionTriggerComponent != null)
		{
			((UPrimitiveComponent)collisionTriggerComponent).SetGenerateOverlapEvents(false);
		}
	}

	public void RestoreCollisionAfterSpawn(IPathDrivenActorRuntimeData runtimeData)
	{
		UBoxComponent collisionTriggerComponent = CollisionTriggerComponent;
		if (collisionTriggerComponent != null && ((UnrealObject)collisionTriggerComponent).IsValid())
		{
			((UPrimitiveComponent)collisionTriggerComponent).SetGenerateOverlapEvents(GenerateOverlapEventsBeforeSpawn);
		}
	}

	public void ClearCollisionBeforeRecycle(IPathDrivenActorRuntimeData runtimeData)
	{
		UBoxComponent? collisionTriggerComponent = CollisionTriggerComponent;
		if (collisionTriggerComponent != null)
		{
			((UPrimitiveComponent)collisionTriggerComponent).SetGenerateOverlapEvents(false);
		}
	}

	public void OnStagnationChanged(IPathDrivenActorRuntimeData runtimeData, bool isStagnated)
	{
		StagnationMaterialEnabled = isStagnated;
		if (isStagnated)
		{
			EnableStagnationMaterial();
		}
		else
		{
			DisableStagnationMaterial();
		}
	}

	private void EnableStagnationMaterial()
	{
		string dataPath = StagnationMaterialDataPath;
		if (string.IsNullOrEmpty(dataPath))
		{
			return;
		}
		if (StagnationMaterialDataCache.TryGetValue(dataPath, out ItemMaterialControllerActorData value) && value != null && ((UnrealObject)value).IsValid())
		{
			ApplyStagnationMaterial(value);
			return;
		}
		ResourceSystem.Instance.LoadAsync<ItemMaterialControllerActorData>(dataPath, (Action<ItemMaterialControllerActorData, string>)((ItemMaterialControllerActorData? asset, string _) =>
		{
			if (asset != null && ((UnrealObject)asset).IsValid())
			{
				StagnationMaterialDataCache[dataPath] = asset;
			}
			if (StagnationMaterialEnabled)
			{
				ApplyStagnationMaterial(asset);
			}
		}), 100, "js_undefined");
	}

	private void ApplyStagnationMaterial(ItemMaterialControllerActorData? asset)
	{
		if (!StagnationMaterialEnabled || StagnationMaterialHandle.HasValue)
		{
			return;
		}
		AActor? stagnationMaterialActor = StagnationMaterialActor;
		if (stagnationMaterialActor != null && ((UnrealObject)stagnationMaterialActor).IsValid() && asset != null && ((UnrealObject)asset).IsValid())
		{
			int num = ItemMaterialManager.Instance.AddMaterialData(StagnationMaterialActor, asset);
			if (num < 0)
			{
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)101, "[WaterBoxTransportBehavior] 凝滞材质控制器挂载失败", new ReadOnlySpan<(string, object)>(("PbDataId", (object)OwnerPbDataId)));
			}
			else
			{
				StagnationMaterialHandle = num;
			}
		}
	}

	private void DisableStagnationMaterial()
	{
		if (StagnationMaterialHandle.HasValue)
		{
			ItemMaterialManager.Instance.DisableActorData(StagnationMaterialHandle.Value);
			StagnationMaterialHandle = null;
		}
	}

	public void OnFinishing(IPathDrivenActorRuntimeData runtimeData, EPathDrivenActorFinishReason reason)
	{
	}

	[AsyncStateMachine(typeof(_003COnTrackSwitched_003Ed__28))]
	public UniTask<bool> OnTrackSwitched(IPathDrivenActorRuntimeData runtimeData, FTransformDouble fromTransform, FTransformDouble toTransform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnTrackSwitched_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.runtimeData = runtimeData;
		obj.fromTransform = fromTransform;
		obj.toTransform = toTransform;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnTrackSwitched_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Cleanup(IPathDrivenActorRuntimeData runtimeData)
	{
		StopTrailEffect();
		StagnationMaterialEnabled = false;
		DisableStagnationMaterial();
		AActor actor = runtimeData.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			runtimeData.Actor.SetOwner((AActor)null);
		}
		StagnationMaterialActor = null;
		StagnationMaterialDataPath = "";
		TrailEffectPath = "";
		CollisionTriggerComponent = null;
	}

	public void OnSpawnerStagnationChanged(IPathDrivenActorRuntimeData runtimeData, bool isStagnated)
	{
		SetTrailStagnated(isStagnated);
	}

	private void SpawnTrailEffect(IPathDrivenActorRuntimeData runtimeData, BP_WaterBox_PhantomBox_C waterBoxActor)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (TrailEffectHandle.HasValue || string.IsNullOrEmpty(TrailEffectPath))
		{
			return;
		}
		USceneComponent rootComponent = ((AActor)waterBoxActor).RootComponent;
		if (rootComponent != null && ((UnrealObject)rootComponent).IsValid())
		{
			EffectSystem instance = EffectSystem.Instance;
			UWorld? world = GlobalData.World;
			FVectorDouble val = rootComponent.D_K2_GetComponentLocation();
			int num = instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val)), TrailEffectPath, "[WaterBoxTransportBehavior] 拖尾特效", new EffectContext(((ObjectBase)runtimeData.OwnerEntity).Id, (UObject?)(object)waterBoxActor));
			if (!EffectSystem.Instance.IsValid(num))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", OwnerPbDataId);
				buffer[1] = ("Path", TrailEffectPath);
				instance2.Warn((ELogModule)345, (ELogAuthor)101, "[WaterBoxTransportBehavior] 拖尾特效生成失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(num);
				effectActor.K2_AttachToComponent(rootComponent, null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
				effectActor.D_K2_SetActorRelativeTransform(waterBoxActor.TrailEffectRelativeTransform, bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
				TrailEffectHandle = num;
			}
		}
	}

	private void SetTrailStagnated(bool isStagnated)
	{
		if (TrailStagnated != isStagnated)
		{
			TrailStagnated = isStagnated;
			StagnatedTrailCount += (isStagnated ? 1 : (-1));
			EffectSystem.Instance.SetAdditionTimeScaleEnable(ETimeScaleSourceType.ElementalField, StagnatedTrailCount > 0);
			if (TrailEffectHandle.HasValue && EffectSystem.Instance.IsValid(TrailEffectHandle.Value))
			{
				EffectSystem.Instance.SetAdditionTimeScale(ETimeScaleSourceType.ElementalField, TrailEffectHandle.Value, (!isStagnated) ? 1 : 0);
			}
		}
	}

	private void StopTrailEffect()
	{
		SetTrailStagnated(isStagnated: false);
		if (TrailEffectHandle.HasValue)
		{
			if (EffectSystem.Instance.IsValid(TrailEffectHandle.Value))
			{
				EffectSystem.Instance.StopEffectById(TrailEffectHandle.Value, "[WaterBoxTransportBehavior] Cleanup", immediately: true);
			}
			TrailEffectHandle = null;
		}
	}

	private void AttachOwnerForHit(IPathDrivenActorRuntimeData runtimeData)
	{
		AActor val = runtimeData.OwnerEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)101, "[WaterBoxTransportBehavior] 找不到spawner实体Actor，箱子受击无法归属", new ReadOnlySpan<(string, object)>(("PbDataId", (object)OwnerPbDataId)));
		}
		else
		{
			runtimeData.Actor.SetOwner(val);
		}
	}
}
