using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PhotoCameraView : UiTickViewBase
{
	private static class EChildType
	{
		public const int UpButton = 0;

		public const int DownButton = 1;

		public const int LeftButton = 2;

		public const int RightButton = 3;

		public const int AddButton = 4;

		public const int ReduceButton = 5;

		public const int FovBarSprite = 6;

		public const int ResetButton = 7;

		public const int PhotographButton = 8;

		public const int BackButton = 9;

		public const int CameraFovSlider = 10;

		public const int HideItem = 11;

		public const int PanelLeft = 12;

		public const int ControlScreenDraggable = 13;

		public const int SetButton = 14;

		public const int EntityPanel = 15;

		public const int PanelContent = 16;

		public const int PanelTitle = 17;

		public const int VisibleButton = 18;

		public const int RedDot = 19;

		public const int PanelKeyNormal = 20;

		public const int ForwardBtn = 21;

		public const int BackBtn = 22;

		public const int PlayerInfoMark = 23;

		public const int CameraMovePanel = 24;

		public const int CharacterMovePanel = 25;

		public const int CharacterMoveJoystick = 26;

		public const int DroneModeToggle = 27;

		public const int OverturnBtn = 28;

		public const int NormalModeToggle = 29;

		public const int SelfieModeToggle = 30;

		public const int FirstPersonModeToggle = 31;
	}

	private const float DRAG_ROTATE_RATE = 0.1f;

	private const float FOV_AXIS_VALUE = 1f;

	private const float MOVE_AXIS_VALUE = 1f;

	private float FovValue;

	private float PendingPitch;

	private float PendingYaw;

	private bool IsDragging;

	private float LastDragX;

	private float LastDragY;

	public PhotoCameraView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUISliderComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIDraggableComponent)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIButtonComponent)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIButtonComponent)),
			(22, typeof(UUIButtonComponent)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIDraggableComponent)),
			(27, typeof(UUIExtendToggle)),
			(28, typeof(UUIButtonComponent)),
			(29, typeof(UUIExtendToggle)),
			(30, typeof(UUIExtendToggle)),
			(31, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(9, new Action(OnBackButtonClicked)),
			(29, new Action<EToggleState>(OnNormalModeToggle)),
			(30, new Action<EToggleState>(OnSelfieModeToggle)),
			(31, new Action<EToggleState>(OnFirstPersonModeToggle)),
			(27, new Action<EToggleState>(OnDroneModeToggle))
		};
	}

	protected override void OnStart()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.MainModel.FightCamera.LogicComponent.EnterPhotoCamera(PhotoCameraType.Normal);
		UniTaskExtensions.Forget(PhotographController.Instance.CloseBlackScreen());
		GetPhotoCamera()?.SetModeChangedCallback(OnModeChanged);
		SyncModeToggles(PhotoCameraType.Normal);
	}

	protected override void OnBeforeDestroy()
	{
		GetPhotoCamera()?.SetModeChangedCallback(null);
		CameraController.Instance.MainModel.FightCamera.LogicComponent.ExitPhotoCamera();
	}

	protected override void OnAddEventListener()
	{
		UUIButtonComponent? button = GetButton(0);
		UUIButtonComponent button2 = GetButton(1);
		UUIButtonComponent button3 = GetButton(2);
		UUIButtonComponent button4 = GetButton(3);
		UUIButtonComponent button5 = GetButton(21);
		UUIButtonComponent button6 = GetButton(22);
		UUIButtonComponent button7 = GetButton(4);
		UUIButtonComponent button8 = GetButton(5);
		UUISliderComponent slider = GetSlider(10);
		UUIDraggableComponent draggable = GetDraggable(13);
		button.OnPointDownCallBack.Bind((Action)OnPressUpButton);
		button.OnPointUpCallBack.Bind((Action)OnReleaseUpDownButton);
		button.OnPointCancelCallBack.Bind((Action)OnReleaseUpDownButton);
		button2.OnPointDownCallBack.Bind((Action)OnPressDownButton);
		button2.OnPointUpCallBack.Bind((Action)OnReleaseUpDownButton);
		button2.OnPointCancelCallBack.Bind((Action)OnReleaseUpDownButton);
		button3.OnPointDownCallBack.Bind((Action)OnPressLeftButton);
		button3.OnPointUpCallBack.Bind((Action)OnReleaseLeftRightButton);
		button3.OnPointCancelCallBack.Bind((Action)OnReleaseLeftRightButton);
		button4.OnPointDownCallBack.Bind((Action)OnPressRightButton);
		button4.OnPointUpCallBack.Bind((Action)OnReleaseLeftRightButton);
		button4.OnPointCancelCallBack.Bind((Action)OnReleaseLeftRightButton);
		button5.OnPointDownCallBack.Bind((Action)OnPressForwardButton);
		button5.OnPointUpCallBack.Bind((Action)OnReleaseForwardBackButton);
		button5.OnPointCancelCallBack.Bind((Action)OnReleaseForwardBackButton);
		button6.OnPointDownCallBack.Bind((Action)OnPressBackButton);
		button6.OnPointUpCallBack.Bind((Action)OnReleaseForwardBackButton);
		button6.OnPointCancelCallBack.Bind((Action)OnReleaseForwardBackButton);
		button7.OnPointDownCallBack.Bind((Action)OnPressAddButton);
		button7.OnPointUpCallBack.Bind((Action)OnReleaseFovButton);
		button7.OnPointCancelCallBack.Bind((Action)OnReleaseFovButton);
		button8.OnPointDownCallBack.Bind((Action)OnPressReduceButton);
		button8.OnPointUpCallBack.Bind((Action)OnReleaseFovButton);
		button8.OnPointCancelCallBack.Bind((Action)OnReleaseFovButton);
		slider.OnValueChangeCb.Bind((Action<float>)OnSliderFov);
		InputDistributeController.Instance.BindAxis("UiIncrease", OnInputUiIncrease);
		InputDistributeController.Instance.BindAxis("UiReduce", OnInputUiReduce);
		InputDistributeController.Instance.BindAxis("UiMoveForward", OnInputUiMoveForward);
		InputDistributeController.Instance.BindAxis("UiMoveRight", OnInputUiMoveRight);
		InputDistributeController.Instance.BindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.BindAxis("UiTurn", OnInputUiTurn);
		InputDistributeController.Instance.BindAxis("UiLookInOut", OnInputUiLookInOut);
		InputDistributeController.Instance.BindAxis("UiCamRotate", OnInputUiCamRotate);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragMoved);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
	}

	protected override void OnRemoveEventListener()
	{
		((FScriptDelegate)GetButton(0).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(0).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(1).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(1).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(2).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(2).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(3).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(3).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(21).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(21).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(22).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(22).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(4).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(4).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetButton(5).OnPointDownCallBack).Unbind();
		((FScriptDelegate)GetButton(5).OnPointUpCallBack).Unbind();
		((FScriptDelegate)GetSlider(10).OnValueChangeCb).Unbind();
		InputDistributeController.Instance.UnBindAxis("UiIncrease", OnInputUiIncrease);
		InputDistributeController.Instance.UnBindAxis("UiReduce", OnInputUiReduce);
		InputDistributeController.Instance.UnBindAxis("UiMoveForward", OnInputUiMoveForward);
		InputDistributeController.Instance.UnBindAxis("UiMoveRight", OnInputUiMoveRight);
		InputDistributeController.Instance.UnBindAxis("UiLookUp", OnInputUiLookUp);
		InputDistributeController.Instance.UnBindAxis("UiTurn", OnInputUiTurn);
		InputDistributeController.Instance.UnBindAxis("UiLookInOut", OnInputUiLookInOut);
		InputDistributeController.Instance.UnBindAxis("UiCamRotate", OnInputUiCamRotate);
		UUIDraggableComponent? draggable = GetDraggable(13);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDownCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerUpCallBack).Unbind();
		ResetAllAxes();
	}

	protected override void OnTick(float delta)
	{
		if (FovValue != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoFov", FovValue);
		}
		if (PendingPitch != 0f || PendingYaw != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoPitch", PendingPitch);
			InputDistributeController.Instance.InputAxis("PhotoYaw", PendingYaw);
			PendingPitch = 0f;
			PendingYaw = 0f;
		}
	}

	private void ResetAllAxes()
	{
		FovValue = 0f;
		PendingPitch = 0f;
		PendingYaw = 0f;
		InputDistributeController.Instance.InputAxis("PhotoMoveForward", 0f);
		InputDistributeController.Instance.InputAxis("PhotoMoveRight", 0f);
		InputDistributeController.Instance.InputAxis("PhotoMoveUp", 0f);
		InputDistributeController.Instance.InputAxis("PhotoFov", 0f);
	}

	private PhotoCamera? GetPhotoCamera()
	{
		return CameraController.Instance.MainModel.FightCamera?.LogicComponent?.CameraSpecialGameplayController.GetCurrentGameplay<PhotoCamera>();
	}

	private void InitFovSlider()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		PhotoCamera photoCamera = GetPhotoCamera();
		BP_PhotoCameraConfig_C bP_PhotoCameraConfig_C = photoCamera?.CurrentConfig;
		if (bP_PhotoCameraConfig_C != null)
		{
			UUISliderComponent? slider = GetSlider(10);
			slider.SetMinValue(bP_PhotoCameraConfig_C.CommonConfig.FovRange.X, false, false);
			slider.SetMaxValue(bP_PhotoCameraConfig_C.CommonConfig.FovRange.Y, false, false);
			slider.SetValue(photoCamera.VirtualCamera.Fov, false);
		}
	}

	private void OnPressUpButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveUp", 1f);
	}

	private void OnPressDownButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveUp", -1f);
	}

	private void OnReleaseUpDownButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveUp", 0f);
	}

	private void OnPressRightButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveRight", 1f);
	}

	private void OnPressLeftButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveRight", -1f);
	}

	private void OnReleaseLeftRightButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveRight", 0f);
	}

	private void OnPressForwardButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveForward", 1f);
	}

	private void OnPressBackButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveForward", -1f);
	}

	private void OnReleaseForwardBackButton()
	{
		InputDistributeController.Instance.InputAxis("PhotoMoveForward", 0f);
	}

	private void OnPressAddButton()
	{
		FovValue = 1f;
	}

	private void OnPressReduceButton()
	{
		FovValue = -1f;
	}

	private void OnReleaseFovButton()
	{
		FovValue = 0f;
		InputDistributeController.Instance.InputAxis("PhotoFov", 0f);
	}

	private void OnSliderFov(float value)
	{
		PhotoCamera photoCamera = GetPhotoCamera();
		if (photoCamera != null)
		{
			photoCamera.VirtualCamera.Fov = value;
		}
	}

	private void OnInputUiIncrease(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			InputDistributeController.Instance.InputAxis("PhotoFov", 0f - value);
		}
	}

	private void OnInputUiReduce(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			InputDistributeController.Instance.InputAxis("PhotoFov", 0f - value);
		}
	}

	private void OnInputUiMoveForward(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoMoveUp", value);
		}
	}

	private void OnInputUiMoveRight(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoMoveRight", value);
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
		if (value != 0f)
		{
			InputDistributeController.Instance.InputAxis("PhotoPitch", 0f - value);
		}
	}

	private void OnInputUiTurn(string axisName, float value, InputIdentification inputIdentification)
	{
		if (value != 0f)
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null)
		{
			IsDragging = true;
			LastDragX = eventData.pointerPosition.X;
			LastDragY = eventData.pointerPosition.Y;
		}
	}

	private void OnDragMoved(ULGUIPointerEventData? eventData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && IsDragging)
		{
			FVector pointerPosition = eventData.pointerPosition;
			PendingPitch += (0f - (pointerPosition.Y - LastDragY)) * 0.1f;
			PendingYaw += (0f - (LastDragX - pointerPosition.X)) * 0.1f;
			LastDragX = pointerPosition.X;
			LastDragY = pointerPosition.Y;
		}
	}

	private void OnDragEnded(ULGUIPointerEventData? eventData)
	{
		IsDragging = false;
	}

	private void OnModeChanged()
	{
		InitFovSlider();
		SyncModeToggles(GetPhotoCamera()?.CurrentMode);
	}

	private void OnBackButtonClicked()
	{
		CloseMe();
	}

	private void OnNormalModeToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 1)
		{
			SyncModeToggles(GetPhotoCamera()?.CurrentMode);
			return;
		}
		SyncModeToggles(PhotoCameraType.Normal);
		PhotoCamera? photoCamera = GetPhotoCamera();
		if (photoCamera != null)
		{
			UniTaskExtensions.Forget<bool>(photoCamera.SwitchMode(PhotoCameraType.Normal));
		}
	}

	private void OnSelfieModeToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 1)
		{
			SyncModeToggles(GetPhotoCamera()?.CurrentMode);
			return;
		}
		SyncModeToggles(PhotoCameraType.Selfie);
		PhotoCamera? photoCamera = GetPhotoCamera();
		if (photoCamera != null)
		{
			UniTaskExtensions.Forget<bool>(photoCamera.SwitchMode(PhotoCameraType.Selfie));
		}
	}

	private void OnFirstPersonModeToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 1)
		{
			SyncModeToggles(GetPhotoCamera()?.CurrentMode);
			return;
		}
		SyncModeToggles(PhotoCameraType.FirstPerson);
		PhotoCamera? photoCamera = GetPhotoCamera();
		if (photoCamera != null)
		{
			UniTaskExtensions.Forget<bool>(photoCamera.SwitchMode(PhotoCameraType.FirstPerson));
		}
	}

	private void OnDroneModeToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		PhotoCameraType photoCameraType = (((int)state == 1) ? PhotoCameraType.Drone : PhotoCameraType.Normal);
		SyncModeToggles(photoCameraType);
		PhotoCamera? photoCamera = GetPhotoCamera();
		if (photoCamera != null)
		{
			UniTaskExtensions.Forget<bool>(photoCamera.SwitchMode(photoCameraType));
		}
	}

	private void SyncModeToggles(PhotoCameraType? mode)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (mode.HasValue)
		{
			bool flag = mode == PhotoCameraType.Normal || mode == PhotoCameraType.Drone;
			UUIExtendToggle? extendToggle = GetExtendToggle(29);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState(ToToggleState(flag), false, false, false);
			}
			UUIExtendToggle? extendToggle2 = GetExtendToggle(30);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState(ToToggleState(mode == PhotoCameraType.Selfie), false, false, false);
			}
			UUIExtendToggle? extendToggle3 = GetExtendToggle(31);
			if (extendToggle3 != null)
			{
				extendToggle3.SetToggleState(ToToggleState(mode == PhotoCameraType.FirstPerson), false, false, false);
			}
			UUIExtendToggle? extendToggle4 = GetExtendToggle(27);
			if (extendToggle4 != null)
			{
				extendToggle4.SetToggleState(ToToggleState(mode == PhotoCameraType.Drone), false, false, false);
			}
			if (extendToggle4 != null)
			{
				((ULGUIBehaviour)extendToggle4).RootUIComp.Get().SetUIActive(flag);
			}
		}
	}

	private EToggleState ToToggleState(bool isChecked)
	{
		if (isChecked)
		{
			return (EToggleState)1;
		}
		return (EToggleState)0;
	}
}
