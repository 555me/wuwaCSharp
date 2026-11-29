using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class FlySkinShowView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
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
		ItemGamePadKeyTipB = 46,
		ToggleLayout = 47,
		ToggleMale = 48,
		ToggleFemale = 49,
		ExtraRewardText = 50,
		ItemBuyPanel = 51
	}

	private FlySkinData? SkinData;

	private EFlySkinType CurrentFlySkinType = EFlySkinType.Paragliding;

	private SkeletalObserverHandle? GliderObserver;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private string? WaitCameraId;

	private PopupCaptionItem? CaptionItem;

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
			(46, typeof(UUIItem)),
			(51, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnClickOnlyUiToggle)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivateUiCameraAnimationHandle, (Delegate)new Action<UiCameraHandleData>(OnActivateUiCameraAnimationHandle));
	}

	protected override void OnStart()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		int itemId = (int)(OpenParam ?? ((object)0));
		SkinData = FlySkinModel.Instance.GetFlySkinData(itemId);
		if (SkinData != null)
		{
			FlySkinConfig flySkinConfig = SkinData.GetFlySkinConfig();
			CurrentFlySkinType = (EFlySkinType)flySkinConfig.SkinType;
		}
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseView);
		CaptionItem.SetTitleLocalText("FlySkinShopTitle_Text");
		CaptionItem.SetTitleIconByResourceId("FlySkinShopTitle_Icon");
		CaptionItem.SetHelpBtnActive(state: false);
		CaptionItem.SetHelpCallBack(OnClickedHelpButton);
		GetItem(7).SetUIActive(false);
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
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item3 = GetItem(51);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		GetItem(9).SetUIActive(false);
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
		TryPushCamera();
		TryLoadModel();
		RefreshView();
	}

	private void RefreshView()
	{
		if (SkinData != null)
		{
			bool uIActive = SkinData.GetSkinGrade() == 1;
			GetItem(33).SetUIActive(uIActive);
			GetItem(32).SetUIActive(uIActive);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), SkinData.GetTitleName());
			LguiUtil.Instance.SetLocalTextNew(GetText(6), SkinData.GetSubTitle());
			LguiUtil.Instance.SetLocalTextNew(GetText(12), SkinData.GetDesc());
			SetTextureByPath(SkinData.GetPreviewTextureInBuyView(), GetTexture(23));
			SetTextureByPath(SkinData.GetBuyPreviewQualityBgPath(), GetTexture(22));
			GetItem(18).SetUIActive(false);
			GetItem(20).SetUIActive(false);
		}
	}

	private void TryPushCamera()
	{
		string handleName = (WaitCameraId = SkinConfig.Instance.GetFlySkinModelCameraId(CurrentFlySkinType));
		UiCameraModel.Instance.PushCameraHandleByHandleName(handleName, blend: true, playSequence: true, "10010");
	}

	public void TryLoadModel()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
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
		FlySkinConfig flySkinConfig = SkinData.GetFlySkinConfig();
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
}
