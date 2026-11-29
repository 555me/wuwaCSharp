using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Fight.Enum;
using AkiClient.Game.Aki.Data.Fight.FollowShooter;
using AkiClient.Game.Aki.Data.Fight.FollowShooter.DeadEye;
using AkiClient.Game.Aki.Data.Fight.Struct;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class FollowShooterDrone
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public CustomPromise loadType;

		public BaseSkillComponent skillComponent;

		public List<UniTask> allPromises;

		public CustomPromise delayPromise;

		internal void _003CAsyncStartShootAtTargets_003Eb__0()
		{
			loadType.SetResult();
		}

		internal void _003CAsyncStartShootAtTargets_003Eb__2(float delta)
		{
			delayPromise.SetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncStartShootAtTargets_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int entityId;

		public BP_FollowShooterConfig_C followShooterConfig;

		public List<Vector> targets;

		public UPrimaryDataAsset deadEyeFollowShooterConfig;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		public float selfCenterTimeDilation;

		private AActor _003Cactor_003E5__2;

		private BaseTagComponent _003CtagComponent_003E5__3;

		private AAIController _003CaiController_003E5__4;

		private float _003CfinishDelayTime_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0685: Unknown result type (might be due to invalid IL or missing references)
			//IL_068a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0692: Unknown result type (might be due to invalid IL or missing references)
			//IL_072b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0730: Unknown result type (might be due to invalid IL or missing references)
			//IL_0738: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b8: Expected Obj, but got Unknown
			//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e1: Expected Obj, but got Unknown
			//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0710: Unknown result type (might be due to invalid IL or missing references)
			//IL_0712: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Expected Obj, but got Unknown
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0647: Unknown result type (might be due to invalid IL or missing references)
			//IL_064c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0650: Unknown result type (might be due to invalid IL or missing references)
			//IL_0655: Unknown result type (might be due to invalid IL or missing references)
			//IL_058f: Unknown result type (might be due to invalid IL or missing references)
			//IL_066a: Unknown result type (might be due to invalid IL or missing references)
			//IL_066c: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d2: Expected Obj, but got Unknown
			//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Expected Obj, but got Unknown
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UniTask val5;
				Awaiter val;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
					Entity val2 = EntitySystem.Instance.Get(entityId);
					_003Cactor_003E5__2 = ((val2 == null) ? null : val2.CheckGetComponent<BaseActorComponent>()?.Owner);
					_003CtagComponent_003E5__3 = ((val2 != null) ? val2.CheckGetComponent<BaseTagComponent>() : null);
					_003C_003E8__1.skillComponent = ((val2 != null) ? val2.CheckGetComponent<BaseSkillComponent>() : null);
					AActor val3 = _003Cactor_003E5__2;
					if (val3 != null && ((UnrealObject)val3).IsValid())
					{
						BP_FollowShooterConfig_C bP_FollowShooterConfig_C = followShooterConfig;
						if (bP_FollowShooterConfig_C != null && ((UnrealObject)bP_FollowShooterConfig_C).IsValid() && targets.Count != 0)
						{
							UPrimaryDataAsset val4 = deadEyeFollowShooterConfig;
							if (val4 != null && ((UnrealObject)val4).IsValid() && _003CtagComponent_003E5__3 != null && _003C_003E8__1.skillComponent != null)
							{
								_003CaiController_003E5__4 = UAIBlueprintHelperLibrary.GetAIController(_003Cactor_003E5__2);
								if (_003CaiController_003E5__4 != null && _003CaiController_003E5__4.CachedGameplayTasksComponent != null && _003CaiController_003E5__4.CachedGameplayTasksComponent != null)
								{
									_003C_003E8__1.loadType = new CustomPromise();
									ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)11), (Action)(() =>
									{
										_003C_003E8__1.loadType.SetResult();
									}), "js_undefined");
									val5 = _003C_003E8__1.loadType.Promise;
									val = val5.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAsyncStartShootAtTargets_003Ed__13>(ref val, ref this);
										return;
									}
									goto IL_01c1;
								}
							}
						}
					}
					goto end_IL_0007;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_06a1;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01c1:
					val.GetResult();
					if (ResourceSystem.Instance.GetLoadedType(EBpTypeNameExtensions.ToEnumString((EBpTypeName)11)) != null && deadEyeFollowShooterConfig is BP_FollowShooterDeadEyeConfig_C bP_FollowShooterDeadEyeConfig_C)
					{
						TMap<FName, SDeadEyeConfig> deadEyeConfig = bP_FollowShooterDeadEyeConfig_C.DeadEyeConfig;
						_003CfinishDelayTime_003E5__5 = bP_FollowShooterDeadEyeConfig_C.FinishDelayTime;
						int num2 = followShooterConfig.LockOnConfig.ArrayAutoAimConfig.Num();
						if (num2 == 0)
						{
							Log.Instance.Error((ELogModule)29, (ELogAuthor)73, "[FollowShooterComponent]无可用射击辅助机", new ReadOnlySpan<(string, object)>(("Config", (object)followShooterConfig)));
						}
						else
						{
							List<(USceneComponent, SDeadEyeConfig)> list = new List<(USceneComponent, SDeadEyeConfig)>();
							for (int num3 = 0; num3 < num2; num3++)
							{
								SLockOnFollowShooterAutoAim sLockOnFollowShooterAutoAim = followShooterConfig.LockOnConfig.ArrayAutoAimConfig.Get(num3);
								SDeadEyeConfig sDeadEyeConfig = deadEyeConfig.Get(sLockOnFollowShooterAutoAim.ShouldAimAtLockOnTargetName);
								if (!((UnrealScriptStructProxy)(object)sDeadEyeConfig == (UnrealScriptStructProxy)null) && !FNameUtil.IsNothing(sLockOnFollowShooterAutoAim.ShouldAimAtLockOnTargetName))
								{
									TArray<UActorComponent> componentsByTag = _003Cactor_003E5__2.GetComponentsByTag(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), sLockOnFollowShooterAutoAim.ShouldAimAtLockOnTargetName);
									if (componentsByTag == null || componentsByTag.Num() != 1)
									{
										Log instance = Log.Instance;
										_003C_003Ey__InlineArray2<(string, object)> buffer = default;
										buffer[0] = ("Config", followShooterConfig);
										buffer[1] = ("components", componentsByTag);
										instance.Error((ELogModule)29, (ELogAuthor)73, "[FollowShooterComponent]射击辅助机Tag重复或者遗漏", (ReadOnlySpan<(string, object)>)buffer);
									}
									else
									{
										list.Add(((USceneComponent)componentsByTag.Get(0), sDeadEyeConfig));
									}
								}
							}
							if (list.Count > 0)
							{
								List<Vector> list2 = new List<Vector>(targets);
								list2.Sort((Vector a, Vector b) =>
								{
									//IL_0000: Unknown result type (might be due to invalid IL or missing references)
									//IL_0006: Expected Obj, but got Unknown
									//IL_0006: Unknown result type (might be due to invalid IL or missing references)
									//IL_000c: Expected Obj, but got Unknown
									//IL_0013: Unknown result type (might be due to invalid IL or missing references)
									//IL_0026: Unknown result type (might be due to invalid IL or missing references)
									Vector2D val8 = new Vector2D();
									Vector2D val9 = new Vector2D();
									HudUnitUtils.PositionUtil.ProjectWorldToScreen(a.ToUeVector(false), val8);
									HudUnitUtils.PositionUtil.ProjectWorldToScreen(b.ToUeVector(false), val9);
									return (int)(val9.X - val8.X);
								});
								List<TArray<FVectorDouble>> list3 = new List<TArray<FVectorDouble>>();
								for (int num4 = 0; num4 < Math.Min(targets.Count, list.Count); num4++)
								{
									list3.Add(new TArray<FVectorDouble>());
								}
								int num5 = 0;
								List<Vector>.Enumerator enumerator = list2.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										Vector current = enumerator.Current;
										int index = num5 % list.Count;
										list3[index].Add(current.ToUeVector(false));
										num5++;
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
								_003C_003E8__1.allPromises = new List<UniTask>();
								_003CtagComponent_003E5__3?.AddTag(deadEyeTag);
								for (int num6 = 0; num6 < list3.Count; num6++)
								{
									_003C_003Ec__DisplayClass13_0 obj = _003C_003E8__1;
									UGameplayTasksComponent cachedGameplayTasksComponent = _003CaiController_003E5__4.CachedGameplayTasksComponent;
									USceneComponent item = list[num6].Item1;
									TArray<FVectorDouble> val6 = list3[num6];
									UAsyncTaskRotateSequence val7 = UAsyncTaskRotateSequence.D_StartRotateSequenceByTranslation((IGameplayTaskOwnerInterface)(object)cachedGameplayTasksComponent, item, ref val6, 30f, 0.01f, true, true, false, 0.05f, default(FRotator), 1f);
									if (val7 == null)
									{
										Log instance2 = Log.Instance;
										_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
										buffer2[0] = ("Config", followShooterConfig);
										buffer2[1] = ("DeadEyeFollowShooter", list);
										instance2.Error((ELogModule)29, (ELogAuthor)73, "[FollowShooterComponent]  创建Task失败", (ReadOnlySpan<(string, object)>)buffer2);
										continue;
									}
									SDeadEyeConfig item2 = list[num6].Item2;
									val7.AimSpeedDegPerSec = item2.AimSpeedDegPerSec;
									val7.AimToleranceDeg = item2.AimToleranceDeg;
									val7.bEaseIn = item2.EaseIn;
									val7.bEaseOut = item2.EaseOut;
									val7.bForceShortestRoute = item2.ForceShortestRoute;
									val7.PostFireDelay = item2.PostFireDelay;
									val7.RotateOffset = item2.RotateOffset;
									if ((double)selfCenterTimeDilation > 1E-08)
									{
										val7.TimeDilation = selfCenterTimeDilation;
									}
									int skillId = item2.SkillId;
									CustomPromise promise = new CustomPromise();
									obj.allPromises.Add(promise.Promise);
									val7.OnShootStepFired.Add((Action<USceneComponent, FVector>)((USceneComponent? aimPivot, FVector targetLocation) =>
									{
										//IL_0033: Unknown result type (might be due to invalid IL or missing references)
										//IL_0038: Unknown result type (might be due to invalid IL or missing references)
										//IL_0044: Unknown result type (might be due to invalid IL or missing references)
										//IL_0045: Unknown result type (might be due to invalid IL or missing references)
										if (aimPivot != null && ((UnrealObject)aimPivot).IsValid())
										{
											UniTask<bool> val8 = obj.skillComponent.BeginSkillAsync(skillId, new SkillParam
											{
												Reason = "FollowShooterComponent.AsyncStartShootAtTargets"
											});
											obj.allPromises.Add(UniTask<bool>.op_Implicit(val8));
										}
									}));
									val7.OnSequenceFinished.Add((Action<USceneComponent>)((USceneComponent? aimPivot) =>
									{
										promise.SetResult();
									}));
									((UGameplayTask)val7).ReadyForActivation();
								}
								val5 = UniTask.WhenAll((IEnumerable<UniTask>)_003C_003E8__1.allPromises);
								val = val5.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAsyncStartShootAtTargets_003Ed__13>(ref val, ref this);
									return;
								}
								goto IL_06a1;
							}
						}
					}
					goto end_IL_0007;
					IL_06a1:
					val.GetResult();
					_003C_003E8__1.delayPromise = new CustomPromise();
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float delta) =>
					{
						_003C_003E8__1.delayPromise.SetResult();
					}), _003CfinishDelayTime_003E5__5, (Stat)null, (string)null, true, 1f);
					val5 = _003C_003E8__1.delayPromise.Promise;
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAsyncStartShootAtTargets_003Ed__13>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				_003CtagComponent_003E5__3?.RemoveTag(deadEyeTag);
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cactor_003E5__2 = null;
				_003CtagComponent_003E5__3 = null;
				_003CaiController_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cactor_003E5__2 = null;
			_003CtagComponent_003E5__3 = null;
			_003CaiController_003E5__4 = null;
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

	private static readonly int deadEyeTag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.死眼跳台.瞄准锁定"];

	private static void ExecuteExecutor(TFollowShooterExecutor executor, Entity entity, FName targetName, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		AActor val = entity.CheckGetComponent<BaseActorComponent>()?.Owner;
		if (val == null)
		{
			return;
		}
		TArray<UActorComponent> componentsByTag = val.GetComponentsByTag(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), targetName);
		if (componentsByTag == null)
		{
			return;
		}
		Enumerator<UActorComponent> enumerator = componentsByTag.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				USceneComponent val2 = (USceneComponent)enumerator.Current;
				if (((UnrealObject)val2).IsValid())
				{
					executor(entity, val2, lockOnFollowShooter, lockOnFollowShooterAutoAim);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private static void TryShoot(Entity entity, AActor target, float angleDiff, Dictionary<string, double> lastAutoShootTime, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		FName shouldAimAtLockOnTargetName = lockOnFollowShooterAutoAim.ShouldAimAtLockOnTargetName;
		bool flag = false;
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(target, showLog: false);
		if (entityByActor != null && entityByActor.Valid)
		{
			WorldEntity? entity2 = entityByActor.Entity;
			if (entity2 != null && ((ObjectBase)entity2).Valid)
			{
				BaseTagComponent baseTagComponent = ((Entity)entityByActor.Entity).CheckGetComponent<BaseTagComponent>();
				if (baseTagComponent == null)
				{
					return;
				}
				Enumerator<FGameplayTag> enumerator = lockOnFollowShooter.AutoShootGameplayTagContainer.GameplayTags.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						FGameplayTag current = enumerator.Current;
						if (baseTagComponent.HasTag(GameplayTagExtensions.TagId(current)))
						{
							flag = true;
							break;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		if (!flag)
		{
			return;
		}
		BaseSkillComponent component = entity.GetComponent<BaseSkillComponent>();
		if (component != null)
		{
			string key = ((object)shouldAimAtLockOnTargetName/*cast due to constrained. prefix*/).ToString();
			if (!lastAutoShootTime.ContainsKey(key))
			{
				lastAutoShootTime.Add(key, -1.0);
			}
			if (angleDiff <= lockOnFollowShooterAutoAim.AutoShootAngle && Time.Instance.Now - lastAutoShootTime[key] >= (double)lockOnFollowShooterAutoAim.AutoShootGapTime)
			{
				lastAutoShootTime[key] = Time.Instance.Now;
				UniTaskExtensions.Forget<bool>(component.BeginSkillAsync(lockOnFollowShooterAutoAim.AutoShootSkillId));
			}
		}
	}

	public static bool ShouldUpdateRotationToAimAtLockOnTarget(SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim, object actorOrEntityId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = null;
		if (actorOrEntityId is int)
		{
			entityHandle = CreatureModel.Instance.GetEntityById((int)actorOrEntityId);
		}
		else if (actorOrEntityId is AActor)
		{
			entityHandle = ActorUtils.GetEntityByActor((AActor)actorOrEntityId, showLog: false);
		}
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null)
		{
			return false;
		}
		for (int i = 0; i < lockOnFollowShooterAutoAim.StopUpdateRotationWhileHasTags.GameplayTags.Num(); i++)
		{
			FGameplayTag val = lockOnFollowShooterAutoAim.StopUpdateRotationWhileHasTags.GameplayTags.Get(i);
			if (baseTagComponent.HasTag(GameplayTagExtensions.TagId(val)))
			{
				return false;
			}
		}
		return true;
	}

	private static void UpdateTransformByStrategy(float deltaTime, FollowShooterAimTarget aimTarget, AActor? targetForShoot, Dictionary<string, double>? lastAutoShootTime, Entity entity, USceneComponent sceneComponent, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldUpdateRotationToAimAtLockOnTarget(lockOnFollowShooterAutoAim, ((ObjectBase)entity).Id))
		{
			IFollowShooterAttachStrategy followShooterAttachStrategy = FollowShooterAttachStrategies.getFollowShooterAttachStrategy(FollowShooterAttachStrategies.getSceneComponentAttachStrategy(sceneComponent));
			IUpdateRotationParams updateRotationParams = new UpdateRotationParams
			{
				DeltaTimeMs = deltaTime,
				RotationInterpSpeed = lockOnFollowShooterAutoAim.RotationInterpSpeed,
				RotateOffset = lockOnFollowShooterAutoAim.RotateOffset,
				AimTarget = aimTarget
			};
			float? num = followShooterAttachStrategy.UpdateTransform(sceneComponent, updateRotationParams);
			if (num.HasValue && targetForShoot != null && lastAutoShootTime != null)
			{
				TryShoot(entity, targetForShoot, num.Value, lastAutoShootTime, lockOnFollowShooter, lockOnFollowShooterAutoAim);
			}
		}
	}

	private static void AllOwnerSceneComponentExecute(Entity entity, BP_FollowShooterConfig_C followShooterConfig, TFollowShooterExecutor executor)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (followShooterConfig == null || !((UnrealObject)followShooterConfig).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("FollowShooterConfig", followShooterConfig);
			buffer[1] = ("entity", ((ObjectBase)entity).Id);
			buffer[2] = ("Executor", executor);
			instance.Error((ELogModule)29, (ELogAuthor)73, "AllOwnerSceneComponentExecute 参数错误", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Enumerator<SLockOnFollowShooterAutoAim> enumerator = followShooterConfig.LockOnConfig.ArrayAutoAimConfig.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SLockOnFollowShooterAutoAim current = enumerator.Current;
				ExecuteExecutor(executor, entity, current.ShouldAimAtLockOnTargetName, followShooterConfig.LockOnConfig, current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public static void SpecificOwnerSceneComponentExecute(Entity entity, BP_FollowShooterConfig_C followShooterConfig, FName targetName, TFollowShooterExecutor executor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (followShooterConfig == null || !((ObjectBase)entity).Valid || FNameUtil.IsNothing(targetName))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("FollowShooterConfig", followShooterConfig);
			buffer[1] = ("entity", ((ObjectBase)entity).Id);
			instance.Error((ELogModule)29, (ELogAuthor)73, "SpecificOwnerSceneComponentExecute 参数错误", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Enumerator<SLockOnFollowShooterAutoAim> enumerator = followShooterConfig.LockOnConfig.ArrayAutoAimConfig.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SLockOnFollowShooterAutoAim current = enumerator.Current;
				if (!(targetName != current.ShouldAimAtLockOnTargetName))
				{
					ExecuteExecutor(executor, entity, targetName, followShooterConfig.LockOnConfig, current);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public static void AttachToByConfig(USceneComponent targetComponent, int tagId, Entity entity, USceneComponent sceneComponent, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayTagById = GameplayTagUtils.GetGameplayTagById(tagId);
		if (!gameplayTagById.HasValue)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)73, "AttachToByConfig 参数错误", new ReadOnlySpan<(string, object)>(("TagId", (object)tagId)));
			return;
		}
		SLockOnFollowShooterAttachmentRule sLockOnFollowShooterAttachmentRule = lockOnFollowShooterAutoAim.MapAttachToFollowingWhileHasTag.Get(gameplayTagById.Value);
		if ((UnrealScriptStructProxy)(object)sLockOnFollowShooterAttachmentRule == (UnrealScriptStructProxy)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TagId", tagId);
			buffer[1] = ("AttachmentRule", sLockOnFollowShooterAttachmentRule);
			instance.Error((ELogModule)29, (ELogAuthor)73, "AttachToByConfig 参数错误", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		foreach (IFollowShooterAttachStrategy allFollowShooterAttachStrategy in FollowShooterAttachStrategies.getAllFollowShooterAttachStrategies())
		{
			allFollowShooterAttachStrategy.OnDetach(sceneComponent, sLockOnFollowShooterAttachmentRule);
		}
		FollowShooterAttachStrategies.getFollowShooterAttachStrategy(TEnumAsByte<BPEFollowShooterAttachStrategy>.op_Implicit(sLockOnFollowShooterAttachmentRule.AttachStrategy)).OnAttach(sceneComponent, sLockOnFollowShooterAttachmentRule, targetComponent);
		FollowShooterAttachStrategies.setSceneComponentAttachStrategy(sceneComponent, TEnumAsByte<BPEFollowShooterAttachStrategy>.op_Implicit(sLockOnFollowShooterAttachmentRule.AttachStrategy));
	}

	public static void ClearStrategyStatesForOwner(Entity entity, BP_FollowShooterConfig_C followShooterConfig)
	{
		AllOwnerSceneComponentExecute(entity, followShooterConfig, ClearStrategyStateExecutor);
	}

	private static void ClearStrategyStateExecutor(Entity entity, USceneComponent sceneComponent, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim)
	{
		FollowShooterAttachStrategies.clearFollowShooterAttachStrategiesStateForSceneComponent(sceneComponent);
	}

	public static void SetHiddenInGame(bool newHidden, Entity entity, USceneComponent sceneComponent, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim)
	{
		sceneComponent.SetHiddenInGame(newHidden, true);
	}

	public static void UpdateTransformToAimAtLockOnTarget(Entity entity, AActor target, Dictionary<string, double> lastAutoShootTime, BP_FollowShooterConfig_C followShooterConfig, float deltaTime)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable lockOnTargetLocation = LockOnUtils.GetLockOnTargetLocation(target);
		if (lockOnTargetLocation.HasValue)
		{
			LockOnAimTarget aimTarget = new LockOnAimTarget(lockOnTargetLocation.Value);
			AllOwnerSceneComponentExecute(entity, followShooterConfig, (Entity entity2, USceneComponent sceneComponent, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim) =>
			{
				UpdateTransformByStrategy(deltaTime, aimTarget, target, lastAutoShootTime, entity2, sceneComponent, lockOnFollowShooter, lockOnFollowShooterAutoAim);
			});
		}
	}

	public static void UpdateTransformToCameraForward(Entity entity, FVector up, BP_FollowShooterConfig_C followShooterConfig, float deltaTime)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		float cameraForwardDistance = followShooterConfig?.LockOnConfig.CameraForwardDistance ?? 0f;
		CameraAimTarget aimTarget = new CameraAimTarget(cameraForwardDistance, up);
		AllOwnerSceneComponentExecute(entity, followShooterConfig, (Entity entity2, USceneComponent sceneComponent, SLockOnFollowShooter lockOnFollowShooter, SLockOnFollowShooterAutoAim lockOnFollowShooterAutoAim) =>
		{
			UpdateTransformByStrategy(deltaTime, aimTarget, null, null, entity2, sceneComponent, lockOnFollowShooter, lockOnFollowShooterAutoAim);
		});
	}

	[AsyncStateMachine(typeof(_003CAsyncStartShootAtTargets_003Ed__13))]
	public static UniTask AsyncStartShootAtTargets(int entityId, BP_FollowShooterConfig_C followShooterConfig, List<Vector> targets, UPrimaryDataAsset? deadEyeFollowShooterConfig, float selfCenterTimeDilation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncStartShootAtTargets_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.entityId = entityId;
		obj.followShooterConfig = followShooterConfig;
		obj.targets = targets;
		obj.deadEyeFollowShooterConfig = deadEyeFollowShooterConfig;
		obj.selfCenterTimeDilation = selfCenterTimeDilation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncStartShootAtTargets_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
