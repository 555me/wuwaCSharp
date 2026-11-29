using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.GamePlay.Physics.FauxPhysics;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSpawnDestructibleActorWithTrackCapability : LevelEventBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public CustomPromise<object?> destructionPromise;

		public LevelEventSpawnDestructibleActorWithTrackCapability _003C_003E4__this;

		public bool hitPlayer;

		public SpawnDestructibleActorWithTrackCapability @params;

		internal void _003CExecuteNewManually_003Eb__0()
		{
			destructionPromise.SetResult((object)null);
		}

		internal void _003CExecuteNewManually_003Eb__1(FVector currentLinearVelocity)
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			AKuroDestructibleActor? kuroDestructibleActor = _003C_003E4__this.KuroDestructibleActor;
			if (kuroDestructibleActor != null && ((UnrealObject)kuroDestructibleActor).IsValid())
			{
				hitPlayer = true;
				AKuroDestructibleActor? kuroDestructibleActor2 = _003C_003E4__this.KuroDestructibleActor;
				float num = @params.DamageAmount;
				FVector val = ((AActor)_003C_003E4__this.KuroDestructibleActor).K2_GetActorLocation();
				kuroDestructibleActor2.ApplyDamage(num, ref val, ref currentLinearVelocity, 100f);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoadTypeAndResourceThenSpawnActor_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private void MoveNext()
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					obj._003C_003E4__this.TrackTargetWhileRotateActor = ActorSystem.Instance.Spawn(BP_KuroTrackTargetWhileRotate_C.StaticClass(), obj.@params.StartTransform, (AActor)null);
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

		public LevelEventSpawnDestructibleActorWithTrackCapability _003C_003E4__this;

		public SpawnDestructibleActorWithTrackCapability @params;

		[AsyncStateMachine(typeof(_003C_003CLoadTypeAndResourceThenSpawnActor_003Eb__0_003Ed))]
		internal UniTask _003CLoadTypeAndResourceThenSpawnActor_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoadTypeAndResourceThenSpawnActor_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoadTypeAndResourceThenSpawnActor_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal UniTask _003CLoadTypeAndResourceThenSpawnActor_003Eb__1()
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.LoadKuroDestructibleAsset(@params.KuroDestructibleAsset, typeof(UKuroDestructibleAsset));
		}

		internal UniTask _003CLoadTypeAndResourceThenSpawnActor_003Eb__2()
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.SpawnKuroDestructibleActor(@params.StartTransform);
		}

		internal UniTask _003CLoadTypeAndResourceThenSpawnActor_003Eb__3()
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			return _003C_003E4__this.LoadKuroDestructibleDestructionAssetName(@params.KuroDestructibleDestructionAsset, typeof(UKuroDestructibleDestructionAsset));
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteNewManually_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LevelEventSpawnDestructibleActorWithTrackCapability _003C_003E4__this;

		public ActionSpawnDestructibleActorWithTrackCapability inParams;

		private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private Awaiter<object?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_037d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventSpawnDestructibleActorWithTrackCapability levelEventSpawnDestructibleActorWithTrackCapability = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				Awaiter<object> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0394;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass11_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.@params = inParams.SpawnDestructibleParam;
				if (_003C_003E8__1.@params != null)
				{
					levelEventSpawnDestructibleActorWithTrackCapability.ResetResource();
					UniTask val3 = levelEventSpawnDestructibleActorWithTrackCapability.LoadTypeAndResourceThenSpawnActor(_003C_003E8__1.@params).Run();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteNewManually_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				result = false;
				goto end_IL_000e;
				IL_0394:
				val2.GetResult();
				AKuroDestructibleActor? kuroDestructibleActor = levelEventSpawnDestructibleActorWithTrackCapability.KuroDestructibleActor;
				if (kuroDestructibleActor != null && ((UnrealObject)kuroDestructibleActor).IsValid())
				{
					((AActor)levelEventSpawnDestructibleActorWithTrackCapability.KuroDestructibleActor).DetachRootComponentFromParent(true);
				}
				AActor? trackTargetWhileRotateActor = levelEventSpawnDestructibleActorWithTrackCapability.TrackTargetWhileRotateActor;
				if (trackTargetWhileRotateActor != null && ((UnrealObject)trackTargetWhileRotateActor).IsValid())
				{
					ActorSystem.Instance.Put("LevelEventSpawnDestructibleActorWithTrackCapability", levelEventSpawnDestructibleActorWithTrackCapability.TrackTargetWhileRotateActor, (TClearFunction)null);
				}
				levelEventSpawnDestructibleActorWithTrackCapability.ResetResource();
				result = _003C_003E8__1.hitPlayer;
				goto end_IL_000e;
				IL_00d3:
				val.GetResult();
				AActor? trackTargetWhileRotateActor2 = levelEventSpawnDestructibleActorWithTrackCapability.TrackTargetWhileRotateActor;
				if (trackTargetWhileRotateActor2 != null && ((UnrealObject)trackTargetWhileRotateActor2).IsValid())
				{
					AKuroDestructibleActor? kuroDestructibleActor2 = levelEventSpawnDestructibleActorWithTrackCapability.KuroDestructibleActor;
					if (kuroDestructibleActor2 != null && ((UnrealObject)kuroDestructibleActor2).IsValid())
					{
						_003C_003E8__1.destructionPromise = new CustomPromise<object>();
						levelEventSpawnDestructibleActorWithTrackCapability.KuroDestructibleActor.StartDestruction.Bind((Action)(() =>
						{
							_003C_003E8__1.destructionPromise.SetResult((object)null);
						}));
						_003C_003E8__1.hitPlayer = false;
						UActorComponent componentByClass = levelEventSpawnDestructibleActorWithTrackCapability.TrackTargetWhileRotateActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsTrackTargetComponent.StaticClass()));
						UKuroFauxPhysicsTrackTargetComponent val4 = (UKuroFauxPhysicsTrackTargetComponent)(object)((componentByClass is UKuroFauxPhysicsTrackTargetComponent) ? componentByClass : null);
						if (val4 != null && ((UnrealObject)val4).IsValid())
						{
							APawn? targetToTrack = _003C_003E8__1.@params.TargetToTrack;
							if (targetToTrack != null && ((UnrealObject)targetToTrack).IsValid())
							{
								((UKuroFauxPhysicsComponentBase)val4).ResetPhysics();
								val4.InitLinearSpeed = _003C_003E8__1.@params.TrackSpeed;
								val4.PredictionFactor = _003C_003E8__1.@params.TrackPredictionFactor;
								val4.StopTrackTargetDistance = _003C_003E8__1.@params.StopTrackTargetDistance;
								val4.StartTrackTarget(_003C_003E8__1.@params.TargetToTrack);
								val4.OnStopTrackTarget.Add((Action<FVector>)((FVector currentLinearVelocity) =>
								{
									//IL_0042: Unknown result type (might be due to invalid IL or missing references)
									//IL_0047: Unknown result type (might be due to invalid IL or missing references)
									AKuroDestructibleActor? kuroDestructibleActor3 = _003C_003E8__1._003C_003E4__this.KuroDestructibleActor;
									if (kuroDestructibleActor3 != null && ((UnrealObject)kuroDestructibleActor3).IsValid())
									{
										_003C_003E8__1.hitPlayer = true;
										AKuroDestructibleActor? kuroDestructibleActor4 = _003C_003E8__1._003C_003E4__this.KuroDestructibleActor;
										float num2 = _003C_003E8__1.@params.DamageAmount;
										FVector val6 = ((AActor)_003C_003E8__1._003C_003E4__this.KuroDestructibleActor).K2_GetActorLocation();
										kuroDestructibleActor4.ApplyDamage(num2, ref val6, ref currentLinearVelocity, 100f);
									}
								}));
							}
						}
						UKuroFauxPhysicsAxisRotateComponent val5 = null;
						if (_003C_003E8__1.@params.RotateParam.Type == EFauxPhysicsRotateParam.AxisRotate)
						{
							IFauxPhysicsAxisRotateParam fauxPhysicsAxisRotateParam = (IFauxPhysicsAxisRotateParam)_003C_003E8__1.@params.RotateParam;
							UActorComponent componentByClass2 = levelEventSpawnDestructibleActorWithTrackCapability.TrackTargetWhileRotateActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsAxisRotateComponent.StaticClass()));
							val5 = (UKuroFauxPhysicsAxisRotateComponent)(object)((componentByClass2 is UKuroFauxPhysicsAxisRotateComponent) ? componentByClass2 : null);
							if (fauxPhysicsAxisRotateParam.LocalRotationAxis.HasValue)
							{
								val5.LocalRotationAxis = fauxPhysicsAxisRotateParam.LocalRotationAxis.Value;
							}
							if (fauxPhysicsAxisRotateParam.AngularForceRadians.HasValue)
							{
								val5.ApplyAngularForce(fauxPhysicsAxisRotateParam.AngularForceRadians.Value);
							}
							if (fauxPhysicsAxisRotateParam.AngularImpulseRadians.HasValue)
							{
								val5.ApplyAngularImpulse(fauxPhysicsAxisRotateParam.AngularImpulseRadians.Value);
							}
							if (fauxPhysicsAxisRotateParam.AngleMovementRadians.HasValue)
							{
								val5.ApplyAngularMovement(fauxPhysicsAxisRotateParam.AngleMovementRadians.Value);
							}
						}
						if (val5 != null && ((UnrealObject)val5).IsValid())
						{
							((AActor)levelEventSpawnDestructibleActorWithTrackCapability.KuroDestructibleActor).K2_AttachToComponent((USceneComponent)(object)val5, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
						}
						val2 = _003C_003E8__1.destructionPromise.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CExecuteNewManually_003Ed__11>(ref val2, ref this);
							return;
						}
						goto IL_0394;
					}
				}
				levelEventSpawnDestructibleActorWithTrackCapability.ResetResource();
				result = false;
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
	private struct _003CLoadKuroDestructibleAsset_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEventSpawnDestructibleActorWithTrackCapability _003C_003E4__this;

		public string path;

		private Awaiter<UPrimaryDataAsset?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UPrimaryDataAsset> val;
				if (num != 0)
				{
					LevelEventSpawnDestructibleActorWithTrackCapability levelEventSpawnDestructibleActorWithTrackCapability = _003C_003E4__this;
					CustomPromise<UPrimaryDataAsset?> promise = new CustomPromise<UPrimaryDataAsset>();
					ResourceSystem.Instance.LoadAsync<UKuroDestructibleAsset>(path, (Action<UKuroDestructibleAsset, string>)((UKuroDestructibleAsset? asset, string _) =>
					{
						promise.SetResult((UPrimaryDataAsset)(object)asset);
						levelEventSpawnDestructibleActorWithTrackCapability.KuroDestructibleAsset = asset;
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UPrimaryDataAsset>, _003CLoadKuroDestructibleAsset_003Ed__14>(ref val, ref this);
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
	private struct _003CLoadKuroDestructibleDestructionAssetName_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEventSpawnDestructibleActorWithTrackCapability _003C_003E4__this;

		public string path;

		private Awaiter<UPrimaryDataAsset?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UPrimaryDataAsset> val;
				if (num != 0)
				{
					LevelEventSpawnDestructibleActorWithTrackCapability levelEventSpawnDestructibleActorWithTrackCapability = _003C_003E4__this;
					CustomPromise<UPrimaryDataAsset?> promise = new CustomPromise<UPrimaryDataAsset>();
					ResourceSystem.Instance.LoadAsync<UKuroDestructibleDestructionAsset>(path, (Action<UKuroDestructibleDestructionAsset, string>)((UKuroDestructibleDestructionAsset? asset, string _) =>
					{
						promise.SetResult((UPrimaryDataAsset)(object)asset);
						levelEventSpawnDestructibleActorWithTrackCapability.KuroDestructibleDestructionAsset = asset;
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UPrimaryDataAsset>, _003CLoadKuroDestructibleDestructionAssetName_003Ed__15>(ref val, ref this);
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
	private struct _003CLoadTypeAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected Obj, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)10), (Action)(() =>
					{
						promise.SetResult();
					}), "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadTypeAsync_003Ed__16>(ref val, ref this);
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

	private UKuroDestructibleAsset? KuroDestructibleAsset;

	private UKuroDestructibleDestructionAsset? KuroDestructibleDestructionAsset;

	private AKuroDestructibleActor? KuroDestructibleActor;

	private AActor? TrackTargetWhileRotateActor;

	private const string KuroDestructibleAssetName = "KuroDestructibleAsset";

	private const string KuroDestructibleDestructionAssetName = "KuroDestructibleDestructionAsset";

	private const string SpawnKuroDestructibleActorFunc = "SpawnKuroDestructibleActor";

	private const string LoadKuroTrackTargetWhileRotateType = "LoadKuroTrackTargetWhileRotateType";

	private const string SpawnTrackTargetWhileRotate = "SpawnTrackTargetWhileRotate";

	public LevelEventSpawnDestructibleActorWithTrackCapability(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (inParams is ActionSpawnDestructibleActorWithTrackCapability inParams2)
		{
			ExecuteNewManually(inParams2);
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteNewManually_003Ed__11))]
	public UniTask<bool> ExecuteNewManually(ActionSpawnDestructibleActorWithTrackCapability inParams)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteNewManually_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.inParams = inParams;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteNewManually_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TaskGraph LoadTypeAndResourceThenSpawnActor(SpawnDestructibleActorWithTrackCapability @params)
	{
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.@params = @params;
		Dictionary<string, IGraphNode> nodeMap = new Dictionary<string, IGraphNode>
		{
			["LoadKuroTrackTargetWhileRotateType"] = new GraphNodeImpl
			{
				Run = LoadTypeAsync
			},
			["SpawnTrackTargetWhileRotate"] = new GraphNodeImpl
			{
				Run = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CLoadTypeAndResourceThenSpawnActor_003Eb__0_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass12_0._003C_003CLoadTypeAndResourceThenSpawnActor_003Eb__0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals9;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CLoadTypeAndResourceThenSpawnActor_003Eb__0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}
			},
			["KuroDestructibleAsset"] = new GraphNodeImpl
			{
				Run = () =>
				{
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					return CS_0024_003C_003E8__locals9._003C_003E4__this.LoadKuroDestructibleAsset(CS_0024_003C_003E8__locals9.@params.KuroDestructibleAsset, typeof(UKuroDestructibleAsset));
				}
			},
			["SpawnKuroDestructibleActor"] = new GraphNodeImpl
			{
				Run = () =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					return CS_0024_003C_003E8__locals9._003C_003E4__this.SpawnKuroDestructibleActor(CS_0024_003C_003E8__locals9.@params.StartTransform);
				}
			},
			["KuroDestructibleDestructionAsset"] = new GraphNodeImpl
			{
				Run = () =>
				{
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					return CS_0024_003C_003E8__locals9._003C_003E4__this.LoadKuroDestructibleDestructionAssetName(CS_0024_003C_003E8__locals9.@params.KuroDestructibleDestructionAsset, typeof(UKuroDestructibleDestructionAsset));
				}
			}
		};
		List<(string, string)> dependencies = new List<(string, string)>
		{
			("KuroDestructibleAsset", "SpawnKuroDestructibleActor"),
			("KuroDestructibleDestructionAsset", "SpawnKuroDestructibleActor"),
			("LoadKuroTrackTargetWhileRotateType", "SpawnTrackTargetWhileRotate")
		};
		return new TaskGraph(nodeMap, dependencies);
	}

	private void ResetResource()
	{
		KuroDestructibleAsset = null;
		KuroDestructibleDestructionAsset = null;
		KuroDestructibleActor = null;
		TrackTargetWhileRotateActor = null;
	}

	[AsyncStateMachine(typeof(_003CLoadKuroDestructibleAsset_003Ed__14))]
	private UniTask LoadKuroDestructibleAsset(string path, Type type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadKuroDestructibleAsset_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadKuroDestructibleAsset_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadKuroDestructibleDestructionAssetName_003Ed__15))]
	private UniTask LoadKuroDestructibleDestructionAssetName(string path, Type type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadKuroDestructibleDestructionAssetName_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadKuroDestructibleDestructionAssetName_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTypeAsync_003Ed__16))]
	private static UniTask LoadTypeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTypeAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTypeAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UniTask SpawnKuroDestructibleActor(FTransformDouble spawnTransform)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		UKuroDestructibleAsset? kuroDestructibleAsset = KuroDestructibleAsset;
		if (kuroDestructibleAsset != null && ((UnrealObject)kuroDestructibleAsset).IsValid())
		{
			UKuroDestructibleDestructionAsset? kuroDestructibleDestructionAsset = KuroDestructibleDestructionAsset;
			if (kuroDestructibleDestructionAsset != null && ((UnrealObject)kuroDestructibleDestructionAsset).IsValid())
			{
				AActor val = UGameplayStatics.D_BeginDeferredActorSpawnFromClass((UObject)(object)Global.BaseCharacter, TSubclassOf<AActor>.op_Implicit(AKuroDestructibleActor.StaticClass()), ref spawnTransform, (ESpawnActorCollisionHandlingMethod)2, (AActor)null);
				KuroDestructibleActor = (AKuroDestructibleActor?)(object)((val is AKuroDestructibleActor) ? val : null);
				AKuroDestructibleActor? kuroDestructibleActor = KuroDestructibleActor;
				if (kuroDestructibleActor == null || !((UnrealObject)kuroDestructibleActor).IsValid())
				{
					return UniTask.CompletedTask;
				}
				KuroDestructibleActor.KuroDestructibleAsset = KuroDestructibleAsset;
				KuroDestructibleActor.KuroDestructibleDestructionAsset = KuroDestructibleDestructionAsset;
				UGameplayStatics.D_FinishSpawningActor((AActor)(object)KuroDestructibleActor, ref spawnTransform);
				return UniTask.CompletedTask;
			}
		}
		return UniTask.CompletedTask;
	}
}
