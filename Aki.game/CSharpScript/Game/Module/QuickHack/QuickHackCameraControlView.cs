using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackCameraControlView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiProhibitRefreshData
{
	private class EComponentType
	{
		public const int CameraPitchText = 0;

		public const int CameraYawText = 1;

		public const int CaptionItem = 2;

		public const int ZoomIncreaseButton = 3;

		public const int ZoomSlider = 4;

		public const int ZoomDecreaseButton = 5;

		public const int LeftCameraButton = 6;

		public const int RightCameraButton = 7;

		public const int CameraListPanel = 8;

		public const int CameraItem = 9;

		public const int PhotoButton = 10;

		public const int QuickHackButton = 11;

		public const int QuickHackKeyItem = 12;

		public const int CameraYawSlider = 13;

		public const int CameraPitchSlider = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuickHackCameraControlView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuickHackCameraControlView quickHackCameraControlView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					quickHackCameraControlView.CaptionItem = new PopupCaptionItem();
					UniTask val = quickHackCameraControlView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)quickHackCameraControlView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				quickHackCameraControlView.CaptionItem.SetTitle("");
				quickHackCameraControlView.CaptionItem.SetHelpBtnActive(state: false);
				quickHackCameraControlView.CaptionItem.SetCloseCallBack(quickHackCameraControlView.OnCloseClick);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuickHackCameraControlView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuickHackCameraControlView quickHackCameraControlView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					QuickHackController.Instance.ChangeCameraByCurrentPbDataId();
					quickHackCameraControlView.UpdateCameraSlider(force: true);
					UniTask val = ((UiViewBase)quickHackCameraControlView).OnPlayingStartSequenceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__17>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<QuickHackCameraControlItem, int>? CameraPanel;

	private UiSequencePlayer? SequencePlayer;

	private float CameraZoomAxisSpeed = 1f;

	private TimerHandle? UpdateFovTimer;

	private bool CameraSwitching;

	private float CameraPitch;

	private float CameraYaw;

	private const float CHANGE_FOV_INTERVAL = 100f;

	private const float CAMERA_YAW_SLIDER_OFFSET = 0.015f;

	private const float CAMERA_PITCH_SLIDER_OFFSET = 0.04f;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUISliderComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUISliderComponent));
		num2++;
		span[num2] = (13, typeof(UUISliderComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnLeftCameraClick));
		num++;
		span2[num] = (7, new Action(OnRightCameraClick));
		num++;
		span2[num] = (10, new Action(OnPhotoClick));
		num++;
		span2[num] = (11, new Action(OnQuickHackClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CameraZoomAxisSpeed = ConfigCommonParamById.GetFloatConfig("CommonCameraZoomSpeed") ?? 1f;
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(8);
		Func<QuickHackCameraControlItem> gridProxyCreateFunction = CreateCameraItem;
		AActor owner = ((UActorComponent)GetItem(9)).GetOwner();
		CameraPanel = new GenericLayout<QuickHackCameraControlItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
	}

	protected override void OnBeforeShow()
	{
		QuickHackModel instance = QuickHackModel.Instance;
		if (CameraPanel != null)
		{
			List<int> cameraControlPbDataIdList = instance.CameraControlPbDataIdList;
			int currentCameraControlIndex = instance.CurrentCameraControlIndex;
			int num = cameraControlPbDataIdList?.Count ?? (-1);
			if (cameraControlPbDataIdList != null)
			{
				CameraPanel.RefreshByData(cameraControlPbDataIdList);
				CameraPanel.SelectGridProxy(currentCameraControlIndex);
			}
			if (num >= 2)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "QuickHack_MultiCamera");
			}
		}
		UpdateKeyItem();
		EventSystem.Instance.Add<bool>(EEventName.OnShowMouseCursor, OnShowMouseCursor);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		EventSystem.Instance.Add<int>(EEventName.OnQuickHackCameraControlChange, OnCameraControlChange);
		UiProhibitFightInputCenter.Instance.RegisterExtraRefreshData(ViewInfo.Name, this);
		InputDistributeController.Instance.RefreshInputTag();
		GetSlider(4).OnValueChangeCb.Bind((Action<float>)OnSliderValueChange);
		UpdateZoomSliderDefaultValue();
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__17))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		UUIButtonComponent? button = GetButton(3);
		button.OnPointDownCallBack.Bind((Action)OnZoomIncreasePress);
		button.OnPointUpCallBack.Bind((Action)OnZoomIncreaseRelease);
		button.OnPointCancelCallBack.Bind((Action)OnZoomIncreaseRelease);
		UUIButtonComponent? button2 = GetButton(5);
		button2.OnPointDownCallBack.Bind((Action)OnZoomDecreasePress);
		button2.OnPointUpCallBack.Bind((Action)OnZoomDecreaseRelease);
		button2.OnPointCancelCallBack.Bind((Action)OnZoomDecreaseRelease);
		InputDistributeController.Instance.BindAxis("WheelAxis", OnInputWheelAxis);
		if (QuickHackModel.Instance.CameraControlAutoOpenQuickHack)
		{
			OpenQuickHack();
		}
	}

	protected override void OnTick(float delta)
	{
		UpdateCameraSlider();
	}

	private void UpdateCameraSlider(bool force = false)
	{
		Rotator cameraRotator = CameraModel.Instance.MainModel.CameraRotator;
		float pitch = cameraRotator.Pitch;
		if (force || pitch != CameraPitch)
		{
			UpdateCameraPitch(pitch);
			CameraPitch = pitch;
		}
		float yaw = cameraRotator.Yaw;
		if (force || yaw != CameraYaw)
		{
			UpdateCameraYaw(yaw);
			CameraYaw = yaw;
		}
	}

	private void UpdateCameraPitch(float pitch)
	{
		QuickHackModel instance = QuickHackModel.Instance;
		float num = MathUtils.Instance.WrapAngle(pitch - instance.CameraControlDefaultPitch);
		float num2 = 0.5f;
		float cameraControlPitchMin = instance.CameraControlPitchMin;
		float cameraControlPitchMax = instance.CameraControlPitchMax;
		if ((double)Math.Abs(cameraControlPitchMin - cameraControlPitchMax) > 0.0001)
		{
			num2 = MathUtils.Instance.RangeClamp(num, cameraControlPitchMin, cameraControlPitchMax, 0.04f, 0.96f);
		}
		GetText(0).SetText(Math.Round(num).ToString("F0"), true);
		GetSlider(14).SetValue(num2, false);
	}

	private void UpdateCameraYaw(float yaw)
	{
		QuickHackModel instance = QuickHackModel.Instance;
		float num = MathUtils.Instance.WrapAngle(yaw - instance.CameraControlDefaultYaw);
		float num2 = 0.5f;
		float cameraControlYawMin = instance.CameraControlYawMin;
		float cameraControlYawMax = instance.CameraControlYawMax;
		if ((double)Math.Abs(cameraControlYawMin - cameraControlYawMax) > 0.0001)
		{
			num2 = MathUtils.Instance.RangeClamp(num, cameraControlYawMin, cameraControlYawMax, 0.015f, 0.985f);
		}
		GetText(1).SetText(Math.Round(num).ToString("F0"), true);
		GetSlider(13).SetValue(num2, false);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
		QuickHackController.Instance.CloseQuickHackCameraControl();
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.Remove(EEventName.OnShowMouseCursor, (Delegate)new Action<bool>(OnShowMouseCursor));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnQuickHackCameraControlChange, (Delegate)new Action<int>(OnCameraControlChange));
		UiProhibitFightInputCenter.Instance.UnRegisterExtraRefreshData(ViewInfo.Name);
		InputDistributeController.Instance.RefreshInputTag();
		((FScriptDelegate)GetSlider(4).OnValueChangeCb).Unbind();
		InputDistributeController.Instance.UnBindAxis("WheelAxis", OnInputWheelAxis);
	}

	private QuickHackCameraControlItem CreateCameraItem()
	{
		QuickHackCameraControlItem quickHackCameraControlItem = new QuickHackCameraControlItem();
		quickHackCameraControlItem.RegisterOnCameraItemClick(OnCameraItemClick);
		return quickHackCameraControlItem;
	}

	private void OnCameraControlChange(int pbDataId)
	{
		SequencePlayer.StopSequenceByKey("Switch");
		CameraSwitching = true;
		SequencePlayer.PlaySequencePurely("Switch");
		QuickHackModel instance = QuickHackModel.Instance;
		List<int> cameraControlPbDataIdList = instance.CameraControlPbDataIdList;
		if (cameraControlPbDataIdList != null)
		{
			CameraPanel?.RefreshByData(cameraControlPbDataIdList);
			CameraPanel?.SelectGridProxy(instance.CurrentCameraControlIndex);
		}
		UpdateZoomSliderDefaultValue();
		UpdateCameraSlider(force: true);
	}

	private void UpdateZoomSliderDefaultValue()
	{
		UUISliderComponent? slider = GetSlider(4);
		QuickHackModel instance = QuickHackModel.Instance;
		float cameraControlMinFov = instance.CameraControlMinFov;
		float cameraControlMaxFov = instance.CameraControlMaxFov;
		float num = MathUtils.Instance.RangeClamp(instance.CameraControlDefaultFov, cameraControlMinFov, cameraControlMaxFov, cameraControlMaxFov, cameraControlMinFov);
		slider.SetMinValue(cameraControlMinFov, false, false);
		slider.SetMaxValue(cameraControlMaxFov, false, false);
		slider.SetValue(num, false);
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Switch" && CameraSwitching)
		{
			CameraSwitching = false;
			if (QuickHackModel.Instance.CameraControlAutoOpenQuickHack)
			{
				OpenQuickHack();
			}
		}
	}

	protected void OnShowMouseCursor(bool value)
	{
		UpdateKeyItem();
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		UpdateKeyItem();
	}

	private void UpdateKeyItem()
	{
		GetItem(12).SetUIActive(Info.Instance.IsInKeyBoard() && !InputManager.Instance.IsShowMouseCursor());
	}

	public bool CheckCondition()
	{
		if (InputManager.Instance.IsShowMouseCursor() && Info.Instance.IsInKeyBoard())
		{
			return false;
		}
		return true;
	}

	public string[] GetDistributeTags()
	{
		return new string[3] { "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" };
	}

	private void OnLeftCameraClick()
	{
		if (!QuickHackModel.Instance.IsQuickHacking)
		{
			QuickHackController.Instance.ChangeNextCamera(isForward: false);
		}
	}

	private void OnRightCameraClick()
	{
		if (!QuickHackModel.Instance.IsQuickHacking)
		{
			QuickHackController.Instance.ChangeNextCamera(isForward: true);
		}
	}

	private void OnCameraItemClick(int pbDataId)
	{
		if (!QuickHackModel.Instance.IsQuickHacking)
		{
			QuickHackController.Instance.ChangeCameraByPbDataId(pbDataId);
		}
	}

	private void OnPhotoClick()
	{
		if (!QuickHackModel.Instance.IsQuickHacking)
		{
			PhotographController.Instance.ScreenShot(new PhotoSaveViewParam
			{
				ScreenShot = true,
				PrepareFullScreenShot = true,
				IsHiddenBattleView = false,
				HandBookPhotoData = null,
				GachaData = null,
				FragmentMemory = null,
				RoleSkinData = null,
				ShareId = 1
			});
		}
	}

	private void OnQuickHackClick()
	{
		if (IsShow)
		{
			OpenQuickHack();
		}
	}

	private void OpenQuickHack()
	{
		if (QuickHackModel.Instance.IsQuickHacking)
		{
			return;
		}
		OnZoomIncreaseRelease();
		OnZoomDecreaseRelease();
		SequencePlayer.PlaySequencePurely("Invade");
		QuickHackController.Instance.OpenQuickHackByCameraControl(() =>
		{
			if (SequencePlayer != null)
			{
				SequencePlayer.StopSequenceByKey("Invade");
				SequencePlayer.PlaySequencePurely("InvadeOut");
			}
		});
	}

	private void OnCloseClick()
	{
		if (!QuickHackModel.Instance.IsQuickHacking)
		{
			QuickHackController.Instance.CloseQuickHackCameraControl();
		}
	}

	private void OnZoomIncreasePress()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		if (!QuickHackModel.Instance.IsQuickHacking)
		{
			UpdateSliderByDeltaValue(1f);
			RemoveUpdateFovTimer();
			UpdateFovTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnIncreaseFov, 100f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnZoomDecreasePress()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		if (!QuickHackModel.Instance.IsQuickHacking)
		{
			UpdateSliderByDeltaValue(-1f);
			RemoveUpdateFovTimer();
			UpdateFovTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnReduceFov, 100f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnZoomIncreaseRelease()
	{
		RemoveUpdateFovTimer();
	}

	private void OnZoomDecreaseRelease()
	{
		RemoveUpdateFovTimer();
	}

	private void RemoveUpdateFovTimer()
	{
		TimerHandle? updateFovTimer = UpdateFovTimer;
		if (updateFovTimer != null)
		{
			updateFovTimer.Remove();
		}
		UpdateFovTimer = null;
	}

	private void OnIncreaseFov(float delta)
	{
		UpdateSliderByDeltaValue(1f);
	}

	private void OnReduceFov(float delta)
	{
		UpdateSliderByDeltaValue(-1f);
	}

	private void OnSliderValueChange(float value)
	{
		UpdateSliderValue(value);
	}

	private void UpdateSliderByDeltaValue(float delta)
	{
		UUISliderComponent? slider = GetSlider(4);
		float num = slider.GetValue() + delta;
		slider.SetValue(num, false);
		UpdateSliderValue(num);
	}

	private void UpdateSliderValue(float value)
	{
		QuickHackModel instance = QuickHackModel.Instance;
		float cameraControlMinFov = instance.CameraControlMinFov;
		float cameraControlMaxFov = instance.CameraControlMaxFov;
		float fov = MathUtils.Instance.RangeClamp(value, cameraControlMinFov, cameraControlMaxFov, cameraControlMaxFov, cameraControlMinFov);
		QuickHackController.Instance.UpdateCameraControlFov(fov);
	}

	private void OnInputWheelAxis(string name, float value, InputIdentification inputIdentification)
	{
		if (!QuickHackModel.Instance.IsQuickHacking && value != 0f)
		{
			UpdateSliderByDeltaValue(value * CameraZoomAxisSpeed);
		}
	}
}
