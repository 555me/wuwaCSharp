using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class SceneItemDollGrabMachineComponent : EntityComponent
{
	private enum EDollSequenceInitializationJob
	{
		Light,
		Claw
	}

	private sealed class DollActorInitializationContext
	{
		public readonly AActor ItemPoolActor;

		public readonly List<BP_DollActor_C> DollActors = new List<BP_DollActor_C>();

		public readonly List<AActor> BoundaryTriggers = new List<AActor>();

		public readonly List<AActor> EndlessSpawnActors = new List<AActor>();

		public readonly List<BP_DollGrabMahcineConveyorBelt_C> ConveyorActors = new List<BP_DollGrabMahcineConveyorBelt_C>();

		public readonly List<AActor> TeleportGroups = new List<AActor>();

		public readonly List<BP_DollActor_C> PendingVisibilityActors = new List<BP_DollActor_C>();

		public readonly HashSet<BP_DollActor_C> PendingVisibilityActorSet = new HashSet<BP_DollActor_C>();

		public readonly List<EDollSequenceInitializationJob> SequenceJobs = new List<EDollSequenceInitializationJob>
		{
			EDollSequenceInitializationJob.Light,
			EDollSequenceInitializationJob.Claw
		};

		public readonly Stopwatch SequenceWaitTime = new Stopwatch();

		public readonly Stopwatch PendingLightWaitTime = new Stopwatch();

		public EDollGrabMachineLightGroupState? PendingLightState;

		public int LightStateRequestVersion;

		public bool IsLightSequenceInitialized;

		public bool IsLightSequenceInitializing;

		public bool IsApplyingLightState;

		public AKuroLevelSequenceActor? LightSequenceActor;

		public BP_ConveyorBelt_C? ConveyorMeshActor;

		public BP_DollActor_C? DollActorInProgress;

		public int DollIndex;

		public int BoundaryIndex;

		public int EndlessSpawnIndex;

		public int ConveyorIndex;

		public int TeleportIndex;

		public int VisibilityIndex;

		public int RunVersion;

		public bool IsConveyorMeshInitialized;

		public bool IsRunning;

		public bool HasFailed;

		public DollActorInitializationContext(AActor itemPoolActor)
		{
			ItemPoolActor = itemPoolActor;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeDollActorsAsync_003Ed__149 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneItemDollGrabMachineComponent _003C_003E4__this;

		public DollActorInitializationContext context;

		public int runVersion;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneItemDollGrabMachineComponent sceneItemDollGrabMachineComponent = _003C_003E4__this;
			try
			{
				try
				{
					if (num != 0)
					{
						goto IL_052e;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
					IL_0340:
					if (context.ConveyorIndex >= context.ConveyorActors.Count)
					{
						goto IL_03d6;
					}
					bool flag = sceneItemDollGrabMachineComponent.InitConveyorActor(context.ConveyorActors[context.ConveyorIndex], context, runVersion);
					if (flag)
					{
						context.ConveyorIndex++;
					}
					if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
					{
						if (flag)
						{
							goto IL_03d6;
						}
						sceneItemDollGrabMachineComponent.FailDollActorInitialization(context, "履带Actor");
					}
					goto end_IL_0011;
					IL_052e:
					if (sceneItemDollGrabMachineComponent.HasPendingActorInitialization(context))
					{
						UniTask val2 = UniTaskEx.NextFrame();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeDollActorsAsync_003Ed__149>(ref val, ref this);
							return;
						}
						goto IL_0073;
					}
					if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
					{
						sceneItemDollGrabMachineComponent.AreDollActorsInitializedInternal = true;
					}
					goto end_IL_0011;
					IL_044f:
					if (context.TeleportIndex >= context.TeleportGroups.Count)
					{
						goto IL_04e5;
					}
					bool flag2 = sceneItemDollGrabMachineComponent.InitTeleportTriggerActor(context.TeleportGroups[context.TeleportIndex], context, runVersion);
					if (flag2)
					{
						context.TeleportIndex++;
					}
					if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
					{
						if (flag2)
						{
							goto IL_04e5;
						}
						sceneItemDollGrabMachineComponent.FailDollActorInitialization(context, "传送门组");
					}
					goto end_IL_0011;
					IL_0073:
					val.GetResult();
					if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
					{
						if (context.DollIndex >= context.DollActors.Count)
						{
							while (context.VisibilityIndex < context.PendingVisibilityActors.Count)
							{
								BP_DollActor_C bP_DollActor_C = context.PendingVisibilityActors[context.VisibilityIndex++];
								if (context.PendingVisibilityActorSet.Remove(bP_DollActor_C) && ((UnrealObject)bP_DollActor_C).IsValid() && sceneItemDollGrabMachineComponent.DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value) && value.ItemActor == bP_DollActor_C && !sceneItemDollGrabMachineComponent.IsActiveInternal)
								{
									context.DollActorInProgress = bP_DollActor_C;
									sceneItemDollGrabMachineComponent.ApplyDollInitialVisibility(bP_DollActor_C, value);
									context.DollActorInProgress = null;
									break;
								}
							}
							goto IL_0207;
						}
						context.DollActorInProgress = context.DollActors[context.DollIndex];
						bool flag3 = sceneItemDollGrabMachineComponent.InitDollItem(context.DollActorInProgress, context, runVersion);
						context.DollActorInProgress = null;
						if (flag3)
						{
							context.DollIndex++;
						}
						if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
						{
							if (flag3)
							{
								goto IL_0207;
							}
							sceneItemDollGrabMachineComponent.FailDollActorInitialization(context, "DollActor");
						}
					}
					goto end_IL_0011;
					IL_0207:
					if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
					{
						if (context.BoundaryIndex >= context.BoundaryTriggers.Count)
						{
							goto IL_02aa;
						}
						bool flag4 = sceneItemDollGrabMachineComponent.InitBoundaryTrigger(context.BoundaryTriggers[context.BoundaryIndex]);
						if (flag4)
						{
							context.BoundaryIndex++;
						}
						if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
						{
							if (flag4)
							{
								goto IL_02aa;
							}
							sceneItemDollGrabMachineComponent.FailDollActorInitialization(context, "边界Trigger");
						}
					}
					goto end_IL_0011;
					IL_02aa:
					if (context.EndlessSpawnIndex >= context.EndlessSpawnActors.Count)
					{
						goto IL_0340;
					}
					bool flag5 = sceneItemDollGrabMachineComponent.InitEndlessSpawnPoint(context.EndlessSpawnActors[context.EndlessSpawnIndex], context, runVersion);
					if (flag5)
					{
						context.EndlessSpawnIndex++;
					}
					if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
					{
						if (flag5)
						{
							goto IL_0340;
						}
						sceneItemDollGrabMachineComponent.FailDollActorInitialization(context, "无尽生成点");
					}
					goto end_IL_0011;
					IL_03d6:
					if (context.IsConveyorMeshInitialized)
					{
						goto IL_044f;
					}
					BP_ConveyorBelt_C? conveyorMeshActor = context.ConveyorMeshActor;
					if (conveyorMeshActor == null || !((UnrealObject)conveyorMeshActor).IsValid())
					{
						sceneItemDollGrabMachineComponent.FailDollActorInitialization(context, "履带Mesh");
					}
					else
					{
						context.ConveyorMeshActor.RunningSpeed = 0f;
						context.IsConveyorMeshInitialized = true;
						if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion))
						{
							goto IL_044f;
						}
					}
					goto end_IL_0011;
					IL_04e5:
					bool flag6 = sceneItemDollGrabMachineComponent.ProcessDollSequenceJob(context, runVersion);
					if (sceneItemDollGrabMachineComponent.IsDollActorInitializationCurrent(context, runVersion) && flag6)
					{
						if (!sceneItemDollGrabMachineComponent.HasPendingCoreActorInitialization(context))
						{
							sceneItemDollGrabMachineComponent.AreDollActorsInitializedInternal = true;
						}
						goto IL_052e;
					}
					end_IL_0011:;
				}
				catch (Exception item)
				{
					if (context == sceneItemDollGrabMachineComponent.ActorInitializationContext && context.RunVersion == runVersion)
					{
						context.HasFailed = true;
						sceneItemDollGrabMachineComponent.AreDollActorsInitializedInternal = false;
					}
					Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] Actor分帧初始化失败", new ReadOnlySpan<(string, object)>(("exception", (object)item)));
				}
				finally
				{
					if (num < 0 && context.RunVersion == runVersion)
					{
						context.IsRunning = false;
						context.DollActorInProgress = null;
						context.SequenceWaitTime.Stop();
						context.PendingLightWaitTime.Stop();
					}
				}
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
	private struct _003CPrepareDollGameplayAsync_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SceneItemDollGrabMachineComponent _003C_003E4__this;

		public CancellationToken cancellationToken;

		private int _003CpreparationVersion_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneItemDollGrabMachineComponent sceneItemDollGrabMachineComponent = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003CpreparationVersion_003E5__2 = sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion;
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = sceneItemDollGrabMachineComponent.PrepareDollGameplayInternalAsync(cancellationToken).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareDollGameplayAsync_003Ed__117>(ref val, ref this);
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
				catch (Exception item)
				{
					Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机玩法准备失败", new ReadOnlySpan<(string, object)>(("exception", (object)item)));
					if (sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion == _003CpreparationVersion_003E5__2 + 1)
					{
						sceneItemDollGrabMachineComponent.CancelDollCollisionPreparation();
					}
					result = false;
				}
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
	private struct _003CPrepareDollGameplayInternalAsync_003Ed__118 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public SceneItemDollGrabMachineComponent _003C_003E4__this;

		private int _003CpreparationVersion_003E5__2;

		private AActor _003CitemPoolActor_003E5__3;

		private DollActorInitializationContext _003CinitializationContext_003E5__4;

		private List<DollGrabMachineItem> _003Citems_003E5__5;

		private int _003CrestoredInFrame_003E5__6;

		private Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__7;

		private void MoveNext()
		{
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneItemDollGrabMachineComponent sceneItemDollGrabMachineComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0146;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_040c;
				}
				if (cancellationToken.IsCancellationRequested || !((EntityComponent)sceneItemDollGrabMachineComponent).Valid)
				{
					goto IL_005e;
				}
				SceneItemActorComponent? actorComp = sceneItemDollGrabMachineComponent.ActorComp;
				if (actorComp == null || !actorComp.GetIsSceneInteractionLoadCompleted())
				{
					goto IL_005e;
				}
				AActor? dollItemPoolActor = sceneItemDollGrabMachineComponent.DollItemPoolActor;
				if (dollItemPoolActor == null || !((UnrealObject)dollItemPoolActor).IsValid())
				{
					goto IL_005e;
				}
				if (!sceneItemDollGrabMachineComponent.AreDollCollisionsPreparedInternal || !sceneItemDollGrabMachineComponent.AreDollActorsInitializedInternal)
				{
					_003CpreparationVersion_003E5__2 = ++sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion;
					_003CitemPoolActor_003E5__3 = sceneItemDollGrabMachineComponent.DollItemPoolActor;
					_003CinitializationContext_003E5__4 = sceneItemDollGrabMachineComponent.ActorInitializationContext;
					goto IL_01cb;
				}
				result = !cancellationToken.IsCancellationRequested;
				goto end_IL_000e;
				IL_0146:
				val.GetResult();
				if (!cancellationToken.IsCancellationRequested && _003CpreparationVersion_003E5__2 == sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion && _003CinitializationContext_003E5__4 == sceneItemDollGrabMachineComponent.ActorInitializationContext && ((EntityComponent)sceneItemDollGrabMachineComponent).Valid)
				{
					SceneItemActorComponent? actorComp2 = sceneItemDollGrabMachineComponent.ActorComp;
					if (actorComp2 != null && actorComp2.GetIsSceneInteractionLoadCompleted() && sceneItemDollGrabMachineComponent.DollItemPoolActor == _003CitemPoolActor_003E5__3 && ((UnrealObject)_003CitemPoolActor_003E5__3).IsValid())
					{
						goto IL_01cb;
					}
				}
				if (_003CpreparationVersion_003E5__2 == sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion)
				{
					sceneItemDollGrabMachineComponent.CancelDollCollisionPreparation();
				}
				result = false;
				goto end_IL_000e;
				IL_0473:
				if (_003CpreparationVersion_003E5__2 == sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion)
				{
					sceneItemDollGrabMachineComponent.CancelDollCollisionPreparation();
				}
				result = false;
				goto end_IL_000e;
				IL_0423:
				UniTask val2;
				if (_003Ci_003E5__7 < _003Citems_003E5__5.Count)
				{
					if (cancellationToken.IsCancellationRequested || _003CpreparationVersion_003E5__2 != sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion || !((EntityComponent)sceneItemDollGrabMachineComponent).Valid)
					{
						goto IL_032a;
					}
					SceneItemActorComponent? actorComp3 = sceneItemDollGrabMachineComponent.ActorComp;
					if (actorComp3 == null || !actorComp3.GetIsSceneInteractionLoadCompleted() || sceneItemDollGrabMachineComponent.DollItemPoolActor != _003CitemPoolActor_003E5__3 || !((UnrealObject)_003CitemPoolActor_003E5__3).IsValid())
					{
						goto IL_032a;
					}
					BP_DollActor_C itemActor = _003Citems_003E5__5[_003Ci_003E5__7].ItemActor;
					if (sceneItemDollGrabMachineComponent.RestoreDollCollisionProfile(itemActor, out var profileChanged))
					{
						if (profileChanged)
						{
							_003CrestoredInFrame_003E5__6++;
							if (_003CrestoredInFrame_003E5__6 >= 8 && _003Ci_003E5__7 + 1 < _003Citems_003E5__5.Count)
							{
								_003CrestoredInFrame_003E5__6 = 0;
								val2 = UniTaskEx.NextFrame();
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareDollGameplayInternalAsync_003Ed__118>(ref val, ref this);
									return;
								}
								goto IL_040c;
							}
						}
						goto IL_0413;
					}
					sceneItemDollGrabMachineComponent.CancelDollCollisionPreparation();
					result = false;
				}
				else
				{
					if (cancellationToken.IsCancellationRequested || _003CpreparationVersion_003E5__2 != sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion || !((EntityComponent)sceneItemDollGrabMachineComponent).Valid)
					{
						goto IL_0473;
					}
					SceneItemActorComponent? actorComp4 = sceneItemDollGrabMachineComponent.ActorComp;
					if (actorComp4 == null || !actorComp4.GetIsSceneInteractionLoadCompleted())
					{
						goto IL_0473;
					}
					sceneItemDollGrabMachineComponent.AreDollCollisionsPreparedInternal = true;
					result = true;
				}
				goto end_IL_000e;
				IL_005e:
				result = false;
				goto end_IL_000e;
				IL_01cb:
				if (!sceneItemDollGrabMachineComponent.AreDollActorsInitializedInternal)
				{
					if (_003CinitializationContext_003E5__4 != null && !_003CinitializationContext_003E5__4.HasFailed && _003CinitializationContext_003E5__4.IsRunning)
					{
						val2 = UniTaskEx.NextFrame();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareDollGameplayInternalAsync_003Ed__118>(ref val, ref this);
							return;
						}
						goto IL_0146;
					}
					sceneItemDollGrabMachineComponent.CancelDollCollisionPreparation();
					result = false;
				}
				else
				{
					if (_003CinitializationContext_003E5__4 != null && !_003CinitializationContext_003E5__4.HasFailed && _003CinitializationContext_003E5__4 == sceneItemDollGrabMachineComponent.ActorInitializationContext)
					{
						AActor? dropTriggerActor = sceneItemDollGrabMachineComponent.DropTriggerActor;
						if (dropTriggerActor != null)
						{
							dropTriggerActor.SetActorEnableCollision(false);
						}
						List<AActor>.Enumerator enumerator = sceneItemDollGrabMachineComponent.TeleportTriggerActorList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								enumerator.Current.SetActorEnableCollision(false);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						_003Citems_003E5__5 = new List<DollGrabMachineItem>(sceneItemDollGrabMachineComponent.DollItemMap.Count);
						Dictionary<int, DollGrabMachineItem>.ValueCollection.Enumerator enumerator2 = sceneItemDollGrabMachineComponent.DollItemMap.Values.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								DollGrabMachineItem current = enumerator2.Current;
								if (!sceneItemDollGrabMachineComponent.GrabbedItemList.Contains(current.ItemId))
								{
									_003Citems_003E5__5.Add(current);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						_003CrestoredInFrame_003E5__6 = 0;
						_003Ci_003E5__7 = 0;
						goto IL_0423;
					}
					sceneItemDollGrabMachineComponent.CancelDollCollisionPreparation();
					result = false;
				}
				goto end_IL_000e;
				IL_032a:
				if (_003CpreparationVersion_003E5__2 == sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion)
				{
					sceneItemDollGrabMachineComponent.CancelDollCollisionPreparation();
				}
				result = false;
				goto end_IL_000e;
				IL_040c:
				val.GetResult();
				goto IL_0413;
				IL_0413:
				_003Ci_003E5__7++;
				goto IL_0423;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemPoolActor_003E5__3 = null;
				_003CinitializationContext_003E5__4 = null;
				_003Citems_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemPoolActor_003E5__3 = null;
			_003CinitializationContext_003E5__4 = null;
			_003Citems_003E5__5 = null;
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
	private struct _003CSetDollActorEndlessMaterial_003Ed__184 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SceneItemDollGrabMachineComponent _003C_003E4__this;

		public DollGrabMachineItem itemInfo;

		private DollActorInitializationContext _003Ccontext_003E5__2;

		private BP_DollActor_C _003CdollActor_003E5__3;

		private USkeletalMeshComponent _003CskeletalMeshComponent_003E5__4;

		private Awaiter<UMaterialInterface?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SceneItemDollGrabMachineComponent sceneItemDollGrabMachineComponent = _003C_003E4__this;
			try
			{
				Awaiter<UMaterialInterface> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0139;
				}
				_003Ccontext_003E5__2 = sceneItemDollGrabMachineComponent.ActorInitializationContext;
				_003CdollActor_003E5__3 = itemInfo.ItemActor;
				BP_DollActor_C bP_DollActor_C = _003CdollActor_003E5__3;
				if (bP_DollActor_C != null && ((UnrealObject)bP_DollActor_C).IsValid())
				{
					UActorComponent componentByClass = ((AActor)_003CdollActor_003E5__3).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
					_003CskeletalMeshComponent_003E5__4 = (USkeletalMeshComponent)(object)((componentByClass is USkeletalMeshComponent) ? componentByClass : null);
					if (_003CskeletalMeshComponent_003E5__4 != null)
					{
						Nullable config = ConfigDollGrabItemsCsvById.GetConfig(itemInfo.CategoryId, true);
						if (config.HasValue)
						{
							CustomPromise<UMaterialInterface?> customPromise = new CustomPromise<UMaterialInterface>();
							ResourceSystem instance = ResourceSystem.Instance;
							DollGrabItemsCsv value = config.Value;
							instance.LoadAsync<UMaterialInterface>(value.InfiniteModeMaterial, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
							{
								customPromise.SetResult(material);
							}), 100, "js_undefined");
							val = customPromise.Promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UMaterialInterface>, _003CSetDollActorEndlessMaterial_003Ed__184>(ref val, ref this);
								return;
							}
							goto IL_0139;
						}
					}
				}
				goto end_IL_000e;
				IL_0139:
				UMaterialInterface result = val.GetResult();
				if (_003Ccontext_003E5__2 == sceneItemDollGrabMachineComponent.ActorInitializationContext && ((EntityComponent)sceneItemDollGrabMachineComponent).Valid && ((UnrealObject)_003CdollActor_003E5__3).IsValid() && ((UnrealObject)_003CskeletalMeshComponent_003E5__4).IsValid())
				{
					int numMaterials = ((UPrimitiveComponent)_003CskeletalMeshComponent_003E5__4).GetNumMaterials();
					for (int num2 = 0; num2 < numMaterials; num2++)
					{
						((UPrimitiveComponent)_003CskeletalMeshComponent_003E5__4).SetMaterial(num2, result);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontext_003E5__2 = null;
				_003CdollActor_003E5__3 = null;
				_003CskeletalMeshComponent_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontext_003E5__2 = null;
			_003CdollActor_003E5__3 = null;
			_003CskeletalMeshComponent_003E5__4 = null;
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

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private SceneItemStateComponent? StateComp;

	private BaseTagComponent? TagComp;

	private DollGrabMachineComponent? Config;

	private AActor? ClawActor;

	private AActor? ClawRootCtrlActor;

	private AActor? ClawChainActor;

	private AActor? DropTriggerActor;

	private AActor? DollItemPoolActor;

	private readonly List<AActor> TeleportTriggerActorList = new List<AActor>();

	private readonly List<FVectorDouble> TeleportTargetLocationList = new List<FVectorDouble>();

	private readonly List<BP_DollGrabMahcineConveyorBelt_C> ConveyorBeltActorList = new List<BP_DollGrabMahcineConveyorBelt_C>();

	private BP_ConveyorBelt_C? ConveyorBeltMeshBpActor;

	private BP_CenterDissolvePosition_C? DissolveActor;

	private readonly List<AActor> BoundaryTriggerActorList = new List<AActor>();

	private AActor? RoofActor;

	private List<AActor> LightActorGroup = new List<AActor>();

	private DgmClawStateController? ClawStateController;

	private readonly DollGrabMachineClawDirection ClawMoveDirectionInternal = new DollGrabMachineClawDirection();

	private Dictionary<int, DollGrabMachineItem> DollItemMap = new Dictionary<int, DollGrabMachineItem>();

	private List<int> GrabbedItemList = new List<int>();

	private List<AActor> GrabbingActorList = new List<AActor>();

	private int LeaveDollCountInternal;

	private readonly Dictionary<int, int> CurrentDropItemListInternal = new Dictionary<int, int>();

	private bool IsActiveInternal;

	private bool IsPauseInternal;

	private bool IsCacheCheckTouchAction;

	private const int DOLL_COLLISION_PREPARATION_BATCH_SIZE = 8;

	private const string DOLL_GAMEPLAY_COLLISION_PROFILE = "PhysicsActor";

	private const string DOLL_IDLE_COLLISION_PROFILE = "NoCollision";

	private bool AreDollCollisionsPreparedInternal;

	private int DollCollisionPreparationVersion;

	private readonly List<BP_DollActor_C> ChangedDollCollisionActors = new List<BP_DollActor_C>();

	private DollActorInitializationContext? ActorInitializationContext;

	private int ActorInitializationRunSerial;

	private bool AreDollActorsInitializedInternal;

	private const double SEQUENCE_INITIALIZATION_TIMEOUT_SECONDS = 30.0;

	private string? AkEvent;

	private int AkEventHandle = -1;

	private Nullable GrabEffectTransform;

	private float ItemRotationDamping;

	private float ItemMoveDamping;

	private AKuroLevelSequenceActor? LightGroupSequenceActor;

	private DollGrabMachineItem? MainDollActorItem;

	private TimerHandle? DissolveStartTimer;

	private TimerHandle? DissolveCloseTimer;

	private float DissolvePerSecond;

	private float DissolveProgress;

	private float DissolveRadius;

	private bool IsEndlessModeInternal;

	private readonly Dictionary<AActor, FVectorDouble> EndlessSpawnPoints = new Dictionary<AActor, FVectorDouble>();

	private readonly List<AActor> EndlessAvailableSpawnPoints = new List<AActor>();

	private readonly Dictionary<AActor, HashSet<AActor>> EndlessAvailableSpawnPointsMap = new Dictionary<AActor, HashSet<AActor>>();

	private readonly Dictionary<int, DollGrabMachineItem> EndlessIdleItemPool = new Dictionary<int, DollGrabMachineItem>();

	private readonly List<int> EndlessIdleItemIdList = new List<int>();

	private bool IsDropRefreshTime;

	private List<DollGrabMachineItem> PendingDropItemInfoList = new List<DollGrabMachineItem>();

	private UCurveFloat? RefreshIntervalCurve;

	private float EndlessElapsedTime;

	private TimerHandle? EndlessDropTimer;

	private IDollGrabInfiniteRewardData? EndlessRewardDataInternal;

	private readonly Dictionary<float, EndlessAudioStateInfo> EndlessAudioDataInternal = new Dictionary<float, EndlessAudioStateInfo>();

	private int ConveyorBeltEventHandle = -1;

	private int RoofDissolveEventHandle = -1;

	public bool AreDollCollisionsPrepared => AreDollCollisionsPreparedInternal;

	public bool AreDollActorsInitialized => AreDollActorsInitializedInternal;

	public int ActorInitializationVersion => ActorInitializationRunSerial;

	public int CollisionPreparationVersion => DollCollisionPreparationVersion;

	public float TimeLimit
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			if (config == null)
			{
				return 0f;
			}
			return config.TimeLimit;
		}
	}

	public FTransformDouble ActorTransform
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActorComp.ActorTransform;
		}
	}

	public bool IsEndlessMode => IsEndlessModeInternal;

	public int LeaveDollCount => LeaveDollCountInternal;

	public List<IGrabItemData> CurrentDropItemList
	{
		get
		{
			List<IGrabItemData> list = new List<IGrabItemData>();
			foreach (var (itemId, count) in CurrentDropItemListInternal)
			{
				list.Add(new GrabItemData
				{
					ItemId = itemId,
					Count = count
				});
			}
			return list;
		}
	}

	public float PlayCost
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			return ((config != null) ? config.PlayCost : ((float?)null)).GetValueOrDefault();
		}
	}

	public bool IsMachineActive => IsActiveInternal;

	public bool IsMachinePause => IsPauseInternal;

	public IDollGrabInfiniteRewardData? EndlessRewardData => EndlessRewardDataInternal;

	public BP_DollActor_C? MainDollActor => MainDollActorItem?.ItemActor;

	public int ConditionId
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			int? num;
			if (config == null)
			{
				num = null;
			}
			else
			{
				IDollGrabInfiniteModeData infiniteModeData = config.InfiniteModeData;
				num = ((infiniteModeData != null) ? infiniteModeData.UnlockConditionGroupId : ((int?)null));
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public IDollGrabInfiniteShowCaseRewardData? CurrentScoreRewardData
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			object obj;
			if (config == null)
			{
				obj = null;
			}
			else
			{
				IDollGrabInfiniteModeData infiniteModeData = config.InfiniteModeData;
				obj = ((infiniteModeData != null) ? infiniteModeData.ScoreReward : null);
			}
			IDollGrabInfiniteScoreReward val = (IDollGrabInfiniteScoreReward)obj;
			if (val == null)
			{
				return null;
			}
			int num = EndlessRewardData?.CurrentAccumulatedScore ?? 0;
			return new DollGrabInfiniteShowCaseRewardData
			{
				DropId = val.RewardId,
				GetRewardIndex = ((val.TargetScore <= num) ? 1 : 0),
				NextRewardIndex = 1
			};
		}
	}

	public bool HasGrabbingActor => GrabbingActorList.Count > 0;

	public DgmClawBaseMoveState ClawState => ClawStateController?.CurrentState;

	public DollGrabMachineClawDirection ClawMoveDirection
	{
		get
		{
			return ClawMoveDirectionInternal;
		}
		set
		{
			ClawMoveDirectionInternal.X = value.X;
			ClawMoveDirectionInternal.Y = value.Y;
		}
	}

	public AKuroLevelSequenceActor? ClawAnimSeqActor => ClawStateController?.ClawAnimSeqActor;

	public EDollGrabMachineClawState? LastClawState => ClawStateController?.LastState;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemDollGrabMachineComponent>();
		DollGrabMachineComponent val = (DollGrabMachineComponent)((param is DollGrabMachineComponent) ? param : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 组件配置缺失", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Config = val;
		IsEndlessModeInternal = val.InfiniteModeData != null;
		if (!string.IsNullOrEmpty(val.AkEvent))
		{
			AkEvent = val.AkEvent.Split(".")[^1];
		}
		OnInitEndlessModeData();
		DissolveRadius = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.溶解半径 ?? 0f;
		if (DissolveRadius > 0f)
		{
			DissolvePerSecond = DissolveRadius / (DollGrabModel.Instance.DollGrabMachineGlobalConfig?.溶解时长 ?? 0f) / 1000f;
		}
		ItemRotationDamping = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.旋转阻尼 ?? 0f;
		ItemMoveDamping = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.平移阻尼 ?? 0f;
		return true;
	}

	private void OnInitEndlessModeData()
	{
		if (!IsEndlessModeInternal)
		{
			return;
		}
		if (Config.InfiniteModeData.RefreshIntervalCurve != "")
		{
			ResourceSystem.Instance.LoadAsync<UCurveFloat>(Config.InfiniteModeData.RefreshIntervalCurve, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
			{
				if (curve == null)
				{
					Log instance = Log.Instance;
					IDollGrabInfiniteModeData infiniteModeData = Config.InfiniteModeData;
					(string, object) reference = ("CurvePath", ((infiniteModeData != null) ? infiniteModeData.RefreshIntervalCurve : null) ?? "NoPath");
					instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp][无尽模式] 无尽关曲线加载失败", new ReadOnlySpan<(string, object)>(in reference));
				}
				else
				{
					RefreshIntervalCurve = curve;
				}
			}), 100, "js_undefined");
		}
		if (Config.InfiniteModeData.StandbyItemPool.Count > 0)
		{
			foreach (IDollGrabStandbyPoolItem item in Config.InfiniteModeData.StandbyItemPool)
			{
				EndlessIdleItemIdList.Add(item.UniqueId);
				DollGrabMachineItem value = new DollGrabMachineItem(item.UniqueId, item.ItemId, null, null, null);
				EndlessIdleItemPool[item.UniqueId] = value;
			}
		}
		IDollGrabInfiniteScoreReward scoreReward = Config.InfiniteModeData.ScoreReward;
		if (scoreReward != null)
		{
			DollGrabInfiniteRewardData dollGrabInfiniteRewardData = new DollGrabInfiniteRewardData
			{
				DropId = scoreReward.RewardId,
				CurrentScore = 0,
				TargetAccumulatedScore = scoreReward.TargetScore
			};
			DollGrabMachineComponentPb? dollGrabMachineInfo = CreatureDataComp.DollGrabMachineInfo;
			dollGrabInfiniteRewardData.CurrentAccumulatedScore = ((dollGrabMachineInfo != null) ? dollGrabMachineInfo.AccumulatedScore : 0);
			dollGrabInfiniteRewardData.IsFinalReward = false;
			DollGrabMachineComponentPb? dollGrabMachineInfo2 = CreatureDataComp.DollGrabMachineInfo;
			dollGrabInfiniteRewardData.HighestScore = ((dollGrabMachineInfo2 != null) ? dollGrabMachineInfo2.HighScore : 0);
			dollGrabInfiniteRewardData.IsFirstGetReward = false;
			EndlessRewardDataInternal = dollGrabInfiniteRewardData;
			EndlessRewardDataInternal.IsFinalReward = EndlessRewardDataInternal.CurrentAccumulatedScore >= EndlessRewardDataInternal.TargetAccumulatedScore;
		}
		List<IDollGrabInfiniteStageConfig> stageConfigs = Config.InfiniteModeData.StageConfigs;
		if (stageConfigs == null)
		{
			return;
		}
		foreach (IDollGrabInfiniteStageConfig item2 in stageConfigs)
		{
			if (item2.AudioState != null)
			{
				EndlessAudioStateInfo value2 = new EndlessAudioStateInfo(item2.Duration, item2.AudioState);
				EndlessAudioDataInternal[item2.Duration] = value2;
			}
		}
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] Actor组件缺失", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		StateComp = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		if (StateComp == null)
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] State组件缺失", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		DollGrabMachineController.Instance.RegisterDollGrabMachine(this);
		if (!EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange))
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange);
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionHideCompleted, CancelDollCollisionPreparation);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionHideCompleted, PauseDollActorInitialization);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, ResumeDollActorInitialization);
		return true;
	}

	protected override void OnActivate()
	{
		if (!ActorComp.GetIsSceneInteractionLoadCompleted())
		{
			EventSystem.Instance.OnceWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, new Action(OnSceneInteractionLoadCompleted));
		}
		else
		{
			OnSceneInteractionLoadCompleted();
		}
	}

	protected override bool OnEnd()
	{
		ResetDollActorInitialization();
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionHideCompleted, PauseDollActorInitialization);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, ResumeDollActorInitialization);
		CancelDollCollisionPreparation();
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionHideCompleted, CancelDollCollisionPreparation);
		ClawStateController?.Dispose();
		ClawStateController = null;
		DollItemMap.Clear();
		GrabbedItemList.Clear();
		GrabbingActorList.Clear();
		IsActiveInternal = false;
		DollGrabMachineController.Instance.UnregisterDollGrabMachine(this);
		LightActorGroup = new List<AActor>();
		GrabEffectTransform = null;
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange);
		}
		if (EndlessDropTimer != null)
		{
			TimerSystem.Instance.Remove(EndlessDropTimer);
			EndlessDropTimer = null;
		}
		if (DissolveStartTimer != null)
		{
			TimerSystem.Instance.Remove(DissolveStartTimer);
			DissolveStartTimer = null;
		}
		if (DissolveCloseTimer != null)
		{
			TimerSystem.Instance.Remove(DissolveCloseTimer);
			DissolveCloseTimer = null;
		}
		return true;
	}

	private void OnStateChange(int stateId, bool isReady)
	{
		CheckSceneItemState();
	}

	public void ExecuteTick(float deltaTime)
	{
		if (!IsActiveInternal)
		{
			DgmClawStateController? clawStateController = ClawStateController;
			if (clawStateController != null && clawStateController.CurrentState?.ClawState == EDollGrabMachineClawState.Idle)
			{
				DisableTick();
				goto IL_0072;
			}
		}
		ClawStateController?.CurrentState?.Update(deltaTime);
		goto IL_0072;
		IL_0072:
		if (IsEndlessModeInternal && IsActiveInternal)
		{
			EndlessElapsedTime += deltaTime;
		}
	}

	private bool IsTickEnabled()
	{
		return DollGrabMachineController.Instance.CheckRegisterTick(this);
	}

	private void EnableTick()
	{
		if (!IsTickEnabled())
		{
			DollGrabMachineController.Instance.RegisterTick(this);
		}
	}

	private void DisableTick()
	{
		if (IsTickEnabled())
		{
			DollGrabMachineController.Instance.UnregisterTick(this);
		}
	}

	private void OnSceneInteractionLoadCompleted()
	{
		ResetDollActorInitialization();
		if (ActorInitializationContext != null)
		{
			return;
		}
		CancelDollCollisionPreparation();
		InitDropTriggerActor();
		AActor referenceActor = ActorComp.GetReferenceActor("ItemsPool");
		if (referenceActor == null || !((UnrealObject)referenceActor).IsValid())
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有娃娃物品池Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DollItemPoolActor = referenceActor;
		bool flag = CollectDollActors(referenceActor);
		DollActorInitializationContext? actorInitializationContext = ActorInitializationContext;
		AActor referenceActor2 = ActorComp.GetReferenceActor("CenterDissolve");
		if (referenceActor2 == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有溶解Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DissolveActor = referenceActor2 as BP_CenterDissolvePosition_C;
		}
		ClawStateController?.Dispose();
		if (actorInitializationContext == ActorInitializationContext)
		{
			InitClawActor();
			LightActorGroup.Clear();
			LightGroupSequenceActor = null;
			InitLightGroup();
			CheckSceneItemState(initializeLight: true);
			DollGrabModel.Instance.EnsureDollGrabSequencesLoaded();
			if (flag)
			{
				StartDollActorInitialization();
			}
		}
	}

	private bool CollectDollActors(AActor itemPoolActor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		DollActorInitializationContext dollActorInitializationContext = (ActorInitializationContext = new DollActorInitializationContext(itemPoolActor));
		TArray<AActor> val = new TArray<AActor>();
		itemPoolActor.GetAttachedActors(ref val, true);
		Enumerator<AActor> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is BP_DollActor_C item)
				{
					dollActorInitializationContext.DollActors.Add(item);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		AActor referenceActor = ActorComp.GetReferenceActor("ConveyBelt");
		AActor referenceActor2 = ActorComp.GetReferenceActor("BoundaryTriggerGroup");
		AActor referenceActor3 = ActorComp.GetReferenceActor("RecycleGroup");
		BP_ConveyorBelt_C bP_ConveyorBelt_C = ActorComp.GetReferenceActor("ConveyBeltCtrl") as BP_ConveyorBelt_C;
		if (referenceActor == null || !((UnrealObject)referenceActor).IsValid() || referenceActor2 == null || !((UnrealObject)referenceActor2).IsValid() || referenceActor3 == null || !((UnrealObject)referenceActor3).IsValid() || bP_ConveyorBelt_C == null || !((UnrealObject)bP_ConveyorBelt_C).IsValid())
		{
			dollActorInitializationContext.HasFailed = true;
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机初始化Actor引用缺失", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		val.Empty(true);
		referenceActor.GetAttachedActors(ref val, true);
		enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is BP_DollGrabMahcineConveyorBelt_C item2)
				{
					dollActorInitializationContext.ConveyorActors.Add(item2);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		dollActorInitializationContext.ConveyorMeshActor = bP_ConveyorBelt_C;
		ConveyorBeltMeshBpActor = bP_ConveyorBelt_C;
		val.Empty(true);
		referenceActor2.GetAttachedActors(ref val, true);
		enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AActor current = enumerator.Current;
				dollActorInitializationContext.BoundaryTriggers.Add(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		val.Empty(true);
		referenceActor3.GetAttachedActors(ref val, true);
		enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AActor current2 = enumerator.Current;
				dollActorInitializationContext.TeleportGroups.Add(current2);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (IsEndlessModeInternal)
		{
			AActor referenceActor4 = ActorComp.GetReferenceActor("EndlessSpawnPoints");
			if (referenceActor4 == null || !((UnrealObject)referenceActor4).IsValid())
			{
				dollActorInitializationContext.HasFailed = true;
				Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 无尽生成点Actor引用缺失", default(ReadOnlySpan<(string, object)>));
				return false;
			}
			val.Empty(true);
			referenceActor4.GetAttachedActors(ref val, true);
			enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					AActor current3 = enumerator.Current;
					dollActorInitializationContext.EndlessSpawnActors.Add(current3);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		return true;
	}

	private void InitDropTriggerActor()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		AActor referenceActor = ActorComp.GetReferenceActor("DropTriggerBox");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有投入口Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DropTriggerActor = referenceActor;
		FVectorDouble val = referenceActor.D_K2_GetActorLocation();
		FTransformDouble value = new FTransformDouble();
		FVectorDouble val2 = new FVectorDouble(val.X, val.Y, val.Z);
		Nullable val3 = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.投出口特效偏移位置;
		FTransformDouble actorTransform;
		FQuat rotation;
		if (val3.HasValue)
		{
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			actorTransform = ActorTransform;
			rotation = actorTransform.GetRotation();
			FVector value2 = val3.Value;
			FVector val4 = rotation.RotateVector(ref value2);
			commonTempVector.FromUeVector(ref val4);
			val2.X += MathUtils.Instance.CommonTempVector.X;
			val2.Y += MathUtils.Instance.CommonTempVector.Y;
			val2.Z += MathUtils.Instance.CommonTempVector.Z;
		}
		value.SetLocation(ref val2);
		actorTransform = ActorTransform;
		rotation = actorTransform.GetRotation();
		value.SetRotation(ref rotation);
		GrabEffectTransform = value;
	}

	private void InitLightGroup()
	{
		AActor referenceActor = ActorComp.GetReferenceActor("Lights");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有灯光组Actor", default(ReadOnlySpan<(string, object)>));
			if (ActorInitializationContext != null)
			{
				ActorInitializationContext.HasFailed = true;
			}
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		referenceActor.GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			AActor item = val.Get(i);
			LightActorGroup.Add(item);
		}
	}

	private bool InitTeleportTriggerActor(AActor groupActor, DollActorInitializationContext context, int runVersion)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)groupActor).IsValid())
		{
			return false;
		}
		TArray<AActor> val = new TArray<AActor>();
		groupActor.GetAttachedActors(ref val, true);
		AActor val2 = null;
		AActor val3 = null;
		Enumerator<AActor> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AActor current = enumerator.Current;
				if (current is ATriggerBox)
				{
					if (val2 != null)
					{
						return false;
					}
					val2 = current;
				}
				else
				{
					if (val3 != null)
					{
						return false;
					}
					val3 = current;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (val.Count != 2 || val2 == null || !((UnrealObject)val2).IsValid() || val3 == null || !((UnrealObject)val3).IsValid())
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 传送门需要完整的Trigger与目标点配对", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		FVectorDouble val4 = val3.D_K2_GetActorLocation();
		if (!IsDollActorInitializationCurrent(context, runVersion))
		{
			return false;
		}
		int num = TeleportTriggerActorList.IndexOf(val2);
		if (num < 0)
		{
			TeleportTriggerActorList.Add(val2);
			TeleportTargetLocationList.Add(val4);
		}
		else
		{
			TeleportTargetLocationList[num] = val4;
		}
		val2.SetActorEnableCollision(false);
		return true;
	}

	private void InitClawActor()
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		AActor referenceActor = ActorComp.GetReferenceActor("Claw");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体抓钩Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ClawActor = referenceActor;
		}
		AActor referenceActor2 = ActorComp.GetReferenceActor("ClawCtrl");
		if (referenceActor2 == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有钩爪根节点Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ClawRootCtrlActor = referenceActor2;
		}
		AActor referenceActor3 = ActorComp.GetReferenceActor("Chain");
		if (referenceActor3 == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有钩爪锁链Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ClawChainActor = referenceActor3;
		}
		AActor? clawActor = ClawActor;
		if (clawActor != null && ((UnrealObject)clawActor).IsValid())
		{
			AActor? clawRootCtrlActor = ClawRootCtrlActor;
			if (clawRootCtrlActor != null && ((UnrealObject)clawRootCtrlActor).IsValid())
			{
				AActor? clawChainActor = ClawChainActor;
				if (clawChainActor != null && ((UnrealObject)clawChainActor).IsValid())
				{
					ClawStateController = new DgmClawStateController(this, ClawActor, ClawRootCtrlActor, ClawChainActor, ActorComp.ActorTransform);
					AActor referenceActor4 = ActorComp.GetReferenceActor("Roof");
					if (referenceActor4 == null)
					{
						Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有屋顶Actor", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						RoofActor = referenceActor4;
					}
					return;
				}
			}
		}
		ClawStateController = null;
		if (ActorInitializationContext != null)
		{
			ActorInitializationContext.HasFailed = true;
		}
	}

	public void OnClawSequenceLoaded()
	{
		StartDollActorInitialization();
	}

	private void CheckSceneItemState(bool initializeLight = false)
	{
		if (StateComp != null && StateComp.State == SceneItemStateComponent.ESceneItemState.Completed)
		{
			bool flag = DollGrabModel.Instance.LightGroupSequenceMap.TryGetValue(EDollGrabMachineLightGroupState.Complete, out ULevelSequence value) && value != null && ((UnrealObject)value).IsValid();
			EDollGrabMachineLightGroupState state = EDollGrabMachineLightGroupState.Complete;
			if (initializeLight && !flag)
			{
				state = EDollGrabMachineLightGroupState.Normal;
			}
			SwitchLightGroup(state);
			if (!initializeLight)
			{
				foreach (DollGrabMachineItem value2 in DollItemMap.Values)
				{
					ToggleEnableDollItemActor(value2.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
				}
			}
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
			}
		}
		else
		{
			if (initializeLight)
			{
				SwitchLightGroup(EDollGrabMachineLightGroupState.Normal);
			}
			if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPrepareDollGameplayAsync_003Ed__117))]
	public UniTask<bool> PrepareDollGameplayAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareDollGameplayAsync_003Ed__117 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareDollGameplayAsync_003Ed__117>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareDollGameplayInternalAsync_003Ed__118))]
	private UniTask<bool> PrepareDollGameplayInternalAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareDollGameplayInternalAsync_003Ed__118 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareDollGameplayInternalAsync_003Ed__118>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool RestoreDollCollisionProfile(BP_DollActor_C? dollActor, out bool profileChanged)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		profileChanged = false;
		if (dollActor != null && ((UnrealObject)dollActor).IsValid())
		{
			USceneComponent rootComponent = ((AActor)dollActor).RootComponent;
			UPrimitiveComponent val = (UPrimitiveComponent)(object)((rootComponent is UPrimitiveComponent) ? rootComponent : null);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				if (((object)val.GetCollisionProfileName()/*cast due to constrained. prefix*/).ToString() != "NoCollision")
				{
					return true;
				}
				ChangedDollCollisionActors.Add(dollActor);
				val.SetCollisionProfileName(new FName("PhysicsActor"), true);
				profileChanged = true;
				return true;
			}
		}
		Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃根碰撞组件无效", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	public void CancelDollCollisionPreparation()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		DollCollisionPreparationVersion++;
		AreDollCollisionsPreparedInternal = false;
		foreach (BP_DollActor_C changedDollCollisionActor in ChangedDollCollisionActors)
		{
			if (((UnrealObject)changedDollCollisionActor).IsValid())
			{
				USceneComponent rootComponent = ((AActor)changedDollCollisionActor).RootComponent;
				UPrimitiveComponent val = (UPrimitiveComponent)(object)((rootComponent is UPrimitiveComponent) ? rootComponent : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					val.SetCollisionProfileName(new FName("NoCollision"), true);
				}
			}
		}
		ChangedDollCollisionActors.Clear();
	}

	public void OnStartDollGrabMachine()
	{
		ClearDollVisibilityRequests();
		IsActiveInternal = true;
		if (DropTriggerActor != null)
		{
			DropTriggerActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnDropTriggerActorBeginOverlap);
			DropTriggerActor.SetActorEnableCollision(true);
		}
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (!GrabbedItemList.Contains(value.ItemId))
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: true, togglePhysics: true, toggleIdleAnim: true);
			}
		}
		DgmClawStateController? clawStateController = ClawStateController;
		if (clawStateController != null)
		{
			DgmClawBaseMoveState? currentState = clawStateController.CurrentState;
			if (currentState != null)
			{
				_ = currentState.ClawState;
				if (0 == 0)
				{
					goto IL_00c7;
				}
			}
		}
		ClawStateController?.SetTargetState(EDollGrabMachineClawState.Idle);
		goto IL_00c7;
		IL_00c7:
		EnableTick();
		foreach (AActor teleportTriggerActor in TeleportTriggerActorList)
		{
			teleportTriggerActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnTeleportTriggerActorBeginOverlap);
			teleportTriggerActor.SetActorEnableCollision(true);
		}
		foreach (AActor boundaryTriggerActor in BoundaryTriggerActorList)
		{
			boundaryTriggerActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnBoundaryTriggerActorBeginOverlap);
			boundaryTriggerActor.SetActorEnableCollision(true);
		}
		EnableConveyorBelt(enable: true);
		StartGameplayAudio();
		AudioSystem.Instance.SetState("ui_music_3_5_wawaji", "stage1", true);
		if (IsEndlessModeInternal)
		{
			EndlessRewardDataInternal.CurrentScore = 0;
			foreach (AActor key in EndlessSpawnPoints.Keys)
			{
				key.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnEndlessSpawnPointActorBeginOverlap);
				key.OnActorEndOverlap.Add((Action<AActor, AActor>)OnEndlessSpawnPointActorEndOverlap);
				key.SetActorEnableCollision(true);
			}
			StartEndlessDropTimer();
			StartEndlessAudioState();
		}
		if (RoofActor != null)
		{
			RoofActor.SetActorEnableCollision(false);
		}
		SwitchLightGroup(EDollGrabMachineLightGroupState.Playing);
		CurrentDropItemListInternal.Clear();
	}

	public void OnStopDollGrabMachine(DollGrabStopResponse response)
	{
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMachineActive)
		{
			return;
		}
		ClearDollVisibilityRequests();
		if (DropTriggerActor != null)
		{
			DropTriggerActor.SetActorEnableCollision(false);
			DropTriggerActor.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnDropTriggerActorBeginOverlap);
		}
		foreach (AActor teleportTriggerActor in TeleportTriggerActorList)
		{
			teleportTriggerActor.SetActorEnableCollision(false);
			teleportTriggerActor.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnTeleportTriggerActorBeginOverlap);
		}
		foreach (AActor boundaryTriggerActor in BoundaryTriggerActorList)
		{
			boundaryTriggerActor.SetActorEnableCollision(false);
			boundaryTriggerActor.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnBoundaryTriggerActorBeginOverlap);
		}
		StopClawTriggerOverlap();
		if (IsEndlessModeInternal)
		{
			TimerHandle? endlessDropTimer = EndlessDropTimer;
			if (endlessDropTimer != null)
			{
				endlessDropTimer.Remove();
			}
			EndlessDropTimer = null;
			foreach (AActor key in EndlessSpawnPoints.Keys)
			{
				key.SetActorEnableCollision(false);
				key.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnEndlessSpawnPointActorBeginOverlap);
				key.OnActorEndOverlap.Remove((Action<AActor, AActor>)OnEndlessSpawnPointActorEndOverlap);
				EndlessAvailableSpawnPointsMap[key].Clear();
			}
			EndlessAvailableSpawnPoints.Clear();
			foreach (AActor key2 in EndlessSpawnPoints.Keys)
			{
				EndlessAvailableSpawnPoints.Add(key2);
			}
		}
		bool flag = LeaveDollCount == 0;
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (GrabbedItemList.Contains(value.ItemId))
			{
				if (value.AddTime.HasValue && value.AddTime > 0f)
				{
					GrabbedItemList.Remove(value.ItemId);
				}
			}
			else if (value.ItemActor != null)
			{
				ToggleEnableDollItemActor(value.ItemActor, !flag, togglePhysics: false, toggleIdleAnim: false);
				FHitResult val = null;
				if (value.OriginLocation != null)
				{
					BP_DollActor_C? itemActor = value.ItemActor;
					FTransformDouble actorTransform = ActorComp.ActorTransform;
					FVectorDouble val2 = value.OriginLocation.ToUeVector(false);
					((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				}
				if (value.OriginRotation != null)
				{
					((AActor)value.ItemActor).K2_SetActorRotation(value.OriginRotation.ToUeRotator(), false);
				}
			}
		}
		IsActiveInternal = false;
		IsPauseInternal = false;
		IsCacheCheckTouchAction = false;
		if (LeaveDollCount == 0)
		{
			SwitchLightGroup(EDollGrabMachineLightGroupState.Complete);
		}
		else
		{
			SwitchLightGroup(EDollGrabMachineLightGroupState.BeforePlay);
		}
		EnableConveyorBelt(enable: false);
		if (AkEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)0, (Nullable)null);
			AkEventHandle = -1;
		}
		ClawMoveDirectionInternal.X = 0f;
		ClawMoveDirectionInternal.Y = 0f;
		if (IsEndlessModeInternal)
		{
			EndlessElapsedTime = 0f;
			PendingDropItemInfoList.Clear();
			IsDropRefreshTime = false;
			ResetEndlessRewardData(response);
			RevertEndlessStartItem();
			StopEndlessAudioState();
		}
		if (RoofActor != null)
		{
			RoofActor.SetActorEnableCollision(true);
		}
		GrabbingActorList.Clear();
		ClawStateController?.SetTargetState(EDollGrabMachineClawState.Reset);
	}

	public void ChangeClawState(EDollGrabMachineClawState newState)
	{
		ClawStateController?.SetTargetState(newState);
	}

	public void StartClawTriggerOverlap()
	{
		if (ClawActor != null)
		{
			if (!((FSparseDelegate)ClawActor.OnActorBeginOverlap).IsBound())
			{
				ClawActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnClawTriggerActorBeginOverlap);
			}
			if (!((FSparseDelegate)ClawActor.OnActorEndOverlap).IsBound())
			{
				ClawActor.OnActorEndOverlap.Add((Action<AActor, AActor>)OnClawTriggerActorEndOverlap);
			}
		}
	}

	public void StopClawTriggerOverlap()
	{
		if (ClawActor != null)
		{
			((FSparseDelegate)ClawActor.OnActorBeginOverlap).Clear();
			((FSparseDelegate)ClawActor.OnActorEndOverlap).Clear();
		}
	}

	private void OnClawTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null && IsMachineActive && otherActor is BP_DollActor_C bP_DollActor_C)
		{
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null)
			{
				GrabbingActorList.Add((AActor)(object)bP_DollActor_C);
				EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGrabbingActorChanged, HasGrabbingActor);
			}
		}
	}

	private void OnClawTriggerActorEndOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null)
		{
			GrabbingActorList.Remove(otherActor);
			(otherActor as BP_DollActor_C)?.TogglePlayIdleAnim(toggle: true);
			EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGrabbingActorChanged, HasGrabbingActor);
		}
	}

	public void CheckTouchGetItemInClawTrigger()
	{
		if (!IsMachineActive)
		{
			if (IsPauseInternal)
			{
				IsCacheCheckTouchAction = true;
			}
			return;
		}
		List<DollGrabMachineItem> list = new List<DollGrabMachineItem>();
		foreach (AActor grabbingActor in GrabbingActorList)
		{
			if (!(grabbingActor is BP_DollActor_C bP_DollActor_C))
			{
				continue;
			}
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null)
			{
				if (value.IsTouchGet)
				{
					list.Add(value);
				}
				bP_DollActor_C.TogglePlayGrabAnim(Enable: true, 1f);
			}
		}
		foreach (DollGrabMachineItem item in list)
		{
			ToggleEnableDollItemActor(item.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			NotifyDollGrabRequest(item, isTimeBall: true);
		}
	}

	private bool InitDollItem(BP_DollActor_C dollActor, DollActorInitializationContext context, int runVersion)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)dollActor).IsValid() || Config == null || ActorInitializationContext == null)
		{
			return false;
		}
		if (!DollItemMap.TryGetValue(dollActor.Id, out DollGrabMachineItem value) || value.ItemActor != dollActor)
		{
			int? num = null;
			foreach (IDollGrabItem item in Config.Items)
			{
				if (item.Id == dollActor.Id)
				{
					num = item.ItemId;
					break;
				}
			}
			if (!num.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[1] = ("ItemId", dollActor.Id);
				instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃实体物品配置缺失", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			FTransformDouble actorTransform = ActorComp.ActorTransform;
			FVectorDouble val = ((AActor)dollActor).D_K2_GetActorLocation();
			FVectorDouble val2 = actorTransform.InverseTransformPosition(ref val);
			commonTempVector.FromUeVector(ref val2);
			Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
			FRotator val3 = ((AActor)dollActor).K2_GetActorRotation();
			commonTempRotator.FromUeRotator(ref val3);
			if (!IsDollActorInitializationCurrent(context, runVersion))
			{
				return false;
			}
			value = new DollGrabMachineItem(dollActor.Id, num.Value, dollActor, MathUtils.Instance.CommonTempVector, MathUtils.Instance.CommonTempRotator);
			DollItemMap[dollActor.Id] = value;
			if (CreatureDataComp.DollGrabMachineInfo != null && !CreatureDataComp.DollGrabMachineInfo.CanCapturedItems.Contains(dollActor.Id) && !IsEndlessModeInternal)
			{
				GrabbedItemList.Add(dollActor.Id);
			}
			else if (!value.AddTime.HasValue)
			{
				LeaveDollCountInternal++;
			}
			if (IsEndlessModeInternal)
			{
				value.IsEndlessStartItem = true;
				UniTaskExtensions.Forget(SetDollActorEndlessMaterial(value));
			}
			else if (!value.AddTime.HasValue)
			{
				dollActor.OnBeginPlay.Add(OnDollActorBeginPlay);
			}
		}
		dollActor.SetPhysicsParameters(ItemRotationDamping, ItemMoveDamping);
		if (!IsDollActorInitializationCurrent(context, runVersion) || !((UnrealObject)dollActor).IsValid())
		{
			return false;
		}
		ApplyDollInitialVisibility(dollActor, value);
		return true;
	}

	private void ApplyDollInitialVisibility(BP_DollActor_C dollActor, DollGrabMachineItem itemInfo)
	{
		if (!GrabbedItemList.Contains(itemInfo.ItemId))
		{
			SceneItemStateComponent? stateComp = StateComp;
			if (stateComp == null || stateComp.State != SceneItemStateComponent.ESceneItemState.Completed)
			{
				if (!itemInfo.AddTime.HasValue)
				{
					ToggleEnableDollItemActor(dollActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
				}
				return;
			}
		}
		ToggleEnableDollItemActor(dollActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
	}

	private void OnDropTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null && IsMachineActive && otherActor is BP_DollActor_C bP_DollActor_C)
		{
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null && !GrabbedItemList.Contains(bP_DollActor_C.Id) && !EndlessIdleItemIdList.Contains(bP_DollActor_C.Id))
			{
				ToggleEnableDollItemActor(bP_DollActor_C, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
				NotifyDollGrabRequest(value, value.IsTouchGet);
			}
		}
	}

	private void NotifyDollGrabRequest(DollGrabMachineItem itemInfo, bool isTimeBall = false)
	{
		if (isTimeBall)
		{
			DollGrabTimeBallRequest val = DollGrabTimeBallRequest.Create();
			val.EntityIncId = CreatureDataComp.GetCreatureDataId();
			val.ItemUniId = itemInfo.ItemId;
			if (!itemInfo.AddTime.HasValue || itemInfo.AddTime <= 0f)
			{
				return;
			}
			Net.Instance.Call((ERequestMessageId)22706, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Invalid comparison between Unknown and I4
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Invalid comparison between Unknown and I4
				//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0144: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Unknown result type (might be due to invalid IL or missing references)
				//IL_0159: Unknown result type (might be due to invalid IL or missing references)
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
				DollGrabTimeBallResponse val3 = (DollGrabTimeBallResponse)msg;
				if (val3 != null)
				{
					if (GrabbingActorList.Contains((AActor)(object)itemInfo.ItemActor))
					{
						GrabbingActorList.Remove((AActor)(object)itemInfo.ItemActor);
					}
					ErrorCode errorCode = val3.ErrorCode;
					if ((int)errorCode != 0)
					{
						if ((int)errorCode != 3400006)
						{
							if ((int)errorCode == 3400017)
							{
								if (itemInfo.OriginLocation != null)
								{
									FHitResult val4 = null;
									BP_DollActor_C? itemActor = itemInfo.ItemActor;
									FTransformDouble actorTransform = ActorComp.ActorTransform;
									FVectorDouble val5 = itemInfo.OriginLocation.ToUeVector(false);
									((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val5), false, ref val4, true);
								}
								ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
								GrabbingActorList.Add((AActor)(object)itemInfo.ItemActor);
							}
							else
							{
								Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 抓取时间球请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val3.ErrorCode)));
							}
						}
						else
						{
							DollGrabMachineController.Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.TimeUp);
						}
					}
					else
					{
						EventSystem.Instance.Emit(EEventName.OnDollGrabMachineRemainingTimeAdd, itemInfo.AddTime.Value * 1000f);
						if (IsEndlessModeInternal)
						{
							OnEndlessDollGrabResponse(itemInfo, isTimeBall);
						}
						else
						{
							GrabbedItemList.Add(itemInfo.ItemId);
						}
						itemInfo.ItemActor.PlayGrabEffect(IsEndlessModeInternal, ((AActor)itemInfo.ItemActor).D_K2_GetActorLocation());
						itemInfo.ItemActor.PlayTimeEffect();
					}
				}
			}), 0);
			return;
		}
		DollGrabRequest val2 = DollGrabRequest.Create();
		val2.EntityIncId = CreatureDataComp.GetCreatureDataId();
		val2.ItemUniId = itemInfo.ItemId;
		Net.Instance.Call((ERequestMessageId)26643, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			DollGrabResponse val3 = (DollGrabResponse)msg;
			if (val3 != null)
			{
				ErrorCode errorCode = val3.ErrorCode;
				if ((int)errorCode != 0)
				{
					if ((int)errorCode != 3400006)
					{
						if ((int)errorCode == 3400017)
						{
							if (itemInfo.OriginLocation != null)
							{
								FHitResult val4 = null;
								BP_DollActor_C? itemActor = itemInfo.ItemActor;
								FTransformDouble actorTransform = ActorComp.ActorTransform;
								FVectorDouble val5 = itemInfo.OriginLocation.ToUeVector(false);
								((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val5), false, ref val4, true);
							}
							ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
						}
						else
						{
							Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 投入物品请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val3.ErrorCode)));
						}
					}
					else
					{
						DollGrabMachineController.Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.TimeUp);
					}
				}
				else
				{
					itemInfo.ItemActor.PlayGrabEffectByTransform(IsEndlessModeInternal, GrabEffectTransform.Value);
					if (IsEndlessModeInternal)
					{
						OnEndlessDollGrabResponse(itemInfo, isTimeBall);
					}
					else
					{
						GrabbedItemList.Add(itemInfo.ItemId);
						LeaveDollCountInternal--;
						List<IGrabItemData> list = new List<IGrabItemData>();
						foreach (DollGrabItemInfo grabItemInfo in val3.GrabItemInfos)
						{
							list.Add(new GrabItemData
							{
								ItemId = grabItemInfo.ItemId,
								Count = grabItemInfo.ItemCount
							});
							if (CurrentDropItemListInternal.ContainsKey(grabItemInfo.ItemId))
							{
								CurrentDropItemListInternal[grabItemInfo.ItemId] = CurrentDropItemListInternal[grabItemInfo.ItemId] + grabItemInfo.ItemCount;
							}
							else
							{
								CurrentDropItemListInternal[grabItemInfo.ItemId] = grabItemInfo.ItemCount;
							}
						}
						EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGrabDoll, LeaveDollCountInternal, list);
						BP_DollActor_C? itemActor2 = itemInfo.ItemActor;
						if (itemActor2 != null && itemActor2.MainDoll)
						{
							MainDollActorItem = itemInfo;
						}
						if (LeaveDollCountInternal <= 0)
						{
							DollGrabMachineController.Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.GetAll);
						}
					}
				}
			}
		}), 0);
	}

	private void QueueDollVisibilityInitialization(BP_DollActor_C dollActor)
	{
		DollActorInitializationContext actorInitializationContext = ActorInitializationContext;
		if (actorInitializationContext != null && !actorInitializationContext.HasFailed && dollActor != actorInitializationContext.DollActorInProgress && DollItemMap.TryGetValue(dollActor.Id, out DollGrabMachineItem value) && value.ItemActor == dollActor && actorInitializationContext.PendingVisibilityActorSet.Add(dollActor))
		{
			actorInitializationContext.PendingVisibilityActors.Add(dollActor);
		}
	}

	private void StartDollActorInitialization()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		DollActorInitializationContext actorInitializationContext = ActorInitializationContext;
		if (actorInitializationContext == null || actorInitializationContext.IsRunning || actorInitializationContext.HasFailed || !((EntityComponent)this).Valid)
		{
			return;
		}
		SceneItemActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.GetIsSceneInteractionLoadCompleted())
		{
			return;
		}
		AActor? dollItemPoolActor = DollItemPoolActor;
		if (dollItemPoolActor == null || !((UnrealObject)dollItemPoolActor).IsValid())
		{
			return;
		}
		if (!HasPendingActorInitialization(actorInitializationContext))
		{
			AreDollActorsInitializedInternal = true;
			return;
		}
		AreDollActorsInitializedInternal = !HasPendingCoreActorInitialization(actorInitializationContext);
		actorInitializationContext.IsRunning = true;
		actorInitializationContext.RunVersion = ++ActorInitializationRunSerial;
		if (actorInitializationContext.SequenceJobs.Count > 0)
		{
			actorInitializationContext.SequenceWaitTime.Start();
		}
		if (actorInitializationContext.PendingLightState.HasValue)
		{
			actorInitializationContext.PendingLightWaitTime.Start();
		}
		UniTaskExtensions.Forget(InitializeDollActorsAsync(actorInitializationContext, actorInitializationContext.RunVersion));
	}

	private bool HasPendingActorInitialization(DollActorInitializationContext context)
	{
		if (!HasPendingCoreActorInitialization(context) && context.VisibilityIndex >= context.PendingVisibilityActors.Count)
		{
			return context.PendingLightState.HasValue;
		}
		return true;
	}

	private bool HasPendingCoreActorInitialization(DollActorInitializationContext context)
	{
		if (context.DollIndex >= context.DollActors.Count && context.BoundaryIndex >= context.BoundaryTriggers.Count && context.EndlessSpawnIndex >= context.EndlessSpawnActors.Count && context.ConveyorIndex >= context.ConveyorActors.Count && context.TeleportIndex >= context.TeleportGroups.Count && context.IsConveyorMeshInitialized)
		{
			return context.SequenceJobs.Count > 0;
		}
		return true;
	}

	private bool IsDollActorInitializationCurrent(DollActorInitializationContext context, int runVersion)
	{
		if (context == ActorInitializationContext && context.RunVersion == runVersion && ((EntityComponent)this).Valid)
		{
			SceneItemActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.GetIsSceneInteractionLoadCompleted() && DollItemPoolActor == context.ItemPoolActor)
			{
				return ((UnrealObject)context.ItemPoolActor).IsValid();
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CInitializeDollActorsAsync_003Ed__149))]
	private UniTask InitializeDollActorsAsync(DollActorInitializationContext context, int runVersion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeDollActorsAsync_003Ed__149 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.context = context;
		obj.runVersion = runVersion;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeDollActorsAsync_003Ed__149>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool ProcessDollSequenceJob(DollActorInitializationContext context, int runVersion)
	{
		if (context.SequenceJobs.Count == 0 && !context.PendingLightState.HasValue)
		{
			return true;
		}
		DollGrabModel instance = DollGrabModel.Instance;
		instance.EnsureDollGrabSequencesLoaded();
		if (!IsDollActorInitializationCurrent(context, runVersion))
		{
			return false;
		}
		if (context.SequenceJobs.Count > 0 && context.SequenceWaitTime.Elapsed.TotalSeconds >= 30.0)
		{
			FailDollActorInitialization(context, "Sequence加载超时");
			return false;
		}
		if (context.SequenceJobs.Count == 0 && context.IsLightSequenceInitialized && context.PendingLightState.HasValue)
		{
			EDollGrabMachineLightGroupState value = context.PendingLightState.Value;
			int lightStateRequestVersion = context.LightStateRequestVersion;
			if (instance.LightGroupSequenceMap.TryGetValue(value, out ULevelSequence value2) && ((UnrealObject)value2).IsValid())
			{
				bool flag = ApplyLightSequence(context.LightSequenceActor, value2, context, runVersion);
				if (!IsDollActorInitializationCurrent(context, runVersion))
				{
					return false;
				}
				if (lightStateRequestVersion == context.LightStateRequestVersion)
				{
					ClearDollLightState(context);
				}
				if (!flag)
				{
					Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 灯光状态应用失败", new ReadOnlySpan<(string, object)>(("State", (object)value)));
				}
				return true;
			}
			bool flag2 = instance.HasLightSequenceLoadFailed(value);
			bool flag3 = context.PendingLightWaitTime.Elapsed.TotalSeconds >= 30.0;
			if (flag2 | flag3)
			{
				ClearDollLightState(context);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("State", value);
				buffer[1] = ("TimedOut", flag3);
				instance2.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 灯光状态资源加载失败或超时", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		for (int i = 0; i < context.SequenceJobs.Count; i++)
		{
			if (context.SequenceJobs[i] == EDollSequenceInitializationJob.Light)
			{
				EDollGrabMachineLightGroupState eDollGrabMachineLightGroupState = EDollGrabMachineLightGroupState.Normal;
				SceneItemStateComponent? stateComp = StateComp;
				if (stateComp != null && stateComp.State == SceneItemStateComponent.ESceneItemState.Completed)
				{
					eDollGrabMachineLightGroupState = EDollGrabMachineLightGroupState.Complete;
				}
				if (context.PendingLightState.HasValue && eDollGrabMachineLightGroupState != EDollGrabMachineLightGroupState.Complete)
				{
					eDollGrabMachineLightGroupState = context.PendingLightState.Value;
				}
				ULevelSequence val = null;
				ULevelSequence value4;
				if (instance.LightGroupSequenceMap.TryGetValue(eDollGrabMachineLightGroupState, out ULevelSequence value3) && ((UnrealObject)value3).IsValid())
				{
					val = value3;
				}
				else if (eDollGrabMachineLightGroupState == EDollGrabMachineLightGroupState.Complete && instance.LightGroupSequenceMap.TryGetValue(EDollGrabMachineLightGroupState.Normal, out value4) && ((UnrealObject)value4).IsValid())
				{
					val = value4;
				}
				if (val == null)
				{
					bool flag4 = instance.HasLightSequenceLoadFailed(eDollGrabMachineLightGroupState);
					bool flag5 = instance.HasLightSequenceLoadFailed(EDollGrabMachineLightGroupState.Normal);
					if (flag4 && ((eDollGrabMachineLightGroupState != EDollGrabMachineLightGroupState.Complete) | flag5))
					{
						FailDollActorInitialization(context, "灯光Sequence加载失败");
						return false;
					}
					continue;
				}
				int lightStateRequestVersion2 = context.LightStateRequestVersion;
				bool flag6 = InitLightSequence(context, runVersion, val);
				if (!IsDollActorInitializationCurrent(context, runVersion))
				{
					return false;
				}
				if (!flag6)
				{
					FailDollActorInitialization(context, "灯光Sequence");
					return false;
				}
				if (lightStateRequestVersion2 == context.LightStateRequestVersion)
				{
					ClearDollLightState(context);
				}
			}
			else
			{
				ULevelSequence? dollGrabClawSequence = instance.DollGrabClawSequence;
				if (dollGrabClawSequence == null || !((UnrealObject)dollGrabClawSequence).IsValid())
				{
					if (instance.HasClawSequenceLoadFailed())
					{
						FailDollActorInitialization(context, "钩爪Sequence加载失败");
						return false;
					}
					continue;
				}
				if (ClawStateController == null)
				{
					FailDollActorInitialization(context, "钩爪状态控制器");
					return false;
				}
				bool flag7 = ClawStateController.Init();
				if (!IsDollActorInitializationCurrent(context, runVersion))
				{
					return false;
				}
				if (!flag7)
				{
					FailDollActorInitialization(context, "钩爪Sequence");
					return false;
				}
			}
			context.SequenceJobs.RemoveAt(i);
			if (context.SequenceJobs.Count == 0)
			{
				context.SequenceWaitTime.Stop();
			}
			return true;
		}
		return true;
	}

	private bool InitLightSequence(DollActorInitializationContext context, int runVersion, ULevelSequence sequence)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		context.IsLightSequenceInitializing = true;
		AKuroLevelSequenceActor val = null;
		try
		{
			val = ActorSystem.Instance.Get<AKuroLevelSequenceActor>(AKuroLevelSequenceActor.StaticClass(), ActorTransform, (AActor)null, false);
			if (!IsDollActorInitializationCurrent(context, runVersion) || val == null || !((UnrealObject)val).IsValid())
			{
				return false;
			}
			context.LightSequenceActor = val;
			LightGroupSequenceActor = val;
			if (!ApplyLightSequence(val, sequence, context, runVersion) || !IsDollActorInitializationCurrent(context, runVersion))
			{
				return false;
			}
			context.IsLightSequenceInitialized = true;
			return true;
		}
		finally
		{
			context.IsLightSequenceInitializing = false;
			if (!context.IsLightSequenceInitialized || context != ActorInitializationContext)
			{
				context.LightSequenceActor = null;
				if (LightGroupSequenceActor == val)
				{
					LightGroupSequenceActor = null;
				}
				if (val != null && ((UnrealObject)val).IsValid())
				{
					ActorSystem.Instance.Put("DollGrab.InitLightSequence.Cancel", (AActor)(object)val, (TClearFunction)null);
				}
			}
		}
	}

	private bool ApplyLightSequence(AKuroLevelSequenceActor director, ULevelSequence sequence, DollActorInitializationContext context, int runVersion)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDollActorInitializationCurrent(context, runVersion) || !((UnrealObject)director).IsValid() || !((UnrealObject)sequence).IsValid())
		{
			return false;
		}
		context.IsApplyingLightState = true;
		try
		{
			ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)director).SequencePlayer;
			if (sequencePlayer != null && ((UMovieSceneSequencePlayer)sequencePlayer).IsPlaying())
			{
				((UMovieSceneSequencePlayer)((ALevelSequenceActor)director).SequencePlayer).Stop();
			}
			if (!IsDollActorInitializationCurrent(context, runVersion) || !((UnrealObject)director).IsValid())
			{
				return false;
			}
			((ALevelSequenceActor)director).SetSequence(sequence);
			if (!IsDollActorInitializationCurrent(context, runVersion) || !((UnrealObject)director).IsValid())
			{
				return false;
			}
			TArray<AActor> val = new TArray<AActor>();
			foreach (AActor item in LightActorGroup)
			{
				if (!((UnrealObject)item).IsValid() || item.Tags.Num() == 0)
				{
					return false;
				}
				val.Add(item);
				((ALevelSequenceActor)director).SetBindingByTag(item.Tags.Get(0), ref val, false, false);
				val.Empty(true);
				if (!IsDollActorInitializationCurrent(context, runVersion) || !((UnrealObject)director).IsValid())
				{
					return false;
				}
			}
			ULevelSequencePlayer sequencePlayer2 = ((ALevelSequenceActor)director).SequencePlayer;
			if (sequencePlayer2 == null || !((UnrealObject)sequencePlayer2).IsValid())
			{
				return false;
			}
			((UMovieSceneSequencePlayer)((ALevelSequenceActor)director).SequencePlayer).Play();
			return IsDollActorInitializationCurrent(context, runVersion) && ((UnrealObject)director).IsValid();
		}
		finally
		{
			context.IsApplyingLightState = false;
			if (context != ActorInitializationContext && !context.IsLightSequenceInitializing && context.LightSequenceActor == director)
			{
				context.LightSequenceActor = null;
				if (((UnrealObject)director).IsValid())
				{
					ActorSystem.Instance.Put("DollGrab.ApplyLightSequence.Cancel", (AActor)(object)director, (TClearFunction)null);
				}
			}
		}
	}

	private void FailDollActorInitialization(DollActorInitializationContext context, string actorType)
	{
		context.HasFailed = true;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ActorType", actorType);
		buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
		instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] Actor初始化未完成", (ReadOnlySpan<(string, object)>)buffer);
	}

	private bool InitBoundaryTrigger(AActor triggerActor)
	{
		if (!((UnrealObject)triggerActor).IsValid())
		{
			return false;
		}
		if (!BoundaryTriggerActorList.Contains(triggerActor))
		{
			BoundaryTriggerActorList.Add(triggerActor);
		}
		triggerActor.SetActorEnableCollision(false);
		return true;
	}

	private bool InitConveyorActor(BP_DollGrabMahcineConveyorBelt_C conveyorActor, DollActorInitializationContext context, int runVersion)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)conveyorActor).IsValid())
		{
			return false;
		}
		if (!ConveyorBeltActorList.Contains(conveyorActor))
		{
			ConveyorBeltActorList.Add(conveyorActor);
		}
		((AKuroSplineConveyorBelt)conveyorActor).ConveyorSpeed = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带移动速度 ?? 0f;
		((AKuroSplineConveyorBelt)conveyorActor).ConveyorAdsorbDistance = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带吸附距离 ?? 0f;
		((AKuroSplineConveyorBelt)conveyorActor).ConveyorAdsorbSpeed = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带吸附速度 ?? 0f;
		((AKuroSplineConveyorBelt)conveyorActor).SetConveyorTriggerZScale(DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带TriggerZ轴缩放值 ?? 0f);
		if (!IsDollActorInitializationCurrent(context, runVersion) || !((UnrealObject)conveyorActor).IsValid())
		{
			return false;
		}
		UActorComponent componentByClass = ((AActor)conveyorActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		UStaticMeshComponent val = (UStaticMeshComponent)(object)((componentByClass is UStaticMeshComponent) ? componentByClass : null);
		if (val != null)
		{
			((UPrimitiveComponent)val).SetCollisionResponseToAllChannels((ECollisionResponse)0);
			if (!IsDollActorInitializationCurrent(context, runVersion) || !((UnrealObject)val).IsValid())
			{
				return false;
			}
			((UPrimitiveComponent)val).SetCollisionResponseToChannel((ECollisionChannel)5, (ECollisionResponse)1);
		}
		return true;
	}

	private void PauseDollActorInitialization()
	{
		AreDollActorsInitializedInternal = false;
		if (ActorInitializationContext != null)
		{
			ActorInitializationContext.RunVersion = ++ActorInitializationRunSerial;
			ActorInitializationContext.IsRunning = false;
			ActorInitializationContext.SequenceWaitTime.Stop();
			ActorInitializationContext.PendingLightWaitTime.Stop();
		}
	}

	private void ResumeDollActorInitialization()
	{
		DollActorInitializationContext actorInitializationContext = ActorInitializationContext;
		if (actorInitializationContext == null)
		{
			return;
		}
		SceneItemActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.GetIsSceneInteractionLoadCompleted())
		{
			if (ActorComp.GetReferenceActor("ItemsPool") != actorInitializationContext.ItemPoolActor)
			{
				OnSceneInteractionLoadCompleted();
			}
			else
			{
				StartDollActorInitialization();
			}
		}
	}

	private void ClearDollVisibilityRequests()
	{
		DollActorInitializationContext actorInitializationContext = ActorInitializationContext;
		if (actorInitializationContext != null)
		{
			actorInitializationContext.PendingVisibilityActors.Clear();
			actorInitializationContext.PendingVisibilityActorSet.Clear();
			actorInitializationContext.VisibilityIndex = 0;
		}
	}

	private void ResetDollActorInitialization()
	{
		PauseDollActorInitialization();
		DollActorInitializationContext actorInitializationContext = ActorInitializationContext;
		ActorInitializationContext = null;
		LightGroupSequenceActor = null;
		AKuroLevelSequenceActor val = null;
		if (actorInitializationContext != null && !actorInitializationContext.IsLightSequenceInitializing && !actorInitializationContext.IsApplyingLightState)
		{
			val = actorInitializationContext.LightSequenceActor;
			actorInitializationContext.LightSequenceActor = null;
		}
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			BP_DollActor_C? itemActor = value.ItemActor;
			if (itemActor != null && ((UnrealObject)itemActor).IsValid())
			{
				value.ItemActor.OnBeginPlay.Remove(OnDollActorBeginPlay);
			}
		}
		DollItemMap.Clear();
		GrabbedItemList.Clear();
		LeaveDollCountInternal = 0;
		ConveyorBeltActorList.Clear();
		BoundaryTriggerActorList.Clear();
		TeleportTriggerActorList.Clear();
		TeleportTargetLocationList.Clear();
		EndlessSpawnPoints.Clear();
		EndlessAvailableSpawnPoints.Clear();
		EndlessAvailableSpawnPointsMap.Clear();
		ClawActor = null;
		ClawRootCtrlActor = null;
		ClawChainActor = null;
		RoofActor = null;
		DissolveActor = null;
		DropTriggerActor = null;
		DollItemPoolActor = null;
		ConveyorBeltMeshBpActor = null;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			ActorSystem.Instance.Put("DollGrab.ResetLightSequence", (AActor)(object)val, (TClearFunction)null);
		}
	}

	private void ToggleEnableDollItemActor(BP_DollActor_C dollActor, bool toggleVisibility, bool togglePhysics, bool toggleIdleAnim)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ActorInitializationContext?.PendingVisibilityActorSet.Remove(dollActor);
		AActor dollItemPoolActor = DollItemPoolActor;
		dollActor.SetVisible(toggleVisibility, togglePhysics);
		if (!togglePhysics && dollItemPoolActor == DollItemPoolActor && dollItemPoolActor != null && ((UnrealObject)dollItemPoolActor).IsValid() && ((UnrealObject)dollActor).IsValid())
		{
			((AActor)dollActor).K2_AttachToActor(dollItemPoolActor, FName.op_Implicit((string)null), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
		}
		if (toggleIdleAnim)
		{
			dollActor.TogglePlayIdleAnim(toggleIdleAnim);
		}
	}

	private void OnTeleportTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (overlappedActor == null || otherActor == null || !(otherActor is BP_DollActor_C bP_DollActor_C))
		{
			return;
		}
		DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
		if (value != null)
		{
			int num = TeleportTriggerActorList.IndexOf(overlappedActor);
			if (num != -1 && TeleportTargetLocationList.Count > num)
			{
				FHitResult val = null;
				((AActor)bP_DollActor_C).D_K2_SetActorLocation(TeleportTargetLocationList[num], false, ref val, true);
			}
		}
	}

	private void EnableConveyorBelt(bool enable)
	{
		if (ConveyorBeltActorList.Count == 0)
		{
			return;
		}
		foreach (BP_DollGrabMahcineConveyorBelt_C conveyorBeltActor in ConveyorBeltActorList)
		{
			((AKuroSplineConveyorBelt)conveyorBeltActor).ToggleEnableConveyorBelt(enable);
		}
		if (ConveyorBeltMeshBpActor != null)
		{
			ConveyorBeltMeshBpActor.RunningSpeed = (enable ? 1 : 0);
		}
		if (enable)
		{
			ConveyorBeltEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_conveyor_belt_loop");
		}
		else if (ConveyorBeltEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(ConveyorBeltEventHandle, (EAudioActionType)0, (Nullable)null);
			ConveyorBeltEventHandle = -1;
		}
		DollGrabModel.Instance.ToggleCancelShadowCache(enable);
	}

	private bool InitEndlessSpawnPoint(AActor spawnPoint, DollActorInitializationContext context, int runVersion)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)spawnPoint).IsValid())
		{
			return false;
		}
		FVectorDouble value = spawnPoint.D_K2_GetActorLocation();
		if (!IsDollActorInitializationCurrent(context, runVersion))
		{
			return false;
		}
		EndlessSpawnPoints[spawnPoint] = value;
		if (!EndlessAvailableSpawnPoints.Contains(spawnPoint))
		{
			EndlessAvailableSpawnPoints.Add(spawnPoint);
		}
		if (!EndlessAvailableSpawnPointsMap.ContainsKey(spawnPoint))
		{
			EndlessAvailableSpawnPointsMap[spawnPoint] = new HashSet<AActor>();
		}
		spawnPoint.SetActorEnableCollision(false);
		return true;
	}

	private void OnEndlessSpawnPointActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null && (ClawStateController.CheckActorInClawPart(otherActor) || otherActor is BP_DollActor_C))
		{
			EndlessAvailableSpawnPointsMap[overlappedActor].Add(otherActor);
			EndlessAvailableSpawnPoints.Remove(overlappedActor);
		}
	}

	private void OnEndlessSpawnPointActorEndOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null)
		{
			if (ClawStateController.CheckActorInClawPart(otherActor) || otherActor is BP_DollActor_C)
			{
				EndlessAvailableSpawnPointsMap[overlappedActor].Remove(otherActor);
			}
			if (!EndlessAvailableSpawnPoints.Contains(overlappedActor) && EndlessAvailableSpawnPointsMap[overlappedActor].Count == 0)
			{
				EndlessAvailableSpawnPoints.Add(overlappedActor);
			}
		}
	}

	private void OnEndlessDollGrabResponse(DollGrabMachineItem itemInfo, bool isTimeBall)
	{
		if (itemInfo.EndlessScore > 0)
		{
			EndlessRewardData.CurrentScore += itemInfo.EndlessScore;
			EventSystem.Instance.Emit(EEventName.OnDollGrabMachineEndlessScoreChanged, EndlessRewardData.CurrentScore, itemInfo.EndlessScore);
		}
		int randomItem = MathUtils.Instance.GetRandomItem<int>((IReadOnlyList<int>)EndlessIdleItemIdList);
		EndlessIdleItemPool.TryGetValue(randomItem, out DollGrabMachineItem value);
		if (value != null)
		{
			if (IsDropRefreshTime)
			{
				SpawnEndlessDollItemActor(value);
				IsDropRefreshTime = false;
				StartEndlessDropTimer();
			}
			else
			{
				PendingDropItemInfoList.Add(value);
			}
			EndlessIdleItemPool.Remove(randomItem);
			EndlessIdleItemIdList.Remove(randomItem);
			EndlessIdleItemPool[itemInfo.ItemId] = itemInfo;
			EndlessIdleItemIdList.Add(itemInfo.ItemId);
			DollItemMap.Remove(itemInfo.ItemId);
			DollItemMap[randomItem] = value;
		}
	}

	private void SpawnEndlessDollItemActor(DollGrabMachineItem itemInfo)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		AActor randomItem = MathUtils.Instance.GetRandomItem<AActor>((IReadOnlyList<AActor>)EndlessAvailableSpawnPoints);
		if (randomItem == null || !EndlessSpawnPoints.TryGetValue(randomItem, out var value))
		{
			return;
		}
		FTransformDouble val = new FTransformDouble();
		val.SetLocation(ref value);
		if (itemInfo.ItemActor == null)
		{
			UClass val2 = ResourceSystem.Instance.Load<UClass>(itemInfo.ItemBpPath, "js_undefined");
			if (val2 == null || !(ActorSystem.Instance.Spawn(val2.ClassStackOnlyPtr, val, ActorComp.Owner) is BP_DollActor_C bP_DollActor_C) || !((UnrealObject)bP_DollActor_C).IsValid())
			{
				return;
			}
			itemInfo.ItemActor = bP_DollActor_C;
			bP_DollActor_C.Id = itemInfo.ItemId;
			((AActor)bP_DollActor_C).K2_AttachToActor(DollItemPoolActor, FName.op_Implicit((string)null), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
		}
		else
		{
			FHitResult val3 = null;
			((AActor)itemInfo.ItemActor).D_K2_SetActorLocation(value, false, ref val3, true);
		}
		if (RestoreDollCollisionProfile(itemInfo.ItemActor, out var _))
		{
			itemInfo.ItemActor.PlaySpawnEffect();
			ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: true, toggleIdleAnim: true);
		}
	}

	private void StartEndlessDropTimer()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (EndlessDropTimer != null || RefreshIntervalCurve == null)
		{
			return;
		}
		float floatValue = RefreshIntervalCurve.GetFloatValue(EndlessElapsedTime * 0.001f);
		TTimerAction val = (float delta) =>
		{
			IsDropRefreshTime = true;
			EndlessDropTimer = null;
			if (PendingDropItemInfoList.Count > 0)
			{
				DollGrabMachineItem itemInfo = ListExtensions.Shift<DollGrabMachineItem>((IList<DollGrabMachineItem>)PendingDropItemInfoList);
				SpawnEndlessDollItemActor(itemInfo);
				IsDropRefreshTime = false;
				StartEndlessDropTimer();
			}
		};
		if (floatValue <= 0f)
		{
			val.Invoke(0f);
		}
		else
		{
			EndlessDropTimer = TimerSystem.Instance.Delay(val, floatValue * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RevertEndlessStartItem()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEndlessModeInternal)
		{
			return;
		}
		FHitResult val = null;
		List<int> list = new List<int>();
		FTransformDouble actorTransform;
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (value.IsEndlessStartItem)
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
				if (value.OriginLocation != null)
				{
					BP_DollActor_C? itemActor = value.ItemActor;
					actorTransform = ActorComp.ActorTransform;
					FVectorDouble val2 = value.OriginLocation.ToUeVector(false);
					((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				}
				if (value.OriginRotation != null)
				{
					((AActor)value.ItemActor).K2_SetActorRotation(value.OriginRotation.ToUeRotator(), false);
				}
			}
			else
			{
				if (value.ItemActor != null)
				{
					ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
				}
				EndlessIdleItemPool[value.ItemId] = value;
				EndlessIdleItemIdList.Add(value.ItemId);
				list.Add(value.ItemId);
			}
		}
		foreach (int item in list)
		{
			DollItemMap.Remove(item);
		}
		list.Clear();
		foreach (DollGrabMachineItem value2 in EndlessIdleItemPool.Values)
		{
			if (value2.IsEndlessStartItem)
			{
				ToggleEnableDollItemActor(value2.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
				BP_DollActor_C? itemActor2 = value2.ItemActor;
				actorTransform = ActorComp.ActorTransform;
				FVectorDouble val2 = value2.OriginLocation.ToUeVector(false);
				((AActor)itemActor2).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				if (value2.OriginRotation != null)
				{
					((AActor)value2.ItemActor).K2_SetActorRotation(value2.OriginRotation.ToUeRotator(), false);
				}
				DollItemMap[value2.ItemId] = value2;
				EndlessIdleItemIdList.Remove(value2.ItemId);
				list.Add(value2.ItemId);
			}
		}
		foreach (int item2 in list)
		{
			EndlessIdleItemPool.Remove(item2);
		}
	}

	private void StartEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.StartAudio();
		}
	}

	private void StopEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.StopAudio();
		}
	}

	private void PauseEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.PauseAudio();
		}
		if (AkEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)1, (Nullable)null);
		}
	}

	private void ResumeEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.ResumeAudio();
		}
		if (AkEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)2, (Nullable)null);
		}
	}

	private void StartGameplayAudio()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMachineActive || string.IsNullOrEmpty(AkEvent))
		{
			return;
		}
		if (AkEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)0, (Nullable)null);
		}
		AkEventHandle = AudioSystem.Instance.PostEvent(AkEvent, ActorComp.Owner, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0 && IsMachineActive)
				{
					StartGameplayAudio();
				}
			}
		});
	}

	public void StartDissolve()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		if (DissolveActor == null || DissolveRadius <= 0f || DissolvePerSecond <= 0f || DissolveActor.DissolveRadius >= DissolveRadius || DissolveStartTimer != null)
		{
			return;
		}
		if (DissolveCloseTimer != null)
		{
			TimerSystem.Instance.Remove(DissolveCloseTimer);
			DissolveCloseTimer = null;
		}
		DissolveStartTimer = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			if (DissolveProgress >= DissolveRadius)
			{
				TimerSystem.Instance.Remove(DissolveStartTimer);
				DissolveStartTimer = null;
			}
			else
			{
				DissolveProgress += delta * DissolvePerSecond;
				DissolveProgress = Math.Min(DissolveProgress, DissolveRadius);
				DissolveActor.DissolveRadius = DissolveProgress;
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
		RoofDissolveEventHandle = AudioSystem.Instance.PostEvent("play_interact_crane_game_roof_melting");
		if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]))
		{
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]);
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		FormationDataController.Instance.AddPlayerTag(playerId, GameplayTagDefine.EGameplayTagId["系统.功能.休闲待机.禁用休闲待机"]);
		SwitchLightGroup(EDollGrabMachineLightGroupState.BeforePlay);
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (value.AddTime.HasValue && value.AddTime > 0f)
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
			}
		}
	}

	public void StopDissolve()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		if (DissolveActor == null || DissolveRadius <= 0f || DissolvePerSecond <= 0f || DissolveActor.DissolveRadius <= 0f || DissolveCloseTimer != null)
		{
			return;
		}
		if (DissolveStartTimer != null)
		{
			DissolveStartTimer.Remove();
			DissolveStartTimer = null;
		}
		DissolveCloseTimer = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			if (DissolveProgress <= 0f)
			{
				TimerSystem.Instance.Remove(DissolveCloseTimer);
				DissolveCloseTimer = null;
			}
			else
			{
				DissolveProgress -= delta * DissolvePerSecond;
				DissolveProgress = Math.Max(DissolveProgress, 0f);
				DissolveActor.DissolveRadius = DissolveProgress;
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
		if (RoofDissolveEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(RoofDissolveEventHandle, (EAudioActionType)0, (Nullable)null);
			RoofDissolveEventHandle = -1;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]))
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]);
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		FormationDataController.Instance.RemovePlayerTag(playerId, GameplayTagDefine.EGameplayTagId["系统.功能.休闲待机.禁用休闲待机"]);
		if (StateComp != null && StateComp.State != SceneItemStateComponent.ESceneItemState.Completed)
		{
			SwitchLightGroup(EDollGrabMachineLightGroupState.Normal);
			if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
			}
		}
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (value.AddTime.HasValue && value.AddTime > 0f)
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			}
		}
	}

	public void PauseDollGrabMachine()
	{
		if (!IsActiveInternal)
		{
			return;
		}
		IsActiveInternal = false;
		IsPauseInternal = true;
		foreach (BP_DollGrabMahcineConveyorBelt_C conveyorBeltActor in ConveyorBeltActorList)
		{
			((AKuroSplineConveyorBelt)conveyorBeltActor).ToggleEnableConveyorBelt(false);
		}
		if (ConveyorBeltEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(ConveyorBeltEventHandle, (EAudioActionType)0, (Nullable)null);
			ConveyorBeltEventHandle = -1;
		}
		if (ClawStateController?.CurrentState != null)
		{
			ClawStateController.CurrentState.Pause();
		}
		foreach (DollGrabMachineItem itemInfo in DollItemMap.Values)
		{
			if (itemInfo.ItemActor != null && !GrabbedItemList.Contains(itemInfo.ItemId) && PendingDropItemInfoList.Find((DollGrabMachineItem item) => item.ItemId == itemInfo.ItemId) == null)
			{
				ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
			}
		}
		if (EndlessDropTimer != null && EndlessDropTimer.Valid())
		{
			EndlessDropTimer.Pause();
		}
		PauseEndlessAudioState();
	}

	public void ResumeDollGrabMachine()
	{
		IsActiveInternal = true;
		IsPauseInternal = false;
		foreach (BP_DollGrabMahcineConveyorBelt_C conveyorBeltActor in ConveyorBeltActorList)
		{
			((AKuroSplineConveyorBelt)conveyorBeltActor).ToggleEnableConveyorBelt(true);
		}
		if (ConveyorBeltEventHandle <= 0)
		{
			ConveyorBeltEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_conveyor_belt_loop");
		}
		if (ClawStateController?.CurrentState != null)
		{
			ClawStateController.CurrentState.Resume();
		}
		foreach (DollGrabMachineItem itemInfo in DollItemMap.Values)
		{
			if (itemInfo.ItemActor != null && !GrabbedItemList.Contains(itemInfo.ItemId) && PendingDropItemInfoList.Find((DollGrabMachineItem item) => item.ItemId == itemInfo.ItemId) == null)
			{
				ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: true, toggleIdleAnim: true);
			}
		}
		if (IsCacheCheckTouchAction)
		{
			CheckTouchGetItemInClawTrigger();
			IsCacheCheckTouchAction = false;
		}
		if (EndlessDropTimer != null && EndlessDropTimer.Valid())
		{
			EndlessDropTimer.Resume();
		}
		ResumeEndlessAudioState();
	}

	private void OnBoundaryTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (overlappedActor != null && otherActor != null && otherActor is BP_DollActor_C bP_DollActor_C)
		{
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null)
			{
				FTransformDouble actorTransform = ActorComp.ActorTransform;
				FVectorDouble val = value.OriginLocation.ToUeVector(false);
				FVectorDouble val2 = actorTransform.TransformPosition(ref val);
				val2.Z += 200.0;
				value.ItemActor.ResetPhysics();
				FHitResult val3 = null;
				((AActor)value.ItemActor).D_K2_SetActorLocation(val2, false, ref val3, true);
			}
		}
	}

	public void SwitchLightGroup(EDollGrabMachineLightGroupState state)
	{
		DollActorInitializationContext actorInitializationContext = ActorInitializationContext;
		if (actorInitializationContext == null || actorInitializationContext.HasFailed || !((EntityComponent)this).Valid)
		{
			return;
		}
		if (actorInitializationContext.IsLightSequenceInitialized && !actorInitializationContext.IsRunning && !actorInitializationContext.IsApplyingLightState)
		{
			SceneItemActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.GetIsSceneInteractionLoadCompleted())
			{
				if (!DollGrabModel.Instance.LightGroupSequenceMap.TryGetValue(state, out ULevelSequence value) || !((UnrealObject)value).IsValid())
				{
					if (!DollGrabModel.Instance.HasLightSequenceLoadFailed(state))
					{
						QueueDollLightState(actorInitializationContext, state);
						StartDollActorInitialization();
					}
					return;
				}
				int runVersion = actorInitializationContext.RunVersion;
				if (!ApplyLightSequence(actorInitializationContext.LightSequenceActor, value, actorInitializationContext, runVersion) && IsDollActorInitializationCurrent(actorInitializationContext, runVersion))
				{
					Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] 灯光状态应用失败", new ReadOnlySpan<(string, object)>(("State", (object)state)));
				}
				if (actorInitializationContext.PendingLightState.HasValue && actorInitializationContext == ActorInitializationContext)
				{
					StartDollActorInitialization();
				}
				return;
			}
		}
		QueueDollLightState(actorInitializationContext, state);
		if (!actorInitializationContext.IsApplyingLightState && !actorInitializationContext.IsLightSequenceInitializing)
		{
			StartDollActorInitialization();
		}
	}

	private void QueueDollLightState(DollActorInitializationContext context, EDollGrabMachineLightGroupState state)
	{
		if (context.PendingLightState != state)
		{
			context.PendingLightState = state;
			context.LightStateRequestVersion++;
			context.PendingLightWaitTime.Restart();
			SceneItemActorComponent? actorComp = ActorComp;
			if (actorComp == null || !actorComp.GetIsSceneInteractionLoadCompleted())
			{
				context.PendingLightWaitTime.Stop();
			}
		}
	}

	private void ClearDollLightState(DollActorInitializationContext context)
	{
		context.PendingLightState = null;
		context.PendingLightWaitTime.Reset();
	}

	private void ResetEndlessRewardData(DollGrabStopResponse response)
	{
		EndlessRewardData.CurrentScore = response.SessionScore;
		EndlessRewardData.CurrentAccumulatedScore = response.AccumulatedScore;
		EndlessRewardData.HighestScore = response.HighScore;
		EndlessRewardData.IsFirstGetReward = false;
		if (EndlessRewardData.CurrentAccumulatedScore >= EndlessRewardData.TargetAccumulatedScore && !EndlessRewardData.IsFinalReward)
		{
			EndlessRewardData.IsFinalReward = true;
			EndlessRewardData.IsFirstGetReward = true;
		}
	}

	[AsyncStateMachine(typeof(_003CSetDollActorEndlessMaterial_003Ed__184))]
	private UniTask SetDollActorEndlessMaterial(DollGrabMachineItem itemInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetDollActorEndlessMaterial_003Ed__184 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemInfo = itemInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetDollActorEndlessMaterial_003Ed__184>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ToggleShowMainDollActor(bool toggle, bool canClear)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (MainDollActorItem != null)
		{
			if (toggle)
			{
				ToggleEnableDollItemActor(MainDollActorItem.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
				MainDollActorItem.ItemActor.TogglePlayShow(Toggle: true, DollGrabModel.Instance.DollGrabMachineGlobalConfig?.展示动画播放速率 ?? 1f);
			}
			else
			{
				FHitResult val = null;
				BP_DollActor_C? itemActor = MainDollActorItem.ItemActor;
				FTransformDouble actorTransform = ActorComp.ActorTransform;
				FVectorDouble val2 = MainDollActorItem.OriginLocation.ToUeVector(false);
				((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				MainDollActorItem.ItemActor.TogglePlayShow(Toggle: false, 1f);
				ToggleEnableDollItemActor(MainDollActorItem.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			}
			if (canClear)
			{
				MainDollActorItem = null;
			}
		}
	}

	private void OnDollActorBeginPlay(BP_DollActor_C? actor)
	{
		Log.Instance.Info((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineComp] OnDollActorBeginPlay", default(ReadOnlySpan<(string, object)>));
		if (actor == null || !((UnrealObject)actor).IsValid() || !((EntityComponent)this).Valid || IsActiveInternal)
		{
			return;
		}
		SceneItemStateComponent? stateComp = StateComp;
		if (stateComp == null || stateComp.State != SceneItemStateComponent.ESceneItemState.Completed)
		{
			if (GrabbedItemList.Contains(actor.Id))
			{
				ToggleEnableDollItemActor(actor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
				return;
			}
			QueueDollVisibilityInitialization(actor);
			StartDollActorInitialization();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemDollGrabMachineComponent sceneItemDollGrabMachineComponent = (SceneItemDollGrabMachineComponent)(object)componentTemplate;
		if (sceneItemDollGrabMachineComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawActor == null)
		{
			ClawActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawActor), "ClawActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawRootCtrlActor == null)
		{
			ClawRootCtrlActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawRootCtrlActor), "ClawRootCtrlActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawChainActor == null)
		{
			ClawChainActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawChainActor), "ClawChainActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DropTriggerActor == null)
		{
			DropTriggerActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DropTriggerActor), "DropTriggerActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DollItemPoolActor == null)
		{
			DollItemPoolActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DollItemPoolActor), "DollItemPoolActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.TeleportTriggerActorList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TeleportTriggerActorList), "TeleportTriggerActorList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.TeleportTargetLocationList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TeleportTargetLocationList), "TeleportTargetLocationList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ConveyorBeltActorList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConveyorBeltActorList), "ConveyorBeltActorList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ConveyorBeltMeshBpActor == null)
		{
			ConveyorBeltMeshBpActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConveyorBeltMeshBpActor), "ConveyorBeltMeshBpActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DissolveActor == null)
		{
			DissolveActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DissolveActor), "DissolveActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.BoundaryTriggerActorList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoundaryTriggerActorList), "BoundaryTriggerActorList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.RoofActor == null)
		{
			RoofActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoofActor), "RoofActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.LightActorGroup == null)
		{
			LightActorGroup = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LightActorGroup), "LightActorGroup"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawStateController == null)
		{
			ClawStateController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawStateController), "ClawStateController"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawMoveDirectionInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawMoveDirectionInternal), "ClawMoveDirectionInternal"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DollItemMap == null)
		{
			DollItemMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DollItemMap), "DollItemMap"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.GrabbedItemList == null)
		{
			GrabbedItemList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GrabbedItemList), "GrabbedItemList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.GrabbingActorList == null)
		{
			GrabbingActorList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GrabbingActorList), "GrabbingActorList"))
		{
			return false;
		}
		LeaveDollCountInternal = sceneItemDollGrabMachineComponent.LeaveDollCountInternal;
		if (sceneItemDollGrabMachineComponent.CurrentDropItemListInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentDropItemListInternal), "CurrentDropItemListInternal"))
		{
			return false;
		}
		IsActiveInternal = sceneItemDollGrabMachineComponent.IsActiveInternal;
		IsPauseInternal = sceneItemDollGrabMachineComponent.IsPauseInternal;
		IsCacheCheckTouchAction = sceneItemDollGrabMachineComponent.IsCacheCheckTouchAction;
		AreDollCollisionsPreparedInternal = sceneItemDollGrabMachineComponent.AreDollCollisionsPreparedInternal;
		DollCollisionPreparationVersion = sceneItemDollGrabMachineComponent.DollCollisionPreparationVersion;
		if (sceneItemDollGrabMachineComponent.ChangedDollCollisionActors != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChangedDollCollisionActors), "ChangedDollCollisionActors"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ActorInitializationContext == null)
		{
			ActorInitializationContext = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorInitializationContext), "ActorInitializationContext"))
		{
			return false;
		}
		ActorInitializationRunSerial = sceneItemDollGrabMachineComponent.ActorInitializationRunSerial;
		AreDollActorsInitializedInternal = sceneItemDollGrabMachineComponent.AreDollActorsInitializedInternal;
		AkEvent = sceneItemDollGrabMachineComponent.AkEvent;
		AkEventHandle = sceneItemDollGrabMachineComponent.AkEventHandle;
		GrabEffectTransform = sceneItemDollGrabMachineComponent.GrabEffectTransform;
		ItemRotationDamping = sceneItemDollGrabMachineComponent.ItemRotationDamping;
		ItemMoveDamping = sceneItemDollGrabMachineComponent.ItemMoveDamping;
		if (sceneItemDollGrabMachineComponent.LightGroupSequenceActor == null)
		{
			LightGroupSequenceActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LightGroupSequenceActor), "LightGroupSequenceActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.MainDollActorItem == null)
		{
			MainDollActorItem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainDollActorItem), "MainDollActorItem"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DissolveStartTimer == null)
		{
			DissolveStartTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DissolveStartTimer), "DissolveStartTimer"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DissolveCloseTimer == null)
		{
			DissolveCloseTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DissolveCloseTimer), "DissolveCloseTimer"))
		{
			return false;
		}
		DissolvePerSecond = sceneItemDollGrabMachineComponent.DissolvePerSecond;
		DissolveProgress = sceneItemDollGrabMachineComponent.DissolveProgress;
		DissolveRadius = sceneItemDollGrabMachineComponent.DissolveRadius;
		IsEndlessModeInternal = sceneItemDollGrabMachineComponent.IsEndlessModeInternal;
		if (sceneItemDollGrabMachineComponent.EndlessSpawnPoints != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessSpawnPoints), "EndlessSpawnPoints"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessAvailableSpawnPoints != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessAvailableSpawnPoints), "EndlessAvailableSpawnPoints"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessAvailableSpawnPointsMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessAvailableSpawnPointsMap), "EndlessAvailableSpawnPointsMap"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessIdleItemPool != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessIdleItemPool), "EndlessIdleItemPool"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessIdleItemIdList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessIdleItemIdList), "EndlessIdleItemIdList"))
		{
			return false;
		}
		IsDropRefreshTime = sceneItemDollGrabMachineComponent.IsDropRefreshTime;
		if (sceneItemDollGrabMachineComponent.PendingDropItemInfoList == null)
		{
			PendingDropItemInfoList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingDropItemInfoList), "PendingDropItemInfoList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.RefreshIntervalCurve == null)
		{
			RefreshIntervalCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RefreshIntervalCurve), "RefreshIntervalCurve"))
		{
			return false;
		}
		EndlessElapsedTime = sceneItemDollGrabMachineComponent.EndlessElapsedTime;
		if (sceneItemDollGrabMachineComponent.EndlessDropTimer == null)
		{
			EndlessDropTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessDropTimer), "EndlessDropTimer"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessRewardDataInternal == null)
		{
			EndlessRewardDataInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessRewardDataInternal), "EndlessRewardDataInternal"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessAudioDataInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessAudioDataInternal), "EndlessAudioDataInternal"))
		{
			return false;
		}
		ConveyorBeltEventHandle = sceneItemDollGrabMachineComponent.ConveyorBeltEventHandle;
		RoofDissolveEventHandle = sceneItemDollGrabMachineComponent.RoofDissolveEventHandle;
		return true;
	}
}
