using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyStickerPreviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorDecorationPreviewComponent
	{
		public const int DragComponent = 0;

		public const int TogEye = 1;

		public const int CaptionItem = 2;

		public const int NotHideUIItem = 3;

		public const int TxtTitle = 4;

		public const int TxtSubTitle = 5;

		public const int ItemRewardLayout = 6;

		public const int RewardItem = 7;

		public const int TxtDescription = 8;

		public const int TxtItemRewardTitle = 9;
	}

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private bool IsNotHidingUi = true;

	private PopupCaptionItem? CaptionItem;

	private Nullable PreviewConfig;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ItemRewardLayout;

	protected UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private List<SkinRewardData> GetPreviewReward(IEnumerable<int> itemIdList)
	{
		List<SkinRewardData> list = new List<SkinRewardData>();
		int count = 1;
		foreach (int itemId in itemIdList)
		{
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(itemId, 0);
			SkinRewardData item = new SkinRewardData
			{
				ItemData = new TItem(itemData, count),
				FinishState = false
			};
			list.Add(item);
		}
		list.Sort((SkinRewardData a, SkinRewardData b) =>
		{
			int num = a.ItemData?.ItemData.ItemId ?? 0;
			int num2 = b.ItemData?.ItemData.ItemId ?? 0;
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(num2);
			int num3 = itemConfigData?.QualityId ?? 0;
			int num4 = itemConfigData2?.QualityId ?? 0;
			return (num3 != num4) ? (num4 - num3) : (num - num2);
		});
		return list;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIDraggableComponent)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnTogEyeClick)) };
	}

	protected override void OnStart()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(2));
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
			UUIText? text = GetText(9);
			MotorGeneralPreview value = motorGeneralPreviewConfig.Value;
			instance.SetLocalTextNew(text, value.IconTitle);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = motorGeneralPreviewConfig.Value;
			instance2.SetLocalTextNew(text2, value.Title);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(5);
			value = motorGeneralPreviewConfig.Value;
			instance3.SetLocalTextNew(text3, value.SubTitle);
			LguiUtil instance4 = LguiUtil.Instance;
			UUIText? text4 = GetText(8);
			value = motorGeneralPreviewConfig.Value;
			instance4.SetLocalTextNew(text4, value.Describe);
			ItemRewardLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(6), InitGridItem);
			value = motorGeneralPreviewConfig.Value;
			List<SkinRewardData> previewReward = GetPreviewReward(value.GetStickerArray());
			ItemRewardLayout.RefreshByData(previewReward);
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
		}
	}

	protected override void OnAfterShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable previewConfig = ref PreviewConfig;
		if (previewConfig.HasValue)
		{
			MotorGeneralPreview valueOrDefault = previewConfig.GetValueOrDefault();
			if (valueOrDefault.IsFree)
			{
				CameraInputBinding.Bind();
			}
		}
	}

	protected override void OnBeforeHide()
	{
		CameraInputBinding.Unbind();
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: false);
	}

	private SkinRewardItemGrid InitGridItem()
	{
		return new SkinRewardItemGrid();
	}

	private void InitMotorModel()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewConfig.HasValue)
		{
			MotorGeneralPreview value = PreviewConfig.Value;
			int frame = value.Frame;
			value = PreviewConfig.Value;
			int[] stickerArray = value.GetStickerArray();
			MotorcycleUiModelParam param = new MotorcycleUiModelParam
			{
				FrameId = frame,
				StickerIds = stickerArray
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
		UiManager.Instance.CloseView(EUiViewName.MotorcycleDiyStickerPreviewView);
	}

	private void OnTogEyeClick(EToggleState toggleState)
	{
		IsNotHidingUi = !IsNotHidingUi;
		GetItem(3).SetUIActive(!IsNotHidingUi);
		bool state = IsNotHidingUi;
		if (state)
		{
			GetItem(3).SetUIActive(state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
		}
		else
		{
			PlaySequence("UiOut", () =>
			{
				GetItem(3).SetUIActive(state);
			}, blockClick: true);
		}
		PushExCameraHandle();
	}
}
