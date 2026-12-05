using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SkinBuyDetailView : UiTickViewBase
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
		ExtraRewardText
	}

	private SkinBuyDetailViewData? ViewData;

	private int CurrentSkinTypeIndex;

	private PopupCaptionItem? CaptionItem;

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	private Nullable CurrentDragPosition;

	private UiCameraInputComponent? UiCameraInputComponent;

	private UiCameraLogicComponent? UiCameraLogicComponent;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ItemLayout;

	private double LastClickButtonTime;

	private double LastSwitchTime;

	private bool CurrentDiscountState;

	private int CurrentPayItemId;

	public SkinBuyDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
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
			(41, typeof(UUITexture)),
			(42, typeof(UUIText)),
			(43, typeof(UUITexture)),
			(44, typeof(UUIText)),
			(45, typeof(UUIItem)),
			(46, typeof(UUIItem)),
			(47, typeof(UUIItem)),
			(48, typeof(UUIExtendToggle)),
			(49, typeof(UUIExtendToggle)),
			(50, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickDetailIconButton)),
			(3, new Action(OnClickLeftButton)),
			(4, new Action(OnClickRightButton)),
			(17, new Action(OnClickBuyButton)),
			(8, new Action<EToggleState>(OnClickToggleLeft)),
			(31, new Action<EToggleState>(OnClickToggleRight)),
			(1, new Action<EToggleState>(OnClickOnlyUiToggle)),
			(48, new Action<EToggleState>(OnClickToggleMale)),
			(49, new Action<EToggleState>(OnClickToggleFemale))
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
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected void RemoveCameraEventListener()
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
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		RefreshView();
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		if (goodsId == ViewData.GetCurrentGoodsData()?.GetCurrentGoodsData().GetGoodsId())
		{
			RefreshView();
		}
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
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraInputComponent = orCreateCamera.GetUiCameraComponent<UiCameraInputComponent>();
		UiCameraLogicComponent = orCreateCamera.GetUiCameraComponent<UiCameraLogicComponent>();
		int itemId = ViewData.GetCurrentSkinData().GetItemId();
		SUiRoleCameraSetting? roleCameraConfigBySkin = UiRoleCameraConfig.Instance.GetRoleCameraConfigBySkin(configId, itemId);
		if (!roleCameraConfigBySkin.HasValue)
		{
			return;
		}
		UiCameraLogicComponent.InitDataByConfig(roleCameraConfigBySkin.Value);
		UiCameraLogicComponent.SetNeedFloorReflection(state: true);
		FVectorDouble sourceLocation = ((AActor)TsUiSceneRoleActor).D_K2_GetActorLocation();
		int roleId = ViewData.GetCurrentSkinData().GetRoleId();
		if (roleId == 0)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			string roleBody = value.RoleBody;
			SUiRoleCameraOffsetSetting? roleCameraOffsetConfig = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(roleBody);
			if (roleCameraOffsetConfig.HasValue)
			{
				UiCameraLogicComponent.UpdateData(sourceLocation, roleCameraOffsetConfig.Value.镜头浮动最大高度, roleCameraOffsetConfig.Value.镜头浮动最低高度, roleCameraOffsetConfig.Value.镜头浮动最长臂长, roleCameraOffsetConfig.Value.镜头浮动最短臂长);
				UiCameraInputComponent.Activate();
				UiCameraInputComponent.ResumeTick();
			}
		}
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
				Log.Instance.Warn((ELogModule)67, (ELogAuthor)59, "手柄重置皮肤预览Ui镜头失败，当前镜头不可重置", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	protected override void OnStart()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInSkinView);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(CloseView);
		ViewData = OpenParam as SkinBuyDetailViewData;
		CaptionItem.SetTitleLocalText(ViewData.GetPreviewTitle());
		CaptionItem.SetTitleIconByResourceId("RoleSkinShopTitle_Icon");
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetHelpCallBack(OnClickedHelpButton);
		ItemLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(10), InitGridItem);
		GetExtendToggle(8).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		GetExtendToggle(31).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		ResetCurrentSkinTypeIndex();
	}

	private bool CanToggleExecuteChange()
	{
		if (TimeUtil.Instance.GetServerTimeStamp() - LastSwitchTime < (double)SkinConfig.Instance.GetSkinDetailButtonSwitchGap())
		{
			return false;
		}
		return true;
	}

	private SkinRewardItemGrid InitGridItem()
	{
		return new SkinRewardItemGrid();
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
		int roleId = ViewData.GetCurrentSkinData().GetRoleId();
		if (roleId != 0)
		{
			RoleController.Instance.RefreshUiSceneRoleActorByConfigId(roleId, ViewData.GetCurrentSkinData().GetItemId(), RefreshWeaponMesh);
			EventSystem.Instance.Emit(EEventName.OnSelectedRoleChanged);
		}
	}

	private void RefreshMontageByCurrentSkinType()
	{
		EPerformanceRoleState roleState = ((CurrentSkinTypeIndex == 0) ? EPerformanceRoleState.Attribute_Perform : EPerformanceRoleState.Weapon);
		(TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleStateMachineComponent>())?.SetState(roleState);
	}

	private void RefreshWeaponMesh()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ViewData?.GetCurrentSkinData().GetSuitWeaponSkinConfig();
		if (!val.HasValue)
		{
			return;
		}
		UiRoleWeaponComponent component = TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleWeaponComponent>();
		if (component != null)
		{
			UiRoleWeaponComponent uiRoleWeaponComponent = component;
			WeaponSkin value = val.Value;
			uiRoleWeaponComponent.ReplaceWeaponModel(value.Models(), () =>
			{
				component?.RefreshWeaponCase();
				component?.AttachWeaponToRole();
			});
		}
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

	private void OnClickToggleRight(EToggleState toggleState)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		CurrentSkinTypeIndex = 1;
		RefreshMontageByCurrentSkinType();
		RefreshCameraBySkinType();
		LastSwitchTime = 0.0;
		GetExtendToggle(8).SetToggleState((EToggleState)0, false, false, false);
		LastSwitchTime = TimeUtil.Instance.GetServerTimeStamp();
	}

	private void OnClickToggleLeft(EToggleState toggleState)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		CurrentSkinTypeIndex = 0;
		RefreshMontageByCurrentSkinType();
		RefreshCameraBySkinType();
		LastSwitchTime = 0.0;
		GetExtendToggle(31).SetToggleState((EToggleState)0, false, false, false);
		LastSwitchTime = TimeUtil.Instance.GetServerTimeStamp();
	}

	private void OnPlayCameraAnimationStart(UiCameraHandleData uiCameraHandleData, UiCameraHandleData cameraHandleData, string arg3)
	{
		UiCameraInputComponent?.PauseTick();
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		RefreshCameraRotationComponentByViewType();
	}

	private void RefreshCameraBySkinType()
	{
		if (CurrentSkinTypeIndex == 0)
		{
			UiLayer.Instance.SetShowMaskLayer("SkinBuyDetailView", show: true);
			UiCameraHandleData lastHandleData = UiCameraModel.Instance.GetLastHandleData();
			if (lastHandleData != null)
			{
				UiCameraModel.Instance.PushCameraHandleByHandleName(lastHandleData.GetHandleName(), blend: true, playSequence: true, "1001", checkSameHandle: true, (UiCameraDefine.IFinishData _) =>
				{
					UiLayer.Instance.SetShowMaskLayer("SkinBuyDetailView", show: false);
				});
			}
			return;
		}
		UiLayer.Instance.SetShowMaskLayer("SkinBuyDetailView", show: true);
		UiCameraHandleData lastHandleData2 = UiCameraModel.Instance.GetLastHandleData();
		if (lastHandleData2 != null)
		{
			UiCameraModel.Instance.PushCameraHandleByHandleName(lastHandleData2.GetHandleName(), blend: true, playSequence: true, "1001", checkSameHandle: true, (UiCameraDefine.IFinishData _) =>
			{
				UiLayer.Instance.SetShowMaskLayer("SkinBuyDetailView", show: false);
			});
		}
	}

	private void OnClickToggleMale(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (ViewData != null)
			{
				ViewData.SwitchToNextSkinData();
				ResetCurrentSkinTypeIndex();
				RefreshView();
				RefreshCameraBySkinType();
			}
			PlaySequence("Switch", null, blockClick: true);
		}
	}

	private void OnClickToggleFemale(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (ViewData != null)
			{
				ViewData.SwitchToNextSkinData();
				ResetCurrentSkinTypeIndex();
				RefreshView();
				RefreshCameraBySkinType();
			}
			PlaySequence("Switch", null, blockClick: true);
		}
	}

	private void OnClickOnlyUiToggle(EToggleState toggleState)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool state = GetItem(28).bIsUIActive;
		if (!state)
		{
			GetItem(28).SetUIActive(!state);
			((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
		}
		else
		{
			PlaySequence("UiOut", () =>
			{
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				GetItem(28).SetUIActive(!state);
				((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!state);
			}, blockClick: true);
		}
	}

	private void OnClickBuyButton()
	{
		if (!ViewData.GetCurrentSkinData().GetIfHaveRole())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.NoRoleBuySkin);
			confirmBoxDataNew.FunctionMap[2] = StartBuyProcess;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			StartBuyProcess();
		}
	}

	private void StartBuyProcess()
	{
		PayShopController.Instance.OpenBuySkinDetailView(ViewData.GetCurrentGoodsData().GetCurrentGoodsData());
	}

	private void OnClickRightButton()
	{
		if (!(TimeUtil.Instance.GetServerTimeStamp() - LastClickButtonTime < (double)SkinConfig.Instance.GetSkinDetailButtonGap()))
		{
			LastClickButtonTime = TimeUtil.Instance.GetServerTimeStamp();
			if (ViewData != null)
			{
				ViewData.SwitchToNextGoods();
				ResetCurrentSkinTypeIndex();
				RefreshView();
				RefreshCameraBySkinType();
			}
			PlaySequence("Switch", null, blockClick: true);
		}
	}

	private void OnClickLeftButton()
	{
		if (!(TimeUtil.Instance.GetServerTimeStamp() - LastClickButtonTime < (double)SkinConfig.Instance.GetSkinDetailButtonGap()))
		{
			LastClickButtonTime = TimeUtil.Instance.GetServerTimeStamp();
			if (ViewData != null)
			{
				ViewData.SwitchToPreGoods();
				ResetCurrentSkinTypeIndex();
				RefreshView();
				RefreshCameraBySkinType();
			}
			PlaySequence("Switch", null, blockClick: true);
		}
	}

	private void ResetCurrentSkinTypeIndex()
	{
		CurrentSkinTypeIndex = 0;
	}

	private void OnClickDetailIconButton()
	{
		SkinController.Instance.OpenSkinShowView(ViewData.GetCurrentSkinData().GetItemId());
	}

	private void RefreshView()
	{
		ViewData?.GetCurrentGoodsData()?.GetCurrentGoodsData().SaveRemindState((long)TimeUtil.Instance.GetServerTime());
		RefreshLeftButton(ViewData);
		RefreshRightButton(ViewData);
		RefreshSexPanel(ViewData);
		RefreshTitleText(ViewData);
		RefreshSubTitleText(ViewData);
		RefreshDescText(ViewData);
		RefreshSwitchItem(ViewData);
		RefreshRoleTexture(ViewData);
		RefreshWeaponTexture(ViewData);
		RefreshWeaponQualityTexture(ViewData);
		RefreshRoleQualityTexture(ViewData);
		RefreshDiscountText(ViewData);
		RefreshDiscountTime(ViewData);
		RefreshBuyItemIcon(ViewData);
		RefreshNowPriceText(ViewData);
		RefreshSourcePriceText(ViewData);
		RefreshPriceTextShowState(ViewData);
		RefreshBuyButtonState(ViewData);
		RefreshHaveItem(ViewData);
		RefreshNotHaveRoleItem(ViewData);
		RefreshExtraReward(ViewData);
		RefreshSwitchToggleByIndex();
		RefreshMontageByCurrentSkinType();
		RefreshRolePerformance();
		RefreshExtraRewardItem(ViewData);
		RefreshEffectItem(ViewData);
		RefreshCouponPrice(ViewData);
	}

	private void RefreshSwitchToggleByIndex()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(8).SetToggleState((EToggleState)(CurrentSkinTypeIndex == 0), false, false, false);
		GetExtendToggle(31).SetToggleState((EToggleState)(CurrentSkinTypeIndex == 1), false, false, false);
		RefreshMontageByCurrentSkinType();
	}

	private void RefreshDescText(SkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			GetText(12).SetText("", true);
			return;
		}
		string desc = data.GetCurrentSkinData().GetDesc();
		LguiUtil.Instance.SetLocalTextNew(GetText(12), desc);
	}

	private void RefreshTitleText(SkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			GetText(5).SetText("", true);
			return;
		}
		string titleName = data.GetCurrentSkinData().GetTitleName();
		LguiUtil.Instance.SetLocalTextNew(GetText(5), titleName);
	}

	private void RefreshSubTitleText(SkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			GetText(6).SetText("", true);
			return;
		}
		string subTitle = data.GetCurrentSkinData().GetSubTitle();
		LguiUtil.Instance.SetLocalTextNew(GetText(6), subTitle);
	}

	private void RefreshRightButton(SkinBuyDetailViewData? data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = data?.CheckIfHaveMutiGood() ?? false;
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void RefreshLeftButton(SkinBuyDetailViewData? data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = data?.CheckIfHaveMutiGood() ?? false;
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void RefreshSwitchItem(SkinBuyDetailViewData? data)
	{
		if (data != null)
		{
			bool ifNeedShowSwitchItem = data.GetIfNeedShowSwitchItem();
			GetItem(7).SetUIActive(ifNeedShowSwitchItem);
		}
	}

	private void RefreshRoleTexture(SkinBuyDetailViewData? data)
	{
		if (data != null)
		{
			string buyPreviewRoleCardPath = data.GetCurrentSkinData().GetBuyPreviewRoleCardPath();
			SetTextureByPath(buyPreviewRoleCardPath, GetTexture(23));
		}
	}

	private void RefreshRoleQualityTexture(SkinBuyDetailViewData? data)
	{
		if (data != null)
		{
			string buyPreviewRoleQualityBgPath = data.GetCurrentSkinData().GetBuyPreviewRoleQualityBgPath();
			SetTextureByPath(buyPreviewRoleQualityBgPath, GetTexture(22));
		}
	}

	private void RefreshWeaponTexture(SkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(26)).SetUIActive(false);
		}
		else if (data.GetCurrentSkinData().GetSuitWeaponSkinId() > 0)
		{
			string suitWeaponPreviewTexturePath = data.GetCurrentSkinData().GetSuitWeaponPreviewTexturePath();
			SetTextureByPath(suitWeaponPreviewTexturePath, GetTexture(26));
			((UUIItem)GetTexture(26)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetTexture(26)).SetUIActive(false);
		}
	}

	private void RefreshWeaponQualityTexture(SkinBuyDetailViewData? data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			GetItem(25).SetUIActive(false);
		}
		else if (data.GetCurrentSkinData().GetSuitWeaponSkinId() > 0)
		{
			RoleSkin roleSkinConfig = data.GetCurrentSkinData().GetRoleSkinConfig();
			FColor color = FColor.FromHex(roleSkinConfig.SuitWeaponSkinColor);
			((UUIItem)GetTexture(30)).SetColor(color);
			GetItem(25).SetUIActive(true);
		}
		else
		{
			GetItem(25).SetUIActive(false);
		}
	}

	private void RefreshDiscountText(SkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			GetItem(18).SetUIActive(false);
			return;
		}
		string discountText = data.GetDiscountText();
		GetItem(18).SetUIActive(discountText != "");
		GetText(19).SetText(discountText, true);
	}

	private void RefreshDiscountTime(SkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			GetItem(20).SetUIActive(false);
			return;
		}
		object discountTimeData = data.GetDiscountTimeData();
		if (discountTimeData == null)
		{
			GetItem(20).SetUIActive(false);
			return;
		}
		GetItem(20).SetUIActive(true);
		UUIText text = GetText(21);
		if (discountTimeData is PayShowCountDownRemainTime<string> val)
		{
			text.SetText(val.Value, true);
		}
		else if (discountTimeData is PayShowCountDownRemainTime<IRemainTime> val2)
		{
			LguiUtil.Instance.SetLocalText(text, val2.Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.Value.TimeValue));
		}
	}

	private void RefreshBuyItemIcon(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			((UUIItem)GetTexture(14)).SetUIActive(false);
			return;
		}
		bool ifDirect = data.GetIfDirect();
		((UUIItem)GetTexture(14)).SetUIActive(!ifDirect);
		if (!ifDirect)
		{
			IPriceData priceData = data.GetPriceData();
			if (priceData != null)
			{
				SetItemIcon(GetTexture(14), priceData.CurrencyId);
			}
		}
	}

	private void RefreshSourcePriceText(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null || !data.GetCurrentGoodsData().GetIfCanBuy())
		{
			GetText(16).SetText("", true);
			return;
		}
		if (data.GetIfDirect())
		{
			GetText(16).SetText("", true);
			return;
		}
		IPriceData priceData = data.GetPriceData();
		if (priceData != null)
		{
			int? originalPrice = priceData.OriginalPrice;
			if (!originalPrice.HasValue)
			{
				((UUIItem)GetText(16)).SetUIActive(false);
				return;
			}
			((UUIItem)GetText(16)).SetUIActive(true);
			GetText(16).SetText("<s>" + originalPrice.Value + "</s>", true);
		}
	}

	private void RefreshNowPriceText(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			GetText(15).SetText("", true);
			return;
		}
		if (data.GetIfDirect())
		{
			string directPriceText = data.GetDirectPriceText();
			GetText(15).SetText(directPriceText, true);
			return;
		}
		IPriceData priceData = data.GetPriceData();
		if (priceData != null)
		{
			int nowPrice = priceData.NowPrice;
			GetText(15).SetText(nowPrice.ToString(), true);
		}
	}

	private void RefreshPriceTextShowState(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			((UUIItem)GetText(15)).SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetCurrentGoodsData().GetIfCanBuy();
		CommonItemData availableCouponItem = data.GetCurrentGoodsData().GetCurrentGoodsData().GetAvailableCouponItem();
		GetItem(38).SetUIActive(ifCanBuy && availableCouponItem == null);
		GetItem(39).SetUIActive(ifCanBuy && availableCouponItem != null);
	}

	private void RefreshBuyButtonState(SkinBuyDetailViewData? data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			((ULGUIBehaviour)GetButton(17)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetCurrentGoodsData().GetIfCanBuy();
		((ULGUIBehaviour)GetButton(17)).RootUIComp.Get().SetUIActive(ifCanBuy);
	}

	private void RefreshHaveItem(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			GetItem(27).SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetCurrentGoodsData().GetIfCanBuy();
		GetItem(27).SetUIActive(!ifCanBuy);
	}

	private void RefreshNotHaveRoleItem(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			GetItem(13).SetUIActive(false);
			return;
		}
		bool ifHaveSkinNeedRole = data.GetIfHaveSkinNeedRole();
		GetItem(13).SetUIActive(!ifHaveSkinNeedRole);
	}

	private void RefreshExtraReward(SkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			return;
		}
		if (data.GetIsActivityReward())
		{
			TItem[] connectOtherReward = data.GetConnectOtherReward();
			List<SkinRewardData> list = new List<SkinRewardData>();
			TItem[] array = connectOtherReward;
			foreach (TItem value in array)
			{
				SkinRewardData skinRewardData = new SkinRewardData();
				skinRewardData.ItemData = value;
				skinRewardData.FinishState = data.GetCurrentSkinData().GetItemCount() >= 1;
				list.Add(skinRewardData);
			}
			ItemLayout?.SetActive(list.Count != 0);
			ItemLayout?.RefreshByData(list);
		}
		else if (data.GetCurrentGoodsData() == null)
		{
			ItemLayout?.SetActive(bActive: false);
		}
		else
		{
			TItem[] otherReward = data.GetCurrentGoodsData().GetOtherReward();
			List<SkinRewardData> list2 = new List<SkinRewardData>();
			TItem[] array = otherReward;
			foreach (TItem value2 in array)
			{
				SkinRewardData skinRewardData2 = new SkinRewardData();
				skinRewardData2.ItemData = value2;
				skinRewardData2.FinishState = !data.GetCurrentGoodsData().GetIfCanBuy();
				list2.Add(skinRewardData2);
			}
			ItemLayout?.SetActive(list2.Count != 0);
			ItemLayout?.RefreshByData(list2);
		}
	}

	private void RefreshExtraRewardItem(SkinBuyDetailViewData? data)
	{
		if (data != null)
		{
			if (data.GetIsActivityReward())
			{
				GetItem(9).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(50), "RoverSkinEvent_ExtraReward");
			}
			else if (data.GetCurrentGoodsData() == null)
			{
				GetItem(9).SetUIActive(false);
			}
			else
			{
				GetItem(9).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(50), "PrefabTextitem_RoleSkinExtraAcquisition_Text");
			}
		}
	}

	private void RefreshEffectItem(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			GetItem(33).SetUIActive(false);
			GetItem(32).SetUIActive(false);
		}
		else
		{
			bool uIActive = data.GetCurrentSkinData().GetSuitWeaponSkinId() > 0;
			GetItem(33).SetUIActive(uIActive);
			GetItem(32).SetUIActive(uIActive);
		}
	}

	private void RefreshCouponPrice(SkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null || data.GetIfDirect())
		{
			return;
		}
		CommonItemData availableCouponItem = data.GetCurrentGoodsData().GetCurrentGoodsData().GetAvailableCouponItem();
		if (availableCouponItem != null)
		{
			IPriceData priceData = data.GetPriceData();
			if (priceData != null)
			{
				int valueOrDefault = priceData.OriginalPrice.GetValueOrDefault();
				int availableCouponDiscount = data.GetCurrentGoodsData().GetCurrentGoodsData().GetAvailableCouponDiscount();
				int nowPrice = priceData.NowPrice;
				GetText(40).SetText($"-{availableCouponDiscount}", true);
				GetText(42).SetText($"<s>{valueOrDefault}</s>", true);
				GetText(44).SetText(nowPrice.ToString(), true);
				SetItemIcon(GetTexture(41), availableCouponItem.GetConfigId());
				SetItemIcon(GetTexture(43), priceData.CurrencyId);
			}
		}
	}

	private void RefreshSexPanel(SkinBuyDetailViewData? data)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			UUIItem? item = GetItem(47);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		bool isActivityReward = data.GetIsActivityReward();
		UUIItem? item2 = GetItem(47);
		if (item2 != null)
		{
			item2.SetUIActive(isActivityReward);
		}
		CaptionItem.SetHelpBtnActive(!isActivityReward);
		UUIExtendToggle? extendToggle = GetExtendToggle(48);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(data.GetIndex() == 0), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(49);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleStateForce((EToggleState)(data.GetIndex() == 1), false, false, false);
		}
	}

	protected override void OnTick(float delta)
	{
		PayShopGoods payShopGoods = ViewData?.GetCurrentGoodsData()?.GetCurrentGoodsData();
		if (payShopGoods == null)
		{
			return;
		}
		if (CurrentPayItemId != payShopGoods.GetGoodsData()?.Id)
		{
			CurrentPayItemId = payShopGoods.GetGoodsData().Id;
			CurrentDiscountState = payShopGoods.HasDiscount();
			return;
		}
		bool flag = payShopGoods.HasDiscount();
		if (CurrentDiscountState != flag && CurrentPayItemId == payShopGoods.GetGoodsData()?.Id)
		{
			CurrentDiscountState = flag;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
			confirmBoxDataNew.FunctionMap[2] = RefreshView;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(169);
	}
}
