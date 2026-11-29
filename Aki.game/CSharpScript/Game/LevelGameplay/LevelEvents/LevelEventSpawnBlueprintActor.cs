using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSpawnBlueprintActor : LevelEventBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public EBpTypeName trackTargetWhileRotateBpType;

		public AActor trackTargetWhileRotateActor;

		public ISpawnDestructibleStoneTrackTargetWhileRotate inParams;

		public EBpTypeName destructibleActorBpType;

		public AKuroDestructibleActor destructibleActor;

		internal UniTask _003CSpawnDestructibleStoneTrackTargetWhileRotate_003Eb__1()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return LoadTypeAsync(trackTargetWhileRotateBpType);
		}

		internal UniTask _003CSpawnDestructibleStoneTrackTargetWhileRotate_003Eb__2()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			UObject loadedType = ResourceSystem.Instance.GetLoadedType(EBpTypeNameExtensions.ToEnumString(trackTargetWhileRotateBpType));
			if (loadedType is UClass)
			{
				trackTargetWhileRotateActor = ActorSystem.Instance.Spawn(((UnrealUObject)loadedType).GetClass(), inParams.StartTransform, (AActor)null);
			}
			return UniTask.CompletedTask;
		}

		internal UniTask _003CSpawnDestructibleStoneTrackTargetWhileRotate_003Eb__3()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return LoadTypeAsync(destructibleActorBpType);
		}

		internal UniTask _003CSpawnDestructibleStoneTrackTargetWhileRotate_003Eb__4()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			UObject loadedType = ResourceSystem.Instance.GetLoadedType(EBpTypeNameExtensions.ToEnumString(destructibleActorBpType));
			if (loadedType is UClass)
			{
				AActor val = ActorSystem.Instance.Spawn(((UnrealUObject)loadedType).GetClass(), inParams.StartTransform, (AActor)null);
				destructibleActor = (AKuroDestructibleActor)(object)((val is AKuroDestructibleActor) ? val : null);
			}
			return UniTask.CompletedTask;
		}

		internal void _003CSpawnDestructibleStoneTrackTargetWhileRotate_003Eb__0(FVector currentLinearVelocity)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			AKuroDestructibleActor val = destructibleActor;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				((AActor)destructibleActor).DetachRootComponentFromParent(true);
				AKuroDestructibleActor val2 = destructibleActor;
				float num = inParams.DamageAmount;
				FVector val3 = ((AActor)destructibleActor).K2_GetActorLocation();
				val2.ApplyDamage(num, ref val3, ref currentLinearVelocity, 100f);
				inParams.Callback?.Invoke();
			}
			AActor val4 = trackTargetWhileRotateActor;
			if (val4 != null && ((UnrealObject)val4).IsValid())
			{
				ActorSystem.Instance.Put("LevelEventSpawnBlueprintActor.SpawnDestructibleStoneTrackTargetWhileRotate", trackTargetWhileRotateActor, (TClearFunction)null);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTypeAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EBpTypeName name;

		private Awaiter<object?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<object> val;
				if (num != 0)
				{
					CustomPromise<object?> promise = new CustomPromise<object>();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString(name), (Action)(() =>
					{
						promise.SetResult((object)null);
					}), "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CLoadTypeAsync_003Ed__3>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSpawnDestructibleStoneTrackTargetWhileRotate_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISpawnDestructibleStoneTrackTargetWhileRotate inParams;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Expected Obj, but got Unknown
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_045f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
					_003C_003E8__1.inParams = inParams;
					_003C_003E8__1.trackTargetWhileRotateBpType = (EBpTypeName)(((Nullable)_003C_003E8__1.inParams.TrackTargetWhileRotateBlueprintType) ?? 10);
					_003C_003E8__1.destructibleActorBpType = (EBpTypeName)(((Nullable)_003C_003E8__1.inParams.DestructibleStoneBlueprintType) ?? 9);
					_003C_003E8__1.trackTargetWhileRotateActor = null;
					_003C_003E8__1.destructibleActor = null;
					Dictionary<string, IGraphNode> nodeMap = new Dictionary<string, IGraphNode>
					{
						["trackTargetWhileRotateBpType"] = new GraphNodeImpl
						{
							Run = () =>
							{
								//IL_0001: Unknown result type (might be due to invalid IL or missing references)
								//IL_0006: Unknown result type (might be due to invalid IL or missing references)
								return LoadTypeAsync(_003C_003E8__1.trackTargetWhileRotateBpType);
							}
						},
						["SpawntrackTargetWhileRotate"] = new GraphNodeImpl
						{
							Run = () =>
							{
								//IL_0006: Unknown result type (might be due to invalid IL or missing references)
								//IL_0040: Unknown result type (might be due to invalid IL or missing references)
								//IL_0025: Unknown result type (might be due to invalid IL or missing references)
								//IL_0030: Unknown result type (might be due to invalid IL or missing references)
								UObject loadedType = ResourceSystem.Instance.GetLoadedType(EBpTypeNameExtensions.ToEnumString(_003C_003E8__1.trackTargetWhileRotateBpType));
								if (loadedType is UClass)
								{
									_003C_003E8__1.trackTargetWhileRotateActor = ActorSystem.Instance.Spawn(((UnrealUObject)loadedType).GetClass(), _003C_003E8__1.inParams.StartTransform, (AActor)null);
								}
								return UniTask.CompletedTask;
							}
						},
						["destructibleActorBpType"] = new GraphNodeImpl
						{
							Run = () =>
							{
								//IL_0001: Unknown result type (might be due to invalid IL or missing references)
								//IL_0006: Unknown result type (might be due to invalid IL or missing references)
								return LoadTypeAsync(_003C_003E8__1.destructibleActorBpType);
							}
						},
						["SpawndestructibleActor"] = new GraphNodeImpl
						{
							Run = () =>
							{
								//IL_0006: Unknown result type (might be due to invalid IL or missing references)
								//IL_0045: Unknown result type (might be due to invalid IL or missing references)
								//IL_0025: Unknown result type (might be due to invalid IL or missing references)
								//IL_0030: Unknown result type (might be due to invalid IL or missing references)
								UObject loadedType = ResourceSystem.Instance.GetLoadedType(EBpTypeNameExtensions.ToEnumString(_003C_003E8__1.destructibleActorBpType));
								if (loadedType is UClass)
								{
									AActor val7 = ActorSystem.Instance.Spawn(((UnrealUObject)loadedType).GetClass(), _003C_003E8__1.inParams.StartTransform, (AActor)null);
									_003C_003E8__1.destructibleActor = (AKuroDestructibleActor)(object)((val7 is AKuroDestructibleActor) ? val7 : null);
								}
								return UniTask.CompletedTask;
							}
						}
					};
					List<(string, string)> dependencies = new List<(string, string)>
					{
						(EBpTypeNameExtensions.ToEnumString(_003C_003E8__1.trackTargetWhileRotateBpType), "SpawntrackTargetWhileRotate"),
						(EBpTypeNameExtensions.ToEnumString(_003C_003E8__1.destructibleActorBpType), "SpawndestructibleActor")
					};
					UniTask val = new TaskGraph(nodeMap, dependencies).Run();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnDestructibleStoneTrackTargetWhileRotate_003Ed__5>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				AActor val3 = _003C_003E8__1.trackTargetWhileRotateActor;
				if (val3 == null || !((UnrealObject)val3).IsValid())
				{
					goto IL_020f;
				}
				AKuroDestructibleActor val4 = _003C_003E8__1.destructibleActor;
				if (val4 == null || !((UnrealObject)val4).IsValid())
				{
					goto IL_020f;
				}
				UActorComponent componentByClass = _003C_003E8__1.trackTargetWhileRotateActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsTrackTargetComponent.StaticClass()));
				UKuroFauxPhysicsTrackTargetComponent val5 = (UKuroFauxPhysicsTrackTargetComponent)(object)((componentByClass is UKuroFauxPhysicsTrackTargetComponent) ? componentByClass : null);
				if (val5 != null && ((UnrealObject)val5).IsValid())
				{
					APawn targetToTrack = _003C_003E8__1.inParams.TargetToTrack;
					if (targetToTrack != null && ((UnrealObject)targetToTrack).IsValid())
					{
						((UKuroFauxPhysicsComponentBase)val5).ResetPhysics();
						val5.StartTrackTarget(_003C_003E8__1.inParams.TargetToTrack);
						val5.OnStopTrackTarget.Add((Action<FVector>)((FVector currentLinearVelocity) =>
						{
							//IL_0038: Unknown result type (might be due to invalid IL or missing references)
							//IL_003d: Unknown result type (might be due to invalid IL or missing references)
							AKuroDestructibleActor val7 = _003C_003E8__1.destructibleActor;
							if (val7 != null && ((UnrealObject)val7).IsValid())
							{
								((AActor)_003C_003E8__1.destructibleActor).DetachRootComponentFromParent(true);
								AKuroDestructibleActor val8 = _003C_003E8__1.destructibleActor;
								float num2 = _003C_003E8__1.inParams.DamageAmount;
								FVector val9 = ((AActor)_003C_003E8__1.destructibleActor).K2_GetActorLocation();
								val8.ApplyDamage(num2, ref val9, ref currentLinearVelocity, 100f);
								_003C_003E8__1.inParams.Callback?.Invoke();
							}
							AActor val10 = _003C_003E8__1.trackTargetWhileRotateActor;
							if (val10 != null && ((UnrealObject)val10).IsValid())
							{
								ActorSystem.Instance.Put("LevelEventSpawnBlueprintActor.SpawnDestructibleStoneTrackTargetWhileRotate", _003C_003E8__1.trackTargetWhileRotateActor, (TClearFunction)null);
							}
						}));
					}
				}
				UKuroFauxPhysicsRotateComponentBase val6 = null;
				IFauxPhysicsRotateParam rotateParam = _003C_003E8__1.inParams.RotateParam;
				if (!(rotateParam is IFauxPhysicsAxisRotateParam fauxPhysicsAxisRotateParam))
				{
					if (!(rotateParam is IFauxPhysicsFreeRotateParam))
					{
						if (rotateParam is IFauxPhysicsConeRotateParam)
						{
							UActorComponent componentByClass2 = _003C_003E8__1.trackTargetWhileRotateActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsConeRotateComponent.StaticClass()));
							val6 = (UKuroFauxPhysicsRotateComponentBase)(object)((componentByClass2 is UKuroFauxPhysicsConeRotateComponent) ? componentByClass2 : null);
						}
					}
					else
					{
						UActorComponent componentByClass3 = _003C_003E8__1.trackTargetWhileRotateActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsFreeRotateComponent.StaticClass()));
						val6 = (UKuroFauxPhysicsRotateComponentBase)(object)((componentByClass3 is UKuroFauxPhysicsFreeRotateComponent) ? componentByClass3 : null);
					}
				}
				else
				{
					val6 = (UKuroFauxPhysicsRotateComponentBase)(UKuroFauxPhysicsAxisRotateComponent)_003C_003E8__1.trackTargetWhileRotateActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsAxisRotateComponent.StaticClass()));
					if (fauxPhysicsAxisRotateParam.LocalRotationAxis.HasValue)
					{
						((UKuroFauxPhysicsAxisRotateComponent)val6).LocalRotationAxis = fauxPhysicsAxisRotateParam.LocalRotationAxis.Value;
					}
					if (fauxPhysicsAxisRotateParam.AngularForceRadians.HasValue)
					{
						((UKuroFauxPhysicsAxisRotateComponent)((val6 is UKuroFauxPhysicsAxisRotateComponent) ? val6 : null)).ApplyAngularForce(fauxPhysicsAxisRotateParam.AngularForceRadians.Value);
					}
					if (fauxPhysicsAxisRotateParam.AngularImpulseRadians.HasValue)
					{
						((UKuroFauxPhysicsAxisRotateComponent)((val6 is UKuroFauxPhysicsAxisRotateComponent) ? val6 : null)).ApplyAngularImpulse(fauxPhysicsAxisRotateParam.AngularImpulseRadians.Value);
					}
					if (fauxPhysicsAxisRotateParam.AngleMovementRadians.HasValue)
					{
						((UKuroFauxPhysicsAxisRotateComponent)((val6 is UKuroFauxPhysicsAxisRotateComponent) ? val6 : null)).ApplyAngularMovement(fauxPhysicsAxisRotateParam.AngleMovementRadians.Value);
					}
				}
				ApplyRotateParam(val6, _003C_003E8__1.inParams.RotateParam);
				if (val6 != null && ((UnrealObject)val6).IsValid())
				{
					((AActor)_003C_003E8__1.destructibleActor).K2_AttachToComponent((USceneComponent)(object)val6, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
				}
				goto end_IL_0007;
				IL_020f:
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("inParams", _003C_003E8__1.inParams);
				buffer[1] = ("trackTargetWhileRotateActor", _003C_003E8__1.trackTargetWhileRotateActor);
				buffer[2] = ("destructibleActor", _003C_003E8__1.destructibleActor);
				instance.Error((ELogModule)122, (ELogAuthor)73, "[LevelEventSpawnBlueprintActor] 没有生成正确的Actor", (ReadOnlySpan<(string, object)>)buffer);
				end_IL_0007:;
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
			_003C_003Et__builder.SetResult();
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

	public LevelEventSpawnBlueprintActor(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		ExecuteNewManually(inParams, context);
	}

	public static void ExecuteNewManually(ActionParams inParams, GeneralContext? context = null)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (inParams is ActionSpawnBlueprintActor actionSpawnBlueprintActor)
		{
			if (actionSpawnBlueprintActor.SpawnBlueprintParam == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("inParams", inParams);
				buffer[1] = ("context", context);
				instance.Error((ELogModule)122, (ELogAuthor)73, "[LevelEventSpawnBlueprintActor] 无效参数", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (actionSpawnBlueprintActor.SpawnBlueprintParam.Type == ELevelEventBlueprintToSpawnType.DestructibleStoneTrackTargetWhileRotate)
			{
				SpawnDestructibleStoneTrackTargetWhileRotate(actionSpawnBlueprintActor.SpawnBlueprintParam);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CLoadTypeAsync_003Ed__3))]
	private static UniTask LoadTypeAsync(EBpTypeName name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTypeAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTypeAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void ApplyRotateParam(UKuroFauxPhysicsRotateComponentBase? baseRotateComponent, IFauxPhysicsRotateParam rotateParam)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (baseRotateComponent == null || !((UnrealObject)baseRotateComponent).IsValid())
		{
			return;
		}
		((UKuroFauxPhysicsComponentBase)baseRotateComponent).ResetInternalState();
		Nullable val = null;
		if (rotateParam.RelativeOffset.HasValue)
		{
			FVector val2 = ((USceneComponent)baseRotateComponent).K2_GetComponentLocation();
			Nullable relativeOffset = rotateParam.RelativeOffset;
			Nullable val3;
			if (!relativeOffset.HasValue)
			{
				val3 = null;
			}
			else
			{
				FVector valueOrDefault = relativeOffset.GetValueOrDefault();
				val3 = (ref val2) + (ref valueOrDefault);
			}
			val = val3;
		}
		if (rotateParam.Origin.HasValue)
		{
			val = rotateParam.Origin;
		}
		if (val.HasValue)
		{
			if (rotateParam.Impulse.HasValue)
			{
				FVector valueOrDefault = val.Value;
				FVector val2 = rotateParam.Impulse.Value;
				((UKuroFauxPhysicsComponentBase)baseRotateComponent).ApplyImpulse(ref valueOrDefault, ref val2);
			}
			if (rotateParam.Force.HasValue)
			{
				FVector valueOrDefault = val.Value;
				FVector val2 = rotateParam.Force.Value;
				((UKuroFauxPhysicsComponentBase)baseRotateComponent).ApplyForce(ref valueOrDefault, ref val2);
			}
			if (rotateParam.Movement.HasValue)
			{
				FVector valueOrDefault = val.Value;
				FVector val2 = rotateParam.Movement.Value;
				((UKuroFauxPhysicsComponentBase)baseRotateComponent).ApplyMovement(ref valueOrDefault, ref val2);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSpawnDestructibleStoneTrackTargetWhileRotate_003Ed__5))]
	private static UniTask SpawnDestructibleStoneTrackTargetWhileRotate(ISpawnDestructibleStoneTrackTargetWhileRotate inParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnDestructibleStoneTrackTargetWhileRotate_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.inParams = inParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnDestructibleStoneTrackTargetWhileRotate_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
