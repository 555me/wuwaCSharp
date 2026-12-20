using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Render.RuntimeBP.GI;
using CSharpScript.Core.Common;
using CSharpScript.Core.GameBudgetAllocator;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Perception;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Controller;
using CSharpScript.Launcher.Platform;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class WorldController : ControllerBase
{
	private sealed class DestroyBucketOnceProvider : BucketOnceConsumerBase
	{
		private const int NORMAL_PENDING_REMOVE_COUNT = 300;

		private const int MAX_GUARANTEE_TARGET = 4;

		private const int MAX_BACKLOG_RECOVERY_UNITS = 4;

		private const double BACKLOG_RECOVERY_BUDGET_MS = 1.5;

		private const int MAX_FAILED_ENTITY_ATTEMPTS = 8;

		private readonly WorldController Owner;

		private long FrameId = -1L;

		private int FrameAttempts;

		private int FailedEntityAttempts;

		private bool RecoveringBacklog;

		public override int PendingUnits => CreatureModel.Instance.PendingRemoveEntitySize();

		public override int HighLoadExitPendingCount
		{
			get
			{
				if (!Info.Instance.IsLowMemoryDevice)
				{
					return 500;
				}
				return 150;
			}
		}

		protected override bool HasQuantityGuarantee => true;

		protected override double OptionalFrameBudgetMs => base.Budget.IsOnceLoading ? 500 : 0;

		public DestroyBucketOnceProvider(WorldController owner)
			: base(GameBudgetInterfaceController.Instance, "GameBudget_OnceBuckets.Destroy")
		{
			Owner = owner;
			((BucketOnceConsumerBase)this).Register(200, 0f, 0f);
		}

		protected override void ConsumeWork(FBucketOnceConsumeContext context, double startMs, double deadlineMs)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (TickSystem.Instance.IsPaused)
			{
				return;
			}
			if (FrameId != context.FrameId)
			{
				FrameId = context.FrameId;
				FrameAttempts = 0;
				FailedEntityAttempts = 0;
			}
			bool destroyed2;
			bool entityReady2;
			if ((int)context.Pass == 1)
			{
				bool isLowMemoryDevice = Info.Instance.IsLowMemoryDevice;
				int pendingUnits = ((BucketOnceConsumerBase)this).PendingUnits;
				int num;
				if (RecoveringBacklog)
				{
					num = (isLowMemoryDevice ? 50 : 300);
				}
				else
				{
					num = ((BucketOnceConsumerBase)this).HighLoadExitPendingCount;
				}
				RecoveringBacklog = pendingUnits > num;
				Owner.UpdateDestroyPendingNum(300);
				int num2 = Math.Min(Owner.DestroyPendingNum, 4);
				bool flag = false;
				bool entityReady;
				bool destroyed;
				while (TryProcessNextUnit(out entityReady, out destroyed))
				{
					flag |= destroyed;
					if (FrameAttempts >= num2 && (flag || !entityReady))
					{
						break;
					}
				}
				if ((RecoveringBacklog && !base.Budget.IsOnceLoading) & flag)
				{
					int num3 = Math.Min(Owner.DestroyPendingNum, 8);
					double num4 = BucketOnceConsumerBase.NowMs + 1.5;
					while (FrameAttempts < num3 && BucketOnceConsumerBase.NowMs < num4 && TryProcessNextUnit(out destroyed2, out entityReady2))
					{
					}
				}
			}
			else
			{
				while ((base.Budget.IsOnceLoading || FrameAttempts < Owner.DestroyPendingNum) && !(BucketOnceConsumerBase.NowMs >= deadlineMs) && TryProcessNextUnit(out entityReady2, out destroyed2))
				{
				}
			}
		}

		private bool TryProcessNextUnit(out bool entityReady, out bool destroyed)
		{
			if (FailedEntityAttempts >= 8)
			{
				entityReady = false;
				destroyed = false;
				return false;
			}
			if (!Owner.TryProcessDestroyUnit(out entityReady, out destroyed))
			{
				return false;
			}
			FrameAttempts++;
			if (entityReady && !destroyed)
			{
				FailedEntityAttempts++;
			}
			return true;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__69_0;

		public static Action<IMessage> _003C_003E9__75_0;

		public static TTimerAction _003C_003E9__107_0;

		internal void _003CRequestToNearestTeleport_003Eb__69_0(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			UnOpenedAreaPullbackResponse val = (UnOpenedAreaPullbackResponse)msg;
			if ((int)val.ErrorCode != 300196 && (int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 24386);
			}
		}

		internal void _003CChangeCustomEntityState_003Eb__75_0(IMessage msg)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			ChangeSummonEntityStateResponse val = (ChangeSummonEntityStateResponse)msg;
			if ((int)val.ErrorCode != 0)
			{
				Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "请求切换机关伴生物状态失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val.ErrorCode)));
			}
		}

		internal void _003CFixWorldOrigin_003Eb__107_0(float _)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.ForceUpdateCSMOnce 1", (APlayerController)null);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndWorldOriginInUiMode_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldController worldController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				if (worldController.IsWorldOriginInUiMode)
				{
					worldController.FixWorldOrigin("UI Enable", worldController.CacheWorldOrigin.ToUeVector(false));
					UniTask val2 = worldController.WaitWorldOriginFinishAsync("EndWorldOriginInUiMode");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndWorldOriginInUiMode_003Ed__94>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "EnableWorldOriginByUi 开关不成对", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0093:
				val.GetResult();
				worldController.IsWorldOriginInUiMode = false;
				EventSystem.Instance.Emit(EEventName.OnWorldOriginInUiMode, p1: false);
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
	private struct _003CStartWorldOriginInUiMode_003Ed__92 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldController _003C_003E4__this;

		public Nullable targetOrigin;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldController worldController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				if (!worldController.IsWorldOriginInUiMode)
				{
					FVectorDouble origin = targetOrigin ?? FVectorDouble.ZeroVector;
					worldController.CacheWorldOrigin.DeepCopy(worldController.WorldOriginValue);
					worldController.FixWorldOrigin("UI Disable", in origin);
					worldController.IsWorldOriginInUiMode = true;
					EventSystem.Instance.Emit(EEventName.OnWorldOriginInUiMode, p1: true);
					UniTask val2 = worldController.WaitWorldOriginFinishAsync("StartWorldOriginInUiMode");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartWorldOriginInUiMode_003Ed__92>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "IsWorldOriginInUiMode 开关不成对", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00d1:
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
	private struct _003CUpdateWorldOriginInUiMode_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldController _003C_003E4__this;

		public FVectorDouble targetOrigin;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldController worldController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
				}
				if (worldController.IsWorldOriginInUiMode && (!(Math.Abs(worldController.WorldOriginValue.X - targetOrigin.X) < 1.0) || !(Math.Abs(worldController.WorldOriginValue.Y - targetOrigin.Y) < 1.0) || !(Math.Abs(worldController.WorldOriginValue.Z - targetOrigin.Z) < 1.0)))
				{
					worldController.FixWorldOrigin("UI Switch", in targetOrigin);
					UniTask val2 = worldController.WaitWorldOriginFinishAsync("UpdateWorldOriginInUiMode");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateWorldOriginInUiMode_003Ed__93>(ref val, ref this);
						return;
					}
					goto IL_0105;
				}
				goto end_IL_000e;
				IL_0105:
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
	private struct _003CWaitWorldOriginFinishAsync_003Ed__91 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Expected Obj, but got Unknown
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Expected Obj, but got Unknown
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldController CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013a;
				}
				if (GlobalData.World != null && ((UnrealObject)GlobalData.World).IsValid() && !CS_0024_003C_003E8__locals8.IsWorldOriginFinish())
				{
					UniTask promise;
					if (CS_0024_003C_003E8__locals8.CheckWorldOriginFinishPromise != null)
					{
						promise = CS_0024_003C_003E8__locals8.CheckWorldOriginFinishPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitWorldOriginFinishAsync_003Ed__91>(ref val, ref this);
							return;
						}
						goto IL_00a3;
					}
					CustomPromise val2 = (CS_0024_003C_003E8__locals8.CheckWorldOriginFinishPromise = new CustomPromise());
					CS_0024_003C_003E8__locals8.CheckWorldOriginFinishTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
					{
						if (GlobalData.World == null || !((UnrealObject)GlobalData.World).IsValid() || CS_0024_003C_003E8__locals8.IsWorldOriginFinish())
						{
							CS_0024_003C_003E8__locals8.ClearWaitWorldOriginFinish();
						}
					}), 50f, 1f, (Stat)null, (string)null, true);
					promise = val2.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitWorldOriginFinishAsync_003Ed__91>(ref val, ref this);
						return;
					}
					goto IL_013a;
				}
				CS_0024_003C_003E8__locals8.ClearWaitWorldOriginFinish();
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
				goto end_IL_000e;
				IL_013a:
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

	private DestroyBucketOnceProvider? DestroyBucket;

	private const int DELTA_TIME_LIMIT_LOW = 20;

	private const int DELTA_TIME_LIMIT_HIGH = 25;

	private const int MIN_DELTA = 0;

	private const int MAX_DELTA = 0;

	private const int SCHEDULER_MINUS_FRAME_COUNT = 5;

	private const int DEFAULT_ENVIRONMENTTYPE = 255;

	private const int IOS_STREAMING_POOL_SIZE = 250;

	private const int IOS_STREAMING_POOL_SIZE_FOR_MESHES = 250;

	private const int IOS_STREAMING_POOL_SIZE_IN_LOADING = 90;

	private const int IOS_STREAMING_POOL_SIZE_FOR_MESHES_IN_LOADING = 90;

	private const int HIGH_SPEED_REMOVE_INTERVAL = 10;

	private const int MAX_PENDING_REMOVE_COUNT = 100;

	private const int LOW_MEMORY_PENDING_REMOVE_COUNT = 50;

	private bool GlobalIsInFight;

	private bool LoopMapStreamingBudgetEnabled;

	private TimerHandle? MemoryGcCheckTimerId;

	private TimerHandle? VoxelCheckTimerId;

	private bool ShouldGcWhenBattleFinished;

	private EShouldGc DeviceShouldGc;

	private bool IsPerformanceLimitMode;

	private int RemoveInterval;

	private int CurrentFrameInterval;

	private int DestroyPendingNum = 1;

	private Ticker? DoTickHandle;

	private Ticker? DoTickFrameEndHandle;

	private bool EnableZAxisOffset = true;

	private readonly List<AActor> DestroyActorList = new List<AActor>();

	private readonly Vector WorldOriginValue = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector LastWorldOriginValue = Vector.Create(0.0, 0.0, 0.0);

	private int LastSetWorldOriginFrame;

	public bool EnableWorldOrigin = true;

	public bool EnableWorldOriginLoadingCheck = true;

	public bool EnableWorldOriginTickCheck = true;

	public int OriginNeedChangeMax = 250000;

	public int CheckRateMax = 30;

	private int CheckRateInternal;

	private bool IsWorldOriginInUiMode;

	private bool IsWorldOriginInLoadingMode;

	private readonly Vector CacheWorldOrigin = Vector.Create(0.0, 0.0, 0.0);

	private TimerHandle? CheckWorldOriginFinishTimer;

	private CustomPromise? CheckWorldOriginFinishPromise;

	private static WorldController? _Instance;

	public static WorldController Instance => _Instance;

	private void InitializeDestroyOnceBucket()
	{
		if (GameBudgetInterfaceController.Instance.UseOnceBuckets)
		{
			DestroyBucket = new DestroyBucketOnceProvider(this);
		}
	}

	private bool TryProcessDestroyUnit(out bool entityReady, out bool entityDestroyed)
	{
		entityDestroyed = CheckDestroyEntity(out entityReady);
		bool flag = CheckDestroyActor();
		return entityReady | flag;
	}

	protected override bool OnInit()
	{
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		WorldModel.Instance.CurrentSchedulerDelta = 0.0;
		if (GameBudgetInterfaceController.IsOpen)
		{
			int frameRate = GameSettingsDeviceRender.Instance.FrameRate;
			GameBudgetInterfaceController.Instance.SetMaximumFrameRate(frameRate);
		}
		PerformanceController.Instance.IsOpenCatchWorldEntity = false;
		EventSystem.Instance.Add<int>(EEventName.SettingFrameRateChanged, OnSettingFrameRateChanged);
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		LoadModeManager.Instance.LoadModeApplied += OnLoadModeApplied;
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationChange);
		EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Add(EEventName.ChangePerformanceLimitMode, (Delegate)new Action<bool, bool>(OnPerformanceLimitModeChanged));
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		Net.Instance.Register((ENotifyMessageId)27648, (Action<IMessage, CallbackStatus>)OnFuncOpenConfirmNotify);
		InitializeDestroyOnceBucket();
		DoTickHandle = TickSystem.Instance.Add((Action<float>)DoTick, "WorldController", (ETickingGroup)2, false, 0, false);
		DoTickFrameEndHandle = TickSystem.Instance.Add((Action<float>)DoTickFrameEnd, "WorldController", (ETickingGroup)5, true, 0, false);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wo.ParallelOffset 1", (APlayerController)null);
		MemoryGcCheckTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnMemoryGcCheck, 1800000f, 1f, (Stat)null, "WorldController.OnInit.MemoryGcCheck", false);
		VoxelCheckTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnPlayerVoxelEnvCheck, 5000f, 1f, (Stat)null, (string)null, true);
		return true;
	}

	protected override bool OnClear()
	{
		ClearWaitWorldOriginFinish();
		DestroyBucketOnceProvider? destroyBucket = DestroyBucket;
		if (destroyBucket != null)
		{
			((BucketOnceConsumerBase)destroyBucket).Dispose();
		}
		DestroyBucket = null;
		EventSystem.Instance.Remove(EEventName.SettingFrameRateChanged, (Delegate)new Action<int>(OnSettingFrameRateChanged));
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		LoadModeManager.Instance.LoadModeApplied -= OnLoadModeApplied;
		LoopMapStreamingBudgetEnabled = false;
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationChange);
		EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		EventSystem.Instance.Remove(EEventName.ChangePerformanceLimitMode, (Delegate)new Action<bool, bool>(OnPerformanceLimitModeChanged));
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		Net.Instance.UnRegister((ENotifyMessageId)27648);
		WorldModel.Instance.ControlPlayerLastLocation = null;
		if (VoxelCheckTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(VoxelCheckTimerId);
			VoxelCheckTimerId = null;
		}
		if (DoTickHandle != null)
		{
			TickSystem.Instance.Remove(DoTickHandle.Id);
			DoTickHandle = null;
		}
		if (DoTickFrameEndHandle != null)
		{
			TickSystem.Instance.Remove(DoTickFrameEndHandle.Id);
			DoTickFrameEndHandle = null;
		}
		return true;
	}

	private unsafe void OnFuncOpenConfirmNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		FuncOpenConfirmNotify val = (FuncOpenConfirmNotify)msg;
		fixed (byte* data = val.FuncInfo.Span)
		{
			UFuncOpenBlueprintFunctionLibrary.TryOpen(new FArrayBuffer
			{
				Data = data,
				Length = (ulong)val.FuncInfo.Length
			});
		}
	}

	private void OnMemoryGcCheck(float delta)
	{
		if (GlobalIsInFight)
		{
			TimerSystem.GameplayTimeInstance.Pause(MemoryGcCheckTimerId, (string)null);
			ShouldGcWhenBattleFinished = true;
		}
		else
		{
			ManuallyGarbageCollection(EGarbageCollectionReason.OnTimerFinish);
			ShouldGcWhenBattleFinished = false;
		}
	}

	private void OnTeleportStart(bool b)
	{
		if (IsPerformanceLimitMode)
		{
			OnPerformanceLimitModeChanged(isPerformanceLimitMode: true, forceDisable: true);
		}
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		if (IsPerformanceLimitMode)
		{
			OnPerformanceLimitModeChanged(isPerformanceLimitMode: true, forceDisable: false);
		}
	}

	private void OnWorldDone()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		WorldModel.Instance.CurEnvironmentInfo.ServerCaveMode = (EActorCavernMode)0;
	}

	private void OnPerformanceLimitModeChanged(bool isPerformanceLimitMode, bool forceDisable)
	{
		IsPerformanceLimitMode = isPerformanceLimitMode;
		GameBudgetInterfaceController.Instance.SetPerformanceLimitMode(isPerformanceLimitMode && !forceDisable);
		BP_GlobalGI_C bP_GlobalGI_C = UKuroGISystem.GetKuroGISystem(UObjectGlobals.GetWorld((UObject)(object)GlobalData.World)).GetKuroGlobalGIActor() as BP_GlobalGI_C;
		if (isPerformanceLimitMode && !forceDisable)
		{
			bP_GlobalGI_C.EnableImposterUpdate = false;
		}
		else
		{
			bP_GlobalGI_C.EnableImposterUpdate = true;
		}
	}

	private void OnBattleStateChanged(bool bStart)
	{
		GlobalIsInFight = bStart;
		if (bStart)
		{
			GameSettingsDeviceRender.Instance.TryReduceCsmUpdateFrequency("Battle");
		}
		else
		{
			GameSettingsDeviceRender.Instance.TryRestoreCsmUpdateFrequency("Battle");
		}
		UpdateWPLoadingStreamingCells();
		if (!bStart && ShouldGcWhenBattleFinished)
		{
			ManuallyGarbageCollection(EGarbageCollectionReason.OnTimerFinishAndWaitForBattle);
			ShouldGcWhenBattleFinished = false;
			TimerSystem.GameplayTimeInstance.Resume(MemoryGcCheckTimerId);
		}
		UKuroStaticLibrary.SetGameThreadAffinity(bStart);
	}

	private void OnPlayerVoxelEnvCheck(float delta)
	{
		WorldModel.Instance?.CurEnvironmentInfo.RequestUpdateVoxelEnv();
	}

	public void SetLoopMapStreamingBudgetEnabled(bool enabled)
	{
		LoopMapStreamingBudgetEnabled = enabled;
		UpdateWPLoadingStreamingCells();
	}

	private void OnLoadModeApplied(ELoadMode mode)
	{
		UpdateWPLoadingStreamingCells();
	}

	private void UpdateWPLoadingStreamingCells()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		ELoadMode loadMode = LoadModeManager.Instance.GetLoadMode();
		UWorld world = GlobalData.World;
		bool flag = (((int)loadMode == 0 || (int)loadMode == 3) ? true : false);
		if (!flag && world != null && ((UnrealObject)world).IsValid())
		{
			int value = (((int)loadMode == 2) ? 8 : 4);
			if (LoopMapStreamingBudgetEnabled)
			{
				value = 16;
			}
			if (((int)loadMode == 1 || (int)loadMode == 4) && GlobalIsInFight)
			{
				value = 1;
			}
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)world, $"wp.Runtime.MaxLoadingStreamingCells {value}", (APlayerController)null);
		}
	}

	public void ForceGarbageCollection(bool bFullPurge)
	{
		double milliseconds = KuroTime.GetMilliseconds64();
		UKuroStaticLibrary.ForceGarbageCollection(bFullPurge);
		double num = KuroTime.GetMilliseconds64() - milliseconds;
		if (PerfSight.Instance.IsEnable)
		{
			FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "ForceGarbageCollection", (float)num);
		}
	}

	public void ManuallyGarbageCollection(EGarbageCollectionReason reason)
	{
		if (DeviceShouldGc == EShouldGc.NotDecided)
		{
			DeviceShouldGc = EShouldGc.ShouldGc;
			if (Platform.Instance.IsAndroidPlatform())
			{
				string deviceCPU = UKuroStaticLibrary.GetDeviceCPU();
				if (deviceCPU.Contains("SDM660"))
				{
					Log.Instance.Info((ELogModule)83, (ELogAuthor)31, "Disable ManuallyGarbageCollection", new ReadOnlySpan<(string, object)>(("cpu", (object)deviceCPU)));
					DeviceShouldGc = EShouldGc.ShouldNotGc;
				}
			}
		}
		if (DeviceShouldGc == EShouldGc.ShouldGc)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)25, "ManuallyGarbageCollection", new ReadOnlySpan<(string, object)>(("Reason: ", (object)reason)));
			EventSystem.Instance.Emit(EEventName.TestManuallyGarbageCollection);
			double milliseconds = KuroTime.GetMilliseconds64();
			if (reason == EGarbageCollectionReason.CloseUiView)
			{
				GC.Collect(0);
			}
			else
			{
				GC.Collect(GC.MaxGeneration);
			}
			double num = KuroTime.GetMilliseconds64() - milliseconds;
			if (PerfSight.Instance.IsEnable)
			{
				FKuroPerfSightHelper.PostValueFloat1("CustomPerformance", "ManuallyGarbageCollection", (float)num);
			}
		}
	}

	public void ManuallyClearStreamingPool()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 1)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)37, "ManuallyClearStreamingPool In IOS", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSize {90}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSizeForMeshes {90}", (APlayerController)null);
		}
		EventSystem.Instance.Emit(EEventName.OnManuallyClearStreamingPool);
	}

	public void ManuallyResetStreamingPool()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 1)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)37, "ManuallyResetStreamingPool In IOS", default(ReadOnlySpan<(string, object)>));
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSize {250}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streaming.PoolSizeForMeshes {250}", (APlayerController)null);
		}
		EventSystem.Instance.Emit(EEventName.OnManuallyResetStreamingPool);
	}

	private void OnSettingFrameRateChanged(int frameRate)
	{
		if (GameBudgetInterfaceController.IsOpen)
		{
			GameBudgetInterfaceController.Instance.SetMaximumFrameRate(frameRate);
		}
		else
		{
			if (WorldModel.Instance?.TickIntervalSchedulers == null)
			{
				return;
			}
			foreach (TickIntervalSchedulerBase tickIntervalScheduler in WorldModel.Instance.TickIntervalSchedulers)
			{
				tickIntervalScheduler.ChangeTickFramePeriodByFrameRate(frameRate);
			}
		}
	}

	private void DoTick(float deltaTime)
	{
		if (!GameBudgetInterfaceController.IsOpen)
		{
			WorldModel instance = WorldModel.Instance;
			if (Time.Instance.DeltaTime <= 25f && Time.Instance.DeltaTime >= 20f)
			{
				instance.ChangeSchedulerLastType = 0L;
			}
			else if (Time.Instance.DeltaTime > 25f && instance.CurrentSchedulerDelta > 0.0)
			{
				if (instance.ChangeSchedulerLastType != 1)
				{
					instance.ChangeSchedulerLastType = 1L;
					instance.ChangeSchedulerDeltaFrameCount = 0L;
				}
				else if (++instance.ChangeSchedulerDeltaFrameCount >= 5)
				{
					instance.CurrentSchedulerDelta--;
					instance.ChangeSchedulerDeltaFrameCount = 0L;
					foreach (TickIntervalSchedulerBase tickIntervalScheduler in WorldModel.Instance.TickIntervalSchedulers)
					{
						tickIntervalScheduler.SetCountDelta(instance.CurrentSchedulerDelta);
					}
					Log.Instance.Info((ELogModule)83, (ELogAuthor)6, "Decrease max tick count", new ReadOnlySpan<(string, object)>(("Delta", (object)instance.CurrentSchedulerDelta)));
				}
			}
			else if (Time.Instance.DeltaTime < 20f && instance.CurrentSchedulerDelta < 0.0)
			{
				if (instance.ChangeSchedulerLastType != 2)
				{
					instance.ChangeSchedulerLastType = 2L;
					instance.ChangeSchedulerDeltaFrameCount = 0L;
				}
				else if (++instance.ChangeSchedulerDeltaFrameCount >= 10)
				{
					instance.CurrentSchedulerDelta++;
					instance.ChangeSchedulerDeltaFrameCount = 0L;
					foreach (TickIntervalSchedulerBase tickIntervalScheduler2 in WorldModel.Instance.TickIntervalSchedulers)
					{
						tickIntervalScheduler2.SetCountDelta(instance.CurrentSchedulerDelta);
					}
					Log.Instance.Info((ELogModule)83, (ELogAuthor)6, "Increase max tick count", new ReadOnlySpan<(string, object)>(("Delta", (object)instance.CurrentSchedulerDelta)));
				}
			}
			foreach (TickIntervalSchedulerBase tickIntervalScheduler3 in WorldModel.Instance.TickIntervalSchedulers)
			{
				tickIntervalScheduler3.Schedule();
			}
		}
		if (!GameBudgetInterfaceController.Instance.UseOnceBuckets && UpdateRemoveInterval())
		{
			CurrentFrameInterval = 0;
			UpdateDestroyPendingNum();
			int destroyPendingNum = DestroyPendingNum;
			while (destroyPendingNum-- > 0)
			{
				TryProcessDestroyUnit(out var _, out var _);
			}
		}
	}

	private void UpdateDestroyPendingNum(int maxPendingRemoveCount = 100)
	{
		if (Info.Instance.IsLowMemoryDevice)
		{
			maxPendingRemoveCount = 50;
		}
		if (CreatureModel.Instance.PendingRemoveEntitySize() > maxPendingRemoveCount)
		{
			DestroyPendingNum++;
		}
		else
		{
			DestroyPendingNum--;
		}
		if (DestroyPendingNum < 1)
		{
			DestroyPendingNum = 1;
		}
	}

	private bool UpdateRemoveInterval()
	{
		CurrentFrameInterval++;
		if (!Info.Instance.IsLowMemoryDevice && CreatureModel.Instance.PendingRemoveEntitySize() < 100 && (PlayerVelocityController.Instance.IsHighSpeedMode() || PlayerSoarMonitorController.Instance.IsPlayerSoar))
		{
			RemoveInterval = 10;
		}
		else
		{
			RemoveInterval = 0;
		}
		return CurrentFrameInterval >= RemoveInterval;
	}

	private void DoTickFrameEnd(float deltaTime)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (EnableWorldOriginTickCheck && Global.BaseCharacter != null)
		{
			FixWorldOriginTickCheck(((AActor)Global.BaseCharacter).D_K2_GetActorLocation());
		}
	}

	private bool CheckDestroyEntity(out bool entityReady)
	{
		CreatureModel instance = CreatureModel.Instance;
		entityReady = instance.PendingRemoveEntitySize() > 0 && instance.PeekPendingRemoveEntity().AllowDestroy;
		if (entityReady)
		{
			return DestroyEntity(instance.PopPendingRemoveEntity());
		}
		return false;
	}

	private bool DestroyEntity(EntityHandle? handle)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (handle == null)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "[WorldController.DestroyEntity] handle参数无效", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!handle.Valid)
		{
			Log.Instance.Warn((ELogModule)9, (ELogAuthor)3, "[WorldController.DestroyEntity] 重复删除Entity", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)handle.CreatureDataId)));
			return false;
		}
		bool flag = AttachToActorController.Instance.DetachActorsBeforeDestroyEntity(handle);
		AActor actor = ((Entity)handle.Entity).GetComponent<BaseActorComponent>()?.Owner;
		long creatureDataId = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>().GetCreatureDataId();
		bool flag2 = WorldEntityHelper.Instance.Destroy(handle);
		bool flag3 = AttachToActorController.Instance.DetachActorsAfterDestroyEntity(handle.Id);
		if (flag2)
		{
			WorldModel.Instance.AddDestroyActor(creatureDataId, handle.Id, actor);
		}
		else
		{
			DestroyEntityActor(creatureDataId, handle.Id, actor, useActorSystem: false);
		}
		if (CreatureController.Instance.CheckEnableEntityLog(OneOf<EEntityType, EntityHandle>.op_Implicit(handle)))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", creatureDataId);
			buffer[1] = ("EntityId", handle.Id);
			buffer[2] = ("EntitySystem.DestroyEntity结果", flag2);
			buffer[3] = ("BeforDetachActors", flag);
			buffer[4] = ("AfterDetachActors", flag3);
			instance.Info((ELogModule)9, (ELogAuthor)3, "[实体生命周期:删除实体] DestroyEntity结束", (ReadOnlySpan<(string, object)>)buffer);
		}
		return flag2;
	}

	private bool CheckDestroyActor()
	{
		WorldModel instance = WorldModel.Instance;
		if (instance.DestroyActorQueue.Size == 0)
		{
			return false;
		}
		(long, int, AActor)? tuple = instance.PopDestroyActor();
		UWorld? world = GlobalData.World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			WorldModel.Instance.RemoveIgnore(tuple.Value.Item3);
			DestroyEntityActor(tuple.Value.Item1, tuple.Value.Item2, tuple.Value.Item3);
		}
		return true;
	}

	public void DoLeaveLevel()
	{
		UWorld? world = GlobalData.World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			CreatureModel instance = CreatureModel.Instance;
			while (instance.PendingRemoveEntitySize() > 0)
			{
				DestroyEntity(instance.PopPendingRemoveEntity());
			}
			WorldModel instance2 = WorldModel.Instance;
			while (instance2.DestroyActorQueue.Size != 0)
			{
				(long, int, AActor)? tuple = instance2.PopDestroyActor();
				DestroyEntityActor(tuple.Value.Item1, tuple.Value.Item2, tuple.Value.Item3);
			}
			instance2.ClearIgnore();
		}
	}

	public void SetActorDataByCreature(CreatureDataComponent creatureData, AActor? actor)
	{
		SetEntityRole(creatureData);
		SetActorGravityDirection(creatureData, actor);
		SetActorLocationAndRotation(creatureData, actor);
		SetActorTags(creatureData, actor);
	}

	private void SetEntityRole(CreatureDataComponent creatureData)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		Entity entity = ((EntityComponent)creatureData).Entity;
		EEntityType entityType = creatureData.GetEntityType();
		if (((int)entityType != 2 && (int)entityType != 10) || entity.GetComponent<FollowShooterComponent>() != null)
		{
			bool flag = creatureData.GetPlayerId() == CreatureModel.Instance.GetPlayerId() || (int)entityType == 1;
			bool value = entity.GetComponent<SceneItemMovementSyncComponent>()?.HasMoveAuthority() ?? flag;
			entity.GetComponent<BaseActorComponent>().SetAutonomous(flag, value);
		}
	}

	public void SetActorGravityDirection(CreatureDataComponent creatureData, AActor? actor)
	{
		if (actor == null)
		{
			return;
		}
		Vector initGravityDirection = creatureData.GetInitGravityDirection();
		if (initGravityDirection != null)
		{
			WorldEntity worldEntity = ActorUtils.GetEntityByActor(actor)?.Entity;
			VehicleGravityComponent vehicleGravityComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<VehicleGravityComponent>() : null);
			if (vehicleGravityComponent != null)
			{
				vehicleGravityComponent.SetGravityDirectForVehicle(0, (IVector)(object)initGravityDirection);
			}
			else
			{
				((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseGravityComponent>() : null)?.SetGravityByPriority(0, (IVector)(object)initGravityDirection);
			}
		}
	}

	public void SetActorLocationAndRotation(CreatureDataComponent creatureData, AActor? actor)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (actor != null)
		{
			FVectorDouble location = creatureData.GetLocation();
			FRotator rotation = creatureData.GetRotation();
			actor.D_K2_SetActorLocationAndRotation(location, rotation, false, ref WorldGlobal.SweepHitResult, true);
			FVector val = UKismetMathLibrary.Conv_VectorDoubleToVector(location);
			EntityHandle? entityByActor = ActorUtils.GetEntityByActor(actor);
			object obj;
			if (entityByActor == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityByActor.Entity;
				obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterMoveComponent>()?.CharacterMovement);
			}
			if (obj != null)
			{
				FVector zeroVector = Vector.ZeroVector;
				FVector zeroVector2 = Vector.ZeroVector;
				((Entity)ActorUtils.GetEntityByActor(actor).Entity).GetComponent<CharacterMoveComponent>().CharacterMovement.AddReplayData(ref val, ref rotation, ref zeroVector, ref zeroVector2, (byte)0, 0f);
			}
		}
	}

	private void SetActorTags(CreatureDataComponent creatureData, AActor? actor)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null)
		{
			return;
		}
		List<string> publicTags = creatureData.GetPublicTags();
		if (publicTags == null)
		{
			return;
		}
		foreach (string item in publicTags)
		{
			Nullable dynamicFName = FNameUtil.GetDynamicFName(item);
			actor.Tags.Add(dynamicFName.Value);
		}
	}

	public bool DestroyEntityActor(long creatureDataId, int entityId, AActor? actor, bool useActorSystem = true)
	{
		bool flag = DestroyActor(actor, creatureDataId, entityId, useActorSystem);
		if (CreatureModel.Instance.EnableEntityLog)
		{
			bool flag2 = AttachToActorController.Instance.CheckAttachError(entityId);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", creatureDataId);
			buffer[1] = ("EntityId", entityId);
			buffer[2] = ("Result", flag);
			buffer[3] = ("AttachSuccess", flag2);
			instance.Info((ELogModule)9, (ELogAuthor)3, "[实体生命周期:删除实体] 删除实体Actor", (ReadOnlySpan<(string, object)>)buffer);
		}
		return flag;
	}

	public bool DestroyActor(AActor? actor, long creatureDataId, int entityId, bool useActorSystem = true)
	{
		AActor? val = actor;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		UWorld world = UObjectGlobals.GetWorld((UObject)(object)actor);
		if (world == null || !((UnrealObject)world).IsValid())
		{
			return false;
		}
		AController val2 = null;
		AActor? val3 = actor;
		APawn val4 = (APawn)(object)((val3 is APawn) ? val3 : null);
		if (val4 != null)
		{
			val2 = val4.Controller;
		}
		DestroyActorList.Clear();
		GetAttachedActors(actor, DestroyActorList, ignore: true);
		AActor destroyActor = default;
		while (ListExtensions.TryPop<AActor>((IList<AActor>)DestroyActorList, ref destroyActor))
		{
			AActor val5 = destroyActor;
			if (val5 != null && ((UnrealObject)val5).IsValid())
			{
				UWorld world2 = UObjectGlobals.GetWorld((UObject)(object)destroyActor);
				if (world2 != null && ((UnrealObject)world2).IsValid() && (object)destroyActor != val2)
				{
					AttachToActorModel.Instance.GetEntityIdByActor(destroyActor);
				}
			}
		}
		if (useActorSystem)
		{
			ActorSystem.Instance.Put($"WorldController.DestroyActor {creatureDataId}", actor, (TClearFunction)null);
		}
		else
		{
			actor.K2_DestroyActor();
		}
		return true;
	}

	private void GetAttachedActors(AActor? actor, List<AActor> outActors, bool ignore)
	{
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			if (!ignore)
			{
				outActors.Add(actor);
			}
			TArray<AActor> val = new TArray<AActor>();
			actor.GetAttachedActors(ref val, true);
			for (int i = 0; i < val.Num(); i++)
			{
				GetAttachedActors(val.Get(i), outActors, ignore: false);
			}
		}
	}

	public Nullable EnvironmentInfoUpdate(FVectorDouble location, bool isRole, bool isTeleport = false)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldModel.Instance.IsEnableEnvironmentDetecting || !isRole)
		{
			return null;
		}
		if (!GameModeModel.Instance.UseWorldPartition)
		{
			return null;
		}
		UWorld world = GlobalData.World;
		if (world == null || !((UnrealObject)world).IsValid())
		{
			return null;
		}
		FKuroVoxelInfo outVoxelInfo = new FKuroVoxelInfo();
		int errorCode = 0;
		VoxelUtils.TryGetVoxelInfo(world, location, ref outVoxelInfo, ref errorCode);
		FKuroVoxelInfo info = outVoxelInfo;
		bool flag = WorldModel.Instance.HandleEnvironmentUpdate(info);
		if (isTeleport | flag)
		{
			return ApplyEnvironmentInfo((UObject)(object)world, location, isTeleport);
		}
		return null;
	}

	public void ChangeCaveOrRoomDatalayer(UObject world, Nullable dataLayer, Nullable subDataLayer, bool isEnter)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (isEnter)
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldPartitionDataLayerState(world, dataLayer ?? FName.NAME_None, true);
			UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldPartitionDataLayerState(world, subDataLayer ?? FName.NAME_None, false);
		}
		else
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldPartitionDataLayerState(world, dataLayer ?? FName.NAME_None, false);
			UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldPartitionDataLayerState(world, subDataLayer ?? FName.NAME_None, true);
		}
	}

	private Nullable ApplyEnvironmentInfo(UObject world, FVectorDouble location, bool isTeleport)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		EStreamingHandleType eStreamingHandleType = WorldModel.Instance.ApplyEnvironmentUpdate();
		if (eStreamingHandleType == EStreamingHandleType.DoNothing)
		{
			return null;
		}
		FName value = FNameUtil.GetDynamicFName(WorldModel.Instance.CurEnvironmentInfo.DataLayerType.ToEnumString()).Value;
		FName value2 = FNameUtil.GetDynamicFName(WorldModel.Instance.CurEnvironmentInfo.SubDataLayerType.ToEnumString()).Value;
		EventSystem.Instance.Emit(EEventName.OnEncloseSpaceTypeChange, eStreamingHandleType);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("DataLayer", value);
		buffer[1] = ("SubDatalayer", value2);
		instance.Info((ELogModule)122, (ELogAuthor)61, "[WorldController]Streaming:体素参数", (ReadOnlySpan<(string, object)>)buffer);
		switch (eStreamingHandleType)
		{
		case EStreamingHandleType.ImmediateEnter:
			ChangeCaveOrRoomDatalayer(world, value, value2, isEnter: true);
			UKuroRenderingRuntimeBPPluginBPLibrary.SetIsUsingInCaveOrIndoorShadow(world, true, 20000f, 8000f);
			EventSystem.Instance.Emit(EEventName.OnOverlapEncloseSpace, p1: true);
			UKuroGameBudgetAllocatorCSharpInterface.SetGlobalCavernMode((EActorCavernMode)2);
			if (!isTeleport)
			{
				Log.Instance.Warn((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:非传送下,无过渡区域进入封闭空间", new ReadOnlySpan<(string, object)>(("Location", (object)location)));
				RequestToNearestTeleport();
			}
			else
			{
				Log.Instance.Info((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:进入封闭空间[传送]", default(ReadOnlySpan<(string, object)>));
			}
			return value;
		case EStreamingHandleType.EnterEncloseSpace:
			ChangeCaveOrRoomDatalayer(world, value, value2, isEnter: true);
			Log.Instance.Info((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:进入封闭空间", default(ReadOnlySpan<(string, object)>));
			UKuroGameBudgetAllocatorCSharpInterface.SetGlobalCavernMode((EActorCavernMode)3);
			return value;
		case EStreamingHandleType.ImmediateExit:
			ChangeCaveOrRoomDatalayer(world, value, value2, isEnter: false);
			EventSystem.Instance.Emit(EEventName.OnOverlapEncloseSpace, p1: false);
			UKuroGameBudgetAllocatorCSharpInterface.SetGlobalCavernMode((EActorCavernMode)1);
			if (!isTeleport)
			{
				Log.Instance.Warn((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:非传送下,无过渡区域退出封闭空间", new ReadOnlySpan<(string, object)>(("Location", (object)location)));
				RequestToNearestTeleport();
			}
			else
			{
				Log.Instance.Info((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:退出封闭空间[传送]", default(ReadOnlySpan<(string, object)>));
			}
			UKuroRenderingRuntimeBPPluginBPLibrary.SetIsUsingInCaveOrIndoorShadow(world, false, 20000f, 8000f);
			break;
		case EStreamingHandleType.ExitEncloseSpace:
			UKuroRenderingRuntimeBPPluginBPLibrary.SetIsUsingInCaveOrIndoorShadow(world, false, 20000f, 8000f);
			UKuroGameBudgetAllocatorCSharpInterface.SetGlobalCavernMode((EActorCavernMode)3);
			EventSystem.Instance.Emit(EEventName.OnOverlapEncloseSpace, p1: false);
			Log.Instance.Info((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:退出封闭空间", default(ReadOnlySpan<(string, object)>));
			break;
		case EStreamingHandleType.FinishExitEncloseSpace:
			UKuroGameBudgetAllocatorCSharpInterface.SetGlobalCavernMode((EActorCavernMode)1);
			ChangeCaveOrRoomDatalayer(world, value, value2, isEnter: false);
			Log.Instance.Info((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:完成退出封闭空间", default(ReadOnlySpan<(string, object)>));
			break;
		case EStreamingHandleType.FinishEnterEncloseSpace:
			UKuroRenderingRuntimeBPPluginBPLibrary.SetIsUsingInCaveOrIndoorShadow(world, true, 20000f, 8000f);
			Log.Instance.Info((ELogModule)122, (ELogAuthor)7, "[WorldController]Streaming:完成进入封闭空间", default(ReadOnlySpan<(string, object)>));
			UKuroGameBudgetAllocatorCSharpInterface.SetGlobalCavernMode((EActorCavernMode)2);
			EventSystem.Instance.Emit(EEventName.OnOverlapEncloseSpace, p1: true);
			break;
		}
		return null;
	}

	public bool IsEncloseSpace(int pbDataId, FVectorDouble location, EEntityType entityType, EntityConfigType entityConfigType, bool isSummonsAndCtrlByMe = false)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.UseWorldPartition || pbDataId == 0)
		{
			return false;
		}
		UWorld world = GlobalData.World;
		if (world == null || !((UnrealObject)world).IsValid())
		{
			return false;
		}
		if (((int)entityType == 0 || (int)entityType == 7) | isSummonsAndCtrlByMe)
		{
			return false;
		}
		Nullable val = null;
		if ((int)entityConfigType == 1)
		{
			val = ConfigEntityVoxelInfoByMapIdAndEntityId.GetConfig(GameModeModel.Instance.MapId, pbDataId, true);
		}
		if (!val.HasValue)
		{
			int errorCode = 0;
			switch (VoxelUtils.GetVoxelInfo(world, location, ref errorCode).EnvType)
			{
			case 0:
			case 1:
				return true;
			case byte.MaxValue:
				return false;
			default:
				return false;
			}
		}
		EntityVoxelInfo value = val.Value;
		switch (value.EnvType)
		{
		case 0:
		case 1:
			return true;
		case 255:
			return false;
		default:
			return false;
		}
	}

	public void RequestToNearestTeleport()
	{
		Net.Instance.Call((ERequestMessageId)29247, (IMessage)(object)UnOpenedAreaPullbackRequest.Create(), (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			UnOpenedAreaPullbackResponse val = (UnOpenedAreaPullbackResponse)msg;
			if ((int)val.ErrorCode != 300196 && (int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 24386);
			}
		}), 0);
	}

	private void OnLeaveOnlineWorld()
	{
		UKuroGameBudgetAllocatorCSharpInterface.ClearAssistantActors();
	}

	private void OnFormationChange()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			return;
		}
		UKuroGameBudgetAllocatorCSharpInterface.ClearAssistantActors();
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (!teamItem.IsMyRole())
			{
				EntityHandle? entityHandle = teamItem.EntityHandle;
				object obj;
				if (entityHandle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor);
				}
				TsBaseCharacter tsBaseCharacter = (TsBaseCharacter)obj;
				if (tsBaseCharacter != null)
				{
					UKuroGameBudgetAllocatorCSharpInterface.AddAssistantActor((AActor)(object)tsBaseCharacter);
				}
			}
		}
	}

	public void GetEntitiesInRangeWithLocation(FVectorDouble location, float distance, EEntityTypeQuery entityType, ICollection<EntityHandle> result, bool bResetArray)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (bResetArray)
		{
			result.Clear();
		}
		CharacterModel instance = CharacterModel.Instance;
		for (int i = 0; i < 9; i++)
		{
			if ((entityType & (1 << i)) == 0)
			{
				continue;
			}
			nint[] array = Array.Empty<nint>();
			FKuroGameBudgetAllocatorCSharpInterface.GetEntitiesInRangeWithLocation(ref location, distance, ref EntityHelperConstants.GlobalEntityTypeQueryName[i], ref array);
			Span<nint> span = array.AsSpan();
			for (int j = 0; j < span.Length; j++)
			{
				nint num = span[j];
				if (num == IntPtr.Zero)
				{
					continue;
				}
				object? target = GCHandle.FromIntPtr(num).Target;
				Entity val = (Entity)((target is Entity) ? target : null);
				if (val != null)
				{
					EntityHandle handleByEntity = instance.GetHandleByEntity(val);
					if (handleByEntity != null)
					{
						result.Add(handleByEntity);
					}
				}
			}
		}
	}

	public void GetEntitiesInRange(float distance, EEntityTypeQuery entityType, ICollection<EntityHandle> result, bool bResetArray, bool bContainPlayer)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if (bResetArray)
		{
			result.Clear();
		}
		List<Entity> list = new List<Entity>();
		uint num = 0u;
		EPerceptionEntityType[] globalEntityTypePerceptionType = CreatureModel.globalEntityTypePerceptionType;
		for (int i = 0; i < 9; i++)
		{
			if ((entityType & (1 << i)) != 0 && i < globalEntityTypePerceptionType.Length)
			{
				EPerceptionEntityType ePerceptionEntityType = globalEntityTypePerceptionType[i];
				if (ePerceptionEntityType != EPerceptionEntityType.Player)
				{
					num |= (uint)ePerceptionEntityType;
				}
			}
		}
		if (((entityType & 0x100) > 0) & bContainPlayer)
		{
			List<Entity> list2 = new List<Entity>();
			nint[] array = Array.Empty<nint>();
			FKuroGameBudgetAllocatorCSharpInterface.GetAllPlayerEntities(ref array);
			foreach (nint num2 in array)
			{
				if (num2 != IntPtr.Zero)
				{
					object? target = GCHandle.FromIntPtr(num2).Target;
					Entity val = (Entity)((target is Entity) ? target : null);
					if (val != null)
					{
						list2.Add(val);
					}
				}
			}
			foreach (Entity item in list2)
			{
				EntityHandle handleByEntity = CharacterModel.Instance.GetHandleByEntity(item);
				if (handleByEntity != null)
				{
					result.Add(handleByEntity);
				}
			}
		}
		nint[] OutEntities = Array.Empty<nint>();
		FKuroPerceptionCSharpInterface.GetEntitiesInPlayerPerceptionRange(distance, num, ref OutEntities);
		foreach (nint num3 in OutEntities)
		{
			if (num3 != IntPtr.Zero)
			{
				object? target2 = GCHandle.FromIntPtr(num3).Target;
				Entity val2 = (Entity)((target2 is Entity) ? target2 : null);
				if (val2 != null)
				{
					list.Add(val2);
				}
			}
		}
		foreach (Entity item2 in list)
		{
			EntityHandle handleByEntity2 = CharacterModel.Instance.GetHandleByEntity(item2);
			if (handleByEntity2 != null)
			{
				result.Add(handleByEntity2);
			}
		}
	}

	public int GetCustomEntityId(int ownerEntityId, int pos)
	{
		Entity val = EntitySystem.Instance.Get(ownerEntityId);
		if (val != null)
		{
			EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(val, (ESummonType)2, pos);
			if (summonedEntity != null)
			{
				return summonedEntity.Id;
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "无法找到伴生物拥有者实体", new ReadOnlySpan<(string, object)>(("ownerEntityId", (object)ownerEntityId)));
		}
		return 0;
	}

	public void ChangeCustomEntityState(int ownerEntityId, int pos, int skillId, int tagId)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		Entity val = EntitySystem.Instance.Get(ownerEntityId);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)49, "无法找到伴生物拥有者实体", new ReadOnlySpan<(string, object)>(("ownerEntityId", (object)ownerEntityId)));
			return;
		}
		EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(val, (ESummonType)2, pos);
		if (summonedEntity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ownerEntityId", ownerEntityId);
			buffer[1] = ("pos", pos);
			instance.Warn((ELogModule)35, (ELogAuthor)49, "无法找到伴生物", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		long? preMessageId = val.GetComponent<BaseSkillComponent>()?.GetSkill(skillId)?.CombatMessageId;
		ChangeSummonEntityStateRequest val2 = new ChangeSummonEntityStateRequest();
		val2.SummonEntityId = summonedEntity.CreatureDataId;
		val2.TagId = tagId;
		CombatNet.Instance.Call((ERequestMessageId)20372, val, (IMessage)(object)val2, (IMessage msg) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			ChangeSummonEntityStateResponse val3 = (ChangeSummonEntityStateResponse)msg;
			if ((int)val3.ErrorCode != 0)
			{
				Log.Instance.Warn((ELogModule)43, (ELogAuthor)49, "请求切换机关伴生物状态失败", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val3.ErrorCode)));
			}
		}, preMessageId);
	}

	private void ClearWaitWorldOriginFinish()
	{
		if (CheckWorldOriginFinishTimer != null)
		{
			TimerSystem.Instance.Remove(CheckWorldOriginFinishTimer);
			CheckWorldOriginFinishTimer = null;
		}
		if (CheckWorldOriginFinishPromise != null)
		{
			CustomPromise? checkWorldOriginFinishPromise = CheckWorldOriginFinishPromise;
			CheckWorldOriginFinishPromise = null;
			checkWorldOriginFinishPromise.SetResult();
		}
	}

	[AsyncStateMachine(typeof(_003CWaitWorldOriginFinishAsync_003Ed__91))]
	private UniTask WaitWorldOriginFinishAsync(string logContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitWorldOriginFinishAsync_003Ed__91 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitWorldOriginFinishAsync_003Ed__91>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartWorldOriginInUiMode_003Ed__92))]
	public UniTask StartWorldOriginInUiMode(Nullable targetOrigin = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStartWorldOriginInUiMode_003Ed__92 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetOrigin = targetOrigin;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartWorldOriginInUiMode_003Ed__92>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateWorldOriginInUiMode_003Ed__93))]
	public UniTask UpdateWorldOriginInUiMode(FVectorDouble targetOrigin)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateWorldOriginInUiMode_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetOrigin = targetOrigin;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateWorldOriginInUiMode_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEndWorldOriginInUiMode_003Ed__94))]
	public UniTask EndWorldOriginInUiMode()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEndWorldOriginInUiMode_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndWorldOriginInUiMode_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool GetIsWorldOriginInUiMode()
	{
		return IsWorldOriginInUiMode;
	}

	public void StartWorldOriginInLoadingMode(string reason)
	{
		if (!IsWorldOriginInLoadingMode)
		{
			IsWorldOriginInLoadingMode = true;
		}
		else
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "IsWorldOriginInLoadingMode 开关不成对", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void EndWorldOriginInLoadingMode(string reason, in FVectorDouble origin)
	{
		if (IsWorldOriginInLoadingMode)
		{
			if (IsWorldOriginInUiMode)
			{
				CacheWorldOrigin.DeepCopy(ref origin);
			}
			else
			{
				FixWorldOrigin(reason, in origin);
			}
			IsWorldOriginInLoadingMode = false;
		}
		else
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)39, "IsWorldOriginInLoadingMode 开关不成对", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void SetEnableWorldOriginTickCheck(string reason, bool enableCheck)
	{
		if (EnableWorldOriginTickCheck == enableCheck)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)39, "SetEnableWorldOriginTickCheck 调用不成对", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EnableWorldOriginTickCheck = enableCheck;
		Log.Instance.Info((ELogModule)83, (ELogAuthor)39, "SetEnableWorldOriginTickCheck", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
	}

	public void SetEnableWorldOrigin(bool enableWorldOrigin)
	{
		EnableWorldOrigin = enableWorldOrigin;
		Log.Instance.Info((ELogModule)83, (ELogAuthor)39, "EnableWorldOrigin", new ReadOnlySpan<(string, object)>(("EnableWorldOrigin", (object)enableWorldOrigin)));
	}

	public void SetEnableWorldOriginForPlot(bool enable, string reason)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble origin = (enable ? ((AActor)Global.BaseCharacter).D_K2_GetActorLocation() : FVectorDouble.ZeroVector);
		if (enable)
		{
			SetEnableWorldOrigin(enableWorldOrigin: true);
		}
		if (IsWorldOriginInUiMode)
		{
			CacheWorldOrigin.DeepCopy(ref origin);
		}
		else
		{
			FixWorldOrigin(reason, in origin);
		}
		if (!enable)
		{
			SetEnableWorldOrigin(enableWorldOrigin: false);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("enable", enable);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)83, (ELogAuthor)75, "剧情临时世界偏移", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void FixWorldOriginTickCheck(in FVectorDouble origin)
	{
		if (IsAllWorldOriginConditionEnable() && IsCheckFixWorldOriginPass(in origin))
		{
			FixWorldOrigin("Tick", in origin);
		}
	}

	public bool FixWorldOriginGm(in FVectorDouble origin)
	{
		if (IsAllWorldOriginConditionEnable())
		{
			FixWorldOrigin("GM", in origin);
			return true;
		}
		return false;
	}

	private bool IsWorldOriginFinish()
	{
		if (GlobalData.World == null)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)39, "IsWorldOriginFinish false No World", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (UKuroRenderingRuntimeBPPluginBPLibrary.IsWorldOriginFinish((UObject)(object)GlobalData.World))
		{
			return true;
		}
		Log.Instance.Info((ELogModule)83, (ELogAuthor)39, "IsWorldOriginFinish false", default(ReadOnlySpan<(string, object)>));
		return false;
	}

	private bool IsAllWorldOriginConditionEnable()
	{
		if (IsWorldOriginInUiMode)
		{
			return false;
		}
		if (IsWorldOriginInLoadingMode)
		{
			return false;
		}
		return true;
	}

	private bool IsCheckFixWorldOriginPass(in FVectorDouble origin)
	{
		CheckRateInternal++;
		if (CheckRateInternal < CheckRateMax)
		{
			return false;
		}
		CheckRateInternal = 0;
		if (Math.Abs(origin.X - WorldOriginValue.X) < (double)OriginNeedChangeMax && Math.Abs(origin.Y - WorldOriginValue.Y) < (double)OriginNeedChangeMax && Math.Abs(origin.Z - WorldOriginValue.Z) < (double)OriginNeedChangeMax)
		{
			return false;
		}
		if (LastSetWorldOriginFrame == Time.Instance.Frame)
		{
			return false;
		}
		if (PlotModel.Instance.IsInPlot)
		{
			return false;
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.BattleView))
		{
			return false;
		}
		if (FormationDataController.Instance.GlobalIsInFight)
		{
			return false;
		}
		int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
		Entity val = EntitySystem.Instance.Get(entityIdNoBlueprint);
		BaseTagComponent baseTagComponent = ((val != null) ? val.GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.控物中"]))
		{
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			return false;
		}
		return true;
	}

	public void SetEnableZAxisOffset(bool enable, string reason)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (EnableZAxisOffset != enable)
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null)
			{
				EnableZAxisOffset = enable;
				FixWorldOrigin(reason, ((AActor)baseCharacter).D_K2_GetActorLocation());
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("enable", enable);
				buffer[1] = ("reason", reason);
				instance.Info((ELogModule)83, (ELogAuthor)62, "SetEnableZAxisOffset", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void FixWorldOrigin(string reason, in FVectorDouble origin)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		if (LastSetWorldOriginFrame != Time.Instance.Frame)
		{
			LastWorldOriginValue.DeepCopy(WorldOriginValue);
			LastSetWorldOriginFrame = Time.Instance.Frame;
		}
		FVectorDouble val = new FVectorDouble();
		val.X = Math.Truncate(origin.X);
		val.Y = Math.Truncate(origin.Y);
		val.Z = (EnableZAxisOffset ? Math.Truncate(origin.Z) : 0.0);
		WorldOriginValue.X = val.X;
		WorldOriginValue.Y = val.Y;
		WorldOriginValue.Z = val.Z;
		if (!EnableWorldOrigin)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)39, "SetWorldOriginIgnore", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKuroRenderingRuntimeBPPluginBPLibrary.SetWorldOrigin((UObject)(object)GlobalData.World, ref val);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Origin", val);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)83, (ELogAuthor)39, "SetWorldOrigin", (ReadOnlySpan<(string, object)>)buffer);
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val2 = _003C_003Ec._003C_003E9__107_0;
		if (val2 == null)
		{
			TTimerAction val3 = (float _) =>
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.ForceUpdateCSMOnce 1", (APlayerController)null);
			};
			_003C_003Ec._003C_003E9__107_0 = val3;
			val2 = val3;
		}
		gameplayTimeInstance.Next(val2, (Stat)null, (string)null);
	}

	public void ToWorldRelativeLocation(IVector location, IVector outRelative)
	{
		if (!EnableWorldOrigin)
		{
			((IVector2D)outRelative).X = ((IVector2D)location).X;
			((IVector2D)outRelative).Y = ((IVector2D)location).Y;
			outRelative.Z = location.Z;
		}
		else
		{
			((IVector2D)outRelative).X = ((IVector2D)location).X - WorldOriginValue.X;
			((IVector2D)outRelative).Y = ((IVector2D)location).Y - WorldOriginValue.Y;
			outRelative.Z = location.Z - WorldOriginValue.Z;
		}
	}

	public static WorldController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new WorldController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WorldController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
