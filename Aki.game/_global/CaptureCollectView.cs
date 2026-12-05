using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Role;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.LevelEvents;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Menu.SubViews.EyeProtect;
using CSharpScript.Game.Module.QuickTimeAction;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CaptureCollectView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IQtaView, IUiProhibitRefreshData
{
	private class EChildType
	{
		public const int CaptionItem = 0;

		public const int ToggleSaveItem = 1;

		public const int PhotographButton = 2;

		public const int FilterButton = 3;

		public const int AddButton = 4;

		public const int CameraFovSlider = 5;

		public const int ReduceButton = 6;

		public const int ControlScreenDraggable = 7;

		public const int AniIn = 8;

		public const int AniOut = 9;

		public const int FilterIcon1 = 10;

		public const int FilterIcon2 = 11;

		public const int AniPhotoTake = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CaptureCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CaptureCollectView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0158;
					}
					CS_0024_003C_003E8__locals26.SetQtaParam(CS_0024_003C_003E8__locals26.OpenParam as QtaViewParam);
					CS_0024_003C_003E8__locals26.ShouldSavePhoto = LocalStorage.GetPlayer(ELocalStoragePlayerKey.ShouldSaveCaptureCollectFlag, defaultValue: false);
					CS_0024_003C_003E8__locals26.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals26.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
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
				CS_0024_003C_003E8__locals26.CaptionItem.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals26.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals26.OnCloseButtonClick);
				if (!Info.Instance.IsXSXPlatform())
				{
					val2 = CS_0024_003C_003E8__locals26.ToggleTabItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0158;
				}
				goto IL_018d;
				IL_0158:
				val.GetResult();
				CS_0024_003C_003E8__locals26.ToggleTabItem.InitToggleState((EToggleState)(CS_0024_003C_003E8__locals26.ShouldSavePhoto ? 1 : 0));
				CS_0024_003C_003E8__locals26.ToggleTabItem.SetClickToggleCallback((EToggleState state) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0003: Invalid comparison between Unknown and I4
					CS_0024_003C_003E8__locals26.UpdateSaveToggle((int)state == 1);
				});
				goto IL_018d;
				IL_018d:
				CS_0024_003C_003E8__locals26.ControlCameraRate = (float)ConfigCommonParamById.GetIntConfig("ControlCameraRate").Value / 100f;
				CS_0024_003C_003E8__locals26.MinFov = ConfigCommonParamById.GetIntConfig("CaptureCollectCameraMinFov").Value;
				CS_0024_003C_003E8__locals26.MaxFov = ConfigCommonParamById.GetIntConfig("CaptureCollectCameraMaxFov").Value;
				CS_0024_003C_003E8__locals26.CameraZoomSpeed = ConfigCommonParamById.GetFloatConfig("CommonCameraZoomSpeed").Value;
				string stringConfig = ConfigCommonParamById.GetStringConfig("PhotographDAPath");
				if (!string.IsNullOrEmpty(stringConfig))
				{
					ResourceSystem.Instance.LoadAsync<UKuroSequenceConsoleCommandDataAsset>(stringConfig, (Action<UKuroSequenceConsoleCommandDataAsset, string>)((UKuroSequenceConsoleCommandDataAsset? result, string path) =>
					{
						UKuroSequencePerformanceManager.OpenKuroPerformanceModeInPhotographModel(result);
					}), (EResourceLoadPriority)100, CS_0024_003C_003E8__locals26.MemoryTag);
				}
				if (WeakRefLastBpFilterFx != null)
				{
					if (WeakRefLastBpFilterFx.TryGetTarget(out BP_PhotoCutFilterPostProcess_C target) && target != null && ((UnrealObject)target).IsValid())
					{
						((AActor)target).K2_DestroyActor();
					}
					WeakRefLastBpFilterFx = null;
				}
				CS_0024_003C_003E8__locals26.TweenAnimPlayer.InitTweenAnim(8, CS_0024_003C_003E8__locals26.GetItem(8));
				CS_0024_003C_003E8__locals26.TweenAnimPlayer.InitTweenAnim(9, CS_0024_003C_003E8__locals26.GetItem(9));
				CS_0024_003C_003E8__locals26.TweenAnimPlayer.InitTweenAnim(12, CS_0024_003C_003E8__locals26.GetItem(12));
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CaptureCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CaptureCollectView captureCollectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0074;
				}
				if (captureCollectView.ShouldSavePhoto)
				{
					UniTask val2 = captureCollectView.TweenAnimPlayer.PlayTweenAnimAsync(9);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0074;
				}
				goto end_IL_000e;
				IL_0074:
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
	private struct _003COnPlayingHideSequenceAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CaptureCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CaptureCollectView captureCollectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0074;
				}
				if (captureCollectView.ShouldSavePhoto)
				{
					UniTask val2 = captureCollectView.TweenAnimPlayer.PlayTweenAnimAsync(9);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingHideSequenceAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0074;
				}
				goto end_IL_000e;
				IL_0074:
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CaptureCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CaptureCollectView captureCollectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = captureCollectView.TweenAnimPlayer.PlayTweenAnimAsync(8);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__28>(ref val2, ref this);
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
	private struct _003CQuickShotDone_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CaptureCollectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CaptureCollectView captureCollectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AudioSystem.Instance.PostEvent("play_ui_camera_shot");
					UniTask val = captureCollectView.TweenAnimPlayer.PlayTweenAnimAsync(12);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CQuickShotDone_003Ed__65>(ref val2, ref this);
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
				if (!captureCollectView.IsDestroyOrDestroying)
				{
					captureCollectView.EndView();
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

	private const int CHANGE_FOV_INTERVAL = 100;

	private TimerHandle? ChangeFovTimerId;

	private Nullable LastMoveVector;

	private float ControlCameraRate;

	private bool InDragMove;

	private bool VisibleMode = true;

	private float MinFov = 30f;

	private float MaxFov = 90f;

	private float CameraZoomSpeed = 1f;

	private PopupCaptionItem? CaptionItem;

	private readonly PopupCaptionToggleItem ToggleTabItem = new PopupCaptionToggleItem();

	private bool PhotographStart;

	private BP_PhotoCutFilterPostProcess_C? BpFilterFx;

	[StaticVariableRuleIgnore]
	private static WeakReference<BP_PhotoCutFilterPostProcess_C>? WeakRefLastBpFilterFx;

	private bool ShouldSavePhoto;

	private QtaViewHandler? QtaViewHandler;

	protected BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private bool IsFilterEnabled;

	private double LastTime;

	private readonly FName MatParam1 = new FName("CameraClipMaskInt");

	private int CameraClipMaskIntOrg = -1;

	private TimerHandle? DelayTimer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUISliderComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIDraggableComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnPhotographButtonClicked)),
			(3, new Action(OnFilterButtonClicked)),
			(4, new Action(OnAddButtonButtonClicked)),
			(6, new Action(OnReduceButtonClicked))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetLodBias(-7);
		if (Info.Instance.IsXSXPlatform())
		{
			ShouldSavePhoto = false;
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveChangeFovTimer();
		RemoveDelayTimer();
		PhotographQuickController.Instance.Reset();
		LoadingModel.Instance.IsShowUidView = true;
		UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
	}

	protected override void OnAfterDestroy()
	{
		SetLodBias(0);
		BP_PhotoCutFilterPostProcess_C? bpFilterFx = BpFilterFx;
		if (bpFilterFx != null && ((UnrealObject)bpFilterFx).IsValid())
		{
			WeakRefLastBpFilterFx = new WeakReference<BP_PhotoCutFilterPostProcess_C>(BpFilterFx);
		}
		if (QtaViewHandler != null)
		{
			QtaViewHandler.Finish();
			QtaViewHandler = null;
		}
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__28))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingHideSequenceAsync_003Ed__29))]
	protected override UniTask OnPlayingHideSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingHideSequenceAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingHideSequenceAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__30))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetLodBias(int lodBias)
	{
		WorldEntity worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
		{
			((Entity)worldEntity).GetComponent<UeSkeletalTickManageComponent>()?.SetLodBias(lodBias);
		}
	}

	protected override void OnAddEventListener()
	{
		UUIButtonComponent? button = GetButton(4);
		UUIButtonComponent button2 = GetButton(6);
		UUISliderComponent slider = GetSlider(5);
		UUIDraggableComponent draggable = GetDraggable(7);
		button.OnPointDownCallBack.Bind((Action)OnPressAddButton);
		button.OnPointUpCallBack.Bind((Action)OnReleaseAddButton);
		button.OnPointCancelCallBack.Bind((Action)OnReleaseAddButton);
		button2.OnPointDownCallBack.Bind((Action)OnPressReduceButton);
		button2.OnPointUpCallBack.Bind((Action)OnReleaseReduceButton);
		button2.OnPointCancelCallBack.Bind((Action)OnReleaseReduceButton);
		slider.OnValueChangeCb.Bind((Action<float>)OnSetFov);
		if (Info.Instance.IsMobileInputModel())
		{
			draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragMoved);
			draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
			draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		}
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		if (Info.Instance.IsPcInputModel())
		{
			InputDistributeController.Instance.BindAxis("WheelAxis", OnInputWheelAxis);
		}
		InputDistributeController.Instance.BindAxis("UiIncrease", OnInputUiIncrease);
		InputDistributeController.Instance.BindAxis("UiReduce", OnInputUiReduce);
		EventSystem.Instance.Add(EEventName.OnPhotographSetVisible, (Action)OnPhotographSetVisible);
		EventSystem.Instance.Add(EEventName.OnScreenShotDone, (Action)OnScreenShotDone);
	}

	protected override void OnRemoveEventListener()
	{
		UUIButtonComponent? button = GetButton(4);
		UUIButtonComponent button2 = GetButton(6);
		UUISliderComponent slider = GetSlider(5);
		UUIDraggableComponent draggable = GetDraggable(7);
		((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		((FScriptDelegate)button.OnPointCancelCallBack).Unbind();
		((FScriptDelegate)button2.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
		((FScriptDelegate)button2.OnPointCancelCallBack).Unbind();
		((FScriptDelegate)slider.OnValueChangeCb).Unbind();
		if (Info.Instance.IsMobileInputModel())
		{
			((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		}
		((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
		if (Info.Instance.IsPcInputModel())
		{
			InputDistributeController.Instance.UnBindAxis("WheelAxis", OnInputWheelAxis);
		}
		InputDistributeController.Instance.UnBindAxis("UiIncrease", OnInputUiIncrease);
		InputDistributeController.Instance.UnBindAxis("UiReduce", OnInputUiReduce);
		EventSystem.Instance.Remove(EEventName.OnPhotographSetVisible, (Action)OnPhotographSetVisible);
		EventSystem.Instance.Remove(EEventName.OnScreenShotDone, (Action)OnScreenShotDone);
	}

	private void OnInputWheelAxis(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
		{
			UUISliderComponent? slider = GetSlider(5);
			slider.SetValue(slider.Value + value * CameraZoomSpeed, true);
		}
	}

	private void OnInputUiIncrease(string axisName, float value, InputIdentification _)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			ChangeFov((0f - value) * CameraZoomSpeed);
		}
	}

	private void OnInputUiReduce(string axisName, float value, InputIdentification _)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			ChangeFov((0f - value) * CameraZoomSpeed);
		}
	}

	protected override void OnBeforeCreate()
	{
		PhotographQuickController.Instance.InitHandlerForCaptureCollect();
	}

	protected override void OnBeforeShow()
	{
		GetItem(10).SetUIActive(IsFilterEnabled);
		GetItem(11).SetUIActive(!IsFilterEnabled);
		if (PhotographQuickController.Instance.Model.GetHandler() != null)
		{
			SetUiProhibitRefresh(reg: true);
			InputDistributeController.Instance.RefreshInputTag();
			if (Info.Instance.IsMobileInputModel())
			{
				InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
			}
			EyeProtectController.Instance.SwitchFilter(isOn: false);
			RefreshFov();
			EnableTipsItem(b: true);
		}
	}

	protected override void OnAfterHide()
	{
		SetUiProhibitRefresh(reg: false);
		InputDistributeController.Instance.RefreshInputTag();
		if (Info.Instance.IsMobileInputModel())
		{
			InputDistributeController.Instance.UnBindTouches(new int[2] { 0, 1 }, OnTouch);
		}
		MenuController.Instance.OpenAllFilter();
		PhotographQuickController.Instance.Reset();
		EnableTipsItem(b: false);
		if (IsFilterEnabled)
		{
			EnableFilterFx(b: false);
		}
	}

	private void SetUiProhibitRefresh(bool reg)
	{
		if (reg)
		{
			UiProhibitFightInputCenter.Instance.RegisterExtraRefreshData(ViewInfo.Name, this);
		}
		else
		{
			UiProhibitFightInputCenter.Instance.UnRegisterExtraRefreshData(ViewInfo.Name);
		}
	}

	public bool CheckCondition()
	{
		return true;
	}

	public string[] GetDistributeTags()
	{
		return new string[7] { "FightInputRoot.FightInput.AxisInput", "FightInputRoot.FightInput.ActionInput.CharacterSkillInput", "FightInputRoot.FightInput.ActionInput", "UiInputRoot.ShortcutKeyTag", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation", "InteractionRoot" };
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			TouchMoved(int.Parse(touchIdName));
		}
	}

	private void TouchMoved(int touchId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (PhotographQuickController.Instance.Model.GetHandler() == null || TouchFingerManager.Instance.GetTouchFingerCount() <= 1)
		{
			return;
		}
		TouchFingerData touchFingerData = TouchFingerManager.Instance.GetTouchFingerData(EFingerIndex.One);
		if (touchFingerData == null || touchFingerData.IsTouchEmpty() || touchFingerData.IsTouchComponentContainTag(PhotographDefine.ignoreTouchTag))
		{
			touchFingerData = TouchFingerManager.Instance.GetTouchFingerData(EFingerIndex.Two);
			if (touchFingerData == null || touchFingerData.IsTouchEmpty() || touchFingerData.IsTouchComponentContainTag(PhotographDefine.ignoreTouchTag))
			{
				float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(EFingerIndex.One, EFingerIndex.Two);
				float changeValue = MathUtils.Instance.RangeClamp(fingerExpandCloseValue, -50000f, 50000f, -1f, 1f);
				ChangeFov(changeValue);
			}
		}
	}

	private void SetVisibleMode(bool bVisible)
	{
		if (VisibleMode != bVisible)
		{
			VisibleMode = bVisible;
			LoadingModel.Instance.IsShowUidView = VisibleMode;
		}
	}

	private void OnPhotographSetVisible()
	{
		SetVisibleMode(bVisible: true);
	}

	private void OnSetFov(float value)
	{
		float fov = MathUtils.Instance.RangeClamp(value, MinFov, MaxFov, MaxFov, MinFov);
		PhotographQuickController.Instance.SetFov(fov);
	}

	private void OnDragMoved(ULGUIPointerEventData? eventData)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (eventData == null)
		{
			return;
		}
		InDragMove = true;
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			return;
		}
		FVector pointerPosition = eventData.pointerPosition;
		if (LastMoveVector.HasValue)
		{
			PhotoCameraHandler handler = PhotographQuickController.Instance.Model.GetHandler();
			if (handler == null)
			{
				return;
			}
			float num = (pointerPosition.Y - LastMoveVector.Value.Y) * ControlCameraRate;
			float num2 = (LastMoveVector.Value.X - pointerPosition.X) * ControlCameraRate;
			handler.AddPitchInput(0f - num);
			handler.AddYawInput(0f - num2);
		}
		LastMoveVector = pointerPosition;
	}

	private void OnDragBegin(ULGUIPointerEventData? _)
	{
		InDragMove = false;
		PhotographQuickController.Instance.Model.GetHandler()?.ClearInput();
	}

	private void OnDragEnded(ULGUIPointerEventData? _)
	{
		LastMoveVector = null;
		if (!InDragMove)
		{
			SetVisibleMode(bVisible: true);
		}
		PhotographQuickController.Instance.Model.GetHandler()?.ClearInput();
	}

	private void OnPressAddButton()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveChangeFovTimer();
		ChangeFovTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnAddFov, 100f, 1f, (Stat)null, (string)null, true);
	}

	private void OnReleaseAddButton()
	{
		RemoveChangeFovTimer();
	}

	private void OnPressReduceButton()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RemoveChangeFovTimer();
		ChangeFovTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnReduceFov, 100f, 1f, (Stat)null, (string)null, true);
	}

	private void OnReleaseReduceButton()
	{
		RemoveChangeFovTimer();
	}

	private void RemoveChangeFovTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(ChangeFovTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(ChangeFovTimerId);
			ChangeFovTimerId = null;
		}
	}

	private void OnAddFov(float _)
	{
		ChangeFov(1f);
	}

	private void OnReduceFov(float _)
	{
		ChangeFov(-1f);
	}

	private void OnAddButtonButtonClicked()
	{
		ChangeFov(1f);
	}

	private void OnReduceButtonClicked()
	{
		ChangeFov(-1f);
	}

	private void RefreshFov()
	{
		UUISliderComponent slider = GetSlider(5);
		slider.SetMinValue(MinFov, false, false);
		slider.SetMaxValue(MaxFov, false, false);
		PhotoCameraHandler handler = PhotographQuickController.Instance.Model.GetHandler();
		if (handler != null)
		{
			float cameraInitializeFov = handler.GetCameraInitializeFov();
			float num = MathUtils.Instance.RangeClamp(cameraInitializeFov, MinFov, MaxFov, MaxFov, MinFov);
			slider.SetValue(num, true);
			handler.SetFov(cameraInitializeFov);
		}
	}

	private void ChangeFov(float changeValue)
	{
		UUISliderComponent? slider = GetSlider(5);
		float num = slider.GetValue() + changeValue;
		slider.SetValue(num, true);
	}

	private void OnCloseButtonClick()
	{
		if (!PhotographStart)
		{
			QtaViewHandler?.SetResult(EQtaResult.Fail);
			if (IsFilterEnabled && BpFilterFx != null && ((UnrealObject)BpFilterFx).IsValid())
			{
				((AActor)BpFilterFx).K2_DestroyActor();
				BpFilterFx = null;
			}
			CloseMe();
		}
	}

	private void UpdateSaveToggle(bool state)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.ShouldSaveCaptureCollectFlag, state);
		ShouldSavePhoto = state;
	}

	private void OnPhotographButtonClicked()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotographStart && IsShowOrShowing)
		{
			PhotographStart = true;
			QtaViewHandler?.SetResult(EQtaResult.Success);
			if (ShouldSavePhoto && !Info.Instance.IsXSXPlatform())
			{
				SetUiActive(visibility: false);
				PhotographController.Instance.ScreenShot(new PhotoSaveViewParam
				{
					ScreenShot = true,
					PrepareFullScreenShot = true,
					IsHiddenBattleView = false,
					ShareId = 1
				});
			}
			else
			{
				QuickShotDone();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CQuickShotDone_003Ed__65))]
	private UniTask QuickShotDone()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQuickShotDone_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQuickShotDone_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnScreenShotDone()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			DelayTimer = null;
			EndView();
		}), 50f, (Stat)null, (string)null, true, 1f);
	}

	private void EndView()
	{
		SceneItemCaptureController.Instance.CollectItemsInViewport();
		LevelEventCaptureRequest.CollectInViewport();
		if (IsFilterEnabled)
		{
			EnableFilterFx(b: false);
			SetupRangeFilterFx();
		}
		CloseMe();
	}

	private void RemoveDelayTimer()
	{
		if (DelayTimer != null)
		{
			TimerSystem.Instance.Remove(DelayTimer);
			DelayTimer = null;
		}
	}

	public void SetQtaParam(QtaViewParam? qtaParam)
	{
		QtaViewHandler = new QtaViewHandler(qtaParam);
	}

	private void EnableTipsItem(bool b)
	{
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.SpecialSkill, EBattleUiChild.InteractionHint, !b);
		if (b)
		{
			EventSystem.Instance.Emit(EEventName.ShowItemTips, p1: true, string.Empty);
			EventSystem.Instance.Emit(EEventName.HideInteractView);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.ShowItemTips, p1: false, string.Empty);
			EventSystem.Instance.Emit(EEventName.InteractionViewUpdate);
		}
	}

	private void OnFilterButtonClicked()
	{
		if (IsShowOrShowing && !(Time.Instance.Now - LastTime < 500.0))
		{
			LastTime = Time.Instance.Now;
			EnableFilterFx(!IsFilterEnabled);
			if (BpFilterFx == null)
			{
				ResourceSystem.Instance.LoadTypeAsync("BP_PhotoCutFilterPostProcess_C", (Action)InitFilterFx, "js_undefined");
			}
		}
	}

	private void InitFilterFx()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		BpFilterFx = ActorSystem.Instance.Get<BP_PhotoCutFilterPostProcess_C>(BP_PhotoCutFilterPostProcess_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		if (BpFilterFx != null)
		{
			CameraClipMaskIntOrg = (int)BpFilterFx.CameraClipMaskInt;
			BpFilterFx.SetUpPostProcess();
			if (IsFilterEnabled && !PhotographStart)
			{
				EnableFilterFx(IsFilterEnabled);
			}
		}
	}

	private void EnableFilterFx(bool b)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		IsFilterEnabled = b;
		if (BpFilterFx != null)
		{
			GetItem(10).SetUIActive(IsFilterEnabled);
			GetItem(11).SetUIActive(!IsFilterEnabled);
			UMaterialInstanceDynamic? postProcessMI = BpFilterFx.PostProcessMI;
			if (postProcessMI != null)
			{
				postProcessMI.SetScalarParameterValue(MatParam1, (float)(b ? CameraClipMaskIntOrg : 0));
			}
			BpFilterFx.IsTickEnd = false;
			BpFilterFx.UseScreenUV = b;
			BpFilterFx.SwitchScreenUV();
		}
	}

	private void SetupRangeFilterFx()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (BpFilterFx != null)
		{
			APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
			AActor target = characterCameraManager.ViewTarget.Target;
			UActorComponent obj = ((target != null) ? target.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCameraComponent.StaticClass())) : null);
			UCameraComponent val = (UCameraComponent)(object)((obj is UCameraComponent) ? obj : null);
			if (val != null)
			{
				BpFilterFx.UseScreenUV = false;
				BpFilterFx.SwitchScreenUV();
				BpFilterFx.UpdateFxParams(characterCameraManager.D_GetCameraLocation(), characterCameraManager.GetCameraRotation(), val.AspectRatio, val.FieldOfView);
				BpFilterFx.SetUpPostProcess();
				BpFilterFx.DelayToFadeOut();
			}
		}
	}
}
