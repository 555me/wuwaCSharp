using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.GamePlay.Physics.FauxPhysics;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelFlow.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow;

public class LevelFlowResourceManager : IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public AKuroDestructibleActor destructibleActor;

		public TimerHandle timerHandle;

		public int key;

		public SpawnDestructibleActorWithTrackCapability destructibleParam;

		internal void _003CLoadDestructibleActor_003Eb__0(float delta)
		{
			AKuroDestructibleActor val = destructibleActor;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				destructibleActor.InsertToGamePartition();
			}
			else if (timerHandle != null)
			{
				TimerSystem.Instance.Remove(timerHandle);
				timerHandle = null;
			}
		}

		internal void _003CLoadDestructibleActor_003Eb__1()
		{
			if (timerHandle != null)
			{
				TimerSystem.Instance.Remove(timerHandle);
				timerHandle = null;
			}
			ClearEffect(key);
			AKuroDestructibleActor val = destructibleActor;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				UKuroDestructibleDestructionAsset kuroDestructibleDestructionAsset = destructibleActor.KuroDestructibleDestructionAsset;
				if (kuroDestructibleDestructionAsset != null && ((UnrealObject)kuroDestructibleDestructionAsset).IsValid())
				{
					SpawnThenCacheEffectId((AActor)(object)destructibleActor, destructibleActor.KuroDestructibleDestructionAsset.DestructionEffect, key);
				}
			}
			OnStopTrackTarget(key, hitPlayer: false, 0, 0);
		}

		internal void _003CLoadDestructibleActor_003Eb__2(FVector currentLinearVelocity)
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			AKuroDestructibleActor val = destructibleActor;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				if (timerHandle != null)
				{
					TimerSystem.Instance.Remove(timerHandle);
					timerHandle = null;
				}
				OnStopTrackTarget(key, hitPlayer: true, destructibleParam.HitBuff.GetValueOrDefault(), destructibleParam.RevertMaxHp.GetValueOrDefault());
				ClearEffect(key);
				SpawnThenCacheEffectId((AActor)(object)destructibleActor, stopTrackTargetEffectParam, key);
				((FScriptDelegate)destructibleActor.StartDestruction).Unbind();
				AKuroDestructibleActor val2 = destructibleActor;
				float num = destructibleParam.DamageAmount;
				FVector val3 = ((AActor)destructibleActor).K2_GetActorLocation();
				val2.ApplyDamage(num, ref val3, ref currentLinearVelocity, 100f);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDestructibleActor_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int key;

		public ActionSpawnDestructibleActorWithTrackCapability param;

		private _003C_003Ec__DisplayClass25_0 _003C_003E8__1;

		private BP_KuroTrackTargetWhileRotate_C _003CtrackTargetWhileRotateActor_003E5__2;

		private UKuroDestructibleAsset _003CdestructibleAsset_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UKuroDestructibleAsset?> _003C_003Eu__2;

		private Awaiter<UKuroDestructibleDestructionAsset?> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fb: Expected Obj, but got Unknown
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0572: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_0677: Unknown result type (might be due to invalid IL or missing references)
			//IL_067c: Unknown result type (might be due to invalid IL or missing references)
			//IL_064f: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val3;
				Awaiter<UKuroDestructibleAsset> val2;
				Awaiter<UKuroDestructibleDestructionAsset> val;
				UKuroDestructibleAsset result;
				BP_KuroTrackTargetWhileRotate_C bP_KuroTrackTargetWhileRotate_C;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass25_0();
					_003C_003E8__1.key = key;
					if (!DestructibleRotateActorMap.ContainsKey(_003C_003E8__1.key))
					{
						UniTask val4 = LoadTypeAsync();
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDestructibleActor_003Ed__25>(ref val3, ref this);
							return;
						}
						goto IL_00e4;
					}
					Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "DestructibleActor已经存在", new ReadOnlySpan<(string, object)>(("Key", (object)_003C_003E8__1.key)));
					goto end_IL_0007;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f0;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01f0:
					result = val2.GetResult();
					_003CdestructibleAsset_003E5__3 = result;
					val = LoadKuroDestructibleDestructionAsset(param.SpawnDestructibleParam.KuroDestructibleDestructionAsset).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UKuroDestructibleDestructionAsset>, _003CLoadDestructibleActor_003Ed__25>(ref val, ref this);
						return;
					}
					break;
					IL_00e4:
					val3.GetResult();
					_003CtrackTargetWhileRotateActor_003E5__2 = ActorSystem.Instance.Spawn(BP_KuroTrackTargetWhileRotate_C.StaticClass(), param.SpawnDestructibleParam.StartTransform, (AActor)null) as BP_KuroTrackTargetWhileRotate_C;
					bP_KuroTrackTargetWhileRotate_C = _003CtrackTargetWhileRotateActor_003E5__2;
					if (bP_KuroTrackTargetWhileRotate_C != null && ((UnrealObject)bP_KuroTrackTargetWhileRotate_C).IsValid())
					{
						DestructibleRotateActorMap.Add(_003C_003E8__1.key, _003CtrackTargetWhileRotateActor_003E5__2);
						val2 = LoadKuroDestructibleAsset(param.SpawnDestructibleParam.KuroDestructibleAsset).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UKuroDestructibleAsset>, _003CLoadDestructibleActor_003Ed__25>(ref val2, ref this);
							return;
						}
						goto IL_01f0;
					}
					Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "DestructibleActor加载失败", new ReadOnlySpan<(string, object)>(("Key", (object)_003C_003E8__1.key)));
					goto end_IL_0007;
				}
				UKuroDestructibleDestructionAsset result2 = val.GetResult();
				if (_003CdestructibleAsset_003E5__3 == null || result2 == null)
				{
					Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "DestructibleAsset加载失败", new ReadOnlySpan<(string, object)>(("Key", (object)_003C_003E8__1.key)));
					ReleaseDestructibleActor(_003C_003E8__1.key);
				}
				else
				{
					_003C_003E8__1.destructibleActor = SpawnKuroDestructibleActor(_003C_003E8__1.key, param.SpawnDestructibleParam.StartTransform, _003CdestructibleAsset_003E5__3, result2);
					AKuroDestructibleActor val5 = _003C_003E8__1.destructibleActor;
					if (val5 == null || !((UnrealObject)val5).IsValid())
					{
						goto IL_033b;
					}
					UStaticMeshComponent proxyMeshComponent = _003C_003E8__1.destructibleActor.ProxyMeshComponent;
					if (proxyMeshComponent == null || !((UnrealObject)proxyMeshComponent).IsValid())
					{
						goto IL_033b;
					}
					((AActor)_003C_003E8__1.destructibleActor).Tags.Add(FNameUtil.GetDynamicFName("关卡.Common.表现.摩托车浮游炮.辅助瞄准") ?? FName.NAME_None);
					_003C_003E8__1.timerHandle = null;
					_003C_003E8__1.timerHandle = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
					{
						AKuroDestructibleActor val10 = _003C_003E8__1.destructibleActor;
						if (val10 != null && ((UnrealObject)val10).IsValid())
						{
							_003C_003E8__1.destructibleActor.InsertToGamePartition();
						}
						else if (_003C_003E8__1.timerHandle != null)
						{
							TimerSystem.Instance.Remove(_003C_003E8__1.timerHandle);
							_003C_003E8__1.timerHandle = null;
						}
					}), 100f, 1f, (Stat)null, (string)null, true);
					DestructibleActorMap.Add(_003C_003E8__1.key, _003C_003E8__1.destructibleActor);
					_003C_003E8__1.destructibleActor.StartDestruction.Bind((System.Action)(() =>
					{
						if (_003C_003E8__1.timerHandle != null)
						{
							TimerSystem.Instance.Remove(_003C_003E8__1.timerHandle);
							_003C_003E8__1.timerHandle = null;
						}
						ClearEffect(_003C_003E8__1.key);
						AKuroDestructibleActor val10 = _003C_003E8__1.destructibleActor;
						if (val10 != null && ((UnrealObject)val10).IsValid())
						{
							UKuroDestructibleDestructionAsset kuroDestructibleDestructionAsset = _003C_003E8__1.destructibleActor.KuroDestructibleDestructionAsset;
							if (kuroDestructibleDestructionAsset != null && ((UnrealObject)kuroDestructibleDestructionAsset).IsValid())
							{
								SpawnThenCacheEffectId((AActor)(object)_003C_003E8__1.destructibleActor, _003C_003E8__1.destructibleActor.KuroDestructibleDestructionAsset.DestructionEffect, _003C_003E8__1.key);
							}
						}
						OnStopTrackTarget(_003C_003E8__1.key, hitPlayer: false, 0, 0);
					}));
					UActorComponent componentByClass = ((AActor)_003CtrackTargetWhileRotateActor_003E5__2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsTrackTargetComponent.StaticClass()));
					UKuroFauxPhysicsTrackTargetComponent val6 = (UKuroFauxPhysicsTrackTargetComponent)(object)((componentByClass is UKuroFauxPhysicsTrackTargetComponent) ? componentByClass : null);
					_003C_003E8__1.destructibleParam = param.SpawnDestructibleParam;
					if (val6 != null && ((UnrealObject)val6).IsValid())
					{
						APawn? targetToTrack = _003C_003E8__1.destructibleParam.TargetToTrack;
						if (targetToTrack != null && ((UnrealObject)targetToTrack).IsValid())
						{
							((UKuroFauxPhysicsComponentBase)val6).ResetPhysics();
							val6.InitLinearSpeed = _003C_003E8__1.destructibleParam.TrackSpeed;
							val6.TrackMethod = _003C_003E8__1.destructibleParam.TrackMethod;
							val6.PredictionFactor = _003C_003E8__1.destructibleParam.TrackPredictionFactor;
							val6.StopTrackTargetDistance = _003C_003E8__1.destructibleParam.StopTrackTargetDistance;
							val6.StartTrackTarget(_003C_003E8__1.destructibleParam.TargetToTrack);
							val6.OnStopTrackTarget.Add((Action<FVector>)((FVector currentLinearVelocity) =>
							{
								//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
								//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
								AKuroDestructibleActor val10 = _003C_003E8__1.destructibleActor;
								if (val10 != null && ((UnrealObject)val10).IsValid())
								{
									if (_003C_003E8__1.timerHandle != null)
									{
										TimerSystem.Instance.Remove(_003C_003E8__1.timerHandle);
										_003C_003E8__1.timerHandle = null;
									}
									OnStopTrackTarget(_003C_003E8__1.key, hitPlayer: true, _003C_003E8__1.destructibleParam.HitBuff.GetValueOrDefault(), _003C_003E8__1.destructibleParam.RevertMaxHp.GetValueOrDefault());
									ClearEffect(_003C_003E8__1.key);
									SpawnThenCacheEffectId((AActor)(object)_003C_003E8__1.destructibleActor, stopTrackTargetEffectParam, _003C_003E8__1.key);
									((FScriptDelegate)_003C_003E8__1.destructibleActor.StartDestruction).Unbind();
									AKuroDestructibleActor val11 = _003C_003E8__1.destructibleActor;
									float num2 = _003C_003E8__1.destructibleParam.DamageAmount;
									FVector val12 = ((AActor)_003C_003E8__1.destructibleActor).K2_GetActorLocation();
									val11.ApplyDamage(num2, ref val12, ref currentLinearVelocity, 100f);
								}
							}));
						}
					}
					UKuroFauxPhysicsAxisRotateComponent val7 = null;
					if (_003C_003E8__1.destructibleParam.RotateParam.Type == EFauxPhysicsRotateParam.AxisRotate)
					{
						IFauxPhysicsAxisRotateParam fauxPhysicsAxisRotateParam = _003C_003E8__1.destructibleParam.RotateParam as IFauxPhysicsAxisRotateParam;
						UActorComponent componentByClass2 = ((AActor)_003CtrackTargetWhileRotateActor_003E5__2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroFauxPhysicsAxisRotateComponent.StaticClass()));
						val7 = (UKuroFauxPhysicsAxisRotateComponent)(object)((componentByClass2 is UKuroFauxPhysicsAxisRotateComponent) ? componentByClass2 : null);
						if (fauxPhysicsAxisRotateParam != null && fauxPhysicsAxisRotateParam.LocalRotationAxis.HasValue)
						{
							val7.LocalRotationAxis = fauxPhysicsAxisRotateParam.LocalRotationAxis.GetValueOrDefault();
						}
						if (fauxPhysicsAxisRotateParam != null && fauxPhysicsAxisRotateParam.AngularForceRadians.HasValue)
						{
							val7.ApplyAngularForce(fauxPhysicsAxisRotateParam.AngularForceRadians.GetValueOrDefault());
						}
						if (fauxPhysicsAxisRotateParam != null && fauxPhysicsAxisRotateParam.AngularImpulseRadians.HasValue)
						{
							val7.ApplyAngularImpulse(fauxPhysicsAxisRotateParam.AngularImpulseRadians.GetValueOrDefault());
						}
						if (fauxPhysicsAxisRotateParam != null && fauxPhysicsAxisRotateParam.AngleMovementRadians.HasValue)
						{
							val7.ApplyAngularMovement(fauxPhysicsAxisRotateParam.AngleMovementRadians.GetValueOrDefault());
						}
					}
					if (val7 != null && ((UnrealObject)val7).IsValid())
					{
						((AActor)_003C_003E8__1.destructibleActor).K2_AttachToComponent((USceneComponent)(object)val7, FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
					}
					FHitResult val8 = null;
					AKuroDestructibleActor val9 = _003C_003E8__1.destructibleActor;
					FTransform modelTransform = param.SpawnDestructibleParam.ModelTransform;
					((AActor)val9).K2_SetActorRelativeTransform(ref modelTransform, false, ref val8, false);
				}
				goto end_IL_0007;
				IL_033b:
				Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "DestructibleActor加载失败", new ReadOnlySpan<(string, object)>(("Key", (object)_003C_003E8__1.key)));
				ReleaseDestructibleActor(_003C_003E8__1.key);
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CtrackTargetWhileRotateActor_003E5__2 = null;
				_003CdestructibleAsset_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CtrackTargetWhileRotateActor_003E5__2 = null;
			_003CdestructibleAsset_003E5__3 = null;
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
	private struct _003CLoadKuroDestructibleAsset_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UKuroDestructibleAsset> _003C_003Et__builder;

		public string path;

		private Awaiter<UKuroDestructibleAsset?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UKuroDestructibleAsset result;
			try
			{
				Awaiter<UKuroDestructibleAsset> val;
				if (num != 0)
				{
					UniTaskCompletionSource<UKuroDestructibleAsset?> tcs = new UniTaskCompletionSource<UKuroDestructibleAsset>();
					ResourceSystem.Instance.LoadAsync<UKuroDestructibleAsset>(path, (Action<UKuroDestructibleAsset, string>)((UKuroDestructibleAsset? asset, string path_) =>
					{
						tcs.TrySetResult(asset);
					}), 100, "js_undefined");
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UKuroDestructibleAsset>, _003CLoadKuroDestructibleAsset_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CLoadKuroDestructibleDestructionAsset_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UKuroDestructibleDestructionAsset> _003C_003Et__builder;

		public string path;

		private Awaiter<UKuroDestructibleDestructionAsset?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UKuroDestructibleDestructionAsset result;
			try
			{
				Awaiter<UKuroDestructibleDestructionAsset> val;
				if (num != 0)
				{
					UniTaskCompletionSource<UKuroDestructibleDestructionAsset?> tcs = new UniTaskCompletionSource<UKuroDestructibleDestructionAsset>();
					ResourceSystem.Instance.LoadAsync<UKuroDestructibleDestructionAsset>(path, (Action<UKuroDestructibleDestructionAsset, string>)((UKuroDestructibleDestructionAsset? asset, string path_) =>
					{
						tcs.TrySetResult(asset);
					}), 100, "js_undefined");
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UKuroDestructibleDestructionAsset>, _003CLoadKuroDestructibleDestructionAsset_003Ed__30>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CLoadTypeAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)10), (System.Action)(() =>
					{
						tcs.TrySetResult(true);
					}), "js_undefined");
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadTypeAsync_003Ed__28>(ref val, ref this);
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

	private const string AUTO_AIM_TAG = "关卡.Common.表现.摩托车浮游炮.辅助瞄准";

	private static Dictionary<string, SimpleLevelSequenceActor>? SimpleSequenceActorMap;

	private static Queue<ResourceLoadCallbackHandle>? ResourceLoadCallbackHandleQueue;

	private static Dictionary<int, GameplayCueHookCommonItem>? HookCueMap;

	private static Dictionary<int, AActor>? HookTargetActorMap;

	private static Dictionary<int, BP_KuroTrackTargetWhileRotate_C>? DestructibleRotateActorMap;

	private static Dictionary<int, HashSet<int>>? DestructibleEffectIds;

	private static Dictionary<int, AKuroDestructibleActor>? DestructibleActorMap;

	[StaticVariableRuleIgnore]
	private static readonly FKuroDestructibleEffect stopTrackTargetEffectParam;

	private const string DEFAULT_AK_EVENT_NAME = "play_interact_seq_luxin_fireball_explode";

	public const string STONE_TRAIL_EFFECT_PATH = "/Game/Aki/Effect/DataAsset/Niagara/Scene/3_0/3_0LuXin/DA_FX_SC1_LuXin_YunShiTrail_02.DA_FX_SC1_LuXin_YunShiTrail_02";

	public const string EXPLOSION_EFFECT_PATH = "/Game/Aki/Effect/DataAsset/Niagara/Scene/3_0/3_0LuXin/DA_Fx_Sc1_LuXin_ExploderSmoke_03.DA_Fx_Sc1_LuXin_ExploderSmoke_03";

	static LevelFlowResourceManager()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		stopTrackTargetEffectParam = new FKuroDestructibleEffect
		{
			AttachLocation = false,
			AttachRotation = false,
			AttachScale = false,
			DetachOnEnd = false,
			EffectModelPath = (FNameUtil.GetDynamicFName("/Game/Aki/Effect/DataAsset/Niagara/Scene/3_0/3_0LuXin/DA_Fx_Sc1_LuXin_ExploderSmoke_02.DA_Fx_Sc1_LuXin_ExploderSmoke_02") ?? FName.NAME_None),
			Offset = new FTransform(),
			Socket = FNameUtil.EMPTY
		};
		StaticVariableRegister.RegisterAndExecute((System.Action)CreateStaticDefaultValue, (System.Action)ResetStaticDefaultValue);
	}

	public static void HandleSequence(PlayLevelSequence inSequenceConfig)
	{
		if (string.IsNullOrEmpty(inSequenceConfig.LevelSequencePath) || inSequenceConfig.LevelSequencePath == "None")
		{
			Log.Instance.Error((ELogModule)133, (ELogAuthor)7, "LevelSequence", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SimpleSequenceActorMap.TryGetValue(inSequenceConfig.LevelSequencePath, out SimpleLevelSequenceActor sequenceActor);
		if (sequenceActor == null)
		{
			LoadResourceAsyncWithQueue<ULevelSequence>(inSequenceConfig.LevelSequencePath, (Action<UObject?>)((UObject? data) =>
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Expected Obj, but got Unknown
				if (data == null || !((UnrealObject)data).IsValid())
				{
					Log.Instance.Error((ELogModule)122, (ELogAuthor)7, "此LevelEvent只能配置在SceneActorRefComponent中", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					sequenceActor = new SimpleLevelSequenceActor((ULevelSequence)data);
					sequenceActor.UpdateSettings(inSequenceConfig.KeepUI == true);
					SimpleSequenceActorMap[inSequenceConfig.LevelSequencePath] = sequenceActor;
					PlaySequence(sequenceActor, inSequenceConfig);
				}
			}), (EResourceLoadPriority)100);
		}
		else
		{
			sequenceActor.UpdateSettings(inSequenceConfig.KeepUI.Value);
			PlaySequence(sequenceActor, inSequenceConfig);
		}
	}

	public static SimpleLevelSequenceActor? GetLevelSequenceActor(string path)
	{
		SimpleSequenceActorMap.TryGetValue(path, out SimpleLevelSequenceActor value);
		return value;
	}

	public static void ReleaseSequence(string path)
	{
		if (SimpleSequenceActorMap.TryGetValue(path, out SimpleLevelSequenceActor value))
		{
			value.Clear();
			SimpleSequenceActorMap.Remove(path);
		}
	}

	public static void ReleaseAllSequence()
	{
		foreach (KeyValuePair<string, SimpleLevelSequenceActor> item in SimpleSequenceActorMap)
		{
			item.Value.Clear();
		}
		SimpleSequenceActorMap.Clear();
	}

	private static void PlaySequence(SimpleLevelSequenceActor sequenceActor, PlayLevelSequence inSequenceConfig)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Invalid comparison between Unknown and I4
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Expected I4, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Expected I4, but got Unknown
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		ILevelSequenceTransitionType val = null;
		RefCompDefine.TransitStruct transitStruct = null;
		RefCompDefine.TransitStruct transitStruct2 = null;
		if (inSequenceConfig.Intro == null)
		{
			transitStruct = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, 0f, 0f, 0f, false);
		}
		else
		{
			ILevelSequenceTransitionType intro = inSequenceConfig.Intro;
			if (intro != null && (int)intro.Type == 0)
			{
				ILevelSequenceTransitionType intro2 = inSequenceConfig.Intro;
				val = ((intro2 is ICameraTransition) ? intro2 : null);
				float? duration;
				if (val == null || !val.Duration.HasValue)
				{
					duration = 0f;
				}
				else
				{
					duration = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				transitStruct = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, duration, 0f, 0f, true);
			}
			else
			{
				ILevelSequenceTransitionType intro3 = inSequenceConfig.Intro;
				IMaskTransition val2 = (IMaskTransition)(object)((intro3 is IMaskTransition) ? intro3 : null);
				float? num;
				if (val == null || !val.Duration.HasValue)
				{
					num = 0f;
				}
				else
				{
					num = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				float? num2 = num;
				float value;
				if (((val2 != null) ? val2.FadeIn : null) == null)
				{
					value = 1f;
				}
				else
				{
					value = ((val2.FadeIn.Duration > 0f) ? val2.FadeIn.Duration : 1f);
				}
				float? duration2 = num2;
				float? transitFadeIn = value;
				float value2;
				if (((val2 != null) ? val2.FadeOut : null) == null)
				{
					value2 = 1f;
				}
				else
				{
					value2 = ((val2.FadeOut.Duration > 0f) ? val2.FadeOut.Duration : 1f);
				}
				transitStruct = new RefCompDefine.TransitStruct((ELevelSequenceTransition)1, duration2, transitFadeIn, value2, true, (val2 != null) ? new Nullable(val2.Mask) : ((Nullable)null));
			}
		}
		if (inSequenceConfig.Outro == null)
		{
			transitStruct2 = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, 0f, 0f, 0f, false);
		}
		else
		{
			ILevelSequenceTransitionType outro = inSequenceConfig.Outro;
			if (outro != null && (int)outro.Type == 0)
			{
				ILevelSequenceTransitionType outro2 = inSequenceConfig.Outro;
				val = ((outro2 is ICameraTransition) ? outro2 : null);
				float? duration3;
				if (val == null || !val.Duration.HasValue)
				{
					duration3 = 0f;
				}
				else
				{
					duration3 = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				transitStruct2 = new RefCompDefine.TransitStruct((ELevelSequenceTransition)0, duration3, 0f, 0f, true);
			}
			else
			{
				ILevelSequenceTransitionType outro3 = inSequenceConfig.Outro;
				IMaskTransition val3 = (IMaskTransition)(object)((outro3 is IMaskTransition) ? outro3 : null);
				float? num3;
				if (val == null || !val.Duration.HasValue)
				{
					num3 = 0f;
				}
				else
				{
					num3 = ((val.Duration > 0f) ? val.Duration : new float?(0f));
				}
				float? num4 = num3;
				float value3;
				if (((val3 != null) ? val3.FadeIn : null) == null)
				{
					value3 = 1f;
				}
				else
				{
					value3 = ((val3.FadeIn.Duration > 0f) ? val3.FadeIn.Duration : 1f);
				}
				float? duration4 = num4;
				float? transitFadeIn2 = value3;
				float value4;
				if (((val3 != null) ? val3.FadeOut : null) == null)
				{
					value4 = 1f;
				}
				else
				{
					value4 = ((val3.FadeOut.Duration > 0f) ? val3.FadeOut.Duration : 1f);
				}
				transitStruct2 = new RefCompDefine.TransitStruct((ELevelSequenceTransition)1, duration4, transitFadeIn2, value4, true, (val3 != null) ? new Nullable(val3.Mask) : ((Nullable)null));
			}
		}
		float? playRateAbs = Math.Abs(inSequenceConfig.Rate ?? 1f);
		IEaseData rateEase = inSequenceConfig.RateEase;
		RefCompDefine.PlayRateStruct playRateStruct = new RefCompDefine.PlayRateStruct(playRateAbs, (EKuroEasingFuncType)0, (rateEase != null) ? new float?(rateEase.Duration) : ((float?)null), 0f);
		IEaseData rateEase2 = inSequenceConfig.RateEase;
		switch ((rateEase2 != null) ? new Nullable(rateEase2.Type) : ((Nullable)null))
		{
		case (EEaseType)1L:
			playRateStruct.EaseType = (EKuroEasingFuncType)0;
			playRateStruct.EaseDuration = 0f;
			break;
		case (EEaseType)2L:
			playRateStruct.EaseType = (EKuroEasingFuncType)3;
			playRateStruct.EaseExponent = 3f;
			break;
		case (EEaseType)4L:
			playRateStruct.EaseType = (EKuroEasingFuncType)2;
			playRateStruct.EaseExponent = 4f;
			break;
		case (EEaseType)3L:
			playRateStruct.EaseType = (EKuroEasingFuncType)5;
			break;
		default:
			playRateStruct.EaseType = (EKuroEasingFuncType)0;
			break;
		}
		EPlayLevelSequenceType value5 = (EPlayLevelSequenceType)inSequenceConfig.PlayMode.Value;
		switch ((int)value5)
		{
		case 1:
			sequenceActor.PlayToMarkByCheckWay(inSequenceConfig.Mark, transitStruct, transitStruct2, playRateStruct, jumpToEnd: false);
			break;
		case 3:
			sequenceActor.PlayToMark(inSequenceConfig.Mark, transitStruct, transitStruct2, playRateStruct, jumpToEnd: true);
			break;
		case 2:
			if (inSequenceConfig.LoopRange != null)
			{
				sequenceActor.PlayLoopBetweenMarks(inSequenceConfig.LoopRange, (inSequenceConfig.Rate ?? 1f) < 0f, transitStruct, transitStruct2, playRateStruct, jumpToEnd: false);
			}
			else
			{
				sequenceActor.PlayLoop((inSequenceConfig.Rate ?? 1f) < 0f, -1, transitStruct, transitStruct2, playRateStruct);
			}
			break;
		default:
			sequenceActor.PlayToMark(inSequenceConfig.Mark, transitStruct, transitStruct2, playRateStruct, jumpToEnd: false);
			break;
		}
	}

	private static int LoadResourceAsyncWithQueue<T>(string path, Action<UObject?> callback, EResourceLoadPriority priority = (EResourceLoadPriority)100) where T : UObject
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (ResourceLoadCallbackHandleQueue == null)
		{
			ResourceLoadCallbackHandleQueue = new Queue<ResourceLoadCallbackHandle>(4);
		}
		ResourceLoadCallbackHandle handle = new ResourceLoadCallbackHandle(path, callback);
		ResourceLoadCallbackHandleQueue.Push(handle);
		handle.ResourceSystemId = ResourceSystem.Instance.LoadAsync<T>(path, (Action<T, string>)((T? asset, string _) =>
		{
			OnResourceLoadAsyncCallback(handle, (UObject?)(object)asset);
		}), priority, "js_undefined");
		return handle.ResourceSystemId;
	}

	private static void OnResourceLoadAsyncCallback(ResourceLoadCallbackHandle handle, UObject? asset)
	{
		handle.Asset = asset;
		handle.LoadAsyncFinished = true;
		while (ResourceLoadCallbackHandleQueue != null && ResourceLoadCallbackHandleQueue.Size > 0)
		{
			ResourceLoadCallbackHandle front = ResourceLoadCallbackHandleQueue.Front;
			if (front != null && front.LoadAsyncFinished)
			{
				ResourceLoadCallbackHandle resourceLoadCallbackHandle = ResourceLoadCallbackHandleQueue.Pop();
				resourceLoadCallbackHandle?.Callback?.Invoke(resourceLoadCallbackHandle.Asset, resourceLoadCallbackHandle.Path);
				continue;
			}
			break;
		}
	}

	private static void SequenceDilationChange(float timeDilation)
	{
		foreach (KeyValuePair<string, SimpleLevelSequenceActor> item in SimpleSequenceActorMap)
		{
			item.Value.SetTimeDilation(timeDilation);
		}
	}

	public static void ShowHookEffect(int entityId, string targetTag, int cueId)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Invalid comparison between Unknown and I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Invalid comparison between Unknown and I4
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		if (HookCueMap.ContainsKey(entityId))
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "HookCue已经存在", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(targetTag) ?? FName.NAME_None, (ECollectActorType)0);
		if (actorWithTag == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Actor加载超时或已被移除", new ReadOnlySpan<(string, object)>(("TargetTag", (object)targetTag)));
			return;
		}
		Nullable config = ConfigGameplayCueById.GetConfig((long)cueId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Invalid GamePlayCue Id", new ReadOnlySpan<(string, object)>(("CueId", (object)cueId)));
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
		if (entityById == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Entity加载超时或已被移除", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		CreatureDataComponent component = ((Entity)entityById.Entity).GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Entity没有ActorComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		EEntityType entityType = component.GetEntityType();
		if ((int)entityType != 0 && (int)entityType != 10)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "Entity不是Character或Vehicle", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return;
		}
		GameplayCue value;
		GameplayCueHookCommonItem value2;
		if ((int)entityType == 10)
		{
			TsBaseVehicle actor = ((Entity)entityById.Entity).GetComponent<VehicleActorComponent>().Actor;
			value = config.Value;
			FName socket = FNameUtil.GetDynamicFName(value.Socket) ?? FName.NAME_None;
			FVectorDouble targetPosition = actorWithTag.D_K2_GetActorLocation();
			value = config.Value;
			value2 = GameplayCueHookCommonItem.Spawn((ABaseCharacter)(object)actor, socket, targetPosition, value.Resources());
		}
		else
		{
			TsBaseCharacter actor2 = ((Entity)entityById.Entity).GetComponent<CharacterActorComponent>().Actor;
			value = config.Value;
			FName socket2 = FNameUtil.GetDynamicFName(value.Socket) ?? FName.NAME_None;
			FVectorDouble targetPosition2 = actorWithTag.D_K2_GetActorLocation();
			value = config.Value;
			value2 = GameplayCueHookCommonItem.Spawn((ABaseCharacter)(object)actor2, socket2, targetPosition2, value.Resources());
		}
		HookCueMap.Add(entityId, value2);
		HookTargetActorMap.Add(entityId, actorWithTag);
	}

	public static void HideHookEffect(int entityId)
	{
		if (HookCueMap.TryGetValue(entityId, out GameplayCueHookCommonItem value))
		{
			value.Destroy();
			HookCueMap.Remove(entityId);
			HookTargetActorMap.Remove(entityId);
		}
	}

	public static void TickHookEffect(float deltaTime)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, GameplayCueHookCommonItem> item in HookCueMap)
		{
			if (HookTargetActorMap.TryGetValue(item.Key, out AActor value) && value != null && ((UnrealObject)value).IsValid())
			{
				item.Value.Tick(value.D_K2_GetActorLocation());
			}
		}
	}

	private static void ReleaseHookEffect()
	{
		foreach (KeyValuePair<int, GameplayCueHookCommonItem> item in HookCueMap)
		{
			item.Value.Destroy();
		}
		HookCueMap.Clear();
		HookTargetActorMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadDestructibleActor_003Ed__25))]
	public static UniTask LoadDestructibleActor(int key, ActionSpawnDestructibleActorWithTrackCapability param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDestructibleActor_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.key = key;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDestructibleActor_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void ReleaseDestructibleActor(int key)
	{
		if (DestructibleActorMap.TryGetValue(key, out AKuroDestructibleActor value) && value != null && ((UnrealObject)value).IsValid())
		{
			((AActor)value).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			ActorSystem.Instance.Put("LevelFlowReleaseDestructibleActor", (AActor)(object)value, (TClearFunction)null);
		}
		DestructibleActorMap.Remove(key);
		if (DestructibleRotateActorMap.TryGetValue(key, out BP_KuroTrackTargetWhileRotate_C value2) && value2 != null && ((UnrealObject)value2).IsValid())
		{
			ActorSystem.Instance.Put("LevelFlowReleaseDestructibleRotateActor", (AActor)(object)value2, (TClearFunction)null);
		}
		DestructibleRotateActorMap.Remove(key);
		ClearEffect(key);
	}

	private static void ReleaseAllDestructibleActor()
	{
		foreach (int item in new List<int>(DestructibleActorMap.Keys))
		{
			ReleaseDestructibleActor(item);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadTypeAsync_003Ed__28))]
	private static UniTask LoadTypeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTypeAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTypeAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadKuroDestructibleAsset_003Ed__29))]
	private static UniTask<UKuroDestructibleAsset?> LoadKuroDestructibleAsset(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadKuroDestructibleAsset_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UKuroDestructibleAsset>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadKuroDestructibleAsset_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadKuroDestructibleDestructionAsset_003Ed__30))]
	private static UniTask<UKuroDestructibleDestructionAsset?> LoadKuroDestructibleDestructionAsset(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadKuroDestructibleDestructionAsset_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UKuroDestructibleDestructionAsset>.Create();
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadKuroDestructibleDestructionAsset_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static int SpawnEffect(AActor actor, FKuroDestructibleEffect effectData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)actor, new Nullable(actor.D_GetTransform()), ((object)effectData.EffectModelPath/*cast due to constrained. prefix*/).ToString(), "LevelFlowResourceManager.SpawnEffect");
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(num);
		if (effectData.AttachLocation || effectData.AttachRotation || effectData.AttachScale)
		{
			effectActor.K2_AttachToActor(actor, new Nullable(effectData.Socket), (EAttachmentRule)((!effectData.AttachLocation) ? 1 : 2), (EAttachmentRule)((!effectData.AttachRotation) ? 1 : 2), (EAttachmentRule)((!effectData.AttachScale) ? 1 : 2), bWeldSimulatedBodies: false);
		}
		FHitResult sweepHitResult = null;
		effectActor.K2_AddActorLocalTransform(effectData.Offset, bSweep: false, ref sweepHitResult, bTeleport: false);
		return num;
	}

	private static void ClearEffect(int key)
	{
		if (!DestructibleEffectIds.TryGetValue(key, out HashSet<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			EffectSystem.Instance.StopEffectById(item, "LevelFlowResourceManager.PlayEffectWhenStartDestruction", immediately: true);
		}
	}

	private static void SpawnThenCacheEffectId(AActor actor, FKuroDestructibleEffect effectData, int key)
	{
		if (((UnrealObject)actor).IsValid())
		{
			int item = SpawnEffect(actor, effectData);
			if (!DestructibleEffectIds.ContainsKey(key))
			{
				DestructibleEffectIds.Add(key, new HashSet<int>());
			}
			DestructibleEffectIds[key].Add(item);
		}
	}

	private static AKuroDestructibleActor? SpawnKuroDestructibleActor(int key, FTransformDouble spawnTransform, UKuroDestructibleAsset kuroDestructibleAsset, UKuroDestructibleDestructionAsset kuroDestructibleDestructionAsset)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AActor val = UGameplayStatics.D_BeginDeferredActorSpawnFromClass((UObject)(object)Global.BaseCharacter, TSubclassOf<AActor>.op_Implicit(AKuroDestructibleActor.StaticClass()), ref spawnTransform, (ESpawnActorCollisionHandlingMethod)2, (AActor)null);
		AKuroDestructibleActor kuroDestructibleActor = (AKuroDestructibleActor)(object)((val is AKuroDestructibleActor) ? val : null);
		AKuroDestructibleActor val2 = kuroDestructibleActor;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			return null;
		}
		kuroDestructibleActor.PlayEffectPostInitialized.Bind((Action<FKuroDestructibleEffect>)((FKuroDestructibleEffect effectData) =>
		{
			SpawnThenCacheEffectId((AActor)(object)kuroDestructibleActor, effectData, key);
		}));
		kuroDestructibleActor.KuroDestructibleAsset = kuroDestructibleAsset;
		kuroDestructibleActor.KuroDestructibleDestructionAsset = kuroDestructibleDestructionAsset;
		UGameplayStatics.D_FinishSpawningActor((AActor)(object)kuroDestructibleActor, ref spawnTransform);
		return kuroDestructibleActor;
	}

	private static void OnStopTrackTarget(int key, bool hitPlayer, int hitBuff, int revertMaxHp)
	{
		if (DestructibleActorMap.TryGetValue(key, out AKuroDestructibleActor value) && ((UnrealObject)value).IsValid())
		{
			((AActor)value).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			AudioSystem.Instance.PostEvent("play_interact_seq_luxin_fireball_explode", (AActor)(object)value, (Nullable)null);
		}
		if (DestructibleRotateActorMap.TryGetValue(key, out BP_KuroTrackTargetWhileRotate_C value2) && ((UnrealObject)value2).IsValid())
		{
			ActorSystem.Instance.Put("LevelFlowReleaseDestructibleRotateActor", (AActor)(object)value2, (TClearFunction)null);
		}
		DestructibleRotateActorMap.Remove(key);
		if (hitPlayer && hitBuff > 0 && revertMaxHp > 0)
		{
			float? num = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity.GetComponent<BaseAttributeComponent>()?.GetCurrentValue((EAttributeType)3);
			if (num.HasValue && num > (float)revertMaxHp)
			{
				LevelFlowModel.Instance.PushDynamicAction(new LevelFlowAddBuffAction().Init(((ObjectBase)((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity).Id, new List<long> { hitBuff }));
			}
		}
	}

	public static void OnTick(float deltaTime)
	{
		TickHookEffect(deltaTime);
	}

	public static void OnTimeDilationChange()
	{
		SequenceDilationChange(Time.Instance.TimeDilation);
	}

	public static void Release()
	{
		ReleaseAllSequence();
		ReleaseHookEffect();
		ReleaseAllDestructibleActor();
	}

	public static void CreateStaticDefaultValue()
	{
		SimpleSequenceActorMap = new Dictionary<string, SimpleLevelSequenceActor>();
		ResourceLoadCallbackHandleQueue = new Queue<ResourceLoadCallbackHandle>(4);
		DestructibleRotateActorMap = new Dictionary<int, BP_KuroTrackTargetWhileRotate_C>();
		DestructibleEffectIds = new Dictionary<int, HashSet<int>>();
		DestructibleActorMap = new Dictionary<int, AKuroDestructibleActor>();
		HookCueMap = new Dictionary<int, GameplayCueHookCommonItem>();
		HookTargetActorMap = new Dictionary<int, AActor>();
	}

	public static void ResetStaticDefaultValue()
	{
		SimpleSequenceActorMap = null;
		ResourceLoadCallbackHandleQueue = null;
		DestructibleRotateActorMap = null;
		DestructibleEffectIds = null;
		DestructibleActorMap = null;
		HookCueMap = null;
		HookTargetActorMap = null;
	}
}
