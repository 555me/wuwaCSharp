using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Gameplay.RhythmGame;
using AkiClient.Game.Aki.Data.Level.PlaneYinyou.BP;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[Controller(0)]
public class RhythmGameController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnWorldDone_003Eb__32_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmGameController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmGameController rhythmGameController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rhythmGameController.StartRhythmGame();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnWorldDone_003Eb__32_0_003Ed>(ref val2, ref this);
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
	private struct _003CLoadRhythmGameConfigAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					ResourceSystem.Instance.LoadAsync<BP_RhythmGameConfig_C>("/Game/Aki/Data/Gameplay/RhythmGame/DefaultRhythmGameConfig.DefaultRhythmGameConfig", (Action<BP_RhythmGameConfig_C, string>)((BP_RhythmGameConfig_C? bP_RhythmGameConfig_C, string _) =>
					{
						if (bP_RhythmGameConfig_C != null)
						{
							if (bP_RhythmGameConfig_C != null)
							{
								bP_RhythmGameConfig_C.Config.GlobalTimeOffset = 0f;
								RhythmGameModel.Instance.RhythmGameConfig = bP_RhythmGameConfig_C;
								RhythmGameModel.Instance.FeverCeiling = bP_RhythmGameConfig_C.Config.FeverScoreMax;
								RhythmGameModel.Instance.InitializeScoreMultipliers();
								tcs.TrySetResult(true);
							}
							else
							{
								tcs.TrySetResult(false);
							}
						}
						else
						{
							tcs.TrySetResult(false);
						}
					}), 100, "js_undefined");
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadRhythmGameConfigAsync_003Ed__37>(ref val, ref this);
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
	private struct _003CLoadRhythmGameItemAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmGameController _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmGameController rhythmGameController = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "LoadRhythmGameSceneItemAsync", default(ReadOnlySpan<(string, object)>));
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)new List<UniTask<bool>>
					{
						rhythmGameController.LoadShipActorAsync(),
						rhythmGameController.LoadRhythmGameConfigAsync()
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CLoadRhythmGameItemAsync_003Ed__35>(ref val, ref this);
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
	private struct _003CLoadShipActorAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public RhythmGameController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					RhythmGameController rhythmGameController = _003C_003E4__this;
					UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
					ResourceSystem.Instance.LoadTypeAsync("BP_Plane_C", (Action)(() =>
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0015: Unknown result type (might be due to invalid IL or missing references)
						rhythmGameController.ShipActor = ActorSystem.Instance.Get(BP_Plane_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_Plane_C;
						if (rhythmGameController.ShipActor != null)
						{
							tcs.TrySetResult(true);
						}
						else
						{
							tcs.TrySetResult(false);
						}
					}), "js_undefined");
					val = tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadShipActorAsync_003Ed__36>(ref val, ref this);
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
	private struct _003CStartRhythmGame_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RhythmGameController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RhythmGameController rhythmGameController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "StartRhythmGame", default(ReadOnlySpan<(string, object)>));
					Nullable config = ConfigRhythmShipLevelById.GetConfig(RhythmShipModel.Instance.RhythmShipLevelId, true);
					object musicEvent;
					if (!config.HasValue)
					{
						musicEvent = null;
					}
					else
					{
						RhythmShipLevel valueOrDefault = config.GetValueOrDefault();
						musicEvent = valueOrDefault.Music;
					}
					rhythmGameController.MusicEvent = (string?)musicEvent;
					AudioSystem.Instance.PreloadAudioEvent(rhythmGameController.MusicEvent);
					UniTask val = rhythmGameController.LoadRhythmGameItemAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartRhythmGame_003Ed__34>(ref val2, ref this);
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
				int roleId = RhythmShipModel.Instance.ActivityData?.CurrentRole ?? 0;
				if (RhythmShipModel.Instance.GetCurrentLevelIsMainLine())
				{
					roleId = 0;
				}
				rhythmGameController.StartRhythmGameInternal(roleId);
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

	private const int SplineEntityId = 229800000;

	private const string RhythmGameConfigPath = "/Game/Aki/Data/Gameplay/RhythmGame/DefaultRhythmGameConfig.DefaultRhythmGameConfig";

	private const int LockInputAfterFinishTime = 300;

	private BP_Plane_C? ShipActor;

	private TsGameSplineActor? SplineActor;

	private USplineComponent? SplineComp;

	private UKuroRhythmGameManager? RhythmGameManager;

	private bool ChangedCamera;

	private int RhythmGameManagerTickId = -1;

	private FKuroRhythmChartData? RhythmGameData;

	private string? MusicEvent;

	private int StartEffectHandle = -1;

	private float TotalOffset;

	private bool IsPause;

	private bool IsDisableRecordUpLoad;

	private bool IsBeginPlayMusic;

	private int[] GuideIds = Array.Empty<int>();

	public bool PlayerCanInput;

	private bool LineHoldKeyPressed;

	private int MusicEventHandle;

	private int CurrentGuideId;

	private int HoldNoteEventHandle;

	private int FeverLoopEventHandle;

	private float CachedTimeOffset;

	private bool IsAccumulatingTimeOffset;

	private readonly float TimeOffsetApplySpeed = 0.3f;

	private int FeverTimes;

	public TimerSystemInstance? RhythmGameTimerSystem;

	private int RoleFeverAudioHandle;

	private bool IsEnterRhythmGame;

	private static RhythmGameController? _Instance;

	public static RhythmGameController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void OnWorldDone()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		FeverTimes = 0;
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int? num;
		if (!instanceDungeon.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.InstSubType;
		}
		if (num != 53)
		{
			IsEnterRhythmGame = false;
			ClearCache();
			return;
		}
		IsEnterRhythmGame = true;
		ClearCache();
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		GameModeController.Instance.AddWorldDoneBlocker([AsyncStateMachine(typeof(_003C_003COnWorldDone_003Eb__32_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnWorldDone_003Eb__32_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnWorldDone_003Eb__32_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	protected override bool OnLeaveLevel()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnterRhythmGame)
		{
			return ((ControllerBase)this).OnLeaveLevel();
		}
		if (MusicEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(MusicEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			MusicEventHandle = 0;
		}
		if (HoldNoteEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(HoldNoteEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			HoldNoteEventHandle = 0;
		}
		if (FeverLoopEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(FeverLoopEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			FeverLoopEventHandle = 0;
		}
		if (EventSystem.Instance.Has<EUiViewName, int>(EEventName.OpenView, OnOpenView))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		}
		if (EventSystem.Instance.Has<EUiViewName, int>(EEventName.CloseView, OnCloseView))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		}
		IsEnterRhythmGame = false;
		return ((ControllerBase)this).OnLeaveLevel();
	}

	[AsyncStateMachine(typeof(_003CStartRhythmGame_003Ed__34))]
	private UniTask StartRhythmGame()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStartRhythmGame_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartRhythmGame_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRhythmGameItemAsync_003Ed__35))]
	private UniTask LoadRhythmGameItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRhythmGameItemAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRhythmGameItemAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadShipActorAsync_003Ed__36))]
	private UniTask<bool> LoadShipActorAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadShipActorAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadShipActorAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRhythmGameConfigAsync_003Ed__37))]
	private UniTask<bool> LoadRhythmGameConfigAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRhythmGameConfigAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRhythmGameConfigAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StartRhythmGameInternal(int roleId)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----[StartRhythmGameInternal]----", default(ReadOnlySpan<(string, object)>));
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----InitTimerSystem----", default(ReadOnlySpan<(string, object)>));
		InitTimerSystem();
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----InitializeRhythmGameShipController----", default(ReadOnlySpan<(string, object)>));
		if (ShipActor != null)
		{
			RhythmGameShipController.Instance.Initialize(ShipActor);
		}
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----FindSplineEntity----", default(ReadOnlySpan<(string, object)>));
		SplineActor = ActorSystem.Instance.Get(TsGameSplineActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as TsGameSplineActor;
		SplineComp = GameSplineUtils.InitGameSplineBySplineEntity(229800000, SplineActor);
		RhythmGameModel.Instance.CurSplineComponent = SplineComp;
		Vector splineLocation = RhythmGameModel.Instance.SplineLocation;
		FVectorDouble val = ((AActor)SplineActor).D_K2_GetActorLocation();
		splineLocation.FromUeVector(ref val);
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----FindRhythmGameManagerActor----", default(ReadOnlySpan<(string, object)>));
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroRhythmGameManager.StaticClass()));
		RhythmGameManager = (UKuroRhythmGameManager?)(object)((subsystem is UKuroRhythmGameManager) ? subsystem : null);
		FKuroRhythmGameConfig config = RhythmGameModel.Instance.RhythmGameConfig.Config;
		config.GlobalTimeOffset += (float)(RhythmShipModel.Instance.LocalCalibrationValue / 1000);
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----StartRhythmGame----", default(ReadOnlySpan<(string, object)>));
		TArray<FKuroRhythmSkillEffectParam> rhythmGameSkillEffectParam = RhythmGameUtil.GetRhythmGameSkillEffectParam(roleId);
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		if (rhythmGameManager != null)
		{
			FKuroRhythmGameConfig config2 = RhythmGameModel.Instance.RhythmGameConfig.Config;
			rhythmGameManager.InitializeGame(ref config2, ref rhythmGameSkillEffectParam, (AActor)(object)ShipActor, SplineComp);
		}
		RhythmGameModel.Instance.ForceTargetActor = (AActor?)(object)ShipActor;
		CameraController.Instance.MainModel.FightCamera.LogicComponent.EnterSpecialGameplayCamera(2);
		ChangedCamera = true;
		UKuroRhythmGameManager? rhythmGameManager2 = RhythmGameManager;
		if (rhythmGameManager2 != null)
		{
			rhythmGameManager2.SetShipMovementSpeed(RhythmGameModel.Instance.GetCurrentSpeedLevelConfig().Speed);
		}
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----LoadMusicGameConfig----", default(ReadOnlySpan<(string, object)>));
		Nullable config3 = ConfigRhythmSubLevelById.GetConfig(RhythmShipModel.Instance.RhythmShipSubLevelId, true);
		int num;
		RhythmSubLevel valueOrDefault;
		if (!config3.HasValue)
		{
			num = 10;
		}
		else
		{
			valueOrDefault = config3.GetValueOrDefault();
			num = valueOrDefault.JsonId;
		}
		Nullable config4 = ConfigMusicGameDataById.GetConfig(num, true);
		object obj;
		if (!config3.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = config3.GetValueOrDefault();
			obj = valueOrDefault.Guide();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		GuideIds = (int[])obj;
		RhythmGamePerformanceCameraConfig startCameraConfig = RhythmGameModel.Instance.RhythmGameConfig.StartCameraConfig;
		EventSystem.Instance.Emit(EEventName.OnRhythmGameStartPhase, startCameraConfig);
		float num2;
		MusicGameData valueOrDefault2;
		if (!config4.HasValue)
		{
			num2 = 0f;
		}
		else
		{
			valueOrDefault2 = config4.GetValueOrDefault();
			num2 = valueOrDefault2.BgmOffset;
		}
		TotalOffset = 0f - num2 + startCameraConfig.Time;
		RhythmGameManager.NoteEventTimeOffset = startCameraConfig.Time;
		FKuroRhythmChartData rhythmGameData = new FKuroRhythmChartData();
		UKuroRhythmGameManager? rhythmGameManager3 = RhythmGameManager;
		if (rhythmGameManager3 != null)
		{
			object obj2;
			if (!config4.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault2 = config4.GetValueOrDefault();
				obj2 = valueOrDefault2.Data;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			rhythmGameManager3.ParseChartDataFromJson((string)obj2, ref rhythmGameData);
		}
		RhythmGameData = rhythmGameData;
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----StartRhythmGame End----", default(ReadOnlySpan<(string, object)>));
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "----AddGameEvent----", default(ReadOnlySpan<(string, object)>));
		UKuroRhythmGameManager? rhythmGameManager4 = RhythmGameManager;
		if (rhythmGameManager4 != null)
		{
			rhythmGameManager4.OnNoteResult.Add((Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat>)OnNoteResult);
		}
		UKuroRhythmGameManager? rhythmGameManager5 = RhythmGameManager;
		if (rhythmGameManager5 != null)
		{
			rhythmGameManager5.OnAllNotesFinished.Add((Action)AllNotesFinished);
		}
		UKuroRhythmGameManager? rhythmGameManager6 = RhythmGameManager;
		if (rhythmGameManager6 != null)
		{
			rhythmGameManager6.OnFeverStateChanged.Add((Action<bool>)OnFeverStateChanged);
		}
		UKuroRhythmGameManager? rhythmGameManager7 = RhythmGameManager;
		if (rhythmGameManager7 != null)
		{
			rhythmGameManager7.OnHiddenScoreLevelChanged.Add((Action<int, int>)OnHiddenScoreLevelChanged);
		}
		UKuroRhythmGameManager? rhythmGameManager8 = RhythmGameManager;
		if (rhythmGameManager8 != null)
		{
			rhythmGameManager8.OnFeverScoreChanged.Add((Action<int, int>)OnFeverScoreChanged);
		}
		UKuroRhythmGameManager? rhythmGameManager9 = RhythmGameManager;
		if (rhythmGameManager9 != null)
		{
			rhythmGameManager9.OnJumpEvent.Add((Action<float>)OnJumpEvent);
		}
		UKuroRhythmGameManager? rhythmGameManager10 = RhythmGameManager;
		if (rhythmGameManager10 != null)
		{
			rhythmGameManager10.OnTrackSwitched.Add((Action<int, int>)OnTrackSwitched);
		}
		UKuroRhythmGameManager? rhythmGameManager11 = RhythmGameManager;
		if (rhythmGameManager11 != null)
		{
			rhythmGameManager11.OnHoldScoreUpdated.Add((Action<int, int>)OnHoldScoreUpdated);
		}
		UKuroRhythmGameManager? rhythmGameManager12 = RhythmGameManager;
		if (rhythmGameManager12 != null)
		{
			rhythmGameManager12.OnGameEvent.Add((Action<EKuroRhythmChartEventType>)OnGameEvent);
		}
		UKuroRhythmGameManager? rhythmGameManager13 = RhythmGameManager;
		if (rhythmGameManager13 != null)
		{
			UKuroRhythmGameJudgement judgementSystem = rhythmGameManager13.JudgementSystem;
			if (judgementSystem != null)
			{
				judgementSystem.OnTunnelFlickSwitch.Add((Action<bool>)OnTunnelFlickSwitch);
			}
		}
		UKuroRhythmGameManager? rhythmGameManager14 = RhythmGameManager;
		if (rhythmGameManager14 != null)
		{
			UKuroRhythmGameJudgement judgementSystem2 = rhythmGameManager14.JudgementSystem;
			if (judgementSystem2 != null)
			{
				judgementSystem2.OnLineHitTrigger.Add((Action)OnLineHitTrigger);
			}
		}
		UKuroRhythmGameManager? rhythmGameManager15 = RhythmGameManager;
		if (rhythmGameManager15 != null)
		{
			UKuroRhythmGameJudgement judgementSystem3 = rhythmGameManager15.JudgementSystem;
			if (judgementSystem3 != null)
			{
				judgementSystem3.OnAutoJudgeCountChange.Add((Action<int>)OnAutoJudgeCountChange);
			}
		}
		UKuroRhythmGameManager? rhythmGameManager16 = RhythmGameManager;
		if (rhythmGameManager16 != null)
		{
			UKuroRhythmGameJudgement judgementSystem4 = rhythmGameManager16.JudgementSystem;
			if (judgementSystem4 != null)
			{
				judgementSystem4.OnHoldNoteInputReleased.Add((Action)OnHoldNoteStop);
			}
		}
		UKuroRhythmGameManager? rhythmGameManager17 = RhythmGameManager;
		if (rhythmGameManager17 != null)
		{
			UKuroRhythmGameJudgement judgementSystem5 = rhythmGameManager17.JudgementSystem;
			if (judgementSystem5 != null)
			{
				judgementSystem5.OnHoldNoteTimeout.Add((Action)OnHoldNoteStop);
			}
		}
		UKuroRhythmGameManager? rhythmGameManager18 = RhythmGameManager;
		if (rhythmGameManager18 != null)
		{
			UKuroRhythmGameJudgement judgementSystem6 = rhythmGameManager18.JudgementSystem;
			if (judgementSystem6 != null)
			{
				judgementSystem6.OnHoldNoteTimeout.Add((Action)OnHoldNoteTimeout);
			}
		}
		UKuroRhythmGameManager? rhythmGameManager19 = RhythmGameManager;
		bool? flag;
		if (rhythmGameManager19 == null)
		{
			flag = null;
		}
		else
		{
			UKuroRhythmGameJudgement judgementSystem7 = rhythmGameManager19.JudgementSystem;
			flag = ((judgementSystem7 != null) ? new bool?(judgementSystem7.IsDisableRecordUpLoad()) : ((bool?)null));
		}
		bool? flag2 = flag;
		IsDisableRecordUpLoad = flag2 == true;
		SpawnStartEffect();
		RhythmGameManagerTickId = TickSystem.Instance.Add((Action<float>)RhythmGameManagerTick, "RhythmGameManager", (ETickingGroup)0, true, 0, false).Id;
		int remainUpgradeRatingCount = RhythmGameManager.JudgementSystem.GetRemainUpgradeRatingCount();
		UiManager.Instance.OpenView(EUiViewName.RhythmShipGameView, new RhythmShipGameViewOpenParam
		{
			RoleId = roleId,
			AutoJudgeCount = remainUpgradeRatingCount
		});
		LoadMusicAndPause();
		AudioSystem.Instance.PostEvent("play_ui_rhythmship_gameship_start");
		PlayStartingCameraAnim();
	}

	private void InitTimerSystem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		if (RhythmGameTimerSystem != null)
		{
			RhythmGameTimerSystem.Clear();
		}
		RhythmGameTimerSystem = new TimerSystemInstance();
	}

	private void ClearTimerSystem()
	{
		if (RhythmGameTimerSystem != null)
		{
			RhythmGameTimerSystem.Clear();
			RhythmGameTimerSystem = null;
		}
	}

	public void GetOffsetFromMusic()
	{
		if (!IsBeginPlayMusic || MusicEventHandle == 0 || IsPause)
		{
			return;
		}
		float num = CurrentPlayedTime() * 1000f;
		int? sourcePlayPositionWithExtrapolation = AudioSystem.Instance.GetSourcePlayPositionWithExtrapolation(MusicEventHandle, true);
		if (!sourcePlayPositionWithExtrapolation.HasValue)
		{
			Log.Instance.Warn((ELogModule)328, (ELogAuthor)32, "audioTime is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		float num2 = (float)sourcePlayPositionWithExtrapolation.Value - num;
		if (Math.Abs(num2) > 500f)
		{
			Log.Instance.Error((ELogModule)328, (ELogAuthor)32, "GetOffsetFromMusic Offset too large", new ReadOnlySpan<(string, object)>(("Offset", (object)num2)));
			CachedTimeOffset = 0f;
			IsAccumulatingTimeOffset = false;
			UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
			rhythmGameManager.GameplayTimeOffset += num2 / 1000f;
		}
		else
		{
			ApplyAudioTimeOffset(num2);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("GameMusicTime", num);
		buffer[1] = ("AudioTime", sourcePlayPositionWithExtrapolation.Value);
		buffer[2] = ("Offset", num2);
		instance.Info((ELogModule)328, (ELogAuthor)32, "MusicSyncBeat", (ReadOnlySpan<(string, object)>)buffer);
	}

	public UKuroRhythmGameShipController? GetRhythmGameShipController()
	{
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		if (rhythmGameManager == null)
		{
			return null;
		}
		return rhythmGameManager.ShipController;
	}

	public void OnPlayerInputDown(EKuroRhythmGameInputType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 4)
		{
			LineHoldKeyPressed = true;
		}
		if (PlayerCanInput)
		{
			UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
			if (rhythmGameManager != null)
			{
				rhythmGameManager.OnPlayerInputDown(type);
			}
		}
	}

	public void OnPlayerInputUp(EKuroRhythmGameInputType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 4)
		{
			LineHoldKeyPressed = false;
		}
		if (PlayerCanInput)
		{
			UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
			if (rhythmGameManager != null)
			{
				rhythmGameManager.OnPlayerInputUp(type);
			}
		}
	}

	private void OnGameEvent(EKuroRhythmChartEventType eventType)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Invalid comparison between Unknown and I4
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "OnGameEvent", new ReadOnlySpan<(string, object)>(("event", (object)eventType)));
		switch (eventType - 1)
		{
		case 2:
		{
			if (CurrentGuideId < GuideIds.Length)
			{
				GuideController.Instance.TryStartGuide(GuideIds[CurrentGuideId++]);
				break;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("GuideId length", GuideIds.Length);
			buffer[1] = ("CurrentGuideId", CurrentGuideId);
			instance.Info((ELogModule)328, (ELogAuthor)32, "OnGameEvent out of range", (ReadOnlySpan<(string, object)>)buffer);
			break;
		}
		case 4:
			RhythmGameShipController.Instance.StopLockIconEffect();
			EventSystem.Instance.Emit(EEventName.OnRhythmGameFreePhase, p1: true);
			RhythmGameModel.Instance.OnRoadMode = false;
			break;
		case 0:
		case 3:
			RhythmGameShipController.Instance.SpawnLockIcon();
			EventSystem.Instance.Emit(EEventName.OnRhythmGameFreePhase, p1: false);
			RhythmGameModel.Instance.OnRoadMode = (int)eventType == 1;
			break;
		case 1:
			break;
		}
	}

	private void SpawnStartEffect()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		RhythmGamePerformanceCameraConfig startCameraConfig = RhythmGameModel.Instance.RhythmGameConfig.StartCameraConfig;
		float num = startCameraConfig.Time * RhythmGameModel.Instance.GetCurrentSpeedLevelConfig().Speed;
		FVectorDouble val = SplineComp.D_GetLocationAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1);
		FTransformDouble value = new FTransformDouble();
		value.SetLocation(ref val);
		FRotator rotationAtDistanceAlongSpline = SplineComp.GetRotationAtDistanceAlongSpline(num, (ESplineCoordinateSpace)1);
		FQuat val2 = rotationAtDistanceAlongSpline.Quaternion();
		value.SetRotation(ref val2);
		StartEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Start.DA_Fx_Group_Start", "[RhythmGameController] Spawn Start Effect");
		RhythmGameTimerSystem.Delay((TTimerAction)((float _) =>
		{
			RhythmGameShipController.Instance.SpawnStartTrailEffect();
			PlayerCanInput = true;
		}), startCameraConfig.Time * 1000f, (Stat)null, (string)null, true, 1f);
		RhythmGameTimerSystem.Delay((TTimerAction)((float _) =>
		{
			if (StartEffectHandle != -1)
			{
				EffectSystem.Instance.StopEffectById(StartEffectHandle, "[RhythmGameController] Stop Start Effect", immediately: false);
				StartEffectHandle = -1;
			}
		}), (startCameraConfig.Time + 2f) * 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void LoadMusicAndPause()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (MusicEvent == null)
		{
			return;
		}
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "PlayMusic", new ReadOnlySpan<(string, object)>(("curLevelConfig.Music", (object)MusicEvent)));
		MusicEventHandle = AudioSystem.Instance.PostEvent(MusicEvent, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)128,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 7 && !IsBeginPlayMusic)
				{
					AudioSystem.Instance.ExecuteAction(MusicEventHandle, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
					{
						TransitionDuration = 0
					});
					AudioSystem.Instance.SeekOnEvent(MusicEvent, 0, (Nullable)new SeekOnEventArgs
					{
						Handle = MusicEventHandle
					});
				}
			}
		});
	}

	private void PlayStartingCameraAnim()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		if (rhythmGameManager != null)
		{
			rhythmGameManager.StartGame();
		}
		RhythmGameTimerSystem.Delay((TTimerAction)((float _) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			AudioSystem.Instance.ExecuteAction(MusicEventHandle, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			IsBeginPlayMusic = true;
		}), TotalOffset * 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearCache()
	{
		if (SplineActor != null && ((UnrealObject)SplineActor).IsValid())
		{
			ActorSystem.Instance.Put("RhythmGameController.ClearCacheSpline", (AActor)(object)SplineActor, (TClearFunction)null);
			SplineActor = null;
		}
		if (ShipActor != null && ((UnrealObject)ShipActor).IsValid())
		{
			ActorSystem.Instance.Put("RhythmGameController.ClearCacheShip", (AActor)(object)ShipActor, (TClearFunction)null);
			ShipActor = null;
		}
		if (SplineComp != null && ((UnrealObject)SplineComp).IsValid())
		{
			SplineComp = null;
		}
		if (RhythmGameManager != null && ((UnrealObject)RhythmGameManager).IsValid())
		{
			RhythmGameManager.OnNoteResult.Remove((Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat>)OnNoteResult);
			RhythmGameManager.OnAllNotesFinished.Remove((Action)AllNotesFinished);
			RhythmGameManager.OnFeverStateChanged.Remove((Action<bool>)OnFeverStateChanged);
			RhythmGameManager.OnHiddenScoreLevelChanged.Remove((Action<int, int>)OnHiddenScoreLevelChanged);
			RhythmGameManager.OnFeverScoreChanged.Remove((Action<int, int>)OnFeverScoreChanged);
			RhythmGameManager.OnJumpEvent.Remove((Action<float>)OnJumpEvent);
			RhythmGameManager.OnTrackSwitched.Remove((Action<int, int>)OnTrackSwitched);
			RhythmGameManager.OnHoldScoreUpdated.Remove((Action<int, int>)OnHoldScoreUpdated);
			RhythmGameManager.OnGameEvent.Remove((Action<EKuroRhythmChartEventType>)OnGameEvent);
			UKuroRhythmGameJudgement judgementSystem = RhythmGameManager.JudgementSystem;
			if (judgementSystem != null)
			{
				judgementSystem.OnTunnelFlickSwitch.Remove((Action<bool>)OnTunnelFlickSwitch);
			}
			UKuroRhythmGameJudgement judgementSystem2 = RhythmGameManager.JudgementSystem;
			if (judgementSystem2 != null)
			{
				judgementSystem2.OnLineHitTrigger.Remove((Action)OnLineHitTrigger);
			}
			UKuroRhythmGameJudgement judgementSystem3 = RhythmGameManager.JudgementSystem;
			if (judgementSystem3 != null)
			{
				judgementSystem3.OnAutoJudgeCountChange.Remove((Action<int>)OnAutoJudgeCountChange);
			}
			UKuroRhythmGameJudgement judgementSystem4 = RhythmGameManager.JudgementSystem;
			if (judgementSystem4 != null)
			{
				judgementSystem4.OnHoldNoteInputReleased.Remove((Action)OnHoldNoteStop);
			}
			UKuroRhythmGameJudgement judgementSystem5 = RhythmGameManager.JudgementSystem;
			if (judgementSystem5 != null)
			{
				judgementSystem5.OnHoldNoteTimeout.Remove((Action)OnHoldNoteStop);
			}
			UKuroRhythmGameJudgement judgementSystem6 = RhythmGameManager.JudgementSystem;
			if (judgementSystem6 != null)
			{
				judgementSystem6.OnHoldNoteTimeout.Remove((Action)OnHoldNoteTimeout);
			}
			RhythmGameManager.Cleanup();
			RhythmGameManager = null;
		}
		if (ChangedCamera)
		{
			CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitSpecialGameplayCamera();
			ChangedCamera = false;
		}
		if (StartEffectHandle != -1)
		{
			EffectSystem.Instance.StopEffectById(StartEffectHandle, "[RhythmGameController] Stop Start Effect", immediately: false);
			StartEffectHandle = -1;
		}
		if (RhythmGameManagerTickId != -1)
		{
			TickSystem.Instance.Remove(RhythmGameManagerTickId);
			RhythmGameManagerTickId = -1;
		}
		RhythmGameShipController.Instance.Release();
		IsBeginPlayMusic = false;
		RhythmGameModel.Instance.CurSpeedLevelConfigIndex = 0;
		ClearTimerSystem();
		StopRoleFeverAudio();
		IsPause = false;
		GuideIds = Array.Empty<int>();
		CurrentGuideId = 0;
		IsAccumulatingTimeOffset = false;
		CachedTimeOffset = 0f;
	}

	private void RhythmGameManagerTick(float deltaTime)
	{
		if (IsPause)
		{
			return;
		}
		GetOffsetFromMusic();
		if (IsAccumulatingTimeOffset && CachedTimeOffset != 0f)
		{
			UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
			if (rhythmGameManager != null && ((UnrealObject)rhythmGameManager).IsValid())
			{
				float num = Math.Min(Math.Abs(CachedTimeOffset), TimeOffsetApplySpeed * deltaTime / 1000f) * (float)Math.Sign(CachedTimeOffset);
				UKuroRhythmGameManager? rhythmGameManager2 = RhythmGameManager;
				rhythmGameManager2.GameplayTimeOffset += num;
				CachedTimeOffset -= num;
				if (Math.Abs(CachedTimeOffset) < 0.0001f)
				{
					CachedTimeOffset = 0f;
					IsAccumulatingTimeOffset = false;
				}
			}
		}
		UKuroRhythmGameManager? rhythmGameManager3 = RhythmGameManager;
		if (rhythmGameManager3 != null && ((UnrealObject)rhythmGameManager3).IsValid())
		{
			RhythmGameManager.Tick(deltaTime);
		}
		if (RhythmGameTimerSystem != null)
		{
			RhythmGameTimerSystem.Tick((double)deltaTime);
		}
	}

	private void OnNoteResult(int noteIndex, EKuroRhythmGameNoteType noteType, EKuroRhythmGameRating result, FVectorDouble worldPosition, FQuat rotation)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("noteIndex", noteIndex);
		buffer[1] = ("noteType", noteType);
		buffer[2] = ("result", result);
		instance.Info((ELogModule)328, (ELogAuthor)32, "OnNoteResult: ", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem instance2 = EventSystem.Instance;
		Nullable p = result;
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		instance2.Emit<Nullable, FKuroRhythmGameStatistics>(EEventName.OnRhythmGameNoteResultUpdate, p, (rhythmGameManager != null) ? rhythmGameManager.Statistics : null);
		if ((int)result != 4)
		{
			PlayHitResultEffect(noteType, worldPosition, rotation);
			if ((int)noteType == 3 || (int)noteType == 4)
			{
				RhythmGameShipController.Instance.TriggerTunnelTranslationAnim((int)noteType == 3);
			}
			RhythmGameShipController.Instance.TriggerHitLockEffect();
			PlayHitAudioEvent(noteType);
		}
	}

	private void PlayHitAudioEvent(EKuroRhythmGameNoteType noteType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		double hitTime = Time.Instance.Now;
		Func<string, int> func = (string eventName) =>
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			return AudioSystem.Instance.PostEvent(eventName, (AActor)null, (Nullable)new PostEventArgs
			{
				CallbackMask = (ECallbackMask)8,
				CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Invalid comparison between Unknown and I4
					if ((int)callbackType == 3)
					{
						_ = Time.Instance.Now;
						_ = hitTime;
					}
				}
			});
		};
		switch (noteType - 7)
		{
		case 2:
			func("play_ui_rhythmship_gamenote_line");
			break;
		case 3:
			if (HoldNoteEventHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(HoldNoteEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
			HoldNoteEventHandle = func("play_ui_rhythmship_gamenote_line_loop");
			break;
		case 4:
			func("play_ui_rhythmship_gamenote_air");
			break;
		case 0:
		case 1:
			func("play_ui_rhythmship_gamenote_spin");
			break;
		default:
			func("play_ui_rhythmship_gamenote_normal");
			break;
		}
	}

	private void OnHoldNoteStop()
	{
		if (HoldNoteEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(HoldNoteEventHandle, (EAudioActionType)0, (Nullable)null);
			HoldNoteEventHandle = 0;
		}
	}

	private void OnHoldNoteTimeout()
	{
		AudioSystem.Instance.PostEvent("play_ui_rhythmship_gamenote_line");
	}

	private void OnFeverStateChanged(bool bFeverActive)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "OnFeverStateChanged", new ReadOnlySpan<(string, object)>(("bFeverActive", (object)bFeverActive)));
		EventSystem.Instance.Emit(EEventName.OnRhythmGameFeverModeChanged, bFeverActive);
		if (bFeverActive)
		{
			if (FeverLoopEventHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(FeverLoopEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
			FeverLoopEventHandle = AudioSystem.Instance.PostEvent("play_ui_rhythmship_gamefever_start_loop");
			FeverTimes++;
		}
		else
		{
			if (FeverLoopEventHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(FeverLoopEventHandle, (EAudioActionType)0, (Nullable)null);
			}
			AudioSystem.Instance.PostEvent("play_ui_rhythmship_gamefever_end");
		}
	}

	private void OnHiddenScoreLevelChanged(int newLevel, int oldLevel)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("newLevel", newLevel - 1);
		buffer[1] = ("oldLevel", oldLevel - 1);
		instance.Info((ELogModule)328, (ELogAuthor)32, "OnHiddenScoreLevelChanged: ", (ReadOnlySpan<(string, object)>)buffer);
		RhythmGameModel.Instance.CurSpeedLevelConfigIndex = newLevel - 1;
		if (newLevel > oldLevel)
		{
			AudioSystem.Instance.PostEvent("play_ui_rhythmship_gamespeedlevel_up");
		}
		else
		{
			AudioSystem.Instance.PostEvent("play_ui_rhythmship_gamespeedlevel_down");
		}
	}

	private void OnFeverScoreChanged(int newScore, int oldScore)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("newScore", newScore);
		buffer[1] = ("oldScore", oldScore);
		instance.Info((ELogModule)328, (ELogAuthor)32, "OnFeverScoreChanged: ", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Emit(EEventName.OnRhythmGameFeverScoreChanged, newScore, oldScore);
	}

	private void AllNotesFinished()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		RhythmGamePerformanceCameraConfig endCameraConfig = RhythmGameModel.Instance.RhythmGameConfig.EndCameraConfig;
		EventSystem.Instance.Emit(EEventName.OnRhythmGameEndPhase, endCameraConfig);
		IsBeginPlayMusic = false;
		RhythmGameTimerSystem.Delay((TTimerAction)((float _) =>
		{
			PlayerCanInput = false;
		}), 300f, (Stat)null, (string)null, true, 1f);
		if (endCameraConfig.Time > 0.02f)
		{
			RhythmGameTimerSystem.Delay((TTimerAction)((float _) =>
			{
				OnStopRhythmGame();
			}), endCameraConfig.Time * 1000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			OnStopRhythmGame();
		}
	}

	public void OnStopRhythmGame(bool isQuit = false)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected I4, but got Unknown
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "OnAllNotesFinished", default(ReadOnlySpan<(string, object)>));
		if (FeverLoopEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(FeverLoopEventHandle, (EAudioActionType)0, (Nullable)null);
		}
		RhythmResultPayload payload = RhythmResultPayload.Create();
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		FKuroRhythmGameStatistics val = ((rhythmGameManager != null) ? rhythmGameManager.Statistics : null);
		payload.Score = ((val != null) ? val.TotalScore : 0);
		int num = ((val != null) ? val.PerfectCount : 0);
		int num2 = ((val != null) ? val.GreatCount : 0);
		int num3 = ((val != null) ? val.GoodCount : 0);
		int num4 = ((val != null) ? val.BadCount : 0);
		int num5 = ((val != null) ? val.MissCount : 0);
		int[] array = new int[5] { num, num2, num3, num4, num5 };
		foreach (int num6 in array)
		{
			payload.JudgementCount.Add(num6);
		}
		payload.MaxCombo = ((val != null) ? val.MaxCombo : 0);
		payload.CostSecond = (int)CurrentPlayedTime();
		payload.FeverCount = FeverTimes;
		Nullable config = ConfigRhythmSubLevelById.GetConfig(RhythmShipModel.Instance.RhythmShipSubLevelId, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			RhythmSubLevel valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.GetRatingJudNewArray();
		}
		int[] array2 = (int[])obj;
		if (array2 == null || array2.Length == 0)
		{
			payload.Rank = (RhythmShipRank)1;
		}
		else
		{
			int j = 0;
			bool flag = false;
			for (; j < array2.Length; j++)
			{
				if (payload.Score >= array2[j])
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				payload.Rank = (RhythmShipRank)(j + 1);
			}
			else
			{
				payload.Rank = (RhythmShipRank)5;
			}
		}
		int num7 = num + num2 + num3 + num4;
		FKuroRhythmChartData? rhythmGameData = RhythmGameData;
		int num8 = ((rhythmGameData == null) ? ((int?)null) : rhythmGameData.Notes?.Count) ?? 1;
		int num9 = (int)Math.Round((float)num7 / (float)num8 * 10000f);
		payload.Accuracy = (int)Math.Round((float)num7 / (float)num8 * 10000f);
		payload.Completion = num9;
		Dictionary<ERhythmShipSettlementType, int> settlementItemMap = new Dictionary<ERhythmShipSettlementType, int>
		{
			{
				ERhythmShipSettlementType.Miss,
				num5
			},
			{
				ERhythmShipSettlementType.OK,
				num4
			},
			{
				ERhythmShipSettlementType.Good,
				num3
			},
			{
				ERhythmShipSettlementType.Great,
				num2
			},
			{
				ERhythmShipSettlementType.Perfect,
				num
			}
		};
		bool isFp = num == num8;
		bool isFc = payload.MaxCombo == num8;
		if (isQuit)
		{
			RhythmShipController.Instance.RhythmSettleRequest(RhythmShipModel.Instance.RhythmShipSubLevelId, (RhythmSettleReasonPb)1, payload, settlementItemMap, IsDisableRecordUpLoad, isQuit);
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.RhythmShipGameEndTipView, new RhythmShipGameEndTipViewOpenParam
		{
			Level = (int)payload.Rank,
			IsFp = isFp,
			IsFc = isFc,
			Accuracy = (float)num9 / 100f,
			Callback = () =>
			{
				RhythmShipController.Instance.RhythmSettleRequest(RhythmShipModel.Instance.RhythmShipSubLevelId, (RhythmSettleReasonPb)0, payload, settlementItemMap, IsDisableRecordUpLoad);
			}
		});
	}

	private void OnTunnelFlickSwitch(bool bToLeft)
	{
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "OnTunnelFlickSwitch", new ReadOnlySpan<(string, object)>(("bToLeft", (object)bToLeft)));
		RhythmGameShipController.Instance.TriggerRollAnim(bToLeft);
	}

	private void OnLineHitTrigger()
	{
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "OnLineHitTrigger", default(ReadOnlySpan<(string, object)>));
		RhythmGameShipController.Instance.TriggerLineHit();
	}

	private void OnJumpEvent(float beatDurationMs)
	{
		Log.Instance.Info((ELogModule)328, (ELogAuthor)32, "OnJumpEvent", new ReadOnlySpan<(string, object)>(("beatDurationMs", (object)beatDurationMs)));
		RhythmGameShipController.Instance.TriggerJumpAnim();
	}

	private void OnTrackSwitched(int newTrackIndex, int oldTrackIndex)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("newTrackIndex", newTrackIndex);
		buffer[1] = ("oldTrackIndex", oldTrackIndex);
		instance.Info((ELogModule)328, (ELogAuthor)32, "OnTrackSwitched", (ReadOnlySpan<(string, object)>)buffer);
		RhythmGameShipController.Instance.TriggerTranslationAnim(newTrackIndex < oldTrackIndex);
	}

	private void OnHoldScoreUpdated(int newHoldScore, int oldHoldScore)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("newHoldScore", newHoldScore);
		buffer[1] = ("oldHoldScore", oldHoldScore);
		instance.Info((ELogModule)328, (ELogAuthor)32, "OnHoldScoreUpdated", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem instance2 = EventSystem.Instance;
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		instance2.Emit<Nullable, FKuroRhythmGameStatistics>(EEventName.OnRhythmGameNoteResultUpdate, null, (rhythmGameManager != null) ? rhythmGameManager.Statistics : null);
	}

	private void PlayHitResultEffect(EKuroRhythmGameNoteType noteType, Nullable worldPosition, Nullable rotation)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<string> readOnlyList2;
		if (!RhythmGameModelDefine.RhythmGameHitResultEffect.ContainsKey(noteType))
		{
			IReadOnlyList<string> readOnlyList = new string[0];
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = RhythmGameModelDefine.RhythmGameHitResultEffect[noteType];
		}
		IReadOnlyList<string> readOnlyList3 = readOnlyList2;
		if (!RhythmGameModel.Instance.OnRoadMode && (int)noteType == 9)
		{
			readOnlyList3 = new string[1] { "/Game/Aki/Effect/DataAsset/Niagara/Scene/3_2/3_2YinYou/DA_FX_Yinyou_Rectangle_Sparks_02.DA_FX_Yinyou_Rectangle_Sparks_02" };
		}
		string text = (RhythmGameModelDefine.RhythmGameHitResultExternalEffect.ContainsKey(noteType) ? RhythmGameModelDefine.RhythmGameHitResultExternalEffect[noteType] : "");
		if (readOnlyList3.Count == 0 && StringUtils.IsBlank(text))
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("worldPosition", worldPosition);
		buffer[1] = ("rotation", rotation);
		buffer[2] = ("effectPath", readOnlyList3);
		instance.Info((ELogModule)328, (ELogAuthor)32, "PlayHitResultEffect", (ReadOnlySpan<(string, object)>)buffer);
		FTransformDouble value = new FTransformDouble();
		FVectorDouble val = worldPosition ?? new FVectorDouble();
		value.SetLocation(ref val);
		FQuat val2 = rotation ?? new FQuat();
		value.SetRotation(ref val2);
		foreach (string item in readOnlyList3)
		{
			if (!StringUtils.IsBlank(item))
			{
				EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), item, "PlayHitResultEffect");
			}
		}
		if (!StringUtils.IsBlank(text))
		{
			int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), text, "PlayHitResultEffect");
			EffectSystem.Instance.GetEffectActor(id).K2_AttachToComponent((USceneComponent?)(object)ShipActor.SkeletalMesh, null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
		}
	}

	private void OnAutoJudgeCountChange(int autoJudgeCount)
	{
		Log.Instance.Info((ELogModule)328, (ELogAuthor)59, "OnAutoJudgeCountChange", new ReadOnlySpan<(string, object)>(("autoJudgeCount", (object)autoJudgeCount)));
		EventSystem.Instance.Emit(EEventName.OnRhythmGameAutoJudgeCountChanged, autoJudgeCount);
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.RhythmShipPauseView || viewName == EUiViewName.GuideTutorialView || viewName == EUiViewName.GuideTutorialPopView)
		{
			PauseGame();
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.RhythmShipPauseView || viewName == EUiViewName.GuideTutorialView || viewName == EUiViewName.GuideTutorialPopView)
		{
			ResumeGame();
		}
	}

	public int GetCurrentBeatDurationMs()
	{
		return (int)Math.Round(60f / RhythmGameManager.CurrentBPM * 1000f);
	}

	public void StopRhythmGame()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		OnStopRhythmGame();
		if (MusicEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(MusicEventHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
			MusicEventHandle = 0;
		}
	}

	public void SetShipSpeed(float speed)
	{
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		if (rhythmGameManager != null)
		{
			rhythmGameManager.SetShipMovementSpeed(speed);
		}
	}

	public void PauseGame()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.OnRhythmGameEndCoolDown);
		IsPause = true;
		PlayerCanInput = false;
		LineHoldKeyPressed = false;
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		if (rhythmGameManager != null)
		{
			rhythmGameManager.PauseGame();
		}
		PauseRoleFeverAudio();
		if (MusicEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(MusicEventHandle, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
		if (HoldNoteEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(HoldNoteEventHandle, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
		if (FeverLoopEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(FeverLoopEventHandle, (EAudioActionType)1, (Nullable)new ExecuteActionArgs
			{
				TransitionDuration = 0
			});
		}
	}

	public void ResumeGame()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		EventSystem.Instance.Emit<TTimerAction>(EEventName.OnRhythmGameStartCoolDown, (float _) =>
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			IsPause = false;
			PlayerCanInput = true;
			UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
			if (rhythmGameManager != null)
			{
				rhythmGameManager.ResumeGame();
			}
			ResumeRoleFeverAudio();
			if (MusicEventHandle != 0)
			{
				AudioSystem.Instance.SeekOnEvent(MusicEvent, (int)(CurrentPlayedTime() * 1000f), (Nullable)new SeekOnEventArgs
				{
					Handle = MusicEventHandle
				});
				AudioSystem.Instance.ExecuteAction(MusicEventHandle, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
			if (HoldNoteEventHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(HoldNoteEventHandle, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
			if (FeverLoopEventHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(FeverLoopEventHandle, (EAudioActionType)2, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = 0
				});
			}
			if (!LineHoldKeyPressed)
			{
				UKuroRhythmGameManager? rhythmGameManager2 = RhythmGameManager;
				if (rhythmGameManager2 != null && rhythmGameManager2.bLineKeyPressed)
				{
					UKuroRhythmGameManager? rhythmGameManager3 = RhythmGameManager;
					if (rhythmGameManager3 != null)
					{
						rhythmGameManager3.OnPlayerInputUp((EKuroRhythmGameInputType)4);
					}
				}
			}
		});
	}

	public float CurrentPlayedTime()
	{
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		float num = ((rhythmGameManager != null) ? rhythmGameManager.GetGameplayTime() : 0f);
		if (num < TotalOffset)
		{
			return 0f;
		}
		return num - TotalOffset;
	}

	public void ApplyAudioTimeOffset(float offset)
	{
		CachedTimeOffset = offset / 1000f;
		IsAccumulatingTimeOffset = true;
	}

	public TsGameSplineActor? GetSplineActor()
	{
		return SplineActor;
	}

	public void SetRhythmGameStatistics(int score, int accuracy, int perfectCount, int greatCount, int goodCount, int badCount, int missCount, int maxCombo)
	{
		UKuroRhythmGameManager? rhythmGameManager = RhythmGameManager;
		FKuroRhythmGameStatistics val = ((rhythmGameManager != null) ? rhythmGameManager.Statistics : null);
		if ((UnrealScriptStructProxy)(object)val != (UnrealScriptStructProxy)null)
		{
			val.TotalScore = score;
			val.Accuracy = accuracy;
			val.PerfectCount = perfectCount;
			val.GreatCount = greatCount;
			val.GoodCount = goodCount;
			val.BadCount = badCount;
			val.MissCount = missCount;
			val.MaxCombo = maxCombo;
			EventSystem instance = EventSystem.Instance;
			UKuroRhythmGameManager? rhythmGameManager2 = RhythmGameManager;
			instance.Emit<Nullable, FKuroRhythmGameStatistics>(EEventName.OnRhythmGameNoteResultUpdate, null, (rhythmGameManager2 != null) ? rhythmGameManager2.Statistics : null);
		}
	}

	public void PlayRoleFeverAudio(string musicEvent)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		StopRoleFeverAudio();
		int handleId = -1;
		handleId = AudioSystem.Instance.PostEvent(musicEvent, (AActor)null, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? _) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0 && RoleFeverAudioHandle == handleId)
				{
					StopRoleFeverAudio();
				}
			}
		});
		RoleFeverAudioHandle = handleId;
	}

	private void StopRoleFeverAudio()
	{
		if (RoleFeverAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(RoleFeverAudioHandle, (EAudioActionType)0, (Nullable)null);
			RoleFeverAudioHandle = 0;
		}
	}

	private void PauseRoleFeverAudio()
	{
		if (RoleFeverAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(RoleFeverAudioHandle, (EAudioActionType)1, (Nullable)null);
		}
	}

	private void ResumeRoleFeverAudio()
	{
		if (RoleFeverAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(RoleFeverAudioHandle, (EAudioActionType)2, (Nullable)null);
		}
	}

	public bool GetIsPause()
	{
		return IsPause;
	}

	public static RhythmGameController GetOrCreateInstance()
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
		_Instance = new RhythmGameController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RhythmGameController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
