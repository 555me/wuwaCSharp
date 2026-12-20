using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class EquipBuffItemDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		CaptionItem,
		OnlyUiToggle,
		DetailIconButton,
		ButtonLeft,
		ButtonRight,
		TitleText,
		SubTitleText,
		SwitchItem,
		ToggleLeft,
		ExtraRewardItem,
		ExtraRewardContentHorizontalLayout,
		RewardItem,
		DescText,
		NotHaveRoleItem,
		BuyItemIcon,
		NowPrice,
		BeforePrice,
		BuyButton,
		DiscountItem,
		DiscountText,
		LeftTimeItem,
		LeftTimeText,
		QualityTexture,
		RoleTexture,
		FrameTexture,
		WeaponRootItem,
		WeaponTexture,
		HaveItem,
		HideUiParentItem,
		DragComponent,
		WeaponQualityTexture,
		ToggleRight,
		EffectItemB,
		EffectItemA,
		TextureToggleLeft,
		TextToggleLeft,
		TextureToggleRight,
		TextToggleRight,
		ItemNonCouponPrice,
		ItemCouponPrice,
		TextCouponPrice,
		TextureCouponIcon,
		TextOriginPrice,
		TexturePriceIcon,
		TextCurPrice,
		ItemGamePadKeyTipA,
		ItemGamePadKeyTipB,
		ToggleLayout,
		ToggleMale,
		ToggleFemale,
		ExtraRewardText,
		ItemPanelBuy,
		ItemPanelRole,
		ItemPanelLeftDownBtn
	}

	private EquipBuffItemDetailViewData? ViewData;

	private int CurrentSkinTypeIndex;

	private PopupCaptionItem? CaptionItem;

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	private Nullable CurrentDragPosition;

	private UiCameraInputComponent? UiCameraInputComponent;

	private UiCameraLogicComponent? UiCameraLogicComponent;

	private float LastSwitchTime;

	private readonly List<int> disableNodeList = new List<int>
	{
		6, 7, 9, 50, 13, 47, 51, 52, 53, 8,
		31, 3, 4
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIExtendToggle)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIText)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIText)),
			(22, typeof(UUITexture)),
			(23, typeof(UUITexture)),
			(24, typeof(UUITexture)),
			(25, typeof(UUIItem)),
			(26, typeof(UUITexture)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIDraggableComponent)),
			(30, typeof(UUITexture)),
			(31, typeof(UUIExtendToggle)),
			(32, typeof(UUIItem)),
			(33, typeof(UUIItem)),
			(34, typeof(UUITexture)),
			(35, typeof(UUIText)),
			(36, typeof(UUITexture)),
			(37, typeof(UUIText)),
			(38, typeof(UUIItem)),
			(39, typeof(UUIItem)),
			(40, typeof(UUIText)),
			(43, typeof(UUITexture)),
			(42, typeof(UUIText)),
			(41, typeof(UUITexture)),
			(44, typeof(UUIText)),
			(45, typeof(UUIItem)),
			(46, typeof(UUIItem)),
			(47, typeof(UUIItem)),
			(48, typeof(UUIExtendToggle)),
			(49, typeof(UUIExtendToggle)),
			(50, typeof(UUIText)),
			(51, typeof(UUIItem)),
			(52, typeof(UUIItem)),
			(53, typeof(UUIItem))
		};
	}

	protected override void OnAddEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(29);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
		draggable.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallBack);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleLookUp, OnInputUiLookUp);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleTurn, OnInputUiTurn);
		EventSystem.Instance.Add<string, float>(EEventName.NavigationTriggerRoleZoom, OnInputUiZoom);
		EventSystem.Instance.Add(EEventName.NavigationTriggerRoleReset, (Action)OnRightStickPress);
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
		EventSystem.Instance.Add<UiCameraHandleData, UiCameraHandleData, string>(EEventName.OnPlayCameraAnimationStart, OnPlayCameraAnimationStart);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
	}

	private void RemoveCameraEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(29);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerScrollCallBack).Unbind();
		EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleLookUp, (Delegate)new Action<float>(OnInputUiLookUp));
		EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleTurn, (Delegate)new Action<float>(OnInputUiTurn));
		EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleZoom, (Delegate)new Action<string, float>(OnInputUiZoom));
		EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleReset, (Action)OnRightStickPress);
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), OnTouch);
		EventSystem.Instance.Remove(EEventName.OnPlayCameraAnimationStart, (Delegate)new Action<UiCameraHandleData, UiCameraHandleData, string>(OnPlayCameraAnimationStart));
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
	}

	protected override void OnHandleLoadScene()
	{
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			TouchMoved();
		}
	}

	private void TouchMoved()
	{
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(EFingerIndex.One, EFingerIndex.Two);
			UiCameraInputComponent.AddZoomInput(0f - fingerExpandCloseValue);
		}
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentDragPosition = eventData.GetLocalPointInPlane();
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1 || InputSettings.Instance.IsInputKeyDown("RightMouseButton"))
		{
			CurrentDragPosition = null;
			return;
		}
		Nullable currentDragPosition = CurrentDragPosition;
		CurrentDragPosition = eventData.GetLocalPointInPlane();
		if (currentDragPosition.HasValue)
		{
			float num = CurrentDragPosition.Value.X - currentDragPosition.Value.X;
			float num2 = CurrentDragPosition.Value.Y - currentDragPosition.Value.Y;
			if (num != 0f)
			{
				UiCameraInputComponent.AddYawInput(num);
			}
			if (num2 != 0f)
			{
				UiCameraInputComponent.AddPitchInput(num2);
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		CurrentDragPosition = null;
	}

	private void OnPointerScrollCallBack(ULGUIPointerEventData? eventData)
	{
		if (eventData.scrollAxisValue != 0f)
		{
			UiCameraInputComponent.AddZoomInput(0f - eventData.scrollAxisValue);
		}
	}

	protected override void OnBeforeShow()
	{
		UiModelBase uiModelBase = TsUiSceneRoleActor?.Model;
		if (uiModelBase != null)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase, visible: true);
		}
		string stringConfig = ConfigCommonParamById.GetStringConfig("ShopPreviewCharacterSkinIcon");
		string stringConfig2 = ConfigCommonParamById.GetStringConfig("ShopPreviewCharacterSkinPackIcon");
		SetTextureByPath(stringConfig, GetTexture(34));
		SetTextureByPath(stringConfig2, GetTexture(36));
		string stringConfig3 = ConfigCommonParamById.GetStringConfig("ShopPreviewCharacterSkinText");
		string stringConfig4 = ConfigCommonParamById.GetStringConfig("ShopPreviewCharacterSkinPackText");
		LguiUtil.Instance.SetLocalTextNew(GetText(35), stringConfig3);
		LguiUtil.Instance.SetLocalTextNew(GetText(37), stringConfig4);
		UUIItem? item = GetItem(45);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(46);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		RefreshView();
		foreach (int disableNode in disableNodeList)
		{
			UUIItem? item3 = GetItem(disableNode);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	protected override void OnAfterShow()
	{
		RefreshCameraRotationComponentByViewType();
	}

	protected override void OnAfterHide()
	{
		UiModelBase uiModelBase = TsUiSceneRoleActor?.Model;
		if (uiModelBase != null)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase, visible: false);
		}
	}

	private void RefreshCameraRotationComponentByViewType()
	{
		if (!UiCameraModel.Instance.IsPlayingAnimation())
		{
			string configId = ((CurrentSkinTypeIndex == 0) ? PayShopConfig.Instance.GetBuySkinDetailRoleCameraConfigId() : PayShopConfig.Instance.GetBuySkinDetailWeaponCameraConfigId());
			RefreshCameraRotationComponent(configId);
		}
	}

	private void RefreshCameraRotationComponent(string configId)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraInputComponent = orCreateCamera.GetUiCameraComponent<UiCameraInputComponent>();
		UiCameraLogicComponent = orCreateCamera.GetUiCameraComponent<UiCameraLogicComponent>();
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig(configId);
		UiCameraLogicComponent.InitDataByConfig(roleCameraConfig.Value);
		UiCameraLogicComponent.SetNeedFloorReflection(state: true);
		FVectorDouble sourceLocation = ((AActor)TsUiSceneRoleActor).D_K2_GetActorLocation();
		int roleId = ViewData.RoleSkinData.GetRoleId();
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		string roleBody = value.RoleBody;
		SUiRoleCameraOffsetSetting? roleCameraOffsetConfig = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(roleBody);
		UiCameraLogicComponent.UpdateData(sourceLocation, roleCameraOffsetConfig.Value.镜头浮动最大高度, roleCameraOffsetConfig.Value.镜头浮动最低高度, roleCameraOffsetConfig.Value.镜头浮动最长臂长, roleCameraOffsetConfig.Value.镜头浮动最短臂长);
		UiCameraInputComponent.Activate();
		UiCameraInputComponent.ResumeTick();
	}

	private void OnInputUiLookUp(float value)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddPitchInput(0f - value);
		}
	}

	private void OnInputUiTurn(float value)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddYawInput(value);
		}
	}

	private void OnInputUiZoom(string axisName, float value)
	{
		if (value != 0f && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddZoomInput(value);
		}
	}

	private void OnRightStickPress()
	{
		UiCameraModel instance = UiCameraModel.Instance;
		UiCamera camera = instance.Camera;
		UiCameraHandleData lastHandleData = instance.GetLastHandleData();
		if (camera == null || !camera.IsEntered || camera.CurrentMode != EUiCameraMode.Normal || lastHandleData == null || lastHandleData.ShouldSkipApply())
		{
			return;
		}
		UiCameraNormalMode mode = camera.GetMode<UiCameraNormalMode>();
		if (mode.State == EUiCameraNormalState.Active && !mode.IsInputBlocked && mode.TryGetLastAppliedData() == lastHandleData && camera.RefreshCameraActor())
		{
			UCineCameraComponent? cineCameraComponent = camera.CineCameraComponent;
			if (cineCameraComponent != null && ((UnrealObject)cineCameraComponent).IsValid() && lastHandleData.Refresh(instance) && !((UnrealScriptStructProxy)(object)lastHandleData.GetUiCameraAnimationConfig() == (UnrealScriptStructProxy)null) && !mode.PushCameraHandle(lastHandleData, lastHandleData, blend: true, playSequence: false, "1001"))
			{
				Log.Instance.Warn((ELogModule)69, (ELogAuthor)59, "手柄重置装备效果预览Ui镜头失败，当前镜头不可重置", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	protected override void OnStart()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInEquipBuffItemPreview);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(CloseView);
		ViewData = OpenParam as EquipBuffItemDetailViewData;
		CaptionItem.SetTitleLocalText("TotalTopUp_1003");
		CaptionItem.SetTitleIconByResourceId("EquipBuffItemDetailTitle_Icon");
		CaptionItem.SetHelpBtnActive(state: false);
		GetExtendToggle(8).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		GetExtendToggle(31).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		ResetCurrentSkinTypeIndex();
	}

	private bool CanToggleExecuteChange()
	{
		if (TimeUtil.Instance.GetServerTimeStamp() - (double)LastSwitchTime < (double)SkinConfig.Instance.GetSkinDetailButtonSwitchGap())
		{
			return false;
		}
		return true;
	}

	protected override void OnBeforeHide()
	{
		RemoveCameraEventListener();
		UiCameraInputComponent.PauseTick();
	}

	protected override void OnBeforeDestroy()
	{
		UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraInputComponent?.Deactivate();
		UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
		TsUiSceneRoleActor = null;
	}

	private void RefreshRolePerformance()
	{
		int roleId = ViewData.RoleSkinData.GetRoleId();
		if (roleId > 0)
		{
			RoleController.Instance.RefreshUiSceneRoleActorByConfigId(roleId, ViewData.RoleSkinData.GetItemId(), () =>
			{
			});
		}
		EventSystem.Instance.Emit(EEventName.OnSelectedRoleChanged);
	}

	private void CloseView()
	{
		CloseMe();
	}

	protected override void OnHandleReleaseScene()
	{
		HandleReleaseScene();
	}

	private void HandleReleaseScene()
	{
	}

	private void OnPlayCameraAnimationStart(UiCameraHandleData uiCameraHandleData, UiCameraHandleData cameraHandleData, string arg3)
	{
		UiCameraInputComponent?.PauseTick();
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		RefreshCameraRotationComponentByViewType();
	}

	private void ResetCurrentSkinTypeIndex()
	{
		CurrentSkinTypeIndex = 0;
	}

	private void RefreshView()
	{
		RefreshTitleText(ViewData);
		RefreshDescText(ViewData);
		RefreshRolePerformance();
	}

	private void RefreshDescText(EquipBuffItemDetailViewData? data)
	{
		if (data == null)
		{
			GetText(12).SetText("", true);
			return;
		}
		string description = data.Description;
		LguiUtil.Instance.SetLocalTextNew(GetText(12), description);
	}

	private void RefreshTitleText(EquipBuffItemDetailViewData? data)
	{
		if (data == null)
		{
			GetText(5).SetText("", true);
			return;
		}
		string titleName = data.TitleName;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), titleName);
	}
}
