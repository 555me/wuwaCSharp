using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorSkinBuyDetailView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComponent
	{
		BtnMask,
		OnlyUiToggle,
		UiItemCaption,
		PanelHide,
		TxtTitle,
		TxtType,
		LeftTimeItem,
		LeftTimeText,
		MainRewardLayout,
		UiItemItemBaseB3,
		ExRewardLayout,
		UiItemItemBaseB4,
		TxtContent,
		BtnConfirmB,
		PanelHorizontalLayout,
		TxtPrice,
		DiscountText,
		PanelGot,
		PanelTagRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorSkinBuyDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorSkinBuyDetailView motorSkinBuyDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorSkinBuyDetailView.TotalTopUpTagItem = new TotalTopUpPayAdditiveTagItem();
					UniTask val = motorSkinBuyDetailView.TotalTopUpTagItem.CreateByResourceIdAsync("UiItem_CumulativeRechargeScoreTag", motorSkinBuyDetailView.GetItem(18));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private const int DEFAULT_MOTOR_SKIN_ID = 89200000;

	private const string MOTORCYCLE_SHOP_ROOT_VIEW_CAMERA_CONFIG_ID = "摩托车贴纸商城";

	private MotorSkinBuyDetailViewData? ViewData;

	private int CurrentPayItemId;

	public UiCameraInputBinding CameraInputBinding = new UiCameraInputBinding();

	private string? WaitCameraId;

	private PopupCaptionItem? CaptionItem;

	private bool CurrentDiscountState;

	private bool CanLoadModel;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? MainRewardLayout;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ExRewardLayout;

	private bool IsObserving;

	private TotalTopUpPayAdditiveTagItem? TotalTopUpTagItem;

	private int CurrentGoodsId;

	private const int MOTOR_SHOP_HELP_ID = 478;

	private const int MOTOR_FIXED_FRAME_ID = 89400001;

	public MotorSkinBuyDetailViewData? GetViewData()
	{
		return ViewData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickOnlyUiToggle));
		num++;
		span2[num] = (13, new Action(OnClickBtnConfirmB));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(2));
		CaptionItem.SetCloseCallBack(OnCloseView);
		ViewData = OpenParam as MotorSkinBuyDetailViewData;
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetHelpCallBack(OnClickedHelpButton);
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		}
		MainRewardLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(8), InitGridItem);
		ExRewardLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(10), InitGridItem);
		CurrentGoodsId = (ViewData.GetCurrentGoodsData()?.GetCurrentGoodsData()?.GetGoodsId()).GetValueOrDefault();
		TotalTopUpTagItem?.RefreshByGoodsId(CurrentGoodsId);
	}

	private SkinRewardItemGrid InitGridItem()
	{
		return new SkinRewardItemGrid();
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MotorcycleUiModelUtil.Instance.CreateMotor(ref VehicleSkeletalHandle))
		{
			MotorcycleUiModelUtil.Instance.AlignMotorToSceneCase(VehicleSkeletalHandle);
			MotorcycleUiModelUtil.Instance.SetSoarWingEnabled(VehicleSkeletalHandle, isEnabled: true);
			InitMotorModel();
			InitCameraInputData();
		}
	}

	private void InitMotorModel()
	{
		HandleMotorShowByRewardList();
	}

	private void HandleMotorShowByRewardList()
	{
		List<TItem> obj = (OpenParam as MotorSkinBuyDetailViewData)?.GetCurrentGoodsData()?.GetMainReward() ?? new List<TItem>();
		int num = 0;
		int frameId = 89400001;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (TItem item in obj)
		{
			int itemId = item.ItemData.ItemId;
			switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId))
			{
			case InventoryDefine.EItemDataType.MotorSkinItem:
				num = itemId;
				break;
			case InventoryDefine.EItemDataType.MotorFrameItem:
				frameId = itemId;
				break;
			case InventoryDefine.EItemDataType.MotorStickerItem:
				list.Add(itemId);
				break;
			case InventoryDefine.EItemDataType.MotorDecorationItem:
				list2.Add(itemId);
				break;
			}
		}
		if (num != 0)
		{
			MotorcycleUiModelUtil.Instance.LoadMotorBySkinId(VehicleSkeletalHandle, num);
			return;
		}
		MotorcycleUiModelParam param = new MotorcycleUiModelParam
		{
			FrameId = frameId,
			StickerIds = list.ToArray(),
			DecorationIds = list2.ToArray()
		};
		MotorcycleUiModelUtil.Instance.LoadMotorByParam(VehicleSkeletalHandle, param);
	}

	public void InitCameraInputData()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		SUiRoleCameraSetting? roleCameraConfig = UiRoleCameraConfig.Instance.GetRoleCameraConfig("摩托车贴纸商城");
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

	protected override void OnBeforeDestroy()
	{
		MotorcycleUiModelUtil.Instance.DestroyMotor(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	protected override void OnBeforeShow()
	{
		MotorcycleUiModelUtil.Instance.SetSoarWingEnabled(VehicleSkeletalHandle, isEnabled: true);
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: true);
		HandleMotorShowByRewardList();
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		MotorSkinBuyDetailViewData viewData = ViewData;
		ShopMotorSkinData shopMotorSkinData = viewData?.GetCurrentGoodsData();
		MotorSkinData motorSkinData = shopMotorSkinData?.GetMotorSkinData();
		if (viewData == null || shopMotorSkinData == null || motorSkinData == null)
		{
			return;
		}
		Nullable motorSkinShow = motorSkinData.GetMotorSkinShow();
		if (motorSkinShow.HasValue)
		{
			shopMotorSkinData.GetCurrentGoodsData().SaveRemindState((long)TimeUtil.Instance.GetServerTime());
			bool ifCanBuy = shopMotorSkinData.GetIfCanBuy();
			((UUIItem)GetText(15)).SetUIActive(ifCanBuy);
			((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(ifCanBuy);
			GetItem(17).SetUIActive(!ifCanBuy);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			MotorSkinShow value = motorSkinShow.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(5);
			value = motorSkinShow.Value;
			instance2.SetLocalTextNew(text2, value.TypeDescription);
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text3 = GetText(12);
			value = motorSkinShow.Value;
			instance3.SetLocalTextNew(text3, value.Desc ?? "");
			string discountText = viewData.GetDiscountText();
			((UUIItem)GetText(16)).SetUIActive(discountText != "");
			GetText(16).SetText(discountText, true);
			RefreshLeftTime(viewData);
			bool ifDirect = viewData.GetIfDirect();
			IPriceData priceData = viewData.GetPriceData();
			if (ifDirect)
			{
				GetText(15).SetText(viewData.GetDirectPriceText(), true);
			}
			else if (priceData != null)
			{
				GetText(15).SetText(priceData.NowPrice.ToString(), true);
			}
			int? num = priceData?.OriginalPrice;
			if (num.HasValue)
			{
				GetText(15).SetText("<s>" + num.Value + "</s>", true);
			}
			RefreshMainReward(ViewData);
			RefreshExtraReward(ViewData);
			if (ifCanBuy)
			{
				TotalTopUpTagItem?.RefreshByGoodsId(CurrentGoodsId);
			}
			else
			{
				TotalTopUpTagItem?.SetUiActive(visibility: false);
			}
		}
	}

	private void RefreshLeftTime(MotorSkinBuyDetailViewData data)
	{
		(EPayCountTimeType, IPayShowCountDownRemainTime, double)? tuple = data.GetCurrentGoodsData()?.GetCurrentGoodsData().GetCountDownData();
		if (!tuple.HasValue)
		{
			return;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) value = tuple.Value;
		if (value.Item3 == 0.0)
		{
			GetItem(6).SetUIActive(false);
			return;
		}
		IPayShowCountDownRemainTime item = value.Item2;
		GetItem(6).SetUIActive(true);
		if (item is PayShowCountDownRemainTime<string> val)
		{
			UUIText? text = GetText(7);
			if (text != null)
			{
				text.SetText(val.Value, true);
			}
		}
		else
		{
			IRemainTime val2 = (IRemainTime)(object)((item is IRemainTime) ? item : null);
			if (val2 != null)
			{
				LguiUtil.Instance.SetLocalText(GetText(7), val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue));
			}
		}
	}

	private void RefreshMainReward(MotorSkinBuyDetailViewData? data)
	{
		if (data == null || data.GetCurrentGoodsData() == null)
		{
			return;
		}
		List<TItem> mainReward = data.GetCurrentGoodsData().GetMainReward();
		List<SkinRewardData> list = new List<SkinRewardData>();
		foreach (TItem item in mainReward)
		{
			SkinRewardData skinRewardData = new SkinRewardData();
			skinRewardData.ItemData = item;
			skinRewardData.FinishState = !data.GetCurrentGoodsData().GetIfCanBuy();
			list.Add(skinRewardData);
		}
		MainRewardLayout?.RefreshByData(list);
	}

	private void RefreshExtraReward(MotorSkinBuyDetailViewData? data)
	{
		if (data != null && data.GetCurrentGoodsData() != null)
		{
			TItem? otherReward = data.GetCurrentGoodsData().GetOtherReward();
			if (otherReward.HasValue)
			{
				SkinRewardData skinRewardData = new SkinRewardData();
				skinRewardData.ItemData = otherReward.Value;
				skinRewardData.FinishState = !data.GetCurrentGoodsData().GetIfCanBuy();
				ExRewardLayout?.RefreshByData(new List<SkinRewardData> { skinRewardData });
			}
		}
	}

	protected override void OnAfterShow()
	{
		CameraInputBinding.Bind();
	}

	protected override void OnTick(float delta)
	{
		PayShopGoods payShopGoods = ViewData?.GetCurrentGoodsData()?.GetCurrentGoodsData();
		if (payShopGoods == null)
		{
			return;
		}
		if (payShopGoods.NeedDown())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
			Action value = () =>
			{
				CloseMe();
			};
			confirmBoxDataNew.FunctionMap[1] = value;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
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
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.PayShopRefresh);
			confirmBoxDataNew2.FunctionMap[2] = RefreshView;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
	}

	protected override void OnBeforeHide()
	{
		CameraInputBinding.Unbind();
		MotorcycleUiModelUtil.Instance.SetSoarWingEnabled(VehicleSkeletalHandle, isEnabled: false);
		MotorcycleUiModelUtil.Instance.ClearMotorBuff(VehicleSkeletalHandle);
		MotorcycleUiModelUtil.Instance.ShowMotor(VehicleSkeletalHandle, isShow: false);
	}

	private void OnCloseView()
	{
		CloseMe();
	}

	private void OnClickBtnConfirmB()
	{
		PayShopController.Instance.OpenBuySkinDetailView(ViewData.GetCurrentGoodsData().GetCurrentGoodsData());
	}

	private void OnClickOnlyUiToggle(EToggleState toggleState)
	{
		IsObserving = !IsObserving;
		bool state = IsObserving;
		if (!state)
		{
			GetItem(3).SetUIActive(!state);
			PlaySequence("UiIn", () =>
			{
			}, blockClick: true);
			return;
		}
		PlaySequence("UiOut", () =>
		{
			if (!IsDestroyOrDestroying)
			{
				GetItem(3).SetUIActive(!state);
			}
		}, blockClick: true);
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (handleData.GetHandleName() == WaitCameraId)
		{
			WaitCameraId = null;
			if (!CanLoadModel)
			{
				CanLoadModel = true;
			}
		}
	}

	private void OnClickedHelpButton()
	{
		HelpController.Instance.OpenHelpById(478);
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
}
