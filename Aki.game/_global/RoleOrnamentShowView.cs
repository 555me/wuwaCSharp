using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Ornament;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleOrnamentShowView : UiTickViewBase, IUiViewCameraBehavior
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
		ItemBuyPanel = 51,
		ItemRolePanel = 52,
		ItemBottomLeftPanel = 53,
		ItemGamePadKeyTipC = 54,
		SpecialBgTexture = 55,
		ItemCountDownPanel = 56,
		TextCountDown = 57,
		TextDirectTips = 58,
		ItemTagRoot = 60
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleOrnamentShowView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleOrnamentShowView roleOrnamentShowView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				string text = TotalTopUpController.Instance?.GetCurrentTagResourcesId() ?? "";
				if (!(text == ""))
				{
					roleOrnamentShowView.TotalTopUpTagItem = new TotalTopUpPayAdditiveTagItem();
					UniTask val2 = roleOrnamentShowView.TotalTopUpTagItem.CreateByResourceIdAsync(text, roleOrnamentShowView.GetItem(60));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				goto end_IL_000e;
				IL_00b0:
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
	private struct _003COnHandlePostLoadSceneAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleOrnamentShowView _003C_003E4__this;

		private Awaiter<TsUiSceneRoleActor> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleOrnamentShowView roleOrnamentShowView = _003C_003E4__this;
			try
			{
				Awaiter<TsUiSceneRoleActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (roleOrnamentShowView.TsUiSceneRoleActor == null)
				{
					val = RoleController.Instance.LoadUiSceneRoleActorByConfigIdAsync(EUiModelUseWay.RoleInSkinView, roleOrnamentShowView.ResolvedRoleId, roleOrnamentShowView.SkinId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<TsUiSceneRoleActor>, _003COnHandlePostLoadSceneAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
				TsUiSceneRoleActor result = val.GetResult();
				roleOrnamentShowView.TsUiSceneRoleActor = result;
				if (!roleOrnamentShowView.IsDestroyOrDestroying)
				{
					(roleOrnamentShowView.TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
					UiSceneManager.Instance.AddUiShowRoomShowActor((AActor?)(object)roleOrnamentShowView.TsUiSceneRoleActor, includeFromChildActors: true);
					roleOrnamentShowView.RefreshOrnamentModel();
					roleOrnamentShowView.InitCameraInputData();
				}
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

	private const int SHOP_HELP_ID = 627;

	private int SkinId;

	private int OrnamentId;

	private int ResolvedRoleId;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private PopupCaptionItem? CaptionItem;

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	private ShopRoleOrnamentData? ShopRoleOrnamentData;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ExtraRewardLayout;

	private int CurrentPayItemId;

	private bool CurrentDiscountState;

	private bool CurrentInSellTime;

	private TotalTopUpPayAdditiveTagItem? TotalTopUpTagItem;

	private bool IsBuyPreview => ShopRoleOrnamentData != null;

	public RoleOrnamentShowView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		IReadOnlyList<UiCameraHandleData> normalHandleStack = UiCameraModel.Instance.NormalHandleStack;
		for (int i = 0; i < normalHandleStack.Count; i++)
		{
			if (normalHandleStack[i].GetViewId() == viewId)
			{
				return;
			}
		}
		UiCameraHandleData uiCameraHandleData = CreateCameraHandleData();
		if (uiCameraHandleData != null)
		{
			uiCameraHandleData.SetViewId(viewId);
			UiCameraModel.Instance.PushCameraHandle(uiCameraHandleData, blend: false, playSequence: false);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView(viewName, nextViewName, closeViewId, operationType);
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
			(45, typeof(UUIItem)),
			(46, typeof(UUIItem)),
			(51, typeof(UUIItem)),
			(52, typeof(UUIItem)),
			(53, typeof(UUIItem)),
			(54, typeof(UUIItem)),
			(55, typeof(UUITexture)),
			(56, typeof(UUIItem)),
			(57, typeof(UUIText)),
			(58, typeof(UUIText)),
			(60, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action<EToggleState>(OnClickOnlyUiToggle)),
			(17, new Action(OnClickBuyButton))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Add(EEventName.PayShopGoodsBuy, (Action)OnPayShopGoodsBuy);
		EventSystem.Instance.Add(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnRefreshGoods));
		EventSystem.Instance.Remove(EEventName.PayShopGoodsBuy, (Action)OnPayShopGoodsBuy);
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__22))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__23))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		InitData();
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseView);
		CaptionItem.SetTitleLocalText("UiDynamicTab_222_TabName");
		CaptionItem.SetTitleIcon("/Game/Aki/UI/UIResources/Common/Atlas/TabIcon/SP_IconRoleAccessoriesSkin.SP_IconRoleAccessoriesSkin");
		bool isBuyPreview = IsBuyPreview;
		CaptionItem.SetHelpBtnActive(isBuyPreview);
		CaptionItem.SetHomeBtnShowState(isBuyPreview);
		if (isBuyPreview)
		{
			CaptionItem.SetHelpCallBack(OnClickedHelpButton);
		}
		GetItem(7).SetUIActive(false);
		GetItem(25).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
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
		UUIItem? item3 = GetItem(54);
		if (item3 != null)
		{
			item3.SetUIActive(false);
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
		UUIItem? item4 = GetItem(51);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		GetItem(9).SetUIActive(false);
		((UUIItem)GetTexture(55)).SetUIActive(true);
		GetItem(56).SetUIActive(false);
		((UUIItem)GetText(16)).SetUIActive(false);
		GetItem(27).SetUIActive(false);
		((ULGUIBehaviour)GetButton(17)).RootUIComp.Get().SetUIActive(false);
		ExtraRewardLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(10), InitExtraRewardGridItem);
	}

	private SkinRewardItemGrid InitExtraRewardGridItem()
	{
		return new SkinRewardItemGrid();
	}

	protected override void OnBeforeDestroy()
	{
		if (TsUiSceneRoleActor != null)
		{
			UiModelBase model = TsUiSceneRoleActor.Model;
			if (model != null)
			{
				UiModelUtil.RefreshRoleOrnaments(model, null, forceRefresh: true);
			}
			UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
		}
		TsUiSceneRoleActor = null;
	}

	protected override void OnHandleReleaseScene()
	{
	}

	protected override void OnBeforeShow()
	{
		if (TsUiSceneRoleActor?.Model != null)
		{
			UiModelUtil.Instance.SetVisible(TsUiSceneRoleActor.Model, visible: true);
		}
		RefreshView();
		if (IsAllowCameraRotate())
		{
			CameraInputBinding.Bind();
		}
		TryPlayRoleMontage();
	}

	protected override void OnAfterHide()
	{
		if (TsUiSceneRoleActor?.Model != null)
		{
			UiModelUtil.Instance.SetVisible(TsUiSceneRoleActor.Model, visible: false);
		}
	}

	protected override void OnBeforeHide()
	{
		CameraInputBinding.Unbind();
	}

	private void InitData()
	{
		RoleOrnamentShowViewParams roleOrnamentShowViewParams = (RoleOrnamentShowViewParams)OpenParam;
		OrnamentId = roleOrnamentShowViewParams.OrnamentId;
		ShopRoleOrnamentData = roleOrnamentShowViewParams.BuyDetailData;
		int? num = roleOrnamentShowViewParams.SkinId;
		if (num.HasValue)
		{
			SkinId = num.Value;
		}
		else
		{
			int[] roleSkinIds = RoleOrnamentModel.Instance.GetRoleOrnamentData(OrnamentId).GetRoleSkinIds();
			foreach (int num2 in roleSkinIds)
			{
				int roleId = RoleSkinModel.Instance.GetRoleSkinData(num2).GetRoleId();
				if (RoleModel.Instance.IsMainRole(roleId))
				{
					if (roleId == RoleModel.Instance.GetCurSelectMainRoleId())
					{
						num = num2;
						break;
					}
					continue;
				}
				num = num2;
				break;
			}
			SkinId = num ?? roleSkinIds[0];
		}
		ResolvedRoleId = RoleSkinModel.Instance.GetRoleSkinData(SkinId).GetRoleId();
		if (!roleOrnamentShowViewParams.SkinId.HasValue && UiSceneManager.Instance.HasRoleSystemRoleActor())
		{
			UiRoleDataComponent uiRoleDataComponent = UiSceneManager.Instance.GetRoleSystemRoleActor()?.Model?.CheckGetComponent<UiRoleDataComponent>();
			if (uiRoleDataComponent != null && uiRoleDataComponent.RoleConfigId == ResolvedRoleId)
			{
				SkinId = uiRoleDataComponent.RoleSkinId;
			}
		}
	}

	private void TryPushCamera()
	{
		UiCameraHandleData uiCameraHandleData = CreateCameraHandleData();
		if (uiCameraHandleData != null)
		{
			uiCameraHandleData.SetViewId(GetViewId());
			string viewName = "RoleOrnamentShowView";
			UiLayer.Instance.SetShowMaskLayer(viewName, show: true);
			UiCameraModel.Instance.PushCameraHandle(uiCameraHandleData, blend: true, playSequence: true, "1001", checkSameHandle: true, (UiCameraDefine.IFinishData _) =>
			{
				UiLayer.Instance.SetShowMaskLayer(viewName, show: false);
			});
		}
	}

	private UiCameraHandleData? CreateCameraHandleData()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Nullable ornamentConfig = RoleConfig.Instance.GetOrnamentConfig(OrnamentId);
		if (!ornamentConfig.HasValue)
		{
			return null;
		}
		Ornament value = ornamentConfig.Value;
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(SkinId);
		if (!roleSkinConfig.HasValue)
		{
			return null;
		}
		RoleSkin value2 = roleSkinConfig.Value;
		string text;
		if (IsHidingUi())
		{
			if (!RoleModel.Instance.IsMainRole(value2.RoleId))
			{
				text = value.HideUiCamera(0) ?? string.Empty;
			}
			else
			{
				MainRoleConfig value3 = RoleConfig.Instance.GetMainRoleById(value2.RoleId).Value;
				text = ((value3.Gender == 1) ? (value.HideUiCamera(0) ?? string.Empty) : (value.HideUiCamera(1) ?? string.Empty));
			}
		}
		else if (!RoleModel.Instance.IsMainRole(value2.RoleId))
		{
			text = value.UiCamera(0) ?? string.Empty;
		}
		else
		{
			MainRoleConfig value4 = RoleConfig.Instance.GetMainRoleById(value2.RoleId).Value;
			text = ((value4.Gender == 1) ? (value.UiCamera(0) ?? string.Empty) : (value.UiCamera(1) ?? string.Empty));
		}
		return UiCameraUtil.CreateHandleData(text, text);
	}

	private UiCameraInputBindingData GetCameraInputData()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(OrnamentId).Value;
		string text = (IsHidingUi() ? value.HideUiCameraConfig : value.UiCameraConfig);
		if (string.IsNullOrEmpty(text))
		{
			text = PayShopConfig.Instance.GetBuySkinDetailRoleCameraConfigId();
		}
		string text2 = (IsHidingUi() ? value.HideUiCameraOffsetConfig : value.UiCameraOffsetConfig);
		SUiRoleCameraSetting value2 = UiRoleCameraConfig.Instance.GetRoleCameraConfig(text).Value;
		SUiRoleCameraOffsetSetting? cameraOffsetConfig = null;
		if (!string.IsNullOrEmpty(text2))
		{
			SUiRoleCameraOffsetSetting? roleCameraOffsetConfig = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(text2);
			if (roleCameraOffsetConfig.HasValue)
			{
				cameraOffsetConfig = roleCameraOffsetConfig.Value;
			}
		}
		FVectorDouble val = ((AActor)TsUiSceneRoleActor).D_K2_GetActorLocation();
		return new UiCameraInputBindingData
		{
			DragComponent = GetDraggable(29),
			CameraSettingConfig = value2,
			CameraOffsetConfig = cameraOffsetConfig,
			SourceLocation = FVectorDouble.op_Implicit(ref val)
		};
	}

	private void InitCameraInputData()
	{
		UiCameraInputBindingData cameraInputData = GetCameraInputData();
		CameraInputBinding.Configure(cameraInputData);
	}

	private void UpdateCameraInputData()
	{
		UiCameraInputBindingData cameraInputData = GetCameraInputData();
		CameraInputBinding.Configure(cameraInputData);
		if (IsAllowCameraRotate())
		{
			CameraInputBinding.Bind();
		}
		else
		{
			CameraInputBinding.Unbind();
		}
	}

	private void RefreshView()
	{
		if (OrnamentId != 0)
		{
			ShopRoleOrnamentData?.GetPayShopGoods()?.SaveRemindState((long)TimeUtil.Instance.GetServerTime());
			RoleOrnamentData roleOrnamentData = RoleOrnamentModel.Instance.GetRoleOrnamentData(OrnamentId);
			GetItem(33).SetUIActive(false);
			GetItem(32).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), roleOrnamentData.GetName());
			LguiUtil.Instance.SetLocalTextNew(GetText(6), roleOrnamentData.GetSubTitle());
			LguiUtil.Instance.SetLocalTextNew(GetText(12), roleOrnamentData.GetBgDescription());
			SetTextureByPath(roleOrnamentData.GetPreviewTextureInBuyView(), GetTexture(23));
			SetTextureByPath(roleOrnamentData.GetBuyPreviewQualityBgPath(), GetTexture(22));
			GetItem(18).SetUIActive(false);
			GetItem(20).SetUIActive(false);
			RefreshBuyPart();
			RefreshExtraReward();
			RefreshSellCountDown();
		}
	}

	private void RefreshExtraReward()
	{
		ShopRoleOrnamentData shopRoleOrnamentData = ShopRoleOrnamentData;
		List<(int, int)> list = shopRoleOrnamentData?.GetOtherRewardSimple();
		List<SkinRewardData> list2 = new List<SkinRewardData>();
		if (list != null)
		{
			foreach (var item in list)
			{
				SkinRewardData skinRewardData = new SkinRewardData();
				skinRewardData.ItemData = new TItem(new InventoryDefine.GetItemData(item.Item1, 0), item.Item2);
				skinRewardData.FinishState = shopRoleOrnamentData != null && !shopRoleOrnamentData.GetIfCanBuy();
				list2.Add(skinRewardData);
			}
		}
		bool flag = list2.Count != 0;
		ExtraRewardLayout?.SetActive(flag);
		GetItem(9).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(50), "PrefabTextitem_RoleSkinExtraAcquisition_Text");
			ExtraRewardLayout?.RefreshByData(list2);
		}
	}

	private void RefreshSellCountDown()
	{
		UUIItem item = GetItem(56);
		UUIText text = GetText(57);
		ShopRoleOrnamentData shopRoleOrnamentData = ShopRoleOrnamentData;
		if (shopRoleOrnamentData == null)
		{
			item.SetUIActive(false);
			return;
		}
		PayShopGoods currentGoodsData = shopRoleOrnamentData.GetCurrentGoodsData();
		if (currentGoodsData.HasDiscount() || !currentGoodsData.InUnPermanentSellTime())
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		((UUIItem)text).SetUIActive(true);
		IPayShowCountDownRemainTime endTimeRemainData = currentGoodsData.GetEndTimeRemainData();
		if (endTimeRemainData is PayShowCountDownRemainTime<string> val)
		{
			text.SetText(val.Value, true);
			return;
		}
		IRemainTime val2 = (IRemainTime)(object)((endTimeRemainData is IRemainTime) ? endTimeRemainData : null);
		if (val2 != null)
		{
			LguiUtil.Instance.SetLocalText(text, val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue));
		}
	}

	private void RefreshOrnamentModel()
	{
		if (!IsDestroyOrDestroying && TsUiSceneRoleActor != null)
		{
			OrnamentModelContext[] contexts = new OrnamentModelContext[1] { UiModelUtil.BuildOrnamentModelContext(SkinId, OrnamentId) };
			TsUiSceneRoleActor.Model?.CheckGetComponent<UiRoleOrnamentComponent>()?.RefreshModels(contexts);
		}
	}

	private bool IsAllowCameraRotate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(OrnamentId).Value;
		if (!IsHidingUi())
		{
			return value.AllowUiCameraRotate;
		}
		return value.AllowHideUiCameraRotate;
	}

	private bool IsHidingUi()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		return (int)GetExtendToggle(1).GetToggleState() == 1;
	}

	private void TryPlayRoleMontage()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(OrnamentId).Value;
		if (value.UiRoleState != 0)
		{
			RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Favor);
			return;
		}
		RoleController.Instance.SetInstantAttributeBlend(RoleUtils.NeedInstantAttributeBlend(ResolvedRoleId));
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
	}

	private void OnCloseView()
	{
		CloseMe();
	}

	protected override void OnTick(float delta)
	{
		if (!IsBuyPreview)
		{
			return;
		}
		PayShopGoods payShopGoods = ShopRoleOrnamentData?.GetCurrentGoodsData();
		if (payShopGoods == null)
		{
			return;
		}
		int num = payShopGoods.GetGoodsData()?.Id ?? 0;
		bool flag = payShopGoods.HasDiscount();
		bool flag2 = payShopGoods.InSellTime();
		if (CurrentPayItemId != num)
		{
			CurrentPayItemId = num;
			CurrentDiscountState = flag;
			CurrentInSellTime = flag2;
		}
		if (CurrentDiscountState != flag || CurrentInSellTime != flag2)
		{
			CurrentDiscountState = flag;
			CurrentInSellTime = flag2;
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				CloseMe();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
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
		UUIItem? item = GetItem(54);
		if (item != null)
		{
			item.SetUIActive(state);
		}
		TryPushCamera();
		UpdateCameraInputData();
	}

	private bool GetIfHaveRoleForCurrentOrnament()
	{
		int? num = RoleSkinModel.Instance.GetRoleSkinData(SkinId)?.GetRoleId();
		if (!num.HasValue)
		{
			return true;
		}
		return RoleModel.Instance.GetRoleInstanceById(num.Value) != null;
	}

	private void StartBuyProcess(PayShopGoods goods)
	{
		if (goods.IfPayGift())
		{
			PayGiftController.Instance.SdkPay(goods.GetGoodsId());
		}
		else
		{
			PayShopController.Instance.OpenBuyViewByGoodsId(goods);
		}
	}

	private void RefreshBuyButtonState(ShopRoleOrnamentData? data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			((ULGUIBehaviour)GetButton(17)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetIfCanBuy();
		((ULGUIBehaviour)GetButton(17)).RootUIComp.Get().SetUIActive(ifCanBuy);
	}

	private void RefreshHaveItem(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			GetItem(27).SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetIfCanBuy();
		GetItem(27).SetUIActive(!ifCanBuy);
	}

	private void RefreshNotHaveRoleItem(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			GetItem(13).SetUIActive(false);
			return;
		}
		bool ifHaveRoleForCurrentOrnament = GetIfHaveRoleForCurrentOrnament();
		GetItem(13).SetUIActive(!ifHaveRoleForCurrentOrnament);
	}

	private void RefreshBuyItemIcon()
	{
		UUITexture texture = GetTexture(14);
		if (texture == null || ShopRoleOrnamentData == null)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		bool ifDirect = ShopRoleOrnamentData.GetIfDirect();
		((UUIItem)texture).SetUIActive(!ifDirect);
		if (!ifDirect)
		{
			IPriceData priceData = ShopRoleOrnamentData.GetPriceData();
			SetItemIcon(texture, priceData.CurrencyId);
		}
	}

	private void RefreshBuyPart()
	{
		if (ShopRoleOrnamentData == null)
		{
			GetItem(51).SetUIActive(false);
			return;
		}
		bool ifCanBuy = ShopRoleOrnamentData.GetIfCanBuy();
		GetItem(51).SetUIActive(ifCanBuy);
		RefreshBuyItemIcon();
		bool ifDirect = ShopRoleOrnamentData.GetIfDirect();
		((UUIItem)GetText(58)).SetUIActive(ifDirect);
		((UUIItem)GetText(15)).SetUIActive(true);
		if (ifDirect)
		{
			string directPriceText = ShopRoleOrnamentData.GetDirectPriceText();
			GetText(15).SetText(directPriceText, true);
		}
		else
		{
			IPriceData priceData = ShopRoleOrnamentData.GetPriceData();
			GetText(15).SetText(priceData.NowPrice.ToString(), true);
		}
		RefreshBuyButtonState(ShopRoleOrnamentData);
		RefreshHaveItem(ShopRoleOrnamentData);
		RefreshNotHaveRoleItem(ShopRoleOrnamentData);
		TotalTopUpTagItem?.RefreshByGoodsId(ShopRoleOrnamentData.GetCurrentGoodsData().GetGoodsId());
	}

	private void OnClickBuyButton()
	{
		ShopRoleOrnamentData shopRoleOrnamentData = ShopRoleOrnamentData;
		if (shopRoleOrnamentData == null || !shopRoleOrnamentData.GetIfCanBuy())
		{
			return;
		}
		PayShopGoods goods = shopRoleOrnamentData.GetPayShopGoods();
		goods.SaveRemindState((long)TimeUtil.Instance.GetServerTime());
		if (!GetIfHaveRoleForCurrentOrnament())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.NoRoleBuySkin);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				StartBuyProcess(goods);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			StartBuyProcess(goods);
		}
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		RefreshView();
	}

	private void OnPayShopGoodsBuy()
	{
		RefreshView();
	}

	private void OnRefreshGoods(int goodsId, PayShopDefine.EPayShopTabType shopId, int tabId)
	{
		int? num = ShopRoleOrnamentData?.GetPayShopGoods()?.GetGoodsId();
		if (num.HasValue && goodsId == num)
		{
			RefreshView();
		}
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(627);
	}
}
