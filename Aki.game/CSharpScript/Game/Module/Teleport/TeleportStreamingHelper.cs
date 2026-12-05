using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Teleport;

public class TeleportStreamingHelper : TeleportContextHolder
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckLiveLocationStreamingCompleted_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isVoxel;

		public TeleportStreamingHelper _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportStreamingHelper teleportStreamingHelper = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014c;
				}
				if (GameModeModel.Instance.UseWorldPartition)
				{
					AActor? streamingSource = GameModeModel.Instance.StreamingSource;
					if (streamingSource != null && ((UnrealObject)streamingSource).IsValid() && !isVoxel)
					{
						WorldController.Instance.EnvironmentInfoUpdate(GameModeModel.Instance.StreamingSource.D_K2_GetActorLocation(), isRole: true, isTeleport: true);
					}
					AActor? val2 = (isVoxel ? GameModeModel.Instance.VoxelStreamingSource : GameModeModel.Instance.StreamingSource);
					GameModePromise gameModePromise = (isVoxel ? teleportStreamingHelper.TeleportContext.VoxelStreamingCompleted : teleportStreamingHelper.TeleportContext.StreamingCompleted);
					UActorComponent componentByClass = val2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
					UWorldPartitionStreamingSourceComponent streamingSourceComponent = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
					teleportStreamingHelper.TeleportContext.CheckStreamingCompletedTimerId = teleportStreamingHelper.CheckTargetLiveLocationStreamingCompleted(streamingSourceComponent, gameModePromise);
					val = gameModePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckLiveLocationStreamingCompleted_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_014c;
				}
				if (isVoxel)
				{
					teleportStreamingHelper.TeleportContext.VoxelStreamingCompleted.SetResult(value: true);
				}
				else
				{
					teleportStreamingHelper.TeleportContext.StreamingCompleted.SetResult(value: true);
				}
				goto end_IL_000e;
				IL_014c:
				val.GetResult();
				teleportStreamingHelper.TeleportContext.CheckStreamingCompletedTimerId = null;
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
	private struct _003CCheckStreamingCompleted_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isVoxel;

		public TeleportStreamingHelper _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeleportStreamingHelper teleportStreamingHelper = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019b;
				}
				if (GameModeModel.Instance.UseWorldPartition)
				{
					TArray<FName> val2 = null;
					if (!isVoxel)
					{
						val2 = new TArray<FName>();
						Nullable val3 = WorldController.Instance.EnvironmentInfoUpdate(teleportStreamingHelper.TeleportContext.TargetPosition, isRole: true, isTeleport: true);
						if (val3.HasValue)
						{
							val2.Add(val3.Value);
						}
						else
						{
							string[] dataLayerRuntimeHLOD = WorldDefine.dataLayerRuntimeHLOD;
							for (int i = 0; i < dataLayerRuntimeHLOD.Length; i++)
							{
								val2.Add(FNameUtil.GetDynamicFName(dataLayerRuntimeHLOD[i]).Value);
							}
						}
						GameModeController.Instance.AppendAllBaseDatalayers(val2);
					}
					AActor? val4 = (isVoxel ? GameModeModel.Instance.VoxelStreamingSource : GameModeModel.Instance.StreamingSource);
					GameModePromise gameModePromise = (isVoxel ? teleportStreamingHelper.TeleportContext.VoxelStreamingCompleted : teleportStreamingHelper.TeleportContext.StreamingCompleted);
					UActorComponent componentByClass = val4.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UWorldPartitionStreamingSourceComponent.StaticClass()));
					UWorldPartitionStreamingSourceComponent streamingSourceComponent = (UWorldPartitionStreamingSourceComponent)(object)((componentByClass is UWorldPartitionStreamingSourceComponent) ? componentByClass : null);
					teleportStreamingHelper.TeleportContext.CheckStreamingCompletedTimerId = teleportStreamingHelper.CheckTargetStreamingCompleted(streamingSourceComponent, gameModePromise, val2, !isVoxel);
					val = gameModePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckStreamingCompleted_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_019b;
				}
				if (isVoxel)
				{
					teleportStreamingHelper.TeleportContext.VoxelStreamingCompleted.SetResult(value: true);
				}
				else
				{
					teleportStreamingHelper.TeleportContext.StreamingCompleted.SetResult(value: true);
				}
				goto end_IL_000e;
				IL_019b:
				val.GetResult();
				teleportStreamingHelper.TeleportContext.CheckStreamingCompletedTimerId = null;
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

	private float StreamingStuckLogInterval;

	public TeleportStreamingHelper(TeleportContext context)
		: base(context)
	{
	}

	public void FlushWorldPartitionUnloadingStreamingCells()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (UKuroStaticLibrary.IsLowMemoryDevice())
		{
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
			UWorldPartitionSubsystem val = (UWorldPartitionSubsystem)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
			if (val != null)
			{
				Log.Instance.Info((ELogModule)200, (ELogAuthor)61, "清理卸载流送单元(开始)", new ReadOnlySpan<(string, object)>(("PhysicalMemory", (object)GameSettingsDeviceRender.Instance.PhysicalGBRam)));
				val.FlushUnloadingStreamingCells();
				Log.Instance.Info((ELogModule)200, (ELogAuthor)61, "清理卸载流送单元(结束)", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckLiveLocationStreamingCompleted_003Ed__3))]
	public UniTask CheckLiveLocationStreamingCompleted(bool isVoxel = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckLiveLocationStreamingCompleted_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isVoxel = isVoxel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckLiveLocationStreamingCompleted_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TimerHandle CheckTargetLiveLocationStreamingCompleted(UWorldPartitionStreamingSourceComponent streamingSourceComponent, GameModePromise completedPromise)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
		UWorldPartitionSubsystem worldPartitionSubsystem = (UWorldPartitionSubsystem)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
		UWorldPartitionSubsystem val = worldPartitionSubsystem;
		if (val != null)
		{
			val.SetStreamingEnable(true, "");
		}
		StreamingStuckLogInterval = 0f;
		TimerHandle timerId = null;
		timerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			AActor? streamingSource = GameModeModel.Instance.StreamingSource;
			if (streamingSource != null && ((UnrealObject)streamingSource).IsValid())
			{
				float num = 0f;
				if (worldPartitionSubsystem == null || !streamingSourceComponent.IsStreamingCompletedForLayers2(new TArray<FName>(), false, 7000f, false, ref num, false))
				{
					TimerStreamingStuckLog(streamingSourceComponent, 100f);
				}
				else
				{
					TimerSystem.GameplayTimeInstance.Remove(timerId);
					completedPromise.SetResult(value: true);
				}
			}
		}), 100f, 1f, (Stat)null, (string)null, true);
		return timerId;
	}

	[AsyncStateMachine(typeof(_003CCheckStreamingCompleted_003Ed__5))]
	public UniTask CheckStreamingCompleted(bool isVoxel = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckStreamingCompleted_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isVoxel = isVoxel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckStreamingCompleted_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TimerHandle CheckTargetStreamingCompleted(UWorldPartitionStreamingSourceComponent streamingSourceComponent, GameModePromise completed, TArray<FName>? dataLayerLabels, bool checkPhysics = false)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		TArray<FName> targetGrids = streamingSourceComponent.TargetGrids;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("dataLayers", (dataLayerLabels != null && dataLayerLabels.Num() > 0) ? ((object)dataLayerLabels.Get(0)/*cast due to constrained. prefix*/).ToString() : null);
		buffer[1] = ("targetGrids", (targetGrids != null && targetGrids.Num() > 0) ? ((object)targetGrids.Get(0)/*cast due to constrained. prefix*/).ToString() : null);
		instance.Info((ELogModule)200, (ELogAuthor)61, "传送:检测参数", (ReadOnlySpan<(string, object)>)buffer);
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
		UWorldPartitionSubsystem worldPartitionSubsystem = (UWorldPartitionSubsystem)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
		UWorldPartitionSubsystem val = worldPartitionSubsystem;
		if (val != null)
		{
			val.SetStreamingEnable(true, "");
		}
		bool isCheckingPhysics = false;
		StreamingStuckLogInterval = 0f;
		TArray<FName> notNullDataLayers = dataLayerLabels ?? new TArray<FName>();
		TimerHandle timerId = null;
		timerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (((UnrealObject)streamingSourceComponent).IsValid())
			{
				if (worldPartitionSubsystem == null)
				{
					checkingCall();
				}
				else
				{
					if (!isCheckingPhysics)
					{
						float num = 0f;
						if (!streamingSourceComponent.IsStreamingCompletedForLayers2(notNullDataLayers, false, 7000f, false, ref num, false))
						{
							checkingCall();
							return;
						}
						isCheckingPhysics = checkPhysics;
						if (isCheckingPhysics)
						{
							Log.Instance.Info((ELogModule)200, (ELogAuthor)61, "传送:检测场景物理体(开始)", default(ReadOnlySpan<(string, object)>));
						}
					}
					if (isCheckingPhysics)
					{
						float num2 = 0f;
						if (!streamingSourceComponent.IsStreamingCompletedForLayers2(notNullDataLayers, false, 7000f, false, ref num2, true))
						{
							checkingCall();
							return;
						}
						Log.Instance.Info((ELogModule)200, (ELogAuthor)61, "传送:检测场景物理体(完成)", default(ReadOnlySpan<(string, object)>));
					}
					TimerSystem.GameplayTimeInstance.Remove(timerId);
					completed.SetResult(value: true);
				}
			}
		}), 100f, 1f, (Stat)null, (string)null, true);
		return timerId;
		void checkingCall()
		{
			TimerStreamingStuckLog(streamingSourceComponent, 100f, isCheckingPhysics);
		}
	}

	private void TimerStreamingStuckLog(UWorldPartitionStreamingSourceComponent streamingSourceComponent, float interval, bool bRequestPhysics = false)
	{
		StreamingStuckLogInterval += interval;
		if (StreamingStuckLogInterval > 60000f)
		{
			GameModeController.Instance.PrintWorldPartitionDebugInfo(streamingSourceComponent, null, bUseGridLoadingRange: false, 7000f, bRequestPhysics);
			StreamingStuckLogInterval = 0f;
		}
	}
}
