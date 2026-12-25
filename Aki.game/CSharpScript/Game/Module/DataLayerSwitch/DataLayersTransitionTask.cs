using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.SceneItem.RefCompController;
using CSharpScript.Game.Render;
using CSharpScript.Game.World.StepSequence;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;

namespace CSharpScript.Game.Module.DataLayerSwitch;

public class DataLayersTransitionTask : IStaticVariableResetter
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<bool> _003C_003E9__60_0;

		public static TTimerAction _003C_003E9__65_0;

		internal bool _003CCreatePlayerDriftChecker_003Eb__60_0()
		{
			return false;
		}

		internal void _003CTransitionPartClearCustomCullFlag_003Eb__65_0(float _)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.CustomCullFlag 0", (APlayerController)null);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		public DataLayersTransitionTask _003C_003E4__this;

		public UWorldPartitionStreamingSourceComponent voxelComp;

		public UWorldPartitionStreamingSourceComponent streamingComp;

		public bool hasDataLayers;

		public TArray<FName> dataLayerNameUeArray;

		public Func<bool> driftExceeded;

		public bool voxelDone;

		internal bool _003CTryWaitDataLayerStreaming_003Eb__0()
		{
			if (driftExceeded())
			{
				Log.Instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 等待DataLayer流送提前结束(玩家漂移)", new ReadOnlySpan<(string, object)>(("TaskId", (object)_003C_003E4__this.TaskId)));
				return true;
			}
			if (!voxelDone)
			{
				float num = 0f;
				voxelDone = voxelComp.IsStreamingCompletedForLayers2((TArray<FName>)null, false, _003C_003E4__this.WaitDataLayerStreamingRadius, false, ref num, false);
				if (!voxelDone)
				{
					return false;
				}
			}
			float num2 = 0f;
			return streamingComp.IsStreamingCompletedForLayers2(hasDataLayers ? dataLayerNameUeArray : null, false, _003C_003E4__this.WaitDataLayerStreamingRadius, false, ref num2, false);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass66_0
	{
		public Func<bool> driftExceeded;

		public DataLayersTransitionTask _003C_003E4__this;

		public UWorldPartitionSubsystem worldPartitionSubsystem;

		public FWorldPartitionStreamingQuerySource querySource;

		public bool ignoreQuerySource;

		internal bool _003CTransitionPartRenderAssetsCheck_003Eb__0()
		{
			if (driftExceeded())
			{
				Log.Instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 检查渲染资源提前结束(玩家漂移)", new ReadOnlySpan<(string, object)>(("TaskId", (object)_003C_003E4__this.TaskId)));
				return true;
			}
			bool flag = worldPartitionSubsystem.IsRenderAssetsStreamingCompleted(ref querySource, ignoreQuerySource, false, false);
			ignoreQuerySource = true;
			if (flag)
			{
				Log.Instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 检查渲染资源(完成)", new ReadOnlySpan<(string, object)>(("TaskId", (object)_003C_003E4__this.TaskId)));
			}
			return flag;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTransitionPartLoadDataLayer_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataLayersTransitionTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DataLayersTransitionTask dataLayersTransitionTask = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				HashSet<FName>? toActivateDataLayerNames = dataLayersTransitionTask.ToActivateDataLayerNames;
				if (toActivateDataLayerNames != null && toActivateDataLayerNames.Count > 0)
				{
					dataLayersTransitionTask.ChangeDataLayerState(dataLayersTransitionTask.ToActivateDataLayerNames, targetState: true);
					if (dataLayersTransitionTask.ShouldWaitDataLayersActivateFinish)
					{
						UniTask val2 = dataLayersTransitionTask.TryWaitDataLayerStreaming(dataLayersTransitionTask.ToActivateDataLayerNames, dataLayersTransitionTask.ShouldConsiderVoxelDuringWaitDataLayersActivateFinish, dataLayersTransitionTask.ShouldModifyBudgetDuringWaitDataLayerActivateFinish, dataLayersTransitionTask.TargetLoadModeDuringWaitDataLayerActivateFinish, dataLayersTransitionTask.MaxTimeForWaitDataLayerActivateFinish);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransitionPartLoadDataLayer_003Ed__61>(ref val, ref this);
							return;
						}
						goto IL_00b7;
					}
				}
				goto end_IL_000e;
				IL_00b7:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CTransitionPartLoadResources_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataLayersTransitionTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected Obj, but got Unknown
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Expected Obj, but got Unknown
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DataLayersTransitionTask dataLayersTransitionTask = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cc;
				}
				List<UniTask> list = new List<UniTask>();
				if (!dataLayersTransitionTask.MatDataForActivatingLoaded)
				{
					string? matPathForActivating = dataLayersTransitionTask.MatPathForActivating;
					if (matPathForActivating != null && matPathForActivating.Length > 0)
					{
						DataLayersTransitionTask dataLayersTransitionTask2 = dataLayersTransitionTask;
						string matPathForActivating2 = dataLayersTransitionTask.MatPathForActivating;
						UniTaskCompletionSource tcs = new UniTaskCompletionSource();
						dataLayersTransitionTask.StartTrackedResourceLoad<UKuroSceneMatModifyDataAsset>(matPathForActivating2, (Action<UKuroSceneMatModifyDataAsset?>)((UKuroSceneMatModifyDataAsset? asset) =>
						{
							dataLayersTransitionTask2.MatDataForActivatingLoaded = true;
							dataLayersTransitionTask2.MatDataForActivating = asset;
							tcs.TrySetResult();
						}));
						list.Add(tcs.Task);
					}
					else
					{
						dataLayersTransitionTask.MatDataForActivatingLoaded = true;
					}
				}
				if (!dataLayersTransitionTask.MatDataForDeactivatingLoaded)
				{
					string? matPathForDeactivating = dataLayersTransitionTask.MatPathForDeactivating;
					if (matPathForDeactivating != null && matPathForDeactivating.Length > 0)
					{
						DataLayersTransitionTask dataLayersTransitionTask3 = dataLayersTransitionTask;
						string matPathForDeactivating2 = dataLayersTransitionTask.MatPathForDeactivating;
						UniTaskCompletionSource tcs2 = new UniTaskCompletionSource();
						dataLayersTransitionTask.StartTrackedResourceLoad<UKuroSceneMatModifyDataAsset>(matPathForDeactivating2, (Action<UKuroSceneMatModifyDataAsset?>)((UKuroSceneMatModifyDataAsset? asset) =>
						{
							dataLayersTransitionTask3.MatDataForDeactivatingLoaded = true;
							dataLayersTransitionTask3.MatDataForDeactivating = asset;
							tcs2.TrySetResult();
						}));
						list.Add(tcs2.Task);
					}
					else
					{
						dataLayersTransitionTask.MatDataForDeactivatingLoaded = true;
					}
				}
				if (!dataLayersTransitionTask.SeqDataLoaded)
				{
					string? seqPath = dataLayersTransitionTask.SeqPath;
					if (seqPath != null && seqPath.Length > 0)
					{
						DataLayersTransitionTask dataLayersTransitionTask4 = dataLayersTransitionTask;
						string seqPath2 = dataLayersTransitionTask.SeqPath;
						UniTaskCompletionSource tcs3 = new UniTaskCompletionSource();
						dataLayersTransitionTask.StartTrackedResourceLoad<ULevelSequence>(seqPath2, (Action<ULevelSequence?>)((ULevelSequence? asset) =>
						{
							dataLayersTransitionTask4.SeqDataLoaded = true;
							dataLayersTransitionTask4.SeqData = asset;
							tcs3.TrySetResult();
						}));
						list.Add(tcs3.Task);
					}
					else
					{
						dataLayersTransitionTask.SeqDataLoaded = true;
					}
				}
				if (list.Count > 0)
				{
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransitionPartLoadResources_003Ed__51>(ref val, ref this);
						return;
					}
					goto IL_01cc;
				}
				goto end_IL_000e;
				IL_01cc:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CTransitionPartPlaySeqToBeforeModifyMatMark_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataLayersTransitionTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Expected Obj, but got Unknown
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DataLayersTransitionTask dataLayersTransitionTask = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015b;
				}
				ULevelSequence? seqData = dataLayersTransitionTask.SeqData;
				SimpleLevelSequenceActor actor;
				UniTaskCompletionSource tcs;
				if (seqData != null && ((UnrealObject)seqData).IsValid() && GameModeModel.Instance != null && TeleportModel.Instance != null && !TeleportModel.Instance.IsTeleport && !GameModeModel.Instance.Loading)
				{
					if (dataLayersTransitionTask.SimpleLevelSequenceActor == null)
					{
						dataLayersTransitionTask.SimpleLevelSequenceActor = new SimpleLevelSequenceActor(dataLayersTransitionTask.SeqData);
					}
					string? seqMarkBeforeModifyMat = dataLayersTransitionTask.SeqMarkBeforeModifyMat;
					if (seqMarkBeforeModifyMat != null && seqMarkBeforeModifyMat.Length > 0)
					{
						actor = dataLayersTransitionTask.SimpleLevelSequenceActor;
						string seqMarkBeforeModifyMat2 = dataLayersTransitionTask.SeqMarkBeforeModifyMat;
						tcs = new UniTaskCompletionSource();
						actor.AddOnPauseCallback(OnSeqCallback);
						actor.PlayToMark(seqMarkBeforeModifyMat2, null, null, new RefCompDefine.PlayRateStruct(1f, (EKuroEasingFuncType)0, 0f, 0f), jumpToEnd: false);
						UniTask task = tcs.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransitionPartPlaySeqToBeforeModifyMatMark_003Ed__56>(ref val, ref this);
							return;
						}
						goto IL_015b;
					}
				}
				goto end_IL_000e;
				IL_015b:
				val.GetResult();
				end_IL_000e:
				void OnSeqCallback()
				{
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_0023: Expected Obj, but got Unknown
					actor.ClearOnPausedCallback();
					TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						tcs.TrySetResult();
					}), (Stat)null, (string)null);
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
	private struct _003CTransitionPartPlaySeqToEnd_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataLayersTransitionTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DataLayersTransitionTask dataLayersTransitionTask = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				}
				ULevelSequence? seqData = dataLayersTransitionTask.SeqData;
				SimpleLevelSequenceActor actor;
				UniTaskCompletionSource tcs;
				if (seqData != null && ((UnrealObject)seqData).IsValid() && GameModeModel.Instance != null && TeleportModel.Instance != null && !TeleportModel.Instance.IsTeleport && !GameModeModel.Instance.Loading)
				{
					if (dataLayersTransitionTask.SimpleLevelSequenceActor == null)
					{
						dataLayersTransitionTask.SimpleLevelSequenceActor = new SimpleLevelSequenceActor(dataLayersTransitionTask.SeqData);
					}
					actor = dataLayersTransitionTask.SimpleLevelSequenceActor;
					tcs = new UniTaskCompletionSource();
					actor.AddOnStopCallback(OnSeqCallback);
					actor.PlayLoop(bReverse: false, 0, null, null, new RefCompDefine.PlayRateStruct(1f, (EKuroEasingFuncType)0, 0f, 0f));
					UniTask task = tcs.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransitionPartPlaySeqToEnd_003Ed__68>(ref val, ref this);
						return;
					}
					goto IL_0137;
				}
				goto end_IL_000e;
				IL_0137:
				val.GetResult();
				end_IL_000e:
				void OnSeqCallback(bool _)
				{
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_0023: Expected Obj, but got Unknown
					actor.ClearOnStopCallback();
					TimerSystem.Instance.Next((TTimerAction)((float num2) =>
					{
						tcs.TrySetResult();
					}), (Stat)null, (string)null);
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
	private struct _003CTransitionPartRenderAssetsCheck_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataLayersTransitionTask _003C_003E4__this;

		private _003C_003Ec__DisplayClass66_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Expected Obj, but got Unknown
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DataLayersTransitionTask dataLayersTransitionTask = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0291;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass66_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (dataLayersTransitionTask.ShouldCheckRenderAssets)
				{
					AWorldSettings val2 = UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings();
					if (val2 == null || !val2.bEnableWorldPartition)
					{
						GameModeModel.Instance.RenderAssetDone = true;
					}
					else
					{
						Nullable val3 = (Global.BaseCharacter?.CharacterActorComponent)?.ActorLocation;
						if (!val3.HasValue)
						{
							Log.Instance.Error((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 检查渲染资源时viewOrigin无效", new ReadOnlySpan<(string, object)>(("TaskId", (object)dataLayersTransitionTask.TaskId)));
							GameModeModel.Instance.RenderAssetDone = true;
						}
						else
						{
							_003C_003Ec__DisplayClass66_0 obj = _003C_003E8__1;
							UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
							obj.worldPartitionSubsystem = (UWorldPartitionSubsystem)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
							UWorldPartitionSubsystem val4 = _003C_003E8__1.worldPartitionSubsystem;
							if (val4 != null && ((UnrealObject)val4).IsValid())
							{
								Log.Instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 检查渲染资源(开始)", new ReadOnlySpan<(string, object)>(("TaskId", (object)dataLayersTransitionTask.TaskId)));
								GameModeModel.Instance.RenderAssetDone = false;
								_003C_003Ec__DisplayClass66_0 obj2 = _003C_003E8__1;
								FWorldPartitionStreamingQuerySource val5 = new FWorldPartitionStreamingQuerySource();
								FVectorDouble value = val3.Value;
								val5.Location = FVectorDouble.op_Implicit(ref value);
								val5.Radius = dataLayersTransitionTask.RenderAssetsCheckRadius;
								val5.bUseGridLoadingRange = false;
								val5.bEnableDataLayerTest = false;
								val5.bDataLayersOnly = false;
								val5.bSpatialQuery = true;
								obj2.querySource = val5;
								_003C_003E8__1.driftExceeded = dataLayersTransitionTask.CreatePlayerDriftChecker();
								_003C_003E8__1.ignoreQuerySource = false;
								UniTask val6 = dataLayersTransitionTask.PollWithTimeout("检查渲染资源", () =>
								{
									if (!_003C_003E8__1.driftExceeded())
									{
										bool flag = _003C_003E8__1.worldPartitionSubsystem.IsRenderAssetsStreamingCompleted(ref _003C_003E8__1.querySource, _003C_003E8__1.ignoreQuerySource, false, false);
										_003C_003E8__1.ignoreQuerySource = true;
										if (flag)
										{
											Log.Instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 检查渲染资源(完成)", new ReadOnlySpan<(string, object)>(("TaskId", (object)_003C_003E8__1._003C_003E4__this.TaskId)));
										}
										return flag;
									}
									Log.Instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 检查渲染资源提前结束(玩家漂移)", new ReadOnlySpan<(string, object)>(("TaskId", (object)_003C_003E8__1._003C_003E4__this.TaskId)));
									return true;
								}, 100, GlobalData.IsPlayInEditor ? 0f : dataLayersTransitionTask.WaitRenderAssetsTimeout);
								val = val6.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransitionPartRenderAssetsCheck_003Ed__66>(ref val, ref this);
									return;
								}
								goto IL_0291;
							}
							Log.Instance.Error((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 获取WorldPartitionSubsystem失败", new ReadOnlySpan<(string, object)>(("TaskId", (object)dataLayersTransitionTask.TaskId)));
							GameModeModel.Instance.RenderAssetDone = true;
						}
					}
				}
				goto end_IL_000e;
				IL_0291:
				val.GetResult();
				_003C_003E8__1.worldPartitionSubsystem.IsRenderAssetsStreamingCompleted(ref _003C_003E8__1.querySource, false, false, true);
				GameModeModel.Instance.RenderAssetDone = true;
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
	private struct _003CTransitionPartUnloadDataLayer_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataLayersTransitionTask _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DataLayersTransitionTask dataLayersTransitionTask = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				HashSet<FName>? toDeactivateDataLayerNames = dataLayersTransitionTask.ToDeactivateDataLayerNames;
				if (toDeactivateDataLayerNames != null && toDeactivateDataLayerNames.Count > 0)
				{
					dataLayersTransitionTask.ChangeDataLayerState(dataLayersTransitionTask.ToDeactivateDataLayerNames, targetState: false);
				}
				if (dataLayersTransitionTask.ShouldWaitDataLayersDeactivateFinish)
				{
					UniTask val2 = dataLayersTransitionTask.TryWaitDataLayerStreaming(null, dataLayersTransitionTask.ShouldConsiderVoxelDuringWaitDataLayersDeactivateFinish, dataLayersTransitionTask.ShouldModifyBudgetDuringWaitDataLayerDeactivateFinish, dataLayersTransitionTask.TargetLoadModeDuringWaitDataLayerDeactivateFinish, dataLayersTransitionTask.MaxTimeForWaitDataLayerDeactivateFinish);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTransitionPartUnloadDataLayer_003Ed__63>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				goto end_IL_000e;
				IL_00aa:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CTryWaitDataLayerStreaming_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataLayersTransitionTask _003C_003E4__this;

		public HashSet<FName> dataLayerNames;

		public bool considerVoxel;

		public bool modifyBudget;

		public ELoadMode loadMode;

		public float maxWaitTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DataLayersTransitionTask dataLayersTransitionTask = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0221;
				}
				_003C_003Ec__DisplayClass62_0 obj = new _003C_003Ec__DisplayClass62_0();
				obj._003C_003E4__this = _003C_003E4__this;
				GameModeModel instance = GameModeModel.Instance;
				if (instance == null || !instance.UseWorldPartition)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("TaskId", dataLayersTransitionTask.TaskId);
					buffer[1] = ("dataLayerNames", dataLayerNames);
					instance2.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 无需等待DataLayer流送(非WP)", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					_003C_003Ec__DisplayClass62_0 obj2 = obj;
					HashSet<FName> hashSet = dataLayerNames;
					obj2.hasDataLayers = hashSet != null && hashSet.Count > 0;
					_003C_003Ec__DisplayClass62_0 obj3 = obj;
					GameModeModel instance3 = GameModeModel.Instance;
					object obj4;
					if (instance3 == null)
					{
						obj4 = null;
					}
					else
					{
						AActor? streamingSource = instance3.StreamingSource;
						obj4 = ((streamingSource != null) ? streamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass())) : null);
					}
					obj3.streamingComp = (UWorldPartitionStreamingSourceComponent)((obj4 is UWorldPartitionStreamingSourceComponent) ? obj4 : null);
					if (obj.streamingComp == null)
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("TaskId", dataLayersTransitionTask.TaskId);
						buffer2[1] = ("dataLayerNames", dataLayerNames);
						instance4.Error((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 未找到StreamingSourceComponent", (ReadOnlySpan<(string, object)>)buffer2);
					}
					else
					{
						_003C_003Ec__DisplayClass62_0 obj5 = obj;
						object voxelComp;
						if (!considerVoxel)
						{
							voxelComp = null;
						}
						else
						{
							GameModeModel instance5 = GameModeModel.Instance;
							object obj6;
							if (instance5 == null)
							{
								obj6 = null;
							}
							else
							{
								AActor? voxelStreamingSource = instance5.VoxelStreamingSource;
								obj6 = ((voxelStreamingSource != null) ? voxelStreamingSource.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass())) : null);
							}
							voxelComp = ((obj6 is UWorldPartitionStreamingSourceComponent) ? obj6 : null);
						}
						obj5.voxelComp = (UWorldPartitionStreamingSourceComponent)voxelComp;
						if (!considerVoxel || obj.voxelComp != null)
						{
							obj.dataLayerNameUeArray = new TArray<FName>();
							if (obj.hasDataLayers)
							{
								dataLayersTransitionTask.InitUeContainerFromSet(dataLayerNames, obj.dataLayerNameUeArray);
							}
							if (modifyBudget)
							{
								LoadModeManager.Instance.SetLoadModeByReason(loadMode, (ELoadModeReason)0);
							}
							goto IL_0221;
						}
						Log.Instance.Error((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 未找到VoxelStreamingSourceComponent", new ReadOnlySpan<(string, object)>(("TaskId", (object)dataLayersTransitionTask.TaskId)));
					}
				}
				goto end_IL_000e;
				IL_0221:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						obj.driftExceeded = dataLayersTransitionTask.CreatePlayerDriftChecker();
						obj.voxelDone = !considerVoxel;
						UniTask val = dataLayersTransitionTask.PollWithTimeout("等待DataLayer流送", obj._003CTryWaitDataLayerStreaming_003Eb__0, 100, maxWaitTime);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryWaitDataLayerStreaming_003Ed__62>(ref val2, ref this);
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
				}
				finally
				{
					if (num < 0 && modifyBudget)
					{
						LoadModeManager.Instance.ResetLoadModeByReason((ELoadModeReason)0);
					}
				}
				end_IL_000e:;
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

	private const float DEFAULT_WAIT_DATALAYER_STREAMING_RADIUS = 3500f;

	private static int MaxTaskId;

	private readonly int TaskId;

	public UKuroSceneMatModifyDataAsset? MatDataForActivating;

	public string? MatPathForActivating;

	public bool MatDataForActivatingLoaded;

	public UKuroSceneMatModifyDataAsset? MatDataForDeactivating;

	public string? MatPathForDeactivating;

	public bool MatDataForDeactivatingLoaded;

	public ULevelSequence? SeqData;

	public string? SeqPath;

	public bool SeqDataLoaded;

	public string? SeqMarkBeforeModifyMat;

	public HashSet<FName>? ToActivateDataLayerNames;

	public HashSet<FName>? ToDeactivateDataLayerNames;

	public bool ShouldWaitDataLayersActivateFinish;

	public bool ShouldConsiderVoxelDuringWaitDataLayersActivateFinish;

	public float MaxTimeForWaitDataLayerActivateFinish;

	public bool ShouldModifyBudgetDuringWaitDataLayerActivateFinish = true;

	public ELoadMode TargetLoadModeDuringWaitDataLayerActivateFinish = (ELoadMode)2;

	public bool ShouldWaitDataLayersDeactivateFinish;

	public bool ShouldConsiderVoxelDuringWaitDataLayersDeactivateFinish;

	public float MaxTimeForWaitDataLayerDeactivateFinish;

	public bool ShouldModifyBudgetDuringWaitDataLayerDeactivateFinish = true;

	public ELoadMode TargetLoadModeDuringWaitDataLayerDeactivateFinish = (ELoadMode)2;

	public float WaitDataLayerStreamingRadius = 3500f;

	public bool IsServerControlledDataLayer;

	public bool ShouldClearCustomCullFlag;

	public bool ShouldCheckRenderAssets;

	public float RenderAssetsCheckRadius = 7000f;

	public float WaitRenderAssetsTimeout = 40f;

	public bool ShouldEmitFixBornLocation;

	public bool ShouldAbortOnPlayerDrift;

	public float DriftAbortDistanceSquare = 10000f;

	public Action<DataLayersTransitionTask, bool>? TaskFinishCallback;

	public ISequenceAbortSignal AbortSignal = new DataLayerTransitionAbortSignal();

	private SimpleLevelSequenceActor? SimpleLevelSequenceActor;

	private TSet<FName>? ToActivateDataLayerNamesUeSet;

	private TSet<FName>? ToDeactivateDataLayerNamesUeSet;

	private UKuroSceneModifierSubsystem? KuroSceneModifierSubsystemCache;

	private readonly HashSet<int> ActiveLoadIds = new HashSet<int>();

	private readonly HashSet<Action> ActivePollFinishers = new HashSet<Action>();

	static DataLayersTransitionTask()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MaxTaskId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		MaxTaskId = 0;
	}

	public DataLayersTransitionTask()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		TaskId = ++MaxTaskId;
	}

	private UKuroSceneModifierSubsystem? GetKuroSceneModifierSubsystem()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UKuroSceneModifierSubsystem? kuroSceneModifierSubsystemCache = KuroSceneModifierSubsystemCache;
		if (kuroSceneModifierSubsystemCache == null || !((UnrealObject)kuroSceneModifierSubsystemCache).IsValid())
		{
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroSceneModifierSubsystem.StaticClass()));
			KuroSceneModifierSubsystemCache = (UKuroSceneModifierSubsystem?)(object)((subsystem is UKuroSceneModifierSubsystem) ? subsystem : null);
			UKuroSceneModifierSubsystem? kuroSceneModifierSubsystemCache2 = KuroSceneModifierSubsystemCache;
			if (kuroSceneModifierSubsystemCache2 == null || !((UnrealObject)kuroSceneModifierSubsystemCache2).IsValid())
			{
				Log.Instance.Error((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 获取KuroSceneModifierSubsystem失败", new ReadOnlySpan<(string, object)>(("TaskId", (object)TaskId)));
				KuroSceneModifierSubsystemCache = null;
			}
		}
		return KuroSceneModifierSubsystemCache;
	}

	public void StartTask()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TaskId", TaskId);
		buffer[1] = ("ToActivateDataLayerNames", ToActivateDataLayerNames);
		buffer[2] = ("ToDeactivateDataLayerNames", ToDeactivateDataLayerNames);
		instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] DataLayer过渡开始", (ReadOnlySpan<(string, object)>)buffer);
		if (ToActivateDataLayerNames == null && ToDeactivateDataLayerNames == null)
		{
			StopTask(success: true);
		}
		else
		{
			Transition();
		}
	}

	private void InitUeContainerFromSet(HashSet<FName> inSet, TArray<FName> outUeSet)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		outUeSet.Empty(true);
		foreach (FName item in inSet)
		{
			outUeSet.Add(item);
		}
	}

	private void InitUeContainerFromSet(HashSet<FName> inSet, TSet<FName> outUeSet)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		outUeSet.Empty(0);
		foreach (FName item in inSet)
		{
			outUeSet.Add(item);
		}
	}

	private void ChangeDataLayerState(HashSet<FName> dataLayerNames, bool targetState)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (IsServerControlledDataLayer && dataLayerNames.Count > 0)
		{
			EventSystem.Instance.Emit<ELevelEnvChangeType, Nullable, float?>(EEventName.OnLevelEnvChange, ELevelEnvChangeType.DataLayer, null, null);
		}
		foreach (FName dataLayerName in dataLayerNames)
		{
			string text = ((object)dataLayerName/*cast due to constrained. prefix*/).ToString();
			if (IsServerControlledDataLayer)
			{
				if (targetState)
				{
					GameModeModel.Instance.AddDataLayer(text);
				}
				else
				{
					GameModeModel.Instance.RemoveDataLayer(text);
				}
			}
			if (RenderModuleController.Instance.IsWorldPartitionDataLayerEnable(text) != targetState)
			{
				RenderModuleController.Instance.SetWorldPartitionDataLayerState(text, targetState);
			}
		}
	}

	private void Transition()
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (ToActivateDataLayerNames != null)
		{
			ToActivateDataLayerNamesUeSet = new TSet<FName>();
			InitUeContainerFromSet(ToActivateDataLayerNames, ToActivateDataLayerNamesUeSet);
		}
		if (ToDeactivateDataLayerNames != null)
		{
			ToDeactivateDataLayerNamesUeSet = new TSet<FName>();
			InitUeContainerFromSet(ToDeactivateDataLayerNames, ToDeactivateDataLayerNamesUeSet);
		}
		new StepSequence().AddStep((SequenceContext _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return TransitionPartLoadResources();
		}).AddStep((SequenceContext ctx) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			TransitionPartCheckBeforeTransition(ctx);
			return UniTask.CompletedTask;
		}).AddStep((SequenceContext _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return TransitionPartPlaySeqToBeforeModifyMatMark();
		})
			.AddStep((SequenceContext _) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				TransitionPartModifyMat();
				return UniTask.CompletedTask;
			})
			.AddStep((SequenceContext _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return TransitionPartLoadDataLayer();
			})
			.AddStep((SequenceContext _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return TransitionPartPlaySeqToEnd();
			})
			.AddStep((SequenceContext _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return TransitionPartUnloadDataLayer();
			})
			.AddStep((SequenceContext _) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				TransitionPartResetMat();
				return UniTask.CompletedTask;
			})
			.AddStep((SequenceContext _) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				TransitionPartClearCustomCullFlag();
				return UniTask.CompletedTask;
			})
			.AddStep((SequenceContext _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return TransitionPartRenderAssetsCheck();
			})
			.AddStep((SequenceContext _) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				TransitionPartFixBornLocation();
				return UniTask.CompletedTask;
			})
			.SetOnAbort(() =>
			{
				OnTransitionAborted();
			})
			.SetFinally(() =>
			{
				StopTask(success: true);
			})
			.Run(AbortSignal);
	}

	[AsyncStateMachine(typeof(_003CTransitionPartLoadResources_003Ed__51))]
	private UniTask TransitionPartLoadResources()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTransitionPartLoadResources_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTransitionPartLoadResources_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StartTrackedResourceLoad<T>(string path, Action<T?> onLoaded) where T : UObject, IUnrealUObject
	{
		int id = -1;
		bool done = false;
		id = ResourceSystem.Instance.LoadAsync<T>(path, (Action<T, string>)((T? asset, string _) =>
		{
			done = true;
			ActiveLoadIds.Remove(id);
			onLoaded(asset);
		}), 100, "js_undefined");
		if (id != -1 && !done)
		{
			ActiveLoadIds.Add(id);
		}
	}

	private void TransitionPartCheckBeforeTransition(SequenceContext ctx)
	{
		HashSet<FName>? toActivateDataLayerNames = ToActivateDataLayerNames;
		if (toActivateDataLayerNames == null || toActivateDataLayerNames.Count <= 0)
		{
			HashSet<FName>? toDeactivateDataLayerNames = ToDeactivateDataLayerNames;
			if (toDeactivateDataLayerNames == null || toDeactivateDataLayerNames.Count <= 0)
			{
				ctx.Stop();
				return;
			}
		}
		CheckLogBeforeTransition();
	}

	private void OnTransitionAborted()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		SimpleLevelSequenceActor simpleLevelSequenceActor = SimpleLevelSequenceActor;
		if (simpleLevelSequenceActor != null && simpleLevelSequenceActor.IsPlaying())
		{
			UMovieSceneSequencePlayer player = simpleLevelSequenceActor.GetPlayer();
			if (player != null && ((UnrealObject)player).IsValid())
			{
				FQualifiedFrameTime endTime = player.GetEndTime();
				player.SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
				{
					Frame = endTime.Time,
					PositionType = (EMovieScenePositionType)0,
					UpdateMethod = (EUpdatePositionMethod)1
				});
			}
		}
		foreach (int activeLoadId in ActiveLoadIds)
		{
			ResourceSystem.Instance.CancelAsyncLoad(activeLoadId);
		}
		ActiveLoadIds.Clear();
		foreach (Action item in new List<Action>(ActivePollFinishers))
		{
			item();
		}
		HashSet<FName>? toActivateDataLayerNames = ToActivateDataLayerNames;
		if (toActivateDataLayerNames != null && toActivateDataLayerNames.Count > 0)
		{
			ChangeDataLayerState(ToActivateDataLayerNames, targetState: true);
		}
		HashSet<FName>? toDeactivateDataLayerNames = ToDeactivateDataLayerNames;
		if (toDeactivateDataLayerNames != null && toDeactivateDataLayerNames.Count > 0)
		{
			ChangeDataLayerState(ToDeactivateDataLayerNames, targetState: false);
		}
		UKuroSceneModifierSubsystem? kuroSceneModifierSubsystem = GetKuroSceneModifierSubsystem();
		if (kuroSceneModifierSubsystem != null)
		{
			kuroSceneModifierSubsystem.ResetMaterialsByDataLayer(ref ToActivateDataLayerNamesUeSet);
		}
		UKuroSceneModifierSubsystem? kuroSceneModifierSubsystem2 = GetKuroSceneModifierSubsystem();
		if (kuroSceneModifierSubsystem2 != null)
		{
			kuroSceneModifierSubsystem2.ResetMaterialsByDataLayer(ref ToDeactivateDataLayerNamesUeSet);
		}
	}

	private void CheckLogBeforeTransition()
	{
		HashSet<FName>? toActivateDataLayerNames = ToActivateDataLayerNames;
		if (toActivateDataLayerNames != null && toActivateDataLayerNames.Count > 0)
		{
			HashSet<FName>? toDeactivateDataLayerNames = ToDeactivateDataLayerNames;
			if (toDeactivateDataLayerNames != null && toDeactivateDataLayerNames.Count > 0 && MatDataForActivating != null && MatDataForDeactivating != null && SeqData != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("TaskId", TaskId);
				buffer[1] = ("ToActivateDataLayerNames", ToActivateDataLayerNames);
				buffer[2] = ("ToDeactivateDataLayerNames", ToDeactivateDataLayerNames);
				instance.Warn((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 同时控制DataLayer显示的过渡和DataLayer隐藏的过渡，可能导致表现问题", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		HashSet<FName>? toActivateDataLayerNames2 = ToActivateDataLayerNames;
		if (toActivateDataLayerNames2 == null || toActivateDataLayerNames2.Count <= 0 || MatDataForActivating == null)
		{
			HashSet<FName>? toDeactivateDataLayerNames2 = ToDeactivateDataLayerNames;
			if (toDeactivateDataLayerNames2 == null || toDeactivateDataLayerNames2.Count <= 0 || MatDataForDeactivating == null)
			{
				return;
			}
		}
		if (SeqData == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("TaskId", TaskId);
			buffer2[1] = ("ToActivateDataLayerNames", ToActivateDataLayerNames);
			buffer2[2] = ("ToDeactivateDataLayerNames", ToDeactivateDataLayerNames);
			instance2.Warn((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] 要处理的DataLayer和过渡材质DA, 但是没有过渡Seq, 可能导致表现问题", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	[AsyncStateMachine(typeof(_003CTransitionPartPlaySeqToBeforeModifyMatMark_003Ed__56))]
	private UniTask TransitionPartPlaySeqToBeforeModifyMatMark()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTransitionPartPlaySeqToBeforeModifyMatMark_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTransitionPartPlaySeqToBeforeModifyMatMark_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TransitionPartModifyMat()
	{
		UKuroSceneMatModifyDataAsset? matDataForActivating = MatDataForActivating;
		if (matDataForActivating != null && ((UnrealObject)matDataForActivating).IsValid())
		{
			UKuroSceneModifierSubsystem? kuroSceneModifierSubsystem = GetKuroSceneModifierSubsystem();
			if (kuroSceneModifierSubsystem != null)
			{
				kuroSceneModifierSubsystem.ModifyMaterialsByDataLayer(ref ToActivateDataLayerNamesUeSet, MatDataForActivating, false);
			}
		}
		UKuroSceneMatModifyDataAsset? matDataForDeactivating = MatDataForDeactivating;
		if (matDataForDeactivating != null && ((UnrealObject)matDataForDeactivating).IsValid())
		{
			UKuroSceneModifierSubsystem? kuroSceneModifierSubsystem2 = GetKuroSceneModifierSubsystem();
			if (kuroSceneModifierSubsystem2 != null)
			{
				kuroSceneModifierSubsystem2.ModifyMaterialsByDataLayer(ref ToDeactivateDataLayerNamesUeSet, MatDataForDeactivating, true);
			}
		}
	}

	private UniTask PollWithTimeout(string logTag, Func<bool> check, int intervalMs, float maxWaitTime)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		TimerHandle pollTimer = null;
		TimerHandle maxTimer = null;
		bool finished = false;
		Action finish = null;
		finish = () =>
		{
			if (!finished)
			{
				finished = true;
				ActivePollFinishers.Remove(finish);
				if (pollTimer != null && TimerSystem.Instance.Has(pollTimer))
				{
					TimerSystem.Instance.Remove(pollTimer);
				}
				if (maxTimer != null && TimerSystem.Instance.Has(maxTimer))
				{
					TimerSystem.Instance.Remove(maxTimer);
				}
				tcs.TrySetResult();
			}
		};
		ActivePollFinishers.Add(finish);
		pollTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (check())
			{
				finish();
			}
		}), (float)intervalMs, 1f, (Stat)null, (string)null, true);
		if (pollTimer == null)
		{
			Log.Instance.Error((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] " + logTag + ":设置轮询计时器时出错,强行结束", new ReadOnlySpan<(string, object)>(("TaskId", (object)TaskId)));
			finish();
			return tcs.Task;
		}
		float num = maxWaitTime * 1000f;
		if (num <= 0f)
		{
			return tcs.Task;
		}
		if (num < 20f)
		{
			Log instance = Log.Instance;
			string text = "[DataLayersTransitionTask] " + logTag + ":超时时间不≤0但又过短,强行结束";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TaskId", TaskId);
			buffer[1] = ("WaitMaxTime", maxWaitTime);
			instance.Error((ELogModule)33, (ELogAuthor)40, text, (ReadOnlySpan<(string, object)>)buffer);
			finish();
			return tcs.Task;
		}
		maxTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Log instance2 = Log.Instance;
			string text2 = "[DataLayersTransitionTask] " + logTag + ":等待超时,强行结束";
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("TaskId", TaskId);
			buffer2[1] = ("WaitMaxTime", maxWaitTime);
			instance2.Warn((ELogModule)33, (ELogAuthor)40, text2, (ReadOnlySpan<(string, object)>)buffer2);
			finish();
		}), num, (Stat)null, (string)null, true, 1f);
		if (maxTimer == null)
		{
			Log.Instance.Error((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] " + logTag + ":设置超时计时器时出错,强行结束", new ReadOnlySpan<(string, object)>(("TaskId", (object)TaskId)));
			finish();
		}
		return tcs.Task;
	}

	private Func<bool> CreatePlayerDriftChecker()
	{
		CharacterActorComponent actorComponent = Global.BaseCharacter?.CharacterActorComponent;
		Vector startLocation = actorComponent?.ActorLocationProxy;
		if (!ShouldAbortOnPlayerDrift || actorComponent == null || startLocation == null)
		{
			return () => false;
		}
		Vector driftTmp = Vector.Create();
		return () =>
		{
			actorComponent.ActorLocationProxy.Subtraction(startLocation, driftTmp);
			return driftTmp.SizeSquared() > (double)DriftAbortDistanceSquare;
		};
	}

	[AsyncStateMachine(typeof(_003CTransitionPartLoadDataLayer_003Ed__61))]
	private UniTask TransitionPartLoadDataLayer()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTransitionPartLoadDataLayer_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTransitionPartLoadDataLayer_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryWaitDataLayerStreaming_003Ed__62))]
	private UniTask TryWaitDataLayerStreaming(HashSet<FName>? dataLayerNames, bool considerVoxel, bool modifyBudget, ELoadMode loadMode, float maxWaitTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CTryWaitDataLayerStreaming_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataLayerNames = dataLayerNames;
		obj.considerVoxel = considerVoxel;
		obj.modifyBudget = modifyBudget;
		obj.loadMode = loadMode;
		obj.maxWaitTime = maxWaitTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryWaitDataLayerStreaming_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTransitionPartUnloadDataLayer_003Ed__63))]
	private UniTask TransitionPartUnloadDataLayer()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTransitionPartUnloadDataLayer_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTransitionPartUnloadDataLayer_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TransitionPartResetMat()
	{
		UKuroSceneModifierSubsystem? kuroSceneModifierSubsystem = GetKuroSceneModifierSubsystem();
		if (kuroSceneModifierSubsystem != null)
		{
			kuroSceneModifierSubsystem.ResetMaterialsByDataLayer(ref ToActivateDataLayerNamesUeSet);
		}
		UKuroSceneModifierSubsystem? kuroSceneModifierSubsystem2 = GetKuroSceneModifierSubsystem();
		if (kuroSceneModifierSubsystem2 != null)
		{
			kuroSceneModifierSubsystem2.ResetMaterialsByDataLayer(ref ToDeactivateDataLayerNamesUeSet);
		}
	}

	private void TransitionPartClearCustomCullFlag()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (!ShouldClearCustomCullFlag)
		{
			return;
		}
		TimerSystemInstance instance = TimerSystem.Instance;
		TTimerAction val = _003C_003Ec._003C_003E9__65_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.kuro.CustomCullFlag 0", (APlayerController)null);
			};
			_003C_003Ec._003C_003E9__65_0 = val2;
			val = val2;
		}
		instance.Delay(val, 1000f, (Stat)null, (string)null, true, 1f);
	}

	[AsyncStateMachine(typeof(_003CTransitionPartRenderAssetsCheck_003Ed__66))]
	private UniTask TransitionPartRenderAssetsCheck()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTransitionPartRenderAssetsCheck_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTransitionPartRenderAssetsCheck_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TransitionPartFixBornLocation()
	{
		if (ShouldEmitFixBornLocation)
		{
			EventSystem.Instance.Emit(EEventName.FixBornLocation);
		}
	}

	[AsyncStateMachine(typeof(_003CTransitionPartPlaySeqToEnd_003Ed__68))]
	private UniTask TransitionPartPlaySeqToEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTransitionPartPlaySeqToEnd_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTransitionPartPlaySeqToEnd_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopTask(bool success)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TaskId", TaskId);
		buffer[1] = ("ToActivateDataLayerNames", ToActivateDataLayerNames);
		buffer[2] = ("ToDeactivateDataLayerNames", ToDeactivateDataLayerNames);
		instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] DataLayer过渡结束", (ReadOnlySpan<(string, object)>)buffer);
		SimpleLevelSequenceActor?.Clear();
		SimpleLevelSequenceActor = null;
		TaskFinishCallback?.Invoke(this, success);
	}

	public void AbortTask()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("TaskId", TaskId);
		buffer[1] = ("ToActivateDataLayerNames", ToActivateDataLayerNames);
		buffer[2] = ("ToDeactivateDataLayerNames", ToDeactivateDataLayerNames);
		instance.Info((ELogModule)33, (ELogAuthor)40, "[DataLayersTransitionTask] DataLayer过渡被中止，强制收到终态", (ReadOnlySpan<(string, object)>)buffer);
		AbortSignal.Abort();
	}
}
