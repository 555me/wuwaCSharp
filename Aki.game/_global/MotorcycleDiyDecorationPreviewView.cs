using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyDecorationPreviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorDecorationPreviewComponent
	{
		public const int DragComponent = 0;

		public const int CaptionItem = 1;

		public const int TogEye = 2;

		public const int TxtTitle = 3;

		public const int TxtSubTitle = 4;

		public const int NotHideUIItem = 5;
	}

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private bool IsNotHidingUi = true;

	private PopupCaptionItem? CaptionItem;

	private Nullable PreviewConfig;

	protected UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDraggableComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action<EToggleState>(OnTogEyeClick)) };
	}

	protected override void OnStart()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(1));
		CaptionItem.SetCloseCallBack(OnBackBtnClick);
		CaptionItem.SetHelpBtnActive(state: false);
		CaptionItem.SetTitleTextActive(value: false);
		CaptionItem.SetTitleIconVisible(bVisible: false);
		int valueOrDefault = (OpenParam as int?).GetValueOrDefault();
		Nullable motorGeneralPreviewConfig = MotorDiyConfig.Instance.GetMotorGeneralPreviewConfig(valueOrDefault);
		if (motorGeneralPreviewConfig.HasValue)
		{
			PreviewConfig = motorGeneralPreviewConfig.Value;
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			MotorGeneralPreview value = motorGeneralPreviewConfig.Value;
			instance.SetLocalTextNew(text, value.Title);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = motorGeneralPreviewConfig.Value;
			instance2.SetLocalTextNew(text2, value.SubTitle);
		}
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
			InitMotorModel();
		}
	}

	protected override void OnBeforeDestroy()
	{
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	protected override void OnBeforeShow()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewConfig.HasValue)
		{
			MotorGeneralPreview value = PreviewConfig.Value;
			InitCameraInputData(value.FreeCameraConfig);
			MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
			PushExCameraHandle();
		}
	}

	private void InitMotorModel()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewConfig.HasValue)
		{
			MotorGeneralPreview value = PreviewConfig.Value;
			int frame = value.Frame;
			int[] decorationsArray = value.GetDecorationsArray();
			MotorcycleUiModelParam param = new MotorcycleUiModelParam
			{
				FrameId = frame,
				DecorationIds = decorationsArray
			};
			MotorcycleUiModelUtil.Instance.LoadMotorByParam(VehicleSkeletalHandle, param);
		}
	}

	private void InitCameraInputData(string cameraRotateConfig)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig(cameraRotateConfig);
		if (roleCameraConfig.HasValue)
		{
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("RoleCase").Value, (ECollectActorType)1);
			if (actorWithTag != null)
			{
				FVectorDouble val = actorWithTag.D_K2_GetActorLocation();
				UiCameraInputBindingData data = new UiCameraInputBindingData
				{
					DragComponent = GetDraggable(0),
					CameraSettingConfig = roleCameraConfig.Value,
					SourceLocation = FVectorDouble.op_Implicit(ref val)
				};
				CameraInputBinding.Configure(data);
			}
		}
	}

	private void PushExCameraHandle()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!PreviewConfig.HasValue)
		{
			return;
		}
		MotorGeneralPreview value;
		string text;
		if (!IsNotHidingUi)
		{
			value = PreviewConfig.Value;
			text = value.FreeCamera;
		}
		else
		{
			value = PreviewConfig.Value;
			text = value.CameraId;
		}
		string handleName = text;
		value = PreviewConfig.Value;
		if (!value.IsFree)
		{
			if (IsNotHidingUi)
			{
				CameraInputBinding.Unbind();
			}
			else
			{
				CameraInputBinding.Bind();
			}
		}
		UiCameraModel.Instance.PushCameraHandleByHandleName(handleName);
	}

	private void OnBackBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.MotorcycleDiyDecorationPreviewView);
	}

	private void OnTogEyeClick(EToggleState toggleState)
	{
		IsNotHidingUi = !IsNotHidingUi;
		GetItem(5).SetUIActive(!IsNotHidingUi);
		bool state = IsNotHidingUi;
		if (state)
		{
			GetItem(5).SetUIActive(state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
			CameraInputBinding.Unbind();
		}
		else
		{
			PlaySequence("UiOut", () =>
			{
				GetItem(5).SetUIActive(state);
			}, blockClick: true);
			CameraInputBinding.Bind();
		}
		PushExCameraHandle();
	}
}
