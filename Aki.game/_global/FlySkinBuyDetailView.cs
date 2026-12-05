using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class FlySkinBuyDetailView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponent
	{
		CaptionItem = 0,
		OnlyUiToggle = 1,
		DetailIconButton = 2,
		ButtonLeft = 3,
		ButtonRight = 4,
		TitleText = 5,
		SubTitleText = 6,
		SwitchItem = 7,
		ToggleLeft = 8,
		ExtraRewardItem = 9,
		ExtraRewardContentHorizontalLayout = 10,
		RewardItem = 11,
		DescText = 12,
		NotHaveRoleItem = 13,
		BuyItemIcon = 14,
		NowPrice = 15,
		BeforePrice = 16,
		BuyButton = 17,
		DiscountItem = 18,
		DiscountText = 19,
		LeftTimeItem = 20,
		LeftTimeText = 21,
		QualityTexture = 22,
		ItemTexture = 23,
		FrameTexture = 24,
		WeaponRootItem = 25,
		WeaponTexture = 26,
		HaveItem = 27,
		HideUiParentItem = 28,
		DragComponent = 29,
		WeaponQualityTexture = 30,
		ToggleRight = 31,
		EffectItemB = 32,
		EffectItemA = 33,
		TextureToggleLeft = 34,
		TextToggleLeft = 35,
		TextureToggleRight = 36,
		TextToggleRight = 37,
		ItemGamePadKeyTipA = 45,
		ItemGamePadKeyTipB = 46
	}

	private FlySkinBuyDetailViewData? ViewData;

	private EFlySkinType CurrentFlySkinType = EFlySkinType.Paragliding;

	private int CurrentPayItemId;

	private SkeletalObserverHandle? GliderObserver;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private string? WaitCameraId;

	private bool CanPushCamera;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ItemLayout;

	private double LastClickButtonTime;

	private double LastSwitchTime;

	private bool CurrentDiscountState;

	private bool CanLoadModel;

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
			(45, typeof(UUIItem)),
			(46, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickLeftButton)),
			(4, new Action(OnClickRightButton)),
			(17, new Action(OnClickBuyButton)),
			(8, new Action<EToggleState>(OnClickToggleLeft)),
			(31, new Action<EToggleState>(OnClickToggleRight)),
			(1, new Action<EToggleState>(OnClickOnlyUiToggle))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnRefreshGoods);
		EventSystem.Instance.Add<PayItemSuccess>(EEventName.OnPayItemSuccess, OnPayItemSuccess);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	protected override void OnStart()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseView);
		ViewData = OpenParam as FlySkinBuyDetailViewData;
		CaptionItem.SetTitleLocalText(ViewData.GetPreviewTitle());
		CaptionItem.SetTitleIconByResourceId("FlySkinShopTitle_Icon");
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetHelpCallBack(OnClickedHelpButton);
		ItemLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(10), InitGridItem);
		GetExtendToggle(8).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		GetExtendToggle(31).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		ResetCurrentFlySkinType();
		string stringConfig = ConfigCommonParamById.GetStringConfig("ShopPreviewGliderSkinIcon");
		string stringConfig2 = ConfigCommonParamById.GetStringConfig("ShopPreviewSoarWingSkinIcon");
		SetTextureByPath(stringConfig, GetTexture(34));
		SetTextureByPath(stringConfig2, GetTexture(36));
		string stringConfig3 = ConfigCommonParamById.GetStringConfig("ShopPreviewGliderSkinText");
		string stringConfig4 = ConfigCommonParamById.GetStringConfig("ShopPreviewSoarWingSkinText");
		LguiUtil.Instance.SetLocalTextNew(GetText(35), stringConfig3);
		LguiUtil.Instance.SetLocalTextNew(GetText(37), stringConfig4);
		GetItem(7).SetUIActive(true);
		GetItem(25).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		UUIItem? item = GetItem(45);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(46);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private SkinRewardItemGrid InitGridItem()
	{
		return new SkinRewardItemGrid();
	}

	protected override void OnHandleLoadScene()
	{
		InitGliderObserver();
		InitCameraInputData();
	}

	private void InitGliderObserver()
	{
		UiSceneManager.Instance.InitGliderSkeletalHandle();
		SkeletalObserverHandle gliderSkeletalHandle = UiSceneManager.Instance.GetGliderSkeletalHandle();
		if (gliderSkeletalHandle != null)
		{
			(gliderSkeletalHandle.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag(FlySkinDefine.DEFAULT_FLY_SKIN_CASE);
			GliderObserver = gliderSkeletalHandle;
		}
	}

	public void InitCameraInputData()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		string rowName = "翱翔滑翔皮肤旋转查看";
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig(rowName);
		if (roleCameraConfig.HasValue && GliderObserver?.Model != null)
		{
			AActor actorWithTag = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName(FlySkinDefine.flySkinTypeToCase[CurrentFlySkinType]).Value, (ECollectActorType)1);
			if (actorWithTag != null)
			{
				FVectorDouble val = actorWithTag.D_K2_GetActorLocation();
				UiCameraInputBindingData data = new UiCameraInputBindingData
				{
					DragComponent = GetDraggable(29),
					CameraSettingConfig = roleCameraConfig.Value,
					SourceLocation = FVectorDouble.op_Implicit(ref val)
				};
				CameraInputBinding.Configure(data);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		CanPushCamera = true;
		TryPushCamera();
		TryLoadModel();
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		FlySkinBuyDetailViewData viewData = ViewData;
		ShopFlySkinData shopFlySkinData = viewData?.GetCurrentGoodsData();
		FlySkinData flySkinData = viewData?.GetCurrentSkinData(CurrentFlySkinType);
		if (viewData == null || shopFlySkinData == null || flySkinData == null)
		{
			return;
		}
		shopFlySkinData.GetCurrentGoodsData().SaveRemindState((long)TimeUtil.Instance.GetServerTime());
		bool uIActive = viewData?.CheckIfHaveMutiGood() ?? false;
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
		bool ifCanBuy = shopFlySkinData.GetIfCanBuy();
		((UUIItem)GetText(15)).SetUIActive(ifCanBuy);
		((ULGUIBehaviour)GetButton(17)).RootUIComp.Get().SetUIActive(ifCanBuy);
		GetItem(27).SetUIActive(!ifCanBuy);
		bool uIActive2 = viewData.GetCurrentSkinData(CurrentFlySkinType).GetSkinGrade() == 1;
		GetItem(33).SetUIActive(uIActive2);
		GetItem(32).SetUIActive(uIActive2);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), flySkinData.GetTitleName());
		LguiUtil.Instance.SetLocalTextNew(GetText(6), flySkinData.GetSubTitle());
		LguiUtil.Instance.SetLocalTextNew(GetText(12), flySkinData.GetDesc());
		SetTextureByPath(flySkinData.GetPreviewTextureInBuyView(), GetTexture(23));
		SetTextureByPath(flySkinData.GetBuyPreviewQualityBgPath(), GetTexture(22));
		string discountText = viewData.GetDiscountText();
		GetItem(18).SetUIActive(discountText != "");
		GetText(19).SetText(discountText, true);
		object discountTimeData = viewData.GetDiscountTimeData();
		if (discountTimeData == null)
		{
			GetItem(20).SetUIActive(false);
		}
		else
		{
			GetItem(20).SetUIActive(true);
			if (discountTimeData is string text)
			{
				UUIText? text2 = GetText(21);
				if (text2 != null)
				{
					text2.SetText(text, true);
				}
			}
			else
			{
				IRemainTime val = (IRemainTime)((discountTimeData is IRemainTime) ? discountTimeData : null);
				if (val != null)
				{
					LguiUtil.Instance.SetLocalText(GetText(21), val.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val.TimeValue));
				}
			}
		}
		bool ifDirect = viewData.GetIfDirect();
		IPriceData priceData = viewData.GetPriceData();
		((UUIItem)GetTexture(14)).SetUIActive(!ifDirect);
		if (ifDirect)
		{
			GetText(15).SetText(viewData.GetDirectPriceText(), true);
		}
		else if (priceData != null)
		{
			SetItemIcon(GetTexture(14), priceData.CurrencyId);
			GetText(15).SetText(priceData.NowPrice.ToString(), true);
		}
		int? num = priceData?.OriginalPrice;
		if (!num.HasValue || num.Value == 0)
		{
			((UUIItem)GetText(16)).SetUIActive(false);
		}
		else
		{
			((UUIItem)GetText(16)).SetUIActive(true);
			GetText(16).SetText("<s>" + num.Value + "</s>", true);
		}
		GetExtendToggle(8).SetToggleState((EToggleState)(CurrentFlySkinType == EFlySkinType.Paragliding), false, false, false);
		GetExtendToggle(31).SetToggleState((EToggleState)(CurrentFlySkinType == EFlySkinType.SoarWing), false, false, false);
		RefreshExtraReward(ViewData);
	}

	private void RefreshExtraReward(FlySkinBuyDetailViewData? data)
	{
		if (data == null)
		{
			return;
		}
		List<TItem> otherReward = data.GetCurrentGoodsData().GetOtherReward();
		List<SkinRewardData> list = new List<SkinRewardData>();
		foreach (TItem item in otherReward)
		{
			SkinRewardData skinRewardData = new SkinRewardData();
			skinRewardData.ItemData = item;
			skinRewardData.FinishState = !data.GetCurrentGoodsData().GetIfCanBuy();
			list.Add(skinRewardData);
		}
		ItemLayout?.SetActive(list.Count != 0);
		GetItem(9).SetUIActive(list.Count != 0);
		ItemLayout?.RefreshByData(list);
	}

	protected override void OnAfterShow()
	{
		InitGliderObserver();
		CanPushCamera = true;
		TryPushCamera();
		TryLoadModel();
	}

	private void TryPushCamera()
	{
		if (CanPushCamera)
		{
			string handleName = (WaitCameraId = SkinConfig.Instance.GetFlySkinModelCameraId(CurrentFlySkinType));
			UiCameraModel.Instance.PushCameraHandleByHandleName(handleName, blend: true, playSequence: true, "10010");
		}
	}

	public void TryLoadModel()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		UiModelBase uiModelBase = GliderObserver?.Model;
		if (uiModelBase == null)
		{
			return;
		}
		string transformByTag = FlySkinDefine.flySkinTypeToCase[CurrentFlySkinType];
		if (!CanLoadModel)
		{
			UiModelUtil.Instance.SetVisible(uiModelBase, visible: false);
			uiModelBase.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag(transformByTag);
			return;
		}
		SkinConfig instance = SkinConfig.Instance;
		EFlySkinType currentFlySkinType = CurrentFlySkinType;
		FlySkinConfig flySkinConfig = ViewData.GetCurrentSkinData(currentFlySkinType).GetFlySkinConfig();
		string standAnimPath = flySkinConfig.StandAnim;
		string flySkinSpawnEffectId = instance.GetFlySkinSpawnEffectId(currentFlySkinType);
		string flySkinSpawnMaterialController = instance.GetFlySkinSpawnMaterialController(currentFlySkinType);
		string effectPath = EffectUtil.GetEffectPath(flySkinSpawnEffectId);
		string changeMaterialControllerPath = EffectUtil.GetEffectPath(flySkinSpawnMaterialController);
		List<string> extraResourceList = new List<string> { standAnimPath, effectPath, changeMaterialControllerPath };
		UiModelLoadComponent loadComponent = uiModelBase.CheckGetComponent<UiModelLoadComponent>();
		if (loadComponent == null)
		{
			return;
		}
		uiModelBase.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag(transformByTag);
		Action loadFinishCallBack = () =>
		{
			UiModelBase uiModelBase2 = GliderObserver?.Model;
			if (uiModelBase2 != null)
			{
				UiModelUtil.Instance.SetVisible(uiModelBase2, visible: true);
				UObject? obj = loadComponent?.GetLoadedResource(standAnimPath);
				UAnimationAsset val = (UAnimationAsset)(object)((obj is UAnimationAsset) ? obj : null);
				if (val == null)
				{
					Log.Instance.Error((ELogModule)40, (ELogAuthor)72, "[FlySkin] 商城飞行皮肤待机动画预加载失败", default(ReadOnlySpan<(string, object)>));
				}
				UiModelAnimationComponent uiModelAnimationComponent = uiModelBase2.CheckGetComponent<UiModelAnimationComponent>();
				if (val != null)
				{
					uiModelAnimationComponent?.PlayAnimation(val);
				}
				UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = uiModelBase2.CheckGetComponent<UiModelRenderingMaterialComponent>();
				if (loadComponent.GetLoadedResource(changeMaterialControllerPath) is PD_CharacterControllerData_C data)
				{
					uiModelRenderingMaterialComponent?.AddRenderingMaterialByData(data);
				}
				UiModelUtil.Instance.PlayEffectOnRoot(uiModelBase2, "GliderEffect");
			}
		};
		loadComponent.LoadModelByModelId(flySkinConfig.ModelId, waitMeshStreaming: true, loadFinishCallBack, extraResourceList);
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

	protected override void OnBeforeHide()
	{
		CameraInputBinding?.Unbind();
	}

	protected override void OnBeforeDestroy()
	{
		DestroyGliderObserver();
	}

	private void DestroyGliderObserver()
	{
		UiSceneManager.Instance.DestroyGliderSkeletalHandle();
		GliderObserver = null;
	}

	private void OnCloseView()
	{
		CloseMe();
	}

	private void OnClickToggleRight(EToggleState toggleState)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CurrentFlySkinType = EFlySkinType.SoarWing;
		GetExtendToggle(8).SetToggleState((EToggleState)0, false, false, false);
		SwitchFlySkinType();
	}

	private void OnClickToggleLeft(EToggleState toggleState)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CurrentFlySkinType = EFlySkinType.Paragliding;
		GetExtendToggle(31).SetToggleState((EToggleState)0, false, false, false);
		SwitchFlySkinType();
	}

	private void SwitchFlySkinType()
	{
		LastSwitchTime = 0.0;
		RefreshView();
		TryLoadModel();
		TryPushCamera();
		LastSwitchTime = TimeUtil.Instance.GetServerTimeStamp();
	}

	private void OnClickOnlyUiToggle(EToggleState toggleState)
	{
		bool state = GetItem(28).bIsUIActive;
		if (!state)
		{
			GetItem(28).SetUIActive(!state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
		}
		else
		{
			PlaySequence("UiOut", () =>
			{
				if (!IsDestroyOrDestroying)
				{
					GetItem(28).SetUIActive(!state);
				}
			}, blockClick: true);
		}
		UUIItem? item = GetItem(46);
		if (item != null)
		{
			item.SetUIActive(state);
		}
		if (state)
		{
			CameraInputBinding.Bind();
		}
		else
		{
			CameraInputBinding.Unbind();
		}
		TryPushCamera();
	}

	private void OnClickBuyButton()
	{
		PayShopController.Instance.OpenBuySkinDetailView(ViewData.GetCurrentGoodsData().GetCurrentGoodsData());
	}

	private void OnClickRightButton()
	{
		if (!(TimeUtil.Instance.GetServerTimeStamp() - LastClickButtonTime < (double)SkinConfig.Instance.GetSkinDetailButtonGap()))
		{
			ViewData.SwitchToNextGoods();
			SwitchFlySkin();
		}
	}

	private void OnClickLeftButton()
	{
		if (!(TimeUtil.Instance.GetServerTimeStamp() - LastClickButtonTime < (double)SkinConfig.Instance.GetSkinDetailButtonGap()))
		{
			ViewData.SwitchToPreGoods();
			SwitchFlySkin();
		}
	}

	private void SwitchFlySkin()
	{
		LastClickButtonTime = TimeUtil.Instance.GetServerTimeStamp();
		ResetCurrentFlySkinType();
		RefreshView();
		TryPushCamera();
		TryLoadModel();
		PlaySequence("Switch", null, blockClick: true);
	}

	private void ResetCurrentFlySkinType()
	{
		CurrentFlySkinType = EFlySkinType.Paragliding;
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (handleData.GetHandleName() == WaitCameraId)
		{
			WaitCameraId = null;
			if (!CanLoadModel)
			{
				CanLoadModel = true;
				TryLoadModel();
			}
		}
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(318);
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

	private bool CanToggleExecuteChange()
	{
		if (TimeUtil.Instance.GetServerTimeStamp() - LastSwitchTime < (double)SkinConfig.Instance.GetSkinDetailButtonSwitchGap())
		{
			return false;
		}
		return true;
	}
}
