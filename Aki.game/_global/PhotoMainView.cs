using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhotoMainView : UiTickViewBase
{
	private enum EComponents
	{
		DragScreen,
		ItemPlayerInfo,
		ItemHideAll,
		ItemLeft,
		ItemRight,
		ItemKeyA,
		ItemStickerContent,
		ItemSliceLinePanel,
		ItemFocusFrame,
		ItemUiParentPanel,
		ItemPhotoFrameParent,
		TextureFrame,
		BtnCursor,
		TextDebug,
		ItemHideOnly,
		ItemKeyALB,
		ItemKeyB,
		ItemKeyBLB,
		ItemKeyC,
		ItemKeyCLB,
		ItemHotKeyRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSticker_003Ed__106 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoMainView _003C_003E4__this;

		private PhotoStickerItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoMainView photoMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					photoMainView.IsCreatingSticker = true;
					_003Citem_003E5__2 = new PhotoStickerItem();
					_003Citem_003E5__2.OnSelectMe = photoMainView.SelectSticker;
					_003Citem_003E5__2.OnDeleteMe = photoMainView.RemoveSticker;
					PhotoStickerItem photoStickerItem = _003Citem_003E5__2;
					AActor owner = ((UActorComponent)photoMainView.GetItem(6)).GetOwner();
					photoStickerItem.SetBoundActor((AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null));
					photoMainView.Sticker = _003Citem_003E5__2;
					UniTask val = _003Citem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_StickerScreenItem", photoMainView.GetItem(6));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSticker_003Ed__106>(ref val2, ref this);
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
				photoMainView.IsCreatingSticker = false;
				if (photoMainView.PendingStickerCfg.HasValue)
				{
					_003Citem_003E5__2.SetData(photoMainView.PendingStickerCfg.Value);
					photoMainView.PendingStickerCfg = null;
				}
				photoMainView.SetStickerVisible(visible: true);
				if (photoMainView.IsPendingRemoveSticker)
				{
					photoMainView.IsPendingRemoveSticker = false;
					photoMainView.RemoveSticker(_003Citem_003E5__2);
				}
				else
				{
					photoMainView.SelectSticker(photoMainView.Sticker);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoMainView photoMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PhotographController.Instance.CurrentJoystickOwner = photoMainView.JoystickOwner;
					PhotoJoystickOwnerController joystickOwner = photoMainView.JoystickOwner;
					joystickOwner.OnOwnerChanged = (Action<EPhotoJoystickOwner, EPhotoJoystickOwner>)Delegate.Combine(joystickOwner.OnOwnerChanged, new Action<EPhotoJoystickOwner, EPhotoJoystickOwner>(photoMainView.OnJoystickOwnerChanged));
					photoMainView.JoystickOwner.InitNavigationFocusState();
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 1", (APlayerController)null);
					int playerId = CreatureModel.Instance.GetPlayerId();
					FormationDataController.Instance.AddPlayerTag(playerId, GameplayTagDefine.EGameplayTagId["系统.功能.进入拍照"]);
					CameraController.Instance.MainModel.FightCamera.LogicComponent.EnterPhotoCamera(PhotoCameraType.Normal);
					PhotographController.Instance.ApplyModeSetupOptions(PhotoCameraType.Normal, null);
					photoMainView.ViewModel.SetMode(PhotoCameraType.Normal);
					UniTaskExtensions.Forget(PhotographController.Instance.CloseBlackScreen());
					List<UniTask> list = new List<UniTask>();
					photoMainView.PlayerInfoItem = new PhotoSaveMarkItem();
					list.Add(photoMainView.PlayerInfoItem.CreateByActorAsync(((UActorComponent)photoMainView.GetItem(1)).GetOwner()));
					photoMainView.LeftPanel = new PhotoLeftPanel();
					photoMainView.LeftPanel.SetViewModel(photoMainView.ViewModel);
					list.Add(photoMainView.LeftPanel.CreateThenShowByActorAsync(((UActorComponent)photoMainView.GetItem(3)).GetOwner()));
					photoMainView.RightPanel = new PhotoRightPanel();
					photoMainView.RightPanel.SetViewModel(photoMainView.ViewModel);
					list.Add(photoMainView.RightPanel.CreateThenShowByActorAsync(((UActorComponent)photoMainView.GetItem(4)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__45>(ref val2, ref this);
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
				UUIItem? item = photoMainView.GetItem(14);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				photoMainView.RefreshHotKeyPanel();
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
	private struct _003CPlaySwitchModeAnimAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoCameraType target;

		public PhotoMainView _003C_003E4__this;

		private CustomPromise<bool> _003Cpromise_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoMainView photoMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				if (target != PhotoCameraType.Drone)
				{
					_003Cpromise_003E5__2 = new CustomPromise<bool>();
					photoMainView.SwitchModeAnimPromise = _003Cpromise_003E5__2;
					AUIBaseActor? rootActor = photoMainView.RootActor;
					if (rootActor != null)
					{
						rootActor.OnSequencePlayEvent.Bind((Action<string, string>)photoMainView.OnSwitchModeSequenceEvent);
					}
					photoMainView.UiViewSequence?.RemoveSequenceFinishEvent("Switch3", photoMainView.OnSwitchModeSequenceEnd);
					photoMainView.UiViewSequence?.AddSequenceFinishEvent("Switch3", photoMainView.OnSwitchModeSequenceEnd);
					photoMainView.PlayOrReplaySequence("Switch3", blockClick: true);
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaySwitchModeAnimAsync_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_0122;
				}
				AudioSystem.Instance.PostEvent("play_ui_camera_zoom_out");
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
				if (photoMainView.SwitchModeAnimPromise == _003Cpromise_003E5__2)
				{
					photoMainView.SwitchModeAnimPromise = null;
					AUIBaseActor? rootActor2 = photoMainView.RootActor;
					if (rootActor2 != null)
					{
						((FScriptDelegate)rootActor2.OnSequencePlayEvent).Unbind();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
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
	private struct _003CWaitSwitchModeAnimEndAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhotoCameraType target;

		public PhotoMainView _003C_003E4__this;

		private CustomPromise<bool> _003Cpromise_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhotoMainView photoMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				if (target != PhotoCameraType.Drone && photoMainView.UiViewSequence != null && photoMainView.UiViewSequence.HasSequenceNameInPlaying("Switch3"))
				{
					_003Cpromise_003E5__2 = new CustomPromise<bool>();
					photoMainView.SwitchModeAnimEndPromise = _003Cpromise_003E5__2;
					val = _003Cpromise_003E5__2.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitSwitchModeAnimEndAsync_003Ed__75>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				goto end_IL_000e;
				IL_00b1:
				val.GetResult();
				if (photoMainView.SwitchModeAnimEndPromise == _003Cpromise_003E5__2)
				{
					photoMainView.SwitchModeAnimEndPromise = null;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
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

	private readonly PhotoMainViewModel ViewModel = new PhotoMainViewModel();

	private readonly PhotoJoystickOwnerController JoystickOwner = new PhotoJoystickOwnerController();

	private PhotoSaveMarkItem? PlayerInfoItem;

	private PhotoLeftPanel? LeftPanel;

	private PhotoRightPanel? RightPanel;

	private const string SWITCH_MODE_BLACK_SCREEN_EVENT = "Sequence_Switch";

	private CustomPromise<bool>? SwitchModeAnimPromise;

	private CustomPromise<bool>? SwitchModeAnimEndPromise;

	private const string STICKER_RES_ID = "UiItem_StickerScreenItem";

	private PhotoStickerItem? Sticker;

	private bool IsCreatingSticker;

	private bool IsPendingRemoveSticker;

	private bool HasSticker;

	private Nullable PendingStickerCfg;

	private float StickerMoveInputHor;

	private float StickerMoveInputVer;

	private bool IsDragging;

	private float LastDragX;

	private float LastDragY;

	private float PendingPitch;

	private float PendingYaw;

	private float PendingFov;

	private bool InDragMove;

	private bool VisibleMode = true;

	private readonly Vector2D TempVector2D = Vector2D.Create();

	private float CursorInputHor;

	private float CursorInputVer;

	private bool CursorBoundsDirty = true;

	private float CursorBoundsMinX;

	private float CursorBoundsMaxX;

	private float CursorBoundsMinY;

	private float CursorBoundsMaxY;

	private int FrameApplyToken;

	private bool IsInCaptureMode;

	private bool HasFrameApplied;

	private const float DRAG_ROTATE_RATE = 0.1f;

	private const int MIN_TOUCH_MOVE_DIFFERENCE = -50000;

	private const int MAX_TOUCH_MOVE_DIFFERENCE = 50000;

	private bool IsStickerSelected => JoystickOwner.Current == EPhotoJoystickOwner.Sticker;

	private bool IsCursorMode => JoystickOwner.Current == EPhotoJoystickOwner.Cursor;

	public PhotoMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDraggableComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIText)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (12, new Action(OnCursorFocusClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__45))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnRequestClose = (Action)Delegate.Combine(viewModel.OnRequestClose, new Action(OnRequestClose));
		PhotoMainViewModel viewModel2 = ViewModel;
		viewModel2.OnRequestHideUi = (Action)Delegate.Combine(viewModel2.OnRequestHideUi, new Action(OnRequestHideUi));
		PhotoMainViewModel viewModel3 = ViewModel;
		viewModel3.OnRequestCreateSticker = (Action<PhotoSticker>)Delegate.Combine(viewModel3.OnRequestCreateSticker, new Action<PhotoSticker>(OnRequestCreateSticker));
		PhotoMainViewModel viewModel4 = ViewModel;
		viewModel4.OnRequestRemoveSticker = (Action)Delegate.Combine(viewModel4.OnRequestRemoveSticker, new Action(OnRequestRemoveSticker));
		PhotoMainViewModel viewModel5 = ViewModel;
		viewModel5.OnStickerSelectedChanged = (Action<bool>)Delegate.Combine(viewModel5.OnStickerSelectedChanged, new Action<bool>(OnStickerSelectedChanged));
		PhotoMainViewModel viewModel6 = ViewModel;
		viewModel6.OnFrameSelected = (Action<int>)Delegate.Combine(viewModel6.OnFrameSelected, new Action<int>(OnFrameSelected));
		ViewModel.OnRequestPlaySwitchModeAnim = PlaySwitchModeAnimAsync;
		ViewModel.OnRequestWaitSwitchModeAnimEnd = WaitSwitchModeAnimEndAsync;
		PhotoMainViewModel viewModel7 = ViewModel;
		viewModel7.OnDetailPanelClosed = (Action)Delegate.Combine(viewModel7.OnDetailPanelClosed, new Action(OnDetailPanelClosed));
		PhotoMainViewModel viewModel8 = ViewModel;
		viewModel8.OnDetailPanelOpened = (Action)Delegate.Combine(viewModel8.OnDetailPanelOpened, new Action(OnDetailPanelOpened));
		PhotoMainViewModel viewModel9 = ViewModel;
		viewModel9.OnModeChanged = (Action<PhotoCameraType>)Delegate.Combine(viewModel9.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotographController instance = PhotographController.Instance;
		instance.OnAuxiliaryLineChanged = (Action<bool>)Delegate.Combine(instance.OnAuxiliaryLineChanged, new Action<bool>(SetAuxiliaryLineVisible));
		PhotographController instance2 = PhotographController.Instance;
		instance2.OnRequestOpenLastDetailPanel = (Action)Delegate.Combine(instance2.OnRequestOpenLastDetailPanel, new Action(OnRequestOpenLastDetailPanel));
		PhotographController instance3 = PhotographController.Instance;
		instance3.OnRequestSelectSticker = (Action)Delegate.Combine(instance3.OnRequestSelectSticker, new Action(OnRequestSelectSticker));
		PhotographController instance4 = PhotographController.Instance;
		instance4.OnRequestDeselectSticker = (Action)Delegate.Combine(instance4.OnRequestDeselectSticker, new Action(OnRequestDeselectSticker));
		PhotographController instance5 = PhotographController.Instance;
		instance5.OnRequestChangeStickerScale = (Action<float>)Delegate.Combine(instance5.OnRequestChangeStickerScale, new Action<float>(OnRequestChangeStickerScale));
		SetAuxiliaryLineVisible(PhotographController.Instance.IsAuxiliaryLineOn());
		PhotographController instance6 = PhotographController.Instance;
		instance6.OnManualFocusChanged = (Action<bool>)Delegate.Combine(instance6.OnManualFocusChanged, new Action<bool>(OnManualFocusChanged));
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		PhotoCamera photoCamera = PhotographController.Instance.GetPhotoCamera();
		if (photoCamera != null)
		{
			photoCamera.OnTiltRollChanged = (Action<float>)Delegate.Combine(photoCamera.OnTiltRollChanged, new Action<float>(OnCameraTiltRollChanged));
			photoCamera.OnTemplateDepthOfFieldChanged = (Action<float, float>)Delegate.Combine(photoCamera.OnTemplateDepthOfFieldChanged, new Action<float, float>(OnTemplateDepthOfFieldChanged));
		}
	}

	private void OnCameraTiltRollChanged(float roll)
	{
		PhotographController.Instance.OnCameraTiltRollChanged(roll);
	}

	private void OnTemplateDepthOfFieldChanged(float focusDistance, float aperture)
	{
		PhotographController.Instance.OnTemplateDepthOfFieldChanged(focusDistance, aperture);
	}

	private void OnRequestOpenLastDetailPanel()
	{
		LeftPanel?.OpenLastDetailPanel();
	}

	protected override void OnBeforeShow()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag(ViewInfo.Name);
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
	}

	protected override void OnAfterPlayStartSequence()
	{
		base.OnAfterPlayStartSequence();
		if (PhotographController.Instance.GetManualFocusOn())
		{
			PlayFocusAtScreenCenter();
		}
	}

	protected override void OnAddEventListener()
	{
		InputDistributeController instance = InputDistributeController.Instance;
		instance.BindAxis("UiIncrease", OnInputUiIncrease);
		instance.BindAxis("UiReduce", OnInputUiReduce);
		instance.BindAxis("UiMoveForward", OnInputUiMoveForward);
		instance.BindAxis("UiMoveRight", OnInputUiMoveRight);
		instance.BindAxis("UiLookUp", OnInputUiLookUp);
		instance.BindAxis("UiTurn", OnInputUiTurn);
		instance.BindAxis("UiLookInOut", OnInputUiLookInOut);
		instance.BindAxis("UiCamRotate2", OnInputUiCamRotate);
		instance.BindAction("UI键盘Q手柄LB", OnCursorAction);
		instance.BindAxis("CameraFocusHor", OnInputCameraFocusHor);
		instance.BindAxis("CameraFocusVer", OnInputCameraFocusVer);
		instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
		UUIDraggableComponent? draggable = GetDraggable(0);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragMoved);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		draggable.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScroll);
		EventSystem.Instance.Add<bool, bool>(EEventName.OnPhotographViewCaptureMode, OnPhotographViewCaptureMode);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChanged);
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenViewForTimeDilation);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseViewForTimeDilation);
		EventSystem.Instance.Add(EEventName.OnPhotographSetVisible, (Action)OnPhotographSetVisible);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	protected override void OnTick(float delta)
	{
		float num = ViewModel.FovInputValue + PendingFov;
		if (num != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoFov", 0f - num);
			RightPanel?.SyncFovFromCamera();
			PendingFov = 0f;
		}
		if (ViewModel.MoveForwardInputValue != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoMoveForward", ViewModel.MoveForwardInputValue);
		}
		if (ViewModel.MoveRightInputValue != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoMoveRight", ViewModel.MoveRightInputValue);
		}
		if (ViewModel.MoveUpInputValue != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoMoveUp", ViewModel.MoveUpInputValue);
		}
		if (PendingPitch != 0f || PendingYaw != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoPitch", PendingPitch);
			InputDistributeController.Instance.InputAxis("PhotoYaw", PendingYaw);
			PendingPitch = 0f;
			PendingYaw = 0f;
		}
		if (IsCursorMode && (CursorInputHor != 0f || CursorInputVer != 0f))
		{
			MoveCursor(delta);
		}
		if (IsStickerSelected && (StickerMoveInputHor != 0f || StickerMoveInputVer != 0f))
		{
			MoveSticker(delta);
		}
		LeftPanel?.TickCurrentDetail(delta);
		LeftPanel?.TickMoveCtrl(delta);
	}

	protected override void OnAfterHide()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag(ViewInfo.Name);
		InputDistributeController.Instance.UnBindTouches(new int[2] { 0, 1 }, OnTouch);
	}

	private void OnOpenViewForTimeDilation(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.PhotoSaveView))
		{
			UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag(ViewInfo.Name);
		}
	}

	private void OnCloseViewForTimeDilation(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.PhotoSaveView))
		{
			UiTimeDilation.Instance.AddWaitSetTimeDilationTag(ViewInfo.Name);
		}
	}

	protected override void OnRemoveEventListener()
	{
		InputDistributeController instance = InputDistributeController.Instance;
		instance.UnBindAxis("UiIncrease", OnInputUiIncrease);
		instance.UnBindAxis("UiReduce", OnInputUiReduce);
		instance.UnBindAxis("UiMoveForward", OnInputUiMoveForward);
		instance.UnBindAxis("UiMoveRight", OnInputUiMoveRight);
		instance.UnBindAxis("UiLookUp", OnInputUiLookUp);
		instance.UnBindAxis("UiTurn", OnInputUiTurn);
		instance.UnBindAxis("UiLookInOut", OnInputUiLookInOut);
		instance.UnBindAxis("UiCamRotate2", OnInputUiCamRotate);
		instance.UnBindAction("UI键盘Q手柄LB", OnCursorAction);
		instance.UnBindAxis("CameraFocusHor", OnInputCameraFocusHor);
		instance.UnBindAxis("CameraFocusVer", OnInputCameraFocusVer);
		instance.UnBindTouches(new int[2] { 0, 1 }, OnTouch);
		UUIDraggableComponent? draggable = GetDraggable(0);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerScrollCallBack).Unbind();
		EventSystem.Instance.Remove<bool, bool>(EEventName.OnPhotographViewCaptureMode, OnPhotographViewCaptureMode);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChanged);
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)OnNavigationFocusChanged);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenViewForTimeDilation);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseViewForTimeDilation);
		EventSystem.Instance.Remove(EEventName.OnPhotographSetVisible, (Action)OnPhotographSetVisible);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		ResetAllAxes();
		ExitCursorMode();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		int playerId = CreatureModel.Instance.GetPlayerId();
		FormationDataController.Instance.RemovePlayerTag(playerId, GameplayTagDefine.EGameplayTagId["系统.功能.进入拍照"]);
		PhotographController.Instance.ResetPhotoCamera();
		if (PhotographController.Instance.GetPhotoCamera() != null)
		{
			CameraController.Instance.MainModel.FightCamera?.LogicComponent?.ExitPhotoCamera();
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		PhotoMainViewModel viewModel = ViewModel;
		viewModel.OnRequestClose = (Action)Delegate.Remove(viewModel.OnRequestClose, new Action(OnRequestClose));
		PhotoMainViewModel viewModel2 = ViewModel;
		viewModel2.OnRequestHideUi = (Action)Delegate.Remove(viewModel2.OnRequestHideUi, new Action(OnRequestHideUi));
		PhotoMainViewModel viewModel3 = ViewModel;
		viewModel3.OnRequestCreateSticker = (Action<PhotoSticker>)Delegate.Remove(viewModel3.OnRequestCreateSticker, new Action<PhotoSticker>(OnRequestCreateSticker));
		PhotoMainViewModel viewModel4 = ViewModel;
		viewModel4.OnRequestRemoveSticker = (Action)Delegate.Remove(viewModel4.OnRequestRemoveSticker, new Action(OnRequestRemoveSticker));
		PhotoMainViewModel viewModel5 = ViewModel;
		viewModel5.OnStickerSelectedChanged = (Action<bool>)Delegate.Remove(viewModel5.OnStickerSelectedChanged, new Action<bool>(OnStickerSelectedChanged));
		PhotoMainViewModel viewModel6 = ViewModel;
		viewModel6.OnFrameSelected = (Action<int>)Delegate.Remove(viewModel6.OnFrameSelected, new Action<int>(OnFrameSelected));
		ViewModel.OnRequestPlaySwitchModeAnim = null;
		SwitchModeAnimPromise?.SetResult(true);
		SwitchModeAnimPromise = null;
		ViewModel.OnRequestWaitSwitchModeAnimEnd = null;
		SwitchModeAnimEndPromise?.SetResult(true);
		SwitchModeAnimEndPromise = null;
		PhotoMainViewModel viewModel7 = ViewModel;
		viewModel7.OnDetailPanelClosed = (Action)Delegate.Remove(viewModel7.OnDetailPanelClosed, new Action(OnDetailPanelClosed));
		PhotoMainViewModel viewModel8 = ViewModel;
		viewModel8.OnDetailPanelOpened = (Action)Delegate.Remove(viewModel8.OnDetailPanelOpened, new Action(OnDetailPanelOpened));
		PhotoMainViewModel viewModel9 = ViewModel;
		viewModel9.OnModeChanged = (Action<PhotoCameraType>)Delegate.Remove(viewModel9.OnModeChanged, new Action<PhotoCameraType>(OnModeChanged));
		PhotographController instance = PhotographController.Instance;
		instance.OnAuxiliaryLineChanged = (Action<bool>)Delegate.Remove(instance.OnAuxiliaryLineChanged, new Action<bool>(SetAuxiliaryLineVisible));
		PhotographController instance2 = PhotographController.Instance;
		instance2.OnRequestOpenLastDetailPanel = (Action)Delegate.Remove(instance2.OnRequestOpenLastDetailPanel, new Action(OnRequestOpenLastDetailPanel));
		PhotographController instance3 = PhotographController.Instance;
		instance3.OnRequestSelectSticker = (Action)Delegate.Remove(instance3.OnRequestSelectSticker, new Action(OnRequestSelectSticker));
		PhotographController instance4 = PhotographController.Instance;
		instance4.OnRequestDeselectSticker = (Action)Delegate.Remove(instance4.OnRequestDeselectSticker, new Action(OnRequestDeselectSticker));
		PhotographController instance5 = PhotographController.Instance;
		instance5.OnRequestChangeStickerScale = (Action<float>)Delegate.Remove(instance5.OnRequestChangeStickerScale, new Action<float>(OnRequestChangeStickerScale));
		PhotographController instance6 = PhotographController.Instance;
		instance6.OnManualFocusChanged = (Action<bool>)Delegate.Remove(instance6.OnManualFocusChanged, new Action<bool>(OnManualFocusChanged));
		PhotoCamera photoCamera = PhotographController.Instance.GetPhotoCamera();
		if (photoCamera != null)
		{
			photoCamera.OnTiltRollChanged = (Action<float>)Delegate.Remove(photoCamera.OnTiltRollChanged, new Action<float>(OnCameraTiltRollChanged));
			photoCamera.OnTemplateDepthOfFieldChanged = (Action<float, float>)Delegate.Remove(photoCamera.OnTemplateDepthOfFieldChanged, new Action<float, float>(OnTemplateDepthOfFieldChanged));
		}
		ExitCursorMode();
		Sticker?.Destroy();
		Sticker = null;
		HasSticker = false;
		ClearStickerSelection();
		PhotoJoystickOwnerController joystickOwner = JoystickOwner;
		joystickOwner.OnOwnerChanged = (Action<EPhotoJoystickOwner, EPhotoJoystickOwner>)Delegate.Remove(joystickOwner.OnOwnerChanged, new Action<EPhotoJoystickOwner, EPhotoJoystickOwner>(OnJoystickOwnerChanged));
		PhotographController.Instance.CurrentJoystickOwner = null;
		PhotoSnapshotController.Instance.ClearSession();
	}

	private void ResetAllAxes()
	{
		PendingPitch = 0f;
		PendingYaw = 0f;
		PendingFov = 0f;
		ViewModel.FovInputValue = 0f;
		ViewModel.MoveForwardInputValue = 0f;
		ViewModel.MoveRightInputValue = 0f;
		ViewModel.MoveUpInputValue = 0f;
		StickerMoveInputHor = 0f;
		StickerMoveInputVer = 0f;
		InputDistributeController instance = InputDistributeController.Instance;
		instance.InputAxis("PhotoMoveForward", 0f);
		instance.InputAxis("PhotoMoveRight", 0f);
		instance.InputAxis("PhotoMoveUp", 0f);
		instance.InputAxis("PhotoFov", 0f);
	}

	private void OnInputUiIncrease(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && Info.Instance.IsInGamepad() && !IsStickerSelected)
		{
			InputDistributeController.Instance.InputAxis("PhotoFov", 0f - value);
			RightPanel?.SyncFovFromCamera();
		}
	}

	private void OnInputUiReduce(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && Info.Instance.IsInGamepad() && !IsStickerSelected)
		{
			InputDistributeController.Instance.InputAxis("PhotoFov", 0f - value);
			RightPanel?.SyncFovFromCamera();
		}
	}

	private void OnInputUiMoveForward(string axisName, float value, InputIdentification inputIdentification)
	{
		switch (JoystickOwner.Current)
		{
		case EPhotoJoystickOwner.Sticker:
			StickerMoveInputVer = value;
			break;
		case EPhotoJoystickOwner.CameraMove:
			if (value != 0f)
			{
				InputDistributeController.Instance.InputAxis("PhotoMoveUp", value);
			}
			break;
		}
	}

	private void OnInputUiMoveRight(string axisName, float value, InputIdentification inputIdentification)
	{
		switch (JoystickOwner.Current)
		{
		case EPhotoJoystickOwner.Sticker:
			StickerMoveInputHor = value;
			break;
		case EPhotoJoystickOwner.CameraMove:
			if (value != 0f)
			{
				InputDistributeController.Instance.InputAxis("PhotoMoveRight", value);
			}
			break;
		}
	}

	private void OnInputUiLookInOut(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoMoveForward", value);
		}
	}

	private void OnInputUiLookUp(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			InputDistributeController.Instance.InputAxis("PhotoPitch", 0f - value);
		}
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			InputDistributeController.Instance.InputAxis("PhotoYaw", value);
		}
	}

	private void OnInputUiCamRotate(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoRoll", value);
		}
	}

	private void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null)
		{
			IsDragging = true;
			InDragMove = false;
			LastDragX = eventData.pointerPosition.X;
			LastDragY = eventData.pointerPosition.Y;
		}
	}

	private void OnDragMoved(ULGUIPointerEventData? eventData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && IsDragging)
		{
			InDragMove = true;
			FVector pointerPosition = eventData.pointerPosition;
			if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
			{
				LastDragX = pointerPosition.X;
				LastDragY = pointerPosition.Y;
				return;
			}
			PendingPitch += (0f - (pointerPosition.Y - LastDragY)) * 0.1f;
			PendingYaw += (0f - (LastDragX - pointerPosition.X)) * 0.1f;
			LastDragX = pointerPosition.X;
			LastDragY = pointerPosition.Y;
		}
	}

	private void OnDragEnded(ULGUIPointerEventData? eventData)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		IsDragging = false;
		if (!InDragMove)
		{
			if (!IsCursorMode)
			{
				SetVisibleMode(bVisible: true);
			}
			if (IsStickerSelected)
			{
				ClearStickerSelection();
			}
			else if (eventData != null)
			{
				FVector pointerPosition = eventData.pointerPosition;
				PhotographController.Instance.FocusAtScreenPosition(new FVector2D(pointerPosition.X, pointerPosition.Y));
				TriggerFocusItem(new FVector2D(pointerPosition.X, pointerPosition.Y));
			}
		}
	}

	private void OnManualFocusChanged(bool on)
	{
		if (!on)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			PlayFocusAtScreenCenter();
		}
	}

	private void PlayFocusAtScreenCenter()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInCaptureMode)
		{
			UUIItem item = GetItem(8);
			if (item != null)
			{
				FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
				item.SetUIActive(true);
				FVector val = ViewportPosToCanvasPos(new FVector2D(viewportSize.X / 2f, viewportSize.Y / 2f));
				item.SetLGUISpaceAbsolutePosition(ref val);
				PlayOrReplaySequence("Focus");
			}
		}
	}

	private void TriggerFocusItem(FVector2D pointerPos)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInCaptureMode && PhotographController.Instance.GetManualFocusOn())
		{
			UUIItem item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
				FVector val = ViewportPosToCanvasPos(pointerPos);
				item.SetLGUISpaceAbsolutePosition(ref val);
				bool hasFocusPoint = PhotographController.Instance.GetHasFocusPoint();
				string sequenceName = (hasFocusPoint ? "Success" : "Fail");
				string sequenceName2 = (hasFocusPoint ? "Fail" : "Success");
				UiViewSequence?.StopSequenceByKey(sequenceName2);
				PlayOrReplaySequence(sequenceName);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlaySwitchModeAnimAsync_003Ed__74))]
	private UniTask PlaySwitchModeAnimAsync(PhotoCameraType target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySwitchModeAnimAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.target = target;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySwitchModeAnimAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitSwitchModeAnimEndAsync_003Ed__75))]
	private UniTask WaitSwitchModeAnimEndAsync(PhotoCameraType target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitSwitchModeAnimEndAsync_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.target = target;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitSwitchModeAnimEndAsync_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSwitchModeSequenceEnd(string sequenceName)
	{
		SwitchModeAnimEndPromise?.SetResult(true);
	}

	private void OnSwitchModeSequenceEvent(string sequenceName, string eventName)
	{
		if (!(eventName != "Sequence_Switch"))
		{
			SwitchModeAnimPromise?.SetResult(true);
		}
	}

	private void OnDetailPanelClosed()
	{
		PlayOrReplaySequence("Close1");
	}

	private void OnDetailPanelOpened()
	{
		PlayOrReplaySequence("BaseStart");
	}

	private FVector ViewportPosToCanvasPos(FVector2D viewportPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		TempVector2D.Set((double)viewportPos.X, (double)viewportPos.Y);
		Vector2D tempVector2D = TempVector2D;
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val = TempVector2D.ToUeVector2D(true);
		tempVector2D.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val));
		return new FVector((float)TempVector2D.X, (float)TempVector2D.Y, 0f);
	}

	private FVector2D CanvasPosToViewportPos(FVector canvasPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		TempVector2D.Set((double)canvasPos.X, (double)canvasPos.Y);
		Vector2D tempVector2D = TempVector2D;
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val = TempVector2D.ToUeVector2D(true);
		tempVector2D.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromLGUICanvasToViewport(ref val));
		return new FVector2D((float)TempVector2D.X, (float)TempVector2D.Y);
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			TouchMoved();
		}
	}

	private void TouchMoved()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (TouchFingerManager.Instance.GetTouchFingerCount() <= 1)
		{
			return;
		}
		TouchFingerData touchFingerData = TouchFingerManager.Instance.GetTouchFingerData(EFingerIndex.One);
		if ((touchFingerData == null || !touchFingerData.IsTouchEmpty()) && (touchFingerData == null || !touchFingerData.IsTouchComponentContainTag(PhotographDefine.ignoreTouchTag)))
		{
			return;
		}
		TouchFingerData touchFingerData2 = TouchFingerManager.Instance.GetTouchFingerData(EFingerIndex.Two);
		if ((touchFingerData2 != null && touchFingerData2.IsTouchEmpty()) || (touchFingerData2 != null && touchFingerData2.IsTouchComponentContainTag(PhotographDefine.ignoreTouchTag)))
		{
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(EFingerIndex.One, EFingerIndex.Two);
			float num = MathUtils.Instance.RangeClamp(fingerExpandCloseValue, -50000f, 50000f, -1f, 1f);
			if (IsStickerSelected)
			{
				OnRequestChangeStickerScale(num);
			}
			else
			{
				RightPanel?.ChangeFovByDelta(num);
			}
		}
	}

	private void OnPointerScroll(ULGUIPointerEventData? eventData)
	{
		if (eventData != null && eventData.scrollAxisValue != 0f)
		{
			PendingFov += eventData.scrollAxisValue;
		}
	}

	private void OnCursorAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		switch (actionType)
		{
		case InputDistributeDefine.EActionType.Press:
			EnterCursorMode();
			break;
		case InputDistributeDefine.EActionType.Release:
			if (!IsActionKeyStillPressed(actionName))
			{
				ExitCursorMode();
			}
			break;
		}
	}

	private bool IsActionKeyStillPressed(string actionName)
	{
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding(actionName);
		if (actionBinding == null)
		{
			return false;
		}
		IReadOnlyList<string> currentPlatformKeyNameList = actionBinding.GetCurrentPlatformKeyNameList();
		int i = 0;
		for (int count = currentPlatformKeyNameList.Count; i < count; i++)
		{
			if (InputSettings.Instance.IsInputKeyDown(currentPlatformKeyNameList[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void OnInputCameraFocusHor(string axisName, float value, InputIdentification inputIdentification)
	{
		if (IsCursorMode)
		{
			CursorInputHor = value;
		}
	}

	private void OnInputCameraFocusVer(string axisName, float value, InputIdentification inputIdentification)
	{
		if (IsCursorMode)
		{
			CursorInputVer = value;
		}
	}

	private void MoveCursor(float delta)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(12);
		UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		if (val != null)
		{
			if (CursorBoundsDirty)
			{
				RefreshCursorBounds();
			}
			float num = ConfigCommonParamById.GetFloatConfig("PhotoCursorMoveSpeed") ?? 1f;
			FVector lGUISpaceAbsolutePosition = val.GetLGUISpaceAbsolutePosition();
			float num2 = MathUtils.Instance.Clamp(lGUISpaceAbsolutePosition.X + CursorInputHor * num * delta, CursorBoundsMinX, CursorBoundsMaxX);
			float num3 = MathUtils.Instance.Clamp(lGUISpaceAbsolutePosition.Y + CursorInputVer * num * delta, CursorBoundsMinY, CursorBoundsMaxY);
			FVector val2 = new FVector(num2, num3, lGUISpaceAbsolutePosition.Z);
			val.SetLGUISpaceAbsolutePosition(ref val2);
		}
	}

	private void RefreshCursorBounds()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		CursorBoundsDirty = false;
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		FVector val = ViewportPosToCanvasPos(new FVector2D(0f, 0f));
		FVector val2 = ViewportPosToCanvasPos(new FVector2D(viewportSize.X, viewportSize.Y));
		CursorBoundsMinX = Math.Min(val.X, val2.X);
		CursorBoundsMaxX = Math.Max(val.X, val2.X);
		CursorBoundsMinY = Math.Min(val.Y, val2.Y);
		CursorBoundsMaxY = Math.Max(val.Y, val2.Y);
	}

	private void OnCursorFocusClick()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (IsCursorMode)
		{
			UUIButtonComponent? button = GetButton(12);
			UUIItem val = ((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
			if (val != null)
			{
				FVector2D val2 = CanvasPosToViewportPos(val.GetLGUISpaceAbsolutePosition());
				PhotographController.Instance.FocusAtScreenPosition(val2);
				TriggerFocusItem(val2);
			}
		}
	}

	private void EnterCursorMode()
	{
		JoystickOwner.Request(EPhotoJoystickOwner.Cursor);
	}

	private void ExitCursorMode()
	{
		JoystickOwner.Release(EPhotoJoystickOwner.Cursor);
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)now != 2)
		{
			ExitCursorMode();
			RefreshStickerHotKey();
		}
	}

	private void OnRequestHideUi()
	{
		SetVisibleMode(bVisible: false);
	}

	private void SetVisibleMode(bool bVisible, bool isShowHotKey = false)
	{
		if (VisibleMode != bVisible)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(bVisible);
			}
			UUIItem? item2 = GetItem(14);
			if (item2 != null)
			{
				item2.SetUIActive(!bVisible);
			}
			UUIItem? item3 = GetItem(20);
			if (item3 != null)
			{
				item3.SetUIActive(bVisible | isShowHotKey);
			}
			VisibleMode = bVisible;
		}
	}

	private void RefreshHotKeyPanel()
	{
		PhotoCameraType currentMode = ViewModel.CurrentMode;
		bool isCursorMode = IsCursorMode;
		bool flag = currentMode == PhotoCameraType.Normal || currentMode == PhotoCameraType.Drone;
		bool flag2 = currentMode == PhotoCameraType.FirstPerson;
		bool flag3 = currentMode == PhotoCameraType.Selfie;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag && !isCursorMode);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(flag & isCursorMode);
		}
		UUIItem? item3 = GetItem(16);
		if (item3 != null)
		{
			item3.SetUIActive(flag2 && !isCursorMode);
		}
		UUIItem? item4 = GetItem(17);
		if (item4 != null)
		{
			item4.SetUIActive(flag2 & isCursorMode);
		}
		UUIItem? item5 = GetItem(18);
		if (item5 != null)
		{
			item5.SetUIActive(flag3 && !isCursorMode);
		}
		UUIItem? item6 = GetItem(19);
		if (item6 != null)
		{
			item6.SetUIActive(flag3 & isCursorMode);
		}
	}

	private void RefreshStickerHotKey()
	{
		Sticker?.SetHotKeyVisible(HasSticker && !IsInCaptureMode && !IsCursorMode);
	}

	private void OnModeChanged(PhotoCameraType mode)
	{
		RefreshHotKeyPanel();
		SyncLightToViewModel();
	}

	private void SyncLightToViewModel()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		PhotoCameraEffectComponent photoCameraComponent = PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraEffectComponent>(EPhotoCameraComponent.Effect);
		if (photoCameraComponent == null)
		{
			return;
		}
		int currentLightId = photoCameraComponent.GetCurrentLightId();
		if (currentLightId > 0)
		{
			ViewModel.CurrentLightId = currentLightId;
			Nullable config = ConfigPhotoLightById.GetConfig(currentLightId, true);
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				PhotoLight valueOrDefault = config.GetValueOrDefault();
				num = (valueOrDefault.IsDefault ? 1 : 0);
			}
			bool flag = (byte)num != 0;
			ViewModel.CurrentLightDirection = ((!flag) ? ((int)photoCameraComponent.GetCurrentLightDirection()) : 0);
		}
	}

	private void OnPhotographSetVisible()
	{
		SetVisibleMode(bVisible: true);
	}

	private void OnPhotographViewCaptureMode(bool enter, bool showMark)
	{
		if (enter)
		{
			SetVisibleMode(bVisible: false);
			ClearStickerSelection();
			PlayerInfoItem?.SetUiActive(showMark);
			IsInCaptureMode = true;
			RefreshStickerHotKey();
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(7);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			ApplyFrame(ViewModel.CurrentFrameId);
		}
		else
		{
			SetVisibleMode(bVisible: true);
			PlayerInfoItem?.SetUiActive(visibility: false);
			IsInCaptureMode = false;
			RefreshStickerHotKey();
			SetAuxiliaryLineVisible(PhotographController.Instance.IsAuxiliaryLineOn());
			ApplyFrame(ViewModel.CurrentFrameId);
		}
	}

	private void SetAuxiliaryLineVisible(bool bVisible)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	private void OnRequestClose()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PhotographController.Instance.ClosePhotoCamera());
	}

	private void OnRequestCreateSticker(PhotoSticker cfg)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.SetStickerId(cfg.Id);
		if (Sticker != null)
		{
			Sticker.SetData(cfg);
			SetStickerVisible(visible: true);
			SelectSticker(Sticker);
			return;
		}
		PendingStickerCfg = cfg;
		if (IsCreatingSticker)
		{
			IsPendingRemoveSticker = false;
		}
		else
		{
			UniTaskExtensions.Forget(CreateSticker());
		}
	}

	[AsyncStateMachine(typeof(_003CCreateSticker_003Ed__106))]
	private UniTask CreateSticker()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSticker_003Ed__106 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSticker_003Ed__106>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SelectSticker(PhotoStickerItem item)
	{
		if (Sticker == item && HasSticker)
		{
			SetStickerSelected(selected: true);
		}
	}

	private void RemoveSticker(PhotoStickerItem item)
	{
		if (Sticker == item && HasSticker)
		{
			SetStickerSelected(selected: false);
			SetStickerVisible(visible: false);
			ViewModel.SetStickerId(0);
			ViewModel.OnStickerRemoved?.Invoke();
		}
	}

	private void SetStickerVisible(bool visible)
	{
		if (Sticker != null)
		{
			HasSticker = visible;
			Sticker.SetUiActive(visible);
			Sticker.SetEditable(visible);
			RefreshStickerHotKey();
		}
	}

	private void OnRequestRemoveSticker()
	{
		if (Sticker != null)
		{
			if (IsCreatingSticker)
			{
				IsPendingRemoveSticker = true;
			}
			else
			{
				RemoveSticker(Sticker);
			}
		}
	}

	private void ClearStickerSelection()
	{
		SetStickerSelected(selected: false);
	}

	private void SetStickerSelected(bool selected)
	{
		if (selected)
		{
			JoystickOwner.Request(EPhotoJoystickOwner.Sticker, occupyNavigationFocus: true);
		}
		else
		{
			JoystickOwner.Release(EPhotoJoystickOwner.Sticker);
		}
	}

	private void OnStickerSelectedChanged(bool selected)
	{
		LeftPanel?.SetStickerEditing(selected);
		RightPanel?.SetStickerEditing(selected);
	}

	private void OnRequestSelectSticker()
	{
		if (Sticker != null && HasSticker)
		{
			SelectSticker(Sticker);
		}
	}

	private void OnRequestDeselectSticker()
	{
		ClearStickerSelection();
	}

	private void OnRequestChangeStickerScale(float ratio)
	{
		if (IsStickerSelected && Sticker != null && HasSticker)
		{
			Sticker.ChangeScaleByDelta(ratio * (ConfigCommonParamById.GetFloatConfig("PhotoStickerScaleStep") ?? 0.01f));
		}
	}

	private void MoveSticker(float delta)
	{
		if (Sticker != null)
		{
			float num = ConfigCommonParamById.GetFloatConfig("PhotoStickerMoveSpeed") ?? 1f;
			Sticker.MoveByDelta(StickerMoveInputHor * num * delta, StickerMoveInputVer * num * delta);
		}
	}

	private void OnNavigationFocusChanged()
	{
		JoystickOwner.OnNavigationFocusChanged();
	}

	private void OnJoystickOwnerChanged(EPhotoJoystickOwner prev, EPhotoJoystickOwner next)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		switch (prev)
		{
		case EPhotoJoystickOwner.Sticker:
		{
			StickerMoveInputHor = 0f;
			StickerMoveInputVer = 0f;
			Sticker?.SetSelected(selected: false);
			ViewModel.OnStickerSelectedChanged?.Invoke(obj: false);
			UUIItem? item = GetItem(20);
			if (item != null)
			{
				item.SetUIActive(VisibleMode);
			}
			break;
		}
		case EPhotoJoystickOwner.Cursor:
		{
			CursorInputHor = 0f;
			CursorInputVer = 0f;
			UUIButtonComponent? button = GetButton(12);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(false);
				}
			}
			SetVisibleMode(bVisible: true, isShowHotKey: true);
			break;
		}
		}
		switch (next)
		{
		case EPhotoJoystickOwner.Sticker:
		{
			Sticker?.SetSelected(selected: true);
			ViewModel.OnStickerSelectedChanged?.Invoke(obj: true);
			UUIItem? item2 = GetItem(20);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			break;
		}
		case EPhotoJoystickOwner.Cursor:
		{
			UUIButtonComponent? button2 = GetButton(12);
			if (button2 != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(true);
				}
			}
			SetVisibleMode(bVisible: false, isShowHotKey: true);
			break;
		}
		}
		RefreshHotKeyPanel();
		RefreshStickerHotKey();
	}

	private void OnFrameSelected(int frameId)
	{
		ApplyFrame(frameId);
	}

	private void OnViewPortSizeChanged()
	{
		CursorBoundsDirty = true;
		ApplyFrame(ViewModel.CurrentFrameId);
	}

	private void ApplyFrame(int frameId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPhotoFrameById.GetConfig(frameId, true);
		if (!config.HasValue)
		{
			ClearFrame();
			return;
		}
		PhotoFrame value = config.Value;
		if (!Enum.IsDefined(typeof(EPhotoFrameMode), value.Mode))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("frameId", frameId);
			buffer[1] = ("mode", value.Mode);
			instance.Error((ELogModule)231, (ELogAuthor)72, "拍照画幅:配表 Mode 非法", (ReadOnlySpan<(string, object)>)buffer);
			ClearFrame();
			return;
		}
		EPhotoFrameMode mode = (EPhotoFrameMode)value.Mode;
		if (mode == EPhotoFrameMode.None)
		{
			ClearFrame();
			return;
		}
		FrameApplyToken++;
		(float, float, float, float) tuple = FightPhotoModel.Instance.CalcFrameRect(value.AspectRatio, value.ScreenRatio);
		PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraEffectComponent>(EPhotoCameraComponent.Effect)?.ApplyFrame(value, tuple.Item3, tuple.Item4, !IsInCaptureMode);
		UUIItem item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(mode == EPhotoFrameMode.Frame);
		}
		if (mode == EPhotoFrameMode.Frame && item != null)
		{
			item.SetWidth(tuple.Item1);
			item.SetHeight(tuple.Item2);
			FRotator val = new FRotator(0f, value.RotationAngle * 360f, 0f);
			item.SetUIRelativeRotation(ref val);
		}
		UUITexture tex = GetTexture(11);
		if (mode != EPhotoFrameMode.TextureFrame)
		{
			UUITexture val2 = tex;
			if (val2 != null)
			{
				((UUIItem)val2).SetUIActive(false);
			}
		}
		else if (tex != null)
		{
			int token = ++FrameApplyToken;
			string texturePath = value.TexturePath;
			float texWidth = tuple.Item1 * value.LengthRatio;
			float texHeight = tuple.Item2 * value.WidthRatio;
			float texRotation = value.RotationAngle * 360f;
			SetTextureByPath(texturePath, tex, null, (bool success) =>
			{
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				if (success && token == FrameApplyToken)
				{
					((UUIItem)tex).SetWidth(texWidth);
					((UUIItem)tex).SetHeight(texHeight);
					UUITexture val3 = tex;
					FRotator val4 = new FRotator(0f, texRotation, 0f);
					((UUIItem)val3).SetUIRelativeRotation(ref val4);
					((UUIItem)tex).SetUIActive(true);
				}
			});
		}
		HasFrameApplied = true;
	}

	private void ClearFrame()
	{
		ViewModel.ResetFrameId();
		if (HasFrameApplied)
		{
			HasFrameApplied = false;
			PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraEffectComponent>(EPhotoCameraComponent.Effect)?.ResetFrame();
			FrameApplyToken++;
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUITexture? texture = GetTexture(11);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
	}
}
